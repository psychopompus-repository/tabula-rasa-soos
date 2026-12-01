// WorldOS1N.cs - World OS, stage 1N: stage 1's world (a copy of WorldOS.cs, which is untouched) plus the NESS energy layer
// behind the flag Energy: quanta, influx by source rule S2/S3, upkeep rising with age, dissolution, endowment, an exact ledger.
// Design (written before this code): world-os\NESS-stage1N_design_v0.2_2026-11-28.md (stage 1: STAGE-0-1_design_v0.1_2026-11-22.md)
// With Energy = false every added rule is skipped and the dynamics are stage 1's (check N-S2).
// Plain C# 5, no external packages: compiles with PowerShell Add-Type on Windows, or in a .NET console app on Linux.
// Usage (PowerShell): see world-os\run\run-sanity.ps1 and run-stage1.ps1.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

public static partial class WorldOS1N
{
    // ---------------- constants from the design (sections 2-6) ----------------
    public const int M = 65536, Slice = 20, MaxErrors = 50, MinAlloc = 12, MaxAlloc = 1024, NOpcodes = 24, MaxTemplate = 8;
    public const double Mu = 0.002, Delta = 0.05, Tau = 1.25e7;
    public const long SampleEvery = 10000000L;
    public const int FINDB = 0, FINDF = 1, MOVBA = 2, SUB = 3, ALLOC = 4, COPY = 5, DEC = 6, IFNZ = 7, JMPB = 8, GATE = 9, DIVIDE = 10;
    public static readonly string[] FuncNames = { "findb", "findf", "movBA", "sub", "alloc", "copy", "dec", "ifnz", "jmpb", "gate", "divide" };
    public static readonly string[] ArmNames = { "A", "B", "C" };
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;

    // opcodes: 0 = nop0, 1 = nop1, then function f has a-synonym 2 + 2f and b-synonym 3 + 2f
    public static int Op(int f, bool b) { return 2 + 2 * f + (b ? 1 : 0); }
    public static int Func(int op) { return op < 2 ? -1 : (op - 2) >> 1; }
    public static bool IsB(int op) { return op >= 2 && ((op - 2) & 1) == 1; }
    // cost by context (0 = L, 1 = H): a-synonyms 1 in L and 2 in H; b-synonyms the reverse; nops 1
    public static int Cost(int op, int ctx) { if (op < 2) return 1; bool b = IsB(op); return ctx == 0 ? (b ? 2 : 1) : (b ? 1 : 2); }
    static bool TakesTemplate(int op) { int f = Func(op); return f == FINDB || f == FINDF || f == JMPB; }
    public static int Cap(int len) { return 20 * len + 100; }

    // ---------------- the ancestor (design section 4) ----------------
    public static byte[] Ancestor()
    {
        var a = new List<byte>();
        Action<int[]> T = bits => { foreach (int b in bits) a.Add((byte)b); };
        Action<int> F = f => a.Add((byte)Op(f, false));
        T(new[] { 1, 1, 1, 0 });            // 0-3   start marker
        F(FINDB); T(new[] { 0, 0, 0, 1 });  // 4, 5-8
        F(MOVBA);                           // 9
        F(FINDF); T(new[] { 0, 0, 1, 1 });  // 10, 11-14
        F(SUB);                             // 15
        F(ALLOC);                           // 16
        T(new[] { 1, 0, 1, 0 });            // 17-20 loop marker
        F(COPY); F(DEC); F(IFNZ);           // 21-23
        F(JMPB); T(new[] { 0, 1, 0, 1 });   // 24, 25-28
        F(GATE); F(DIVIDE);                 // 29-30
        F(JMPB); T(new[] { 0, 0, 0, 1 });   // 31, 32-35
        T(new[] { 1, 1, 0, 0 });            // 36-39 end marker
        return a.ToArray();
    }

    // ---------------- the CPU and the interpreter (design section 3), shared by the world and the sandbox ----------------
    public class Cpu
    {
        public int Start, Len, Ip, A, B, C, CStart = -1, CLen, W, Errors;
        public bool GatePassed, FailedGate;
    }

    public abstract class Env
    {
        public byte[] Mem; public int Ctx;
        public abstract bool Alloc(Cpu c, int size);   // false only if the requester itself was removed
        public abstract void Gate(Cpu c);
        public abstract void Divide(Cpu c);
        public abstract int CopyValue(int v);
    }

    static int ReadTemplate(byte[] mem, Cpu c, int pos, out int bits)
    {
        bits = 0; int n = 0;
        while (n < MaxTemplate && n < c.Len)
        {
            int v = mem[c.Start + (pos + n) % c.Len];
            if (v > 1) break;
            bits |= v << n; n++;
        }
        return n;
    }
    static bool Matches(byte[] mem, Cpu c, int s, int n, int bits)
    {
        for (int j = 0; j < n; j++)
        {
            int v = mem[c.Start + (s + j) % c.Len];
            if (v > 1 || v != 1 - ((bits >> j) & 1)) return false;
        }
        return true;
    }
    static int MatchBack(byte[] mem, Cpu c, int n, int bits)
    {
        for (int k = 1; k < c.Len; k++) { int s = ((c.Ip - k) % c.Len + c.Len) % c.Len; if (Matches(mem, c, s, n, bits)) return s; }
        return -1;
    }
    static int MatchFwd(byte[] mem, Cpu c, int from, int n, int bits)
    {
        for (int k = 0; k < c.Len; k++) { int s = (from + k) % c.Len; if (Matches(mem, c, s, n, bits)) return s; }
        return -1;
    }

    // executes the instruction at IP; the caller has already checked that its cost fits the slice
    public static void Step(Env env, Cpu c)
    {
        byte[] mem = env.Mem; int op = mem[c.Start + c.Ip]; int f = Func(op);
        int next = (c.Ip + 1) % c.Len;
        switch (f)
        {
            case -1: c.Ip = next; break;
            case FINDB:
                {
                    int bits; int n = ReadTemplate(mem, c, next, out bits);
                    int s = n == 0 ? -1 : MatchBack(mem, c, n, bits);
                    if (s < 0) c.Errors++; else c.A = c.Start + s;
                    c.Ip = (c.Ip + 1 + n) % c.Len; break;
                }
            case FINDF:
                {
                    int bits; int n = ReadTemplate(mem, c, next, out bits);
                    int s = n == 0 ? -1 : MatchFwd(mem, c, (c.Ip + 1 + n) % c.Len, n, bits);
                    if (s < 0) c.Errors++; else c.A = c.Start + s + n;
                    c.Ip = (c.Ip + 1 + n) % c.Len; break;
                }
            case MOVBA: c.B = c.A; c.Ip = next; break;
            case SUB: c.C = c.A - c.B; c.Ip = next; break;
            case ALLOC:
                if (c.CStart >= 0 || c.C < MinAlloc || c.C > MaxAlloc) c.Errors++;
                else { c.GatePassed = false; c.FailedGate = false; if (!env.Alloc(c, c.C)) return; }
                c.Ip = next; break;
            case COPY:
                if (c.B < c.Start || c.B >= c.Start + c.Len || c.CStart < 0 || c.W >= c.CLen) c.Errors++;
                else { mem[c.CStart + c.W] = (byte)env.CopyValue(mem[c.B]); c.W++; c.B++; }
                c.Ip = next; break;
            case DEC: c.C--; c.Ip = next; break;
            case IFNZ:
                if (c.C != 0) c.Ip = next;
                else
                {
                    int op2 = mem[c.Start + next]; int skip = 1;
                    if (TakesTemplate(op2)) { int b2; skip += ReadTemplate(mem, c, (next + 1) % c.Len, out b2); }
                    c.Ip = (next + skip) % c.Len;
                }
                break;
            case JMPB:
                {
                    int bits; int n = ReadTemplate(mem, c, next, out bits);
                    int s = n == 0 ? -1 : MatchBack(mem, c, n, bits);
                    if (s < 0) { c.Errors++; c.Ip = (c.Ip + 1 + n) % c.Len; } else c.Ip = (s + n) % c.Len;
                    break;
                }
            case GATE: env.Gate(c); c.Ip = next; break;
            default: env.Divide(c); c.Ip = next; break;   // DIVIDE
        }
    }

    // ---------------- the sandbox (design section 5): the code alone, private empty memory, no copy noise ----------------
    class SandEnv : Env
    {
        public bool Divided, GateSeen, GateBeforeDivide;
        public override bool Alloc(Cpu c, int size) { c.CStart = c.Len; c.CLen = size; c.W = 0; return true; }
        public override void Gate(Cpu c) { GateSeen = true; }   // inside the sandbox, gate is a no-op [as coded]
        public override void Divide(Cpu c)
        {
            if (c.CStart >= 0 && c.W == c.CLen) { Divided = true; GateBeforeDivide = GateSeen; }
            else c.Errors++;
        }
        public override int CopyValue(int v) { return v; }
    }
    // time units to the first successful divide, or -1 if it does not divide within the cap
    public static int Sandbox(byte[] code, int ctx, out bool gateBefore)
    {
        var env = new SandEnv { Mem = new byte[code.Length + MaxAlloc], Ctx = ctx };
        Array.Copy(code, env.Mem, code.Length);
        var c = new Cpu { Start = 0, Len = code.Length };
        int t = 0, cap = Cap(code.Length);
        while (true)
        {
            int cost = Cost(env.Mem[c.Ip], ctx);
            if (t + cost > cap) break;
            Step(env, c); t += cost;
            if (env.Divided) { gateBefore = env.GateBeforeDivide; return t; }
        }
        gateBefore = false; return -1;
    }

    // ---------------- organisms and the world (design sections 2, 5, 7) ----------------
    public class Org : Cpu
    {
        public int Id, Life; public long Birth, Debt; public bool Alive = true;
        public long Store, BirthRound;                       // 1N: energy store (quanta) and birth round
        public long StoreAtCut = -1;                         // 1N relaxation: the store when the source was cut (-1: born after the cut)
        public int TL, TH; public bool GateL, GateH; public byte[] Code;
    }

    public partial class World : Env
    {
        public int Arm, Seed; public double MuW = Mu; public long RunLength;
        public Random R, Obs;
        public long Clock, NextSwitch, NextSample;
        public List<Org> Orgs = new List<Org>();
        Queue<Org> byBirth = new Queue<Org>();
        SortedList<int, int> free = new SortedList<int, int>();
        int freeTotal = M, nextId = 0; public int Pop;
        Dictionary<string, int[]> cache = new Dictionary<string, int[]>();
        public byte[] AncestorCode; int ancTL, ancTH;
        // counters (totals, and per sample period)
        public long Births, NonViable, GateTests, GateRejects, SandboxUnits, Switches;
        long pBirths, pNonViable, pGateTests, pGateRejects, pSandbox, pSpent;
        public List<byte[]> FirstChildren = new List<byte[]>();
        public StringBuilder Samples = new StringBuilder(), SwitchLog = new StringBuilder();
        public bool Extinct;

        // ---- 1N energy layer (design v0.2 section 2); all integer ----
        public bool Energy; public int Source = 2;            // 2 = S2 (by code length), 3 = S3 (equal per organism)
        public long Jin = 243139; public const int Q = 100, U0 = 5, AgeA = 47; public const long AncStore = 40560;
        public double TauW = Tau; public bool FixCtx;
        public long Round, RoundsAtCut = -1;
        public long InTotal, InitialStore, UpkeepTotal, InstrTotal, SandTotal, LeftTotal, SinkTotal, LedgerMaxAbs, MinStore = long.MaxValue;
        public long DeathExhaust, DeathErrors, DeathReaper; long pDE, pDErr, pDR, pUpk, pIns, pSand, pIn; double pLifeSum; long pLifeN;
        public List<long> Lifespans = new List<long>();       // (round of death - birth round) for every death, in order
        public List<long> LifeRound = new List<long>();       // the round of each death
        public StringBuilder EnergySamples = new StringBuilder();

        public World(int arm, int seed, double mu, long runLength) : this(arm, seed, mu, runLength, false, 2, false) { }
        public World(int arm, int seed, double mu, long runLength, bool energy, int source, bool fixCtx)
        {
            Arm = arm; Seed = seed; MuW = mu; RunLength = runLength;
            Energy = energy; Source = source; FixCtx = fixCtx; if (energy) TauW = 5555566;
            R = new Random(1000003 * (seed + 1) + 7 * arm);          // dynamics: context switches, copy noise, the ancestor's position
            Obs = new Random(2000003 * (seed + 1) + 7 * arm + 1);    // observer sampling only; never touches the dynamics
            Mem = new byte[M]; Ctx = 0; free.Add(0, M);
            NextSwitch = DrawDwell(); NextSample = SampleEvery;
            AncestorCode = Ancestor();
            var st = Stats(AncestorCode); ancTL = st[0]; ancTH = st[1];
            int at = R.Next(M - AncestorCode.Length);
            Take(at, AncestorCode.Length);
            Array.Copy(AncestorCode, 0, Mem, at, AncestorCode.Length);
            var anc0 = AddOrg(at, AncestorCode.Length);
            if (Energy) { anc0.Store = AncStore; InitialStore = AncStore; }
            if (FixCtx) NextSwitch = long.MaxValue;
            EnergySamples.AppendLine("clock,round,N,code_cells,code_occupancy,mem_fill,income_per_cell,deaths_exhaust,deaths_errors,deaths_reaper,upkeep_share,mean_lifespan_of_deaths,mean_store,ctx");
            Samples.AppendLine("clock,births,N,mem_fill,mean_len,b_frac,median_tL,median_tH,nonviable_frac,median_d_anc,mean_C_anc,median_edit_anc,phys_complexity,mode_len,gate_tests,gate_reject_frac,sandbox_share,gate_exec_share,ctx");
            SwitchLog.AppendLine("clock,ended_ctx,b_frac_all,N");
        }
        long DrawDwell() { return Clock + 1 + (long)(-TauW * Math.Log(1.0 - R.NextDouble())); }

        public int[] Stats(byte[] code)
        {
            string key = Convert.ToBase64String(code); int[] v;
            if (cache.TryGetValue(key, out v)) return v;
            bool g0, g1; int t0 = Sandbox(code, 0, out g0), t1 = Sandbox(code, 1, out g1);
            v = new[] { t0, t1, g0 ? 1 : 0, g1 ? 1 : 0 };
            if (cache.Count > 300000) cache.Clear();
            cache[key] = v; return v;
        }

        Org AddOrg(int start, int len)
        {
            var o = new Org { Start = start, Len = len, Id = nextId++, Birth = Clock, BirthRound = Round };
            o.Code = new byte[len]; Array.Copy(Mem, start, o.Code, 0, len);
            var st = Stats(o.Code); o.TL = st[0]; o.TH = st[1]; o.GateL = st[2] == 1; o.GateH = st[3] == 1;
            // observer only (added 2026-11-26 for Alisha's Q7; draws no random numbers, changes nothing):
            // count organisms born faster than the ancestor in BOTH contexts
            if (st[0] > 0 && st[1] > 0 && st[0] < ancTL && st[1] < ancTH)
            {
                BothFaster++;
                if (FirstBothFasterClock < 0) { FirstBothFasterClock = Clock; FirstBothFasterCode = Disasm(o.Code); FirstBothFasterT = st[0] + "/" + st[1]; }
            }
            Orgs.Add(o); byBirth.Enqueue(o); Pop++;
            return o;
        }
        public long BothFaster = 0, FirstBothFasterClock = -1; public string FirstBothFasterCode = "", FirstBothFasterT = "";

        // ---- free memory: intervals that do not cross the end of the array [as coded] ----
        int IndexAtOrBefore(int p)   // last interval index with start <= p, or -1
        {
            IList<int> k = free.Keys; int lo = 0, hi = k.Count - 1, ans = -1;
            while (lo <= hi) { int mid = (lo + hi) >> 1; if (k[mid] <= p) { ans = mid; lo = mid + 1; } else hi = mid - 1; }
            return ans;
        }
        int FindFree(int p, int size)
        {
            p %= M; int n = free.Count; if (n == 0) return -1;
            IList<int> ks = free.Keys; IList<int> vs = free.Values;
            int i0 = IndexAtOrBefore(p); if (i0 < 0) i0 = 0;
            for (int i = i0; i < n; i++)
            {
                int s = ks[i], l = vs[i]; int cand = s < p ? p : s; int avail = s + l - cand;
                if (avail >= size) return cand;
            }
            for (int i = 0; i <= i0 && i < n; i++) { int s = ks[i], l = vs[i]; if (l >= size) return s; }
            return -1;
        }
        void Take(int at, int size)
        {
            int i = IndexAtOrBefore(at); int s = free.Keys[i], l = free.Values[i];
            free.RemoveAt(i);
            if (at > s) free.Add(s, at - s);
            if (at + size < s + l) free.Add(at + size, s + l - (at + size));
            freeTotal -= size;
        }
        void Free(int at, int size)
        {
            int s = at, l = size;
            int i = IndexAtOrBefore(at);
            if (i >= 0) { int ps = free.Keys[i], pl = free.Values[i]; if (ps + pl == at) { s = ps; l += pl; free.RemoveAt(i); } }
            int j = free.IndexOfKey(at + size);
            if (j >= 0) { l += free.Values[j]; free.RemoveAt(j); }
            free.Add(s, l); freeTotal += size;
        }
        void Kill(Org v) { Kill(v, 1); }
        void Kill(Org v, int cause)                            // cause: 0 exhaustion, 1 errors, 2 reaper
        {
            if (!v.Alive) return;
            v.Alive = false; Pop--;
            if (Energy)
            {
                LeftTotal += v.Store; v.Store = 0;
                if (cause == 0) { DeathExhaust++; pDE++; } else if (cause == 1) { DeathErrors++; pDErr++; } else { DeathReaper++; pDR++; }
                long life = Round - v.BirthRound; Lifespans.Add(life); LifeRound.Add(Round); pLifeSum += life; pLifeN++;
                if (RoundsAtCut >= 0 && v.StoreAtCut >= 0)
                {
                    long tr = Round - RoundsAtCut; RelaxTimes.Add(tr); CohortLeft--;
                    long bound = v.StoreAtCut / ((long)U0 * v.Len) + 1;          // N-S5: at most store/(u0 L) rounds, plus the round of the cut
                    if (tr > bound) RelaxBoundViolations++;
                }
            }
            Free(v.Start, v.Len);
            if (v.CStart >= 0) { Free(v.CStart, v.CLen); v.CStart = -1; }
        }
        Org Oldest()
        {
            while (byBirth.Count > 0) { var o = byBirth.Peek(); if (o.Alive) return o; byBirth.Dequeue(); }
            return null;
        }

        public override bool Alloc(Cpu c, int size)
        {
            var o = (Org)c;
            while (true)
            {
                int at = FindFree(o.Start + o.Len, size);
                if (at >= 0) { Take(at, size); o.CStart = at; o.CLen = size; o.W = 0; return true; }
                var v = Oldest(); if (v == null) return false;
                Kill(v, 2);
                if (!o.Alive) return false;
            }
        }
        public override int CopyValue(int v) { return R.NextDouble() < MuW ? R.Next(NOpcodes) : v; }

        void DropChild(Org o) { Free(o.CStart, o.CLen); o.CStart = -1; o.C = 0; }
        byte[] ChildCode(Org o) { var b = new byte[o.CLen]; Array.Copy(Mem, o.CStart, b, 0, o.CLen); return b; }

        // the gate: d(parent -> child) = max over the parent's experienced contexts of (ln t_child - ln t_parent)+ <= delta
        bool GatePass(Org o)
        {
            var code = ChildCode(o); var st = Stats(code); bool pass = true;
            GateTests++; pGateTests++;
            for (int ctx = 0; ctx < 2; ctx++)
            {
                if (((o.Life >> ctx) & 1) == 0) continue;
                int tc = st[ctx], tp = ctx == 0 ? o.TL : o.TH;
                o.Debt += tc < 0 ? Cap(code.Length) : tc;          // the parent pays for every sandbox run
                if (tp < 0) continue;                               // contexts where the parent itself fails the sandbox are skipped [as coded]
                if (tc < 0 || Math.Log(tc) - Math.Log(tp) > Delta) pass = false;
            }
            if (!pass) { GateRejects++; pGateRejects++; }
            return pass;
        }
        public override void Gate(Cpu c)
        {
            if (Arm != 2) return;
            var o = (Org)c;
            if (o.CStart < 0 || o.W < o.CLen) { o.Errors++; return; }
            if (GatePass(o)) o.GatePassed = true;
            else { DropChild(o); o.FailedGate = true; }
        }
        public override void Divide(Cpu c)
        {
            var o = (Org)c;
            if (o.CStart < 0) { if (o.FailedGate) { o.FailedGate = false; return; } o.Errors++; return; }
            if (o.W < o.CLen) { o.Errors++; return; }
            if (Arm == 1 && !GatePass(o)) { DropChild(o); return; }
            int s = o.CStart, l = o.CLen; o.CStart = -1; o.GatePassed = false; o.FailedGate = false;
            var ch = AddOrg(s, l);
            if (Energy) { long give = o.Store / 2; o.Store -= give; ch.Store = give; }   // endowment: half the parent's store, a transfer
            Births++; pBirths++;
            if ((Ctx == 0 ? ch.TL : ch.TH) < 0) { NonViable++; pNonViable++; }
            if (FirstChildren.Count < 5) FirstChildren.Add(ch.Code);
        }

        void RunSlice(Org o)
        {
            o.Life |= 1 << Ctx; int budget = Slice;
            if (o.Debt > 0)
            {
                long payL = Math.Min(o.Debt, (long)budget);
                if (Energy) payL = Math.Min(payL, o.Store / Q);   // 1N: the parent pays the sandbox in energy too, and waits while it cannot [as coded: paid unit by unit]
                int pay = (int)payL; o.Debt -= pay; budget -= pay; Clock += pay; SandboxUnits += pay; pSandbox += pay; pSpent += pay;
                if (Energy) { long e = (long)pay * Q; o.Store -= e; SandTotal += e; pSand += e; if (o.Debt > 0) budget = 0; }
            }
            while (o.Alive && budget > 0)
            {
                int cost = Cost(Mem[o.Start + o.Ip], Ctx);
                if (cost > budget) break;
                if (Energy && o.Store < (long)cost * Q) break;    // 1N: no energy, no instruction; it runs first next round
                // 1N: the instruction is paid BEFORE it runs (fix 2026-11-28 05:05 UTC: paying after Step let divide's endowment
                // halve the store first, so the parent could go negative; check N-S3 caught it)
                if (Energy) { long e = (long)cost * Q; o.Store -= e; InstrTotal += e; pIns += e; }
                Step(this, o); budget -= cost; Clock += cost; pSpent += cost;
                if (o.Alive && o.Errors >= MaxErrors) Kill(o, 1);
            }
        }

        public void Run(long untilBirths)
        {
            while (Clock < RunLength && Pop > 0 && Births < untilBirths)
            {
                if (Energy) { EnergyRound(); if (Pop == 0) break; }
                int n = Orgs.Count;
                for (int i = 0; i < n && Clock < RunLength && Births < untilBirths; i++)
                {
                    var o = Orgs[i]; if (!o.Alive) continue;
                    RunSlice(o);
                    while (Clock >= NextSwitch) { LogSwitch(); Ctx ^= 1; Switches++; NextSwitch = DrawDwell(); }
                    while (Clock >= NextSample) { Sample(); NextSample += SampleEvery; }
                }
                Orgs.RemoveAll(x => !x.Alive);
                if (Energy) { CheckLedger(); Round++; }
            }
            if (Pop == 0) Extinct = true;
        }

        // ---- 1N: the start of a round: influx by the source rule, then upkeep with aging, then dissolution ----
        public long CurrentJin() { return RoundsAtCut >= 0 ? 0 : Jin; }
        void EnergyRound()
        {
            Orgs.RemoveAll(x => !x.Alive);
            long J = CurrentJin(); InTotal += J; pIn += J;
            int n = Orgs.Count;
            if (n == 0) { SinkTotal += J; return; }
            long given = 0;
            if (Source == 2)
            {
                long C = 0; foreach (var o in Orgs) C += o.Len;
                foreach (var o in Orgs) { long g = J * o.Len / C; o.Store += g; given += g; }
            }
            else { long g = J / n; foreach (var o in Orgs) { o.Store += g; given += g; } }
            long rem = J - given; int start = (int)(Round % n);
            for (long k = 0; k < rem; k++) Orgs[(int)((start + k) % n)].Store++;
            foreach (var o in Orgs)
            {
                long age = Round - o.BirthRound; long due = (long)o.Len * (U0 + age / AgeA);
                if (o.Store < due) { Kill(o, 0); continue; }      // exhaustion: the rest of the store goes to the sink inside Kill
                o.Store -= due; UpkeepTotal += due; pUpk += due;
            }
            Orgs.RemoveAll(x => !x.Alive);
        }
        // the ledger: everything that came in equals everything held plus everything dissipated or sunk (checked exactly, every round)
        void CheckLedger()
        {
            long held = 0; foreach (var o in Orgs) if (o.Alive) { held += o.Store; if (o.Store < MinStore) MinStore = o.Store; }
            long res = (InTotal + InitialStore) - (held + UpkeepTotal + InstrTotal + SandTotal + LeftTotal + SinkTotal);
            if (Math.Abs(res) > LedgerMaxAbs) LedgerMaxAbs = Math.Abs(res);
        }
        public List<long> RelaxTimes = new List<long>(); public long CohortLeft, RelaxBoundViolations;
        public void CutSource()
        {
            RoundsAtCut = Round; CohortLeft = 0;
            foreach (var o in Orgs) if (o.Alive) { o.StoreAtCut = o.Store; CohortLeft++; }
        }
        // after a cut: run until every organism alive at the cut has dissolved (or maxRounds pass)
        public void RunRelaxation(long maxRounds)
        {
            long end = Round + maxRounds;
            while (CohortLeft > 0 && Pop > 0 && Round < end)
            {
                RunLength = long.MaxValue;
                EnergyRound(); if (Pop == 0) break;
                int n = Orgs.Count;
                for (int i = 0; i < n; i++) { var o = Orgs[i]; if (!o.Alive) continue; RunSlice(o); while (Clock >= NextSwitch) { LogSwitch(); Ctx ^= 1; Switches++; NextSwitch = DrawDwell(); } }
                Orgs.RemoveAll(x => !x.Alive);
                CheckLedger(); Round++;
            }
        }

        double BFrac(IEnumerable<Org> os)
        {
            long b = 0, f = 0;
            foreach (var o in os) for (int i = 0; i < o.Len; i++) { int op = Mem[o.Start + i]; if (op >= 2) { f++; if (IsB(op)) b++; } }
            return f == 0 ? double.NaN : (double)b / f;
        }
        void LogSwitch() { SwitchLog.AppendLine(string.Format(IC, "{0},{1},{2:F5},{3}", Clock, Ctx == 0 ? "L" : "H", BFrac(Alive()), Pop)); }
        IEnumerable<Org> Alive() { foreach (var o in Orgs) if (o.Alive) yield return o; }

        static double Median(List<double> v) { if (v.Count == 0) return double.NaN; v.Sort(); int n = v.Count; return n % 2 == 1 ? v[n / 2] : 0.5 * (v[n / 2 - 1] + v[n / 2]); }
        double DAnc(Org o)
        {
            if (o.TL < 0 || o.TH < 0) return double.PositiveInfinity;
            return Math.Max(Math.Max(0, Math.Log(o.TL) - Math.Log(ancTL)), Math.Max(0, Math.Log(o.TH) - Math.Log(ancTH)));
        }
        static int Edit(byte[] a, byte[] b)
        {
            var d = new int[b.Length + 1]; for (int j = 0; j <= b.Length; j++) d[j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                int prev = d[0]; d[0] = i;
                for (int j = 1; j <= b.Length; j++) { int t = d[j]; d[j] = Math.Min(Math.Min(d[j] + 1, d[j - 1] + 1), prev + (a[i - 1] == b[j - 1] ? 0 : 1)); prev = t; }
            }
            return d[b.Length];
        }
        double PhysComplexity(List<Org> live, out int modeLen)
        {
            var cnt = new Dictionary<int, int>(); foreach (var o in live) { int c; cnt.TryGetValue(o.Len, out c); cnt[o.Len] = c + 1; }
            modeLen = 0; int best = 0; foreach (var kv in cnt) if (kv.Value > best || (kv.Value == best && kv.Key < modeLen)) { best = kv.Value; modeLen = kv.Key; }
            if (best < 2) return double.NaN;
            double h = 0; var f = new int[NOpcodes];
            for (int i = 0; i < modeLen; i++)
            {
                Array.Clear(f, 0, NOpcodes); int n = 0;
                foreach (var o in live) if (o.Len == modeLen) { f[Mem[o.Start + i]]++; n++; }
                for (int k = 0; k < NOpcodes; k++) if (f[k] > 0) { double p = (double)f[k] / n; h -= p * Math.Log(p) / Math.Log(NOpcodes); }
            }
            return modeLen - h;
        }
        void Sample()
        {
            var live = new List<Org>(Alive());
            double meanLen = 0; foreach (var o in live) meanLen += o.Len; meanLen /= Math.Max(1, live.Count);
            var smp = new List<Org>(); int k = Math.Min(100, live.Count);
            var idx = new List<int>(); for (int i = 0; i < live.Count; i++) idx.Add(i);
            for (int i = 0; i < k; i++) { int j = i + Obs.Next(live.Count - i); int t = idx[i]; idx[i] = idx[j]; idx[j] = t; smp.Add(live[idx[i]]); }
            var tl = new List<double>(); var th = new List<double>(); var da = new List<double>(); var ed = new List<double>(); double cSum = 0; int gEx = 0;
            foreach (var o in smp)
            {
                tl.Add(o.TL < 0 ? double.PositiveInfinity : o.TL); th.Add(o.TH < 0 ? double.PositiveInfinity : o.TH);
                double d = DAnc(o); da.Add(d); cSum += Math.Exp(-d);
                var code = new byte[o.Len]; Array.Copy(Mem, o.Start, code, 0, o.Len); ed.Add(Edit(code, AncestorCode));
                if (o.GateL) gEx++;
            }
            int modeLen; double pc = PhysComplexity(live, out modeLen);
            Samples.AppendLine(string.Format(IC, "{0},{1},{2},{3:F4},{4:F2},{5:F5},{6},{7},{8:F5},{9:F5},{10:F5},{11},{12:F3},{13},{14},{15:F5},{16:F5},{17:F4},{18}",
                Clock, Births, Pop, (double)(M - freeTotal) / M, meanLen, BFrac(live), Median(tl), Median(th),
                pBirths == 0 ? double.NaN : (double)pNonViable / pBirths, Median(da), k == 0 ? double.NaN : cSum / k, Median(ed), pc, modeLen,
                pGateTests, pGateTests == 0 ? double.NaN : (double)pGateRejects / pGateTests, pSpent == 0 ? double.NaN : (double)pSandbox / pSpent,
                k == 0 ? double.NaN : (double)gEx / k, Ctx == 0 ? "L" : "H"));
            pBirths = pNonViable = pGateTests = pGateRejects = pSandbox = pSpent = 0;
            if (Energy)
            {
                long cells = 0, st = 0; foreach (var o in live) { cells += o.Len; st += o.Store; }
                long diss = pUpk + pIns + pSand;
                EnergySamples.AppendLine(string.Format(IC, "{0},{1},{2},{3},{4:F4},{5:F4},{6:F4},{7},{8},{9},{10:F4},{11:F2},{12:F1},{13}",
                    Clock, Round, Pop, cells, (double)cells / M, (double)(M - freeTotal) / M, cells == 0 ? double.NaN : (double)CurrentJin() / cells,
                    pDE, pDErr, pDR, diss == 0 ? double.NaN : (double)pUpk / diss, pLifeN == 0 ? double.NaN : pLifeSum / pLifeN,
                    live.Count == 0 ? double.NaN : (double)st / live.Count, Ctx == 0 ? "L" : "H"));
                pDE = pDErr = pDR = pUpk = pIns = pSand = pIn = 0; pLifeSum = 0; pLifeN = 0;
            }
        }

        public string Fingerprint()
        {
            unchecked
            {
                long h = 1469598103934665603L;
                foreach (byte b in Mem) { h ^= b; h *= 1099511628211L; }
                h ^= Clock; h *= 1099511628211L; h ^= Births; h *= 1099511628211L; h ^= Pop; h *= 1099511628211L; h ^= Ctx;
                return h.ToString("X16");
            }
        }
    }

    // ---------------- sanity checks S1-S3 (design section 8) ----------------
    public static string Sanity()
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        var anc = Ancestor();
        sb.AppendLine("World OS stages 0-1, sanity checks (design section 8).");
        sb.AppendLine("Ancestor: " + anc.Length + " cells: " + Disasm(anc));
        // S3 first: it needs nothing but the sandbox
        bool g; int tL = Sandbox(anc, 0, out g), tH = Sandbox(anc, 1, out g);
        Rep(string.Format("S3 ancestor sandbox t_L = {0} (174 derived), t_H = {1} (340 derived)", tL, tH), tL == 174 && tH == 340);
        // S1: at mu = 0 in an empty world, the ancestor's first children are exact copies, in every arm
        for (int arm = 0; arm < 3; arm++)
        {
            var w = new World(arm, 0, 0.0, long.MaxValue); w.Run(5);
            bool same = w.FirstChildren.Count == 5; foreach (var c in w.FirstChildren) if (!Same(c, anc)) same = false;
            Rep(string.Format("S1 arm {0}: first {1} children at mu = 0 are exact 40-cell copies", ArmNames[arm], w.FirstChildren.Count), same);
        }
        // S2: the same seed gives a bit-identical run (arm C, the most involved; and arm B)
        foreach (int arm in new[] { 1, 2 })
        {
            var w1 = new World(arm, 3, Mu, 30000000L); w1.Run(long.MaxValue);
            var w2 = new World(arm, 3, Mu, 30000000L); w2.Run(long.MaxValue);
            Rep(string.Format("S2 arm {0}, seed 3, 3e7 units, run twice: fingerprints {1} / {2} (births {3} / {4})", ArmNames[arm], w1.Fingerprint(), w2.Fingerprint(), w1.Births, w2.Births),
                w1.Fingerprint() == w2.Fingerprint() && w1.Births == w2.Births && w1.Samples.ToString() == w2.Samples.ToString());
        }
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }
    static bool Same(byte[] a, byte[] b) { if (a.Length != b.Length) return false; for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false; return true; }
    public static string Disasm(byte[] code)
    {
        var sb = new StringBuilder();
        foreach (byte op in code) { if (sb.Length > 0) sb.Append(' '); if (op < 2) sb.Append(op); else sb.Append(FuncNames[Func(op)] + (IsB(op) ? "'" : "")); }
        return sb.ToString();
    }

    // ---------------- speed test, and one scored run ----------------
    public static string Speed(long units)
    {
        var sb = new StringBuilder();
        for (int arm = 0; arm < 3; arm++)
        {
            var sw = Stopwatch.StartNew(); var w = new World(arm, 9, Mu, units); w.Run(long.MaxValue); sw.Stop();
            sb.AppendLine(string.Format(IC, "arm {0}: {1:E2} units in {2:F1} s = {3:E2} units/s; births {4}, N {5}, extinct {6}",
                ArmNames[arm], (double)w.Clock, sw.Elapsed.TotalSeconds, w.Clock / sw.Elapsed.TotalSeconds, w.Births, w.Pop, w.Extinct));
        }
        return sb.ToString();
    }

    public static string RunOne(int arm, int seed, long units, string outPrefix)
    {
        var sw = Stopwatch.StartNew(); var w = new World(arm, seed, Mu, units); w.Run(long.MaxValue); sw.Stop();
        File.WriteAllText(outPrefix + "_samples.csv", w.Samples.ToString());
        File.WriteAllText(outPrefix + "_switches.csv", w.SwitchLog.ToString());
        File.WriteAllText(outPrefix + "_summary.csv", "arm,seed,clock,births,nonviable,N,extinct,switches,gate_tests,gate_rejects,sandbox_units,seconds\n" +
            string.Format(IC, "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11:F1}\n", ArmNames[arm], seed, w.Clock, w.Births, w.NonViable, w.Pop, w.Extinct ? 1 : 0,
                w.Switches, w.GateTests, w.GateRejects, w.SandboxUnits, sw.Elapsed.TotalSeconds));
        return string.Format(IC, "arm {0} seed {1}: clock {2}, births {3}, non-viable {4}, N {5}, extinct {6}, switches {7}, gate tests {8}, rejects {9}, sandbox units {10}, {11:F0} s",
            ArmNames[arm], seed, w.Clock, w.Births, w.NonViable, w.Pop, w.Extinct, w.Switches, w.GateTests, w.GateRejects, w.SandboxUnits, sw.Elapsed.TotalSeconds);
    }

    // ---------------- Alisha's Q7: logged rerun of arm A (added 2026-11-26, before unsealing) ----------------
    // Reruns arm A seeds 0-9 exactly as the sealed runs, writing samples/switches to 'dir' for a byte-for-byte check,
    // and reports how many organisms were born faster than the ancestor in both contexts.
    public static string RerunArmALogged(long units, string dir, int threads)
    {
        var lines = new string[10];
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, 10, opt, s =>
        {
            var w = new World(0, s, Mu, units); w.Run(long.MaxValue);
            string p = Path.Combine(dir, "armA_seed" + s);
            File.WriteAllText(p + "_samples.csv", w.Samples.ToString());
            File.WriteAllText(p + "_switches.csv", w.SwitchLog.ToString());
            lines[s] = string.Format(IC, "A,{0},{1},{2},{3},{4}", s, w.BothFaster, w.FirstBothFasterClock, w.FirstBothFasterT, w.FirstBothFasterCode);
        });
        return "arm,seed,born_faster_in_both,first_clock,first_tL/tH,first_code" + Environment.NewLine + string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }

    // ---------------- scoring of Alisha's Q1-Q6 (definitions frozen 2026-11-26 02:03 UTC, SCORING-DEFINITIONS_2026-11-26.md) ----------------
    public static string ScoreAlisha(string dir)
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        var ext = new bool[3, 10]; var gate = new double[3, 10]; var imp = new double[3, 10]; var bf = new double[3, 10]; var spd = new double[3, 10]; var cc = new double[3, 10]; var ed = new double[3, 10];
        for (int a = 0; a < 3; a++)
            for (int s = 0; s < 10; s++)
            {
                string p = Path.Combine(dir, "arm" + ArmNames[a] + "_seed" + s);
                ext[a, s] = ReadCsv(p + "_summary.csv")[0][6] == "1";
                var smp = ReadCsv(p + "_samples.csv"); var l = smp[smp.Count - 1];
                double tl = D(l[6]), th = D(l[7]), avg = 0.5 * (tl + th);
                gate[a, s] = D(l[17]); spd[a, s] = avg; imp[a, s] = 1 - avg / 257.0; bf[a, s] = D(l[5]); cc[a, s] = D(l[10]); ed[a, s] = D(l[11]);
            }
        Func<double[,], int, double> MedLive = (m, a) => { var v = new List<double>(); for (int s = 0; s < 10; s++) if (!ext[a, s] && !double.IsNaN(m[a, s]) && !double.IsInfinity(m[a, s])) v.Add(m[a, s]); if (v.Count == 0) return double.NaN; v.Sort(); int n = v.Count; return n % 2 == 1 ? v[n / 2] : 0.5 * (v[n / 2 - 1] + v[n / 2]); };
        int[] live = new int[3]; for (int a = 0; a < 3; a++) for (int s = 0; s < 10; s++) if (!ext[a, s]) live[a]++;
        sb.AppendLine("Alisha's predictions Q1-Q6, scored under SCORING-DEFINITIONS_2026-11-26.md (frozen before unsealing). Q7 is scored from the logged rerun.");
        sb.AppendLine(string.Format(IC, "Runs alive at the end: A {0}/10, B {1}/10, C {2}/10 (extinct runs are left out of Q3-Q6).", live[0], live[1], live[2]));
        sb.AppendLine("Medians over live runs: copy time avg(tL,tH) | improvement I | b_frac | mean C(anc) | median edit distance to ancestor | mean gate-exec share (all runs)");
        for (int a = 0; a < 3; a++)
        {
            double gm = 0; for (int s = 0; s < 10; s++) gm += gate[a, s] / 10;
            sb.AppendLine(string.Format(IC, "  {0}: {1:F1} | {2:F4} | {3:F4} | {4:F4} | {5:F1} | {6:F3}", ArmNames[a], MedLive(spd, a), MedLive(imp, a), MedLive(bf, a), MedLive(cc, a), MedLive(ed, a), gm));
        }
        sb.AppendLine();
        { int k = 0; for (int s = 0; s < 10; s++) if (ext[0, s]) k++; Rep(string.Format("Q1 A extinct in {0}/10 runs (needs >= 5)", k), k >= 5); }
        { int k = 0; for (int s = 0; s < 10; s++) if (gate[2, s] > 0.5) k++; Rep(string.Format("Q2 strict: C gate-exec share > 0.5 at the end in {0}/10 runs (needs >= 6)", k), k >= 6); }
        { double m = 0; for (int s = 0; s < 10; s++) m += gate[2, s] / 10; Rep(string.Format(IC, "Q2 loose: mean C gate-exec share {0:F3} (needs > 0.5)", m), m > 0.5); }
        { double ib = MedLive(imp, 1), ia = MedLive(imp, 0); Rep(string.Format(IC, "Q3 strict: B median improvement {0:F4} (needs 0.02 to 0.20)", ib), ib >= 0.02 && ib <= 0.20);
          Rep(string.Format(IC, "Q3 loose: B median improvement {0:F4} > 0.02 and < A's {1:F4}", ib, ia), ib > 0.02 && ib < ia); }
        { double a0 = MedLive(bf, 0), b0 = MedLive(bf, 1), c0 = MedLive(bf, 2); Rep(string.Format(IC, "Q4a: A median b_frac {0:F4} highest (B {1:F4}, C {2:F4})", a0, b0, c0), a0 > b0 && a0 > c0);
          Rep(string.Format(IC, "Q4b: B median b_frac {0:F4} < 0.5", b0), b0 < 0.5); }
        {
            var lost = new List<double>(); var kept = new List<double>();
            for (int s = 0; s < 10; s++) if (!ext[2, s]) { if (gate[2, s] <= 0.5) lost.Add(bf[2, s]); else kept.Add(bf[2, s]); }
            Func<List<double>, string> F = v => { if (v.Count == 0) return "none"; var w = new List<double>(v); w.Sort(); int n = w.Count; double m = n % 2 == 1 ? w[n / 2] : 0.5 * (w[n / 2 - 1] + w[n / 2]); return string.Format(IC, "{0} runs, median b_frac {1:F4}", n, m); };
            sb.AppendLine("  Q4c (reported only): C runs that lost the check: " + F(lost) + "; C runs that kept it: " + F(kept));
        }
        { double a0 = MedLive(spd, 0), b0 = MedLive(spd, 1), c0 = MedLive(spd, 2);
          Rep(string.Format(IC, "Q5 order A < C < B by copy time: A {0:F1}, C {1:F1}, B {2:F1}", a0, c0, b0), a0 < c0 && c0 < b0);
          sb.AppendLine(string.Format("     pairs: A<C {0}, C<B {1}, A<B {2}", a0 < c0, c0 < b0, a0 < b0)); }
        { double a0 = MedLive(cc, 0), b0 = MedLive(cc, 1), c0 = MedLive(cc, 2);
          Rep(string.Format(IC, "Q6 order B > C > A by correspondence to the ancestor: B {0:F4}, C {1:F4}, A {2:F4}", b0, c0, a0), b0 > c0 && c0 > a0);
          double ea = MedLive(ed, 0), eb = MedLive(ed, 1), ec = MedLive(ed, 2);
          Rep(string.Format(IC, "Q6 second reading, B < C < A by edit distance: B {0:F1}, C {1:F1}, A {2:F1}", eb, ec, ea), eb < ec && ec < ea); }
        sb.AppendLine(string.Format("Totals (Q1-Q6, both readings counted): {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }

    // all 30 scored runs (3 arms x seeds 0-9), each world independent, in parallel
    public static string RunAll(long units, string dir, int threads)
    {
        var lines = new string[30];
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, 30, opt, k =>
        {
            int arm = k / 10, seed = k % 10;
            lines[k] = RunOne(arm, seed, units, Path.Combine(dir, "arm" + ArmNames[arm] + "_seed" + seed));
        });
        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }

    // ---------------- scoring of P1-P7 (design section 8); written before any scored run ----------------
    // Operational choices fixed here, before the data:
    //  - "generations" at a sample = cumulative births / N at that sample;
    //  - P2/P4 pairs: an L dwell's end (switch row with ended_ctx = L) followed by the next H dwell's end (ended_ctx = H);
    //    the b-fraction is over all living organisms at the switch;
    //  - P3 uses run totals: non-viable / births;
    //  - P5 and P6 use the last sample row; P7 uses the last sample's mean length;
    //  - a run that went extinct fails P1, and is excluded from paired comparisons only where its value is undefined.
    static List<string[]> ReadCsv(string path)
    {
        var rows = new List<string[]>(); var ls = File.ReadAllLines(path);
        for (int i = 1; i < ls.Length; i++) if (ls[i].Trim().Length > 0) rows.Add(ls[i].Split(','));
        return rows;
    }
    static double D(string s) { double v; return double.TryParse(s, NumberStyles.Float, IC, out v) ? v : double.NaN; }
    static void Pairs(string path, out int nPairs, out int nHigher, out double swing)
    {
        var rows = ReadCsv(path); nPairs = 0; nHigher = 0; double sum = 0;
        for (int i = 0; i + 1 < rows.Count; i++)
            if (rows[i][1] == "L" && rows[i + 1][1] == "H")
            {
                double l = D(rows[i][2]), h = D(rows[i + 1][2]);
                if (double.IsNaN(l) || double.IsNaN(h)) continue;
                nPairs++; if (h > l) nHigher++; sum += h - l;
            }
        swing = nPairs == 0 ? double.NaN : sum / nPairs;
    }
    public static string Score(string dir)
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        var sum = new string[3, 10][]; var last = new string[3, 10][]; var swing = new double[3, 10]; var frac = new double[3, 10]; var np = new int[3, 10];
        var firstFill = new double[3, 10];
        for (int a = 0; a < 3; a++)
            for (int s = 0; s < 10; s++)
            {
                string p = Path.Combine(dir, "arm" + ArmNames[a] + "_seed" + s);
                sum[a, s] = ReadCsv(p + "_summary.csv")[0];
                var smp = ReadCsv(p + "_samples.csv"); last[a, s] = smp.Count > 0 ? smp[smp.Count - 1] : null;
                firstFill[a, s] = double.NaN;
                foreach (var r in smp) if (D(r[3]) >= 0.8) { firstFill[a, s] = D(r[1]) / D(r[2]); break; }
                int nh; Pairs(p + "_switches.csv", out np[a, s], out nh, out swing[a, s]); frac[a, s] = np[a, s] == 0 ? double.NaN : (double)nh / np[a, s];
            }
        sb.AppendLine("World OS stage 1: scoring against the design's predictions P1-P7 (by Milo's Claude, recorded 2026-11-22 21:16 UTC).");
        sb.AppendLine();
        sb.AppendLine("Per run: arm, seed | extinct | births | non-viable share | generations when memory first >= 80 % | L->H pairs, share higher, mean swing | last sample: N, mean length, b-fraction, mean C(anc), gate-exec share");
        for (int a = 0; a < 3; a++)
            for (int s = 0; s < 10; s++)
            {
                var u = sum[a, s]; var l = last[a, s];
                sb.AppendLine(string.Format(IC, "  {0} {1} | {2} | {3} | {4:F5} | {5:F1} | {6}, {7:F3}, {8:F4} | {9}",
                    ArmNames[a], s, u[6], u[3], D(u[4]) / D(u[3]), firstFill[a, s], np[a, s], frac[a, s], swing[a, s],
                    l == null ? "-" : string.Format(IC, "{0}, {1}, {2}, {3}, {4}", l[2], l[4], l[5], l[10], l[17])));
            }
        sb.AppendLine();
        {
            int ok = 0; for (int s = 0; s < 10; s++) if (sum[0, s][6] == "0" && !double.IsNaN(firstFill[0, s]) && firstFill[0, s] <= 200) ok++;
            Rep(string.Format("P1 arm A: survives the run and memory >= 80 % within 200 generations, in {0}/10 seeds (needs 10/10)", ok), ok == 10);
        }
        {
            int ok = 0; for (int s = 0; s < 10; s++) if (!double.IsNaN(frac[0, s]) && frac[0, s] >= 0.70) ok++;
            Rep(string.Format("P2 arm A: b-fraction higher at the end of H than at the end of the L before it, in >= 70 % of pairs, in {0}/10 seeds (needs >= 8)", ok), ok >= 8);
        }
        {
            int ok = 0; for (int s = 0; s < 10; s++) { double fa = D(sum[0, s][4]) / D(sum[0, s][3]), fb = D(sum[1, s][4]) / D(sum[1, s][3]); if (fb <= 0.5 * fa) ok++; }
            Rep(string.Format("P3 non-viable birth share, arm B <= half of arm A, in {0}/10 paired seeds (needs 10/10)", ok), ok == 10);
        }
        {
            int ok = 0; for (int s = 0; s < 10; s++) if (!double.IsNaN(swing[0, s]) && !double.IsNaN(swing[1, s]) && swing[1, s] < swing[0, s]) ok++;
            Rep(string.Format("P4 b-fraction swing, arm B < arm A, in {0}/10 paired seeds (needs >= 8)", ok), ok >= 8);
        }
        {
            int ok = 0; for (int s = 0; s < 10; s++) { var l = last[2, s]; if (l != null && D(l[17]) < 0.5) ok++; }
            Rep(string.Format("P5 arm C: gate executed before divide by < 50 % of sampled organisms at the end, in {0}/10 seeds (needs >= 7)", ok), ok >= 7);
        }
        {
            int ok = 0; for (int s = 0; s < 10; s++) { var la = last[0, s]; var lb = last[1, s]; if (la != null && lb != null && D(lb[10]) > D(la[10])) ok++; }
            Rep(string.Format("P6 correspondence to the ancestor at the end (mean C), arm B > arm A, in {0}/10 paired seeds (needs >= 8)", ok), ok >= 8);
        }
        for (int a = 0; a < 3; a++)
        {
            int ok = 0; for (int s = 0; s < 10; s++) { var l = last[a, s]; if (l != null) { double m = D(l[4]); if (m >= 30 && m <= 50) ok++; } }
            Rep(string.Format("P7 arm {0}: mean genome length at the end in [30, 50], in {1}/10 seeds (needs >= 8)", ArmNames[a], ok), ok >= 8);
        }
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }

    // ================= stage 1N: checks, plumbing test and one scored run (design v0.2 sections 5-7) =================
    public const long RunLength1N = 888890497L;
    static string ArmName1N(int arm, int source) { return "N-" + ArmNames[arm] + (source == 3 ? "3" : ""); }

    // occupancy of code cells, and the mean lifespan of deaths, measured over the second half of a run of 'units' world time units
    static void SecondHalf(World w, long units, long chunk, out double occ, out double life, out int nDeaths)
    {
        var occs = new List<double>(); long half = units / 2;
        while (w.Clock < units && w.Pop > 0)
        {
            w.RunLength = Math.Min(units, w.Clock + chunk); w.Run(long.MaxValue);
            if (w.Clock >= half) { long cells = 0; foreach (var o in w.Orgs) if (o.Alive) cells += o.Len; occs.Add((double)cells / M); }
        }
        occ = 0; foreach (var x in occs) occ += x; occ = occs.Count == 0 ? double.NaN : occ / occs.Count;
        long halfRound = w.Round / 2; double s = 0; nDeaths = 0;
        for (int i = 0; i < w.Lifespans.Count; i++) if (w.LifeRound[i] >= halfRound) { s += w.Lifespans[i]; nDeaths++; }
        life = nDeaths == 0 ? double.NaN : s / nDeaths;
    }

    public static string Checks1N()
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        sb.AppendLine("World OS stage 1N checks (design v0.2 section 6).");
        // N-S2: with the layer off, stage 1 sanity checks and its recorded fingerprints
        string s1 = Sanity();
        bool fp = s1.Contains("92B17F0AB83F3E6D / 92B17F0AB83F3E6D") && s1.Contains("615CC29412D8C8D5 / 615CC29412D8C8D5") && s1.Contains("Totals: 6 pass, 0 fail.");
        Rep("N-S2 layer off: stage 1 S1-S3 pass and S2 fingerprints equal the recorded 92B17F0AB83F3E6D and 615CC29412D8C8D5", fp);
        // determinism with the layer on
        var a1 = new World(1, 3, Mu, 3000000L, true, 2, false); a1.Run(long.MaxValue);
        var a2 = new World(1, 3, Mu, 3000000L, true, 2, false); a2.Run(long.MaxValue);
        Rep(string.Format("Determinism, layer on (arm N-B, seed 3, 3e6 units, run twice): fingerprints {0} / {1}, births {2} / {3}", a1.Fingerprint(), a2.Fingerprint(), a1.Births, a2.Births),
            a1.Fingerprint() == a2.Fingerprint() && a1.Births == a2.Births && a1.EnergySamples.ToString() == a2.EnergySamples.ToString() && a1.Round == a2.Round);
        // N-S4: single clone at mu = 0, arm A, S2, context fixed at L
        var w = new World(0, 0, 0.0, long.MaxValue, true, 2, true);
        double occ, life; int nd; long units = 6000000L;
        SecondHalf(w, units, 50000L, out occ, out life, out nd);
        Rep(string.Format(IC, "N-S4 clone (mu 0, L fixed, {0:E1} units, {1} rounds): second-half occupancy {2:F4} (0.40 +/- 20 %), mean lifespan {3:F1} rounds over {4} deaths (200 +/- 20 %)",
            (double)units, w.Round, occ, life, nd), Math.Abs(occ - 0.40) <= 0.08 && Math.Abs(life - 200) <= 40);
        sb.AppendLine(string.Format(IC, "      deaths: exhaustion {0}, errors {1}, reaper {2}; ledger max |residual| {3}; min store {4}", w.DeathExhaust, w.DeathErrors, w.DeathReaper, w.LedgerMaxAbs, w.MinStore));
        // N-S5: relaxation from that state, source cut
        long persistFromRound = w.Round * 9 / 10; double ps = 0; int pn = 0;
        for (int i = 0; i < w.Lifespans.Count; i++) if (w.LifeRound[i] >= persistFromRound) { ps += w.Lifespans[i]; pn++; }
        double tauP = pn == 0 ? double.NaN : ps / pn;
        w.CutSource(); long cohort = w.CohortLeft; w.RunRelaxation(200000L);
        double tr = 0; foreach (var x in w.RelaxTimes) tr += x; double tauR = w.RelaxTimes.Count == 0 ? double.NaN : tr / w.RelaxTimes.Count;
        Rep(string.Format(IC, "N-S5 relaxation: cohort {0}, all dissolved: {1}, bound violations {2}; tau_relax {3:F2} rounds (for the record: tau_persist {4:F1}, M = {5:F3})",
            cohort, w.CohortLeft == 0, w.RelaxBoundViolations, tauR, tauP, Math.Log(tauP / tauR)), w.CohortLeft == 0 && w.RelaxBoundViolations == 0);
        Rep(string.Format("N-S1/N-S3 in the clone run and its relaxation: ledger max |residual| {0}, min store {1}", w.LedgerMaxAbs, w.MinStore), w.LedgerMaxAbs == 0 && w.MinStore >= 0);
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }

    // the 1 % plumbing test (not scored): all four arms, seed 0; N-S1 and N-S3 over the whole run, and the run time
    public static string Plumbing1N(double fraction)
    {
        var sb = new StringBuilder(); long units = (long)(RunLength1N * fraction);
        sb.AppendLine(string.Format(IC, "Stage 1N plumbing test (not scored): {0} units ({1:P1} of a scored run), seed 0", units, fraction));
        var arms = new[] { new[] { 0, 2 }, new[] { 1, 2 }, new[] { 2, 2 }, new[] { 0, 3 } };
        foreach (var a in arms)
        {
            var sw = Stopwatch.StartNew(); var w = new World(a[0], 0, Mu, units, true, a[1], false); w.Run(long.MaxValue); sw.Stop();
            long cells = 0; double len = 0; foreach (var o in w.Orgs) if (o.Alive) { cells += o.Len; len += o.Len; }
            long deaths = w.DeathExhaust + w.DeathErrors + w.DeathReaper;
            sb.AppendLine(string.Format(IC, "  {0}: {1:F1} s, rounds {2}, births {3}, N {4}, code occupancy {5:F3}, mean length {6:F1}; deaths: exhaustion {7} ({8:P1}), errors {9}, reaper {10}; ledger max |res| {11}, min store {12}; N-S1 {13}, N-S3 {14}",
                ArmName1N(a[0], a[1]), sw.Elapsed.TotalSeconds, w.Round, w.Births, w.Pop, (double)cells / M, w.Pop == 0 ? double.NaN : len / w.Pop,
                w.DeathExhaust, deaths == 0 ? double.NaN : (double)w.DeathExhaust / deaths, w.DeathErrors, w.DeathReaper, w.LedgerMaxAbs, w.MinStore,
                w.LedgerMaxAbs == 0 ? "PASS" : "FAIL", w.MinStore >= 0 ? "PASS" : "FAIL"));
            sb.AppendLine(string.Format(IC, "      estimated time for a full scored run: {0:F0} min", sw.Elapsed.TotalSeconds / fraction / 60));
        }
        return sb.ToString();
    }

    // one scored run (for later): samples, energy samples, switches, summary with E6 (tau_persist, tau_relax, M)
    public static string RunOne1N(int arm, int source, int seed, double mu, string outPrefix)
    {
        var sw = Stopwatch.StartNew(); var w = new World(arm, seed, mu, RunLength1N, true, source, false); w.Run(long.MaxValue);
        long fromRound = w.Round * 9 / 10; double ps = 0; int pn = 0;
        for (int i = 0; i < w.Lifespans.Count; i++) if (w.LifeRound[i] >= fromRound) { ps += w.Lifespans[i]; pn++; }
        double tauP = pn == 0 ? double.NaN : ps / pn;
        string fpEnd = w.Fingerprint(); long roundsEnd = w.Round, birthsEnd = w.Births; int popEnd = w.Pop; bool ext = w.Extinct;
        File.WriteAllText(outPrefix + "_samples.csv", w.Samples.ToString());
        File.WriteAllText(outPrefix + "_energy.csv", w.EnergySamples.ToString());
        File.WriteAllText(outPrefix + "_switches.csv", w.SwitchLog.ToString());
        w.CutSource(); long cohort = w.CohortLeft; w.RunRelaxation(200000L);
        double tr = 0; foreach (var x in w.RelaxTimes) tr += x; double tauR = w.RelaxTimes.Count == 0 ? double.NaN : tr / w.RelaxTimes.Count;
        sw.Stop();
        File.WriteAllText(outPrefix + "_summary.csv",
            "arm,seed,mu,clock,rounds,births,N,extinct,switches,gate_tests,gate_rejects,deaths_exhaust,deaths_errors,deaths_reaper,ledger_max_abs,min_store,tau_persist,tau_relax,M,cohort,cohort_left,relax_bound_violations,fingerprint,seconds\n" +
            string.Format(IC, "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16:F3},{17:F3},{18:F4},{19},{20},{21},{22},{23:F1}\n",
                ArmName1N(arm, source), seed, mu, w.Clock, roundsEnd, birthsEnd, popEnd, ext ? 1 : 0, w.Switches, w.GateTests, w.GateRejects, w.DeathExhaust, w.DeathErrors, w.DeathReaper,
                w.LedgerMaxAbs, w.MinStore, tauP, tauR, Math.Log(tauP / tauR), cohort, w.CohortLeft, w.RelaxBoundViolations, fpEnd, sw.Elapsed.TotalSeconds));
        return string.Format(IC, "{0} seed {1}: rounds {2}, births {3}, N {4}, extinct {5}, tau_persist {6:F1}, tau_relax {7:F1}, M {8:F3}, ledger {9}, {10:F0} s",
            ArmName1N(arm, source), seed, roundsEnd, birthsEnd, popEnd, ext, tauP, tauR, Math.Log(tauP / tauR), w.LedgerMaxAbs, sw.Elapsed.TotalSeconds);
    }

    // the 40 scored runs (N-A, N-B, N-C, N-A3 x seeds 0-9) plus the drive-only null (N-A, seed 0, mu = 0), in parallel
    public static string RunAll1N(string dir, int threads)
    {
        int nJobs = 41; var lines = new string[nJobs]; object gate = new object();
        string progress = Path.Combine(dir, "progress.txt");
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, nJobs, opt, k =>
        {
            int arm, source, seed; double mu; string name;
            if (k < 40) { int a = k / 10; seed = k % 10; arm = a == 3 ? 0 : a; source = a == 3 ? 3 : 2; mu = Mu; name = ArmName1N(arm, source) + "_seed" + seed; }
            else { arm = 0; source = 2; seed = 0; mu = 0.0; name = "N-A_null-mu0_seed0"; }
            lines[k] = RunOne1N(arm, source, seed, mu, Path.Combine(dir, name));
            lock (gate) { File.AppendAllText(progress, DateTime.UtcNow.ToString("HH:mm:ss", IC) + " " + lines[k] + Environment.NewLine); }
        });
        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }
}
