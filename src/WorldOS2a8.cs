// WorldOS2a8.cs - World OS stage 2a, design v0.8 (STAGE-2_design_v0.8_2026-11-27.md, with its Amendment 1): v0.7 plus, for SUM and MAX only,
// three changes to how families form; the field law is v0.7's, unchanged:
// (1) the family test turned round: a node if tying the members changes the imagined continuation by at most delta_c in EVERY context;
// (2) families judged on lasting association: S_L, the same statistic as S with alpha_L = 0.0001, and "associated" = S_L > 0.5,
//     for both edges and closure (S still sets the law's sign);
// (3) a phase lock is a phase-locking value |Z| >= 0.9, Z a running average (lambda 0.02) of exp(i dtheta) over co-active steps
//     (L is still computed and reported). Plus the section 5 and Amendment 1 measures, checks T9a-b (updated) and T10, scoring of G8.
// CTRL stays the v0.3 law and v0.3 family rule as coded. Started as a copy of WorldOS2a7.cs (with its observer hooks), which is unchanged.
// v0.7 was: v0.6 plus, for the SUM and MAX laws only,
// (1) the reach: sigma 0.5 -> 1, with r0 re-derived (1/r0^2 - 1/sigma^2 kept at v0.6's 7.11, so d*(t) is unchanged);
// (2) families follow association: an edge needs L >= 50 AND S > 0, and a component is tested only if it is closed
//     (no live sibling outside it has S > 0 with a member); plus the section 5 descriptive measures, check T9 and the scoring of G6, G7.
// The read-out, the linkage, beta, eta and everything else are v0.6's. CTRL stays the v0.3 law as coded, so it repeats v0.6 exactly.
// Started as a copy of WorldOS2a6.cs, which is unchanged.
// v0.6 was: v0.5 plus (1) exclusion, a preferred distance,
// for the SUM and MAX laws; (2) the family fix (no re-nesting) for SUM and MAX; (3) the tie rule for Q10; linkage 0.6; checks T4d, T6, T7, T8.
// CTRL stays the v0.3 law as coded (bug included), for the T1a regression.
// v0.5 was: v0.4 with one term changed: for the v0.4 laws, the prediction from above is the change in memory's expectation.
// From v0.4: the v0.3 field (kept unchanged as law 0, CTRL) plus the v0.4 law:
// an absolute kernel, an attract/repel sign set by co-arrival history (PMI of arrival traces), sum (law 1) or max (law 2).
// Design (frozen before this code): world-os\STAGE-2_design_v0.4_2026-11-26.md, on top of STAGE-2_design_v0.3_2026-11-26.md
// with its Amendments 1 and 2. WorldOS2a.cs (v0.3) is left byte-identical as the record; this file started as a copy of it.
// Plain C# 5; compile with PowerShell Add-Type (see world-os\run\run-2a-v04-checks.ps1, run-2a-v04.ps1).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public static class WorldOS2a8
{
    public const int D = 16, SceneLen = 50, Cap = 1024, NPat = 28;
    public const int CTRL = 0, SUM = 1, MAX = 2;
    public const double Sigma = 1.0, Alpha = 0.001, Eps = 1e-4, SBound = 3.0, MEv = 100.0;   // v0.4 sections 1.1-1.2; v0.7 section 1: sigma = 1 (was 0.5)
    public const int SIGHT = 0, SOUND = 1, NODE = 2;
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;

    static double Gauss(Random r) { double u1 = 1.0 - r.NextDouble(), u2 = r.NextDouble(); return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2); }
    static double Dot(double[] a, double[] b) { double s = 0; for (int k = 0; k < D; k++) s += a[k] * b[k]; return s; }
    static double Dist(double[] a, double[] b) { double s = 0; for (int k = 0; k < D; k++) { double e = a[k] - b[k]; s += e * e; } return Math.Sqrt(s); }

    // pattern sources: 0-7 objects o, 8-15 sounds s, 16-19 domain A (sight), 20-23 domain B (sound), 24-27 domain C (sound)
    public static int ChannelOf(int src) { return (src < 8 || (src >= 16 && src < 20)) ? SIGHT : SOUND; }

    public class World
    {
        // switches
        public bool FB = true, PhaseSign = true, Habituation = true, Inhibition = true;
        public int Law = CTRL;
        public int Seed, Arm;
        public Random RW, RF, RC;   // v0.4 section 1.5: world, focus noise, new concepts (one shared object under v0.3 streams)
        // v0.4 section 1.2: sign statistics (state, not weights)
        public double[] Tau = new double[Cap], Pm = new double[Cap];
        public double[] EhatPrev = new double[Cap];   // v0.5: memory's expectation at the previous step (NaN = none yet)
        public List<int>[] ArrT = new List<int>[Cap];
        public Dictionary<long, double> Pp = new Dictionary<long, double>();
        public Dictionary<long, long> PpT = new Dictionary<long, long>();
        public Dictionary<long, int> Jn = new Dictionary<long, int>();
        public long StatsT = -1;
        Dictionary<long, double> sCache = new Dictionary<long, double>(); long sCacheT = -2;
        public Dictionary<int, double>[] Cp = new Dictionary<int, double>[Cap];   // signed contributions c_ij of the previous/current step
        public double[][] Pat = new double[NPat][];
        // concept state, indexed by id (ids are never reused)
        public int N = 0;
        public int[] Ch = new int[Cap], Parent = new int[Cap], CandRuns = new int[Cap]; public long[] CreatedAt = new long[Cap];
        public bool[] Alive = new bool[Cap], Cand = new bool[Cap];
        public double[] A = new double[Cap], Abar = new double[Cap], Cc = new double[Cap], Th = new double[Cap], Om = new double[Cap];
        public double[][] P = new double[Cap][], X = new double[Cap][];
        public List<int>[] Members = new List<int>[Cap];
        public int[][] SrcCount = new int[Cap][];
        public double[,] M = new double[Cap, Cap];
        public double[] APrev = new double[Cap];
        public Dictionary<int, double>[] W = new Dictionary<int, double>[Cap];   // attention weights of the previous/current step
        public Dictionary<long, double> L = new Dictionary<long, double>();
        public double[] F = new double[D];
        public long T = 0;
        // world schedule
        int sceneType = -1, sceneObj = -1, sceneSnd = -1, sceneStart = 0; int[] seq = new int[5];
        // contexts
        public List<Dictionary<int, double>> Recent = new List<Dictionary<int, double>>(), Anchor = new List<Dictionary<int, double>>();
        List<List<int>> famCands = new List<List<int>>();
        int consIndex = 0;
        // measures
        public double SumE = 0; public long CandCreated = 0, CandDeleted = 0, NodesMade = 0;
        public StringBuilder Series = new StringBuilder();
        double winE = 0;
        // T2 support
        public bool FreezeFocus = false, FixedScene = false;
        public List<double> ETrace = new List<double>(), ATrace = new List<double>();
        // v0.7 section 5: descriptive counters (observers only; they never feed back into the world)
        public long FamFound = 0, FamBlocked = 0, FamTested = 0, FamMade = 0;            // components after the edge rule; held back by closure; tested; made nodes
        public long PFamFound = 0, PFamBlocked = 0, PFamTested = 0, PFamMade = 0;        // the same, for components that are exactly one partner pair
        public long RuleViolations = 0;                                                   // T9b: nodes made that break section 2 at their making
        public long EdgeChecks = 0; public long[] PairEdgeHits = new long[8];             // family computations from step 5000 on; per pair, how often it was an edge
        public double[] PairStartD = new double[8]; public long[] PairStartT = new long[8];   // distance when both concepts first exist (after that step)
        bool allStart = false;
        // T9a support: when set, the family rule reads S from here instead of SScore (tests only; null in every run)
        public Func<int, int, double> SOverride = null;
        // added 2026-11-27 after the scored runs, for the binding diagnosis (run\BindDiag.cs): observer-only hooks, null in every run.
        // They are called with copies; they read the world and never write to it.
        public Action<List<int>, double[]> FamTestHook = null;   // a family that reached the continuation test: its members, d per context
        public Action<List<int>> FamBlockedHook = null;          // a component held back by closure
        // v0.8 section 2: the lasting association S_L (the S statistic with alpha_L), kept beside S; section 3: the phase-locking value Z
        // (instance fields so that the Amendment 1 sweep can vary them; the scored runs use these defaults)
        public double AlphaL = 0.0001, AssocT = 0.5, Lambda = 0.02, ZLock = 0.9;
        public double[] PmL = new double[Cap];
        public Dictionary<long, double> PpL = new Dictionary<long, double>();   // decays lazily with PpT, like Pp
        Dictionary<long, double> sLCache = new Dictionary<long, double>(); long sLCacheT = -2;
        public Dictionary<long, double> ZRe = new Dictionary<long, double>(), ZIm = new Dictionary<long, double>();
        public Func<int, int, double> ZOverride = null;   // T9a only: |Z| given by hand; null in every run
        // v0.8 section 5 (observers)
        public long FamRefused = 0; public double RefusedDMax = 0, RefusedDSum = 0;
        public long DelRegular = 0, DelRing = 0, DelC = 0;
        public long[] PairBoundT = new long[8];

        public World(int seed, int arm, bool v03Streams)
        {
            Seed = seed; Arm = arm;
            if (v03Streams) { RW = new Random(1000003 * (seed + 1) + 17 * arm); RF = RW; RC = RW; }
            else { RW = new Random(1000003 * (seed + 1)); RF = new Random(1000003 * (seed + 1) + 17 * arm + 1); RC = new Random(1000003 * (seed + 1) + 17 * arm + 2); }
            for (int s = 0; s < NPat; s++)
            {
                var v = new double[D]; double n = 0;
                for (int k = 0; k < D; k++) { v[k] = Gauss(RW); n += v[k] * v[k]; }
                n = Math.Sqrt(n); for (int k = 0; k < D; k++) v[k] /= n; Pat[s] = v;
            }
            Series.AppendLine("t,elementary,candidates,nodes,top_nodes,meanE_last1000");
            for (int k = 0; k < 8; k++) { PairStartD[k] = double.NaN; PairStartT[k] = -1; PairBoundT[k] = -1; }
        }

        List<int> LiveIds() { var l = new List<int>(); for (int i = 0; i < N; i++) if (Alive[i]) l.Add(i); return l; }

        int NewConcept(int ch, double[] p, double[] x, int parent)
        {
            if (N >= Cap) throw new Exception("concept capacity exceeded");
            int i = N++;
            Ch[i] = ch; Parent[i] = parent; Alive[i] = true; Cand[i] = true; CandRuns[i] = 0; CreatedAt[i] = T;
            P[i] = (double[])p.Clone(); X[i] = (double[])x.Clone();
            A[i] = 0; Abar[i] = 0; Cc[i] = 0; Th[i] = 2 * Math.PI * RC.NextDouble(); Om[i] = (2 * Math.PI / 20.0) * (1 + 0.1 * Gauss(RC));
            Members[i] = new List<int>(); SrcCount[i] = new int[NPat]; W[i] = new Dictionary<int, double>();
            Cp[i] = new Dictionary<int, double>(); Tau[i] = 0; Pm[i] = 0; ArrT[i] = new List<int>(); EhatPrev[i] = double.NaN; PmL[i] = 0;
            return i;
        }

        static bool Involves(long k, int i) { return (int)(k >> 20) == i || (int)(k & 0xFFFFF) == i; }
        void Delete(int i)
        {
            Alive[i] = false;
            for (int j = 0; j < N; j++) { M[i, j] = 0; M[j, i] = 0; }
            W[i].Clear(); foreach (int j in LiveIds()) W[j].Remove(i);
            Cp[i].Clear(); foreach (int j in LiveIds()) Cp[j].Remove(i);
            var keys = new List<long>(); foreach (var k in L.Keys) if (Involves(k, i)) keys.Add(k); foreach (var k in keys) L.Remove(k);
            // v0.4 section 1.2: a deleted candidate's averages are deleted with it
            keys.Clear(); foreach (var k in Pp.Keys) if (Involves(k, i)) keys.Add(k); foreach (var k in keys) { Pp.Remove(k); PpT.Remove(k); PpL.Remove(k); }
            keys.Clear(); foreach (var k in Jn.Keys) if (Involves(k, i)) keys.Add(k); foreach (var k in keys) Jn.Remove(k);
            keys.Clear(); foreach (var k in ZRe.Keys) if (Involves(k, i)) keys.Add(k); foreach (var k in keys) { ZRe.Remove(k); ZIm.Remove(k); }   // v0.8
            sCache.Clear(); sLCache.Clear();
            if (Ch[i] != NODE) { int s = SrcOf(i); if (s >= 0 && s < 16) DelRegular++; else if (s >= 16 && s < 24) DelRing++; else if (s >= 24) DelC++; }   // v0.8 observer
            if (Parent[i] >= 0)
            {
                int p = Parent[i]; Members[p].Remove(i);
                if (Members[p].Count == 0 && Alive[p]) Delete(p);
            }
        }

        // ---------- the world (section 2) ----------
        void SceneStart()
        {
            sceneStart = (int)T;
            if (FixedScene) { sceneType = 0; sceneObj = 0; sceneSnd = 8; return; }
            double u = RW.NextDouble();
            if (u < 0.6) { sceneType = 0; sceneObj = RW.Next(8); sceneSnd = RW.NextDouble() < 0.8 ? 8 + sceneObj : 8 + RW.Next(8); }
            else if (u < 0.7) { sceneType = 1; int st = RW.Next(4); for (int k = 0; k < 5; k++) seq[k] = 16 + (st + k) % 4; }
            else if (u < 0.8) { sceneType = 2; int st = RW.Next(4); for (int k = 0; k < 5; k++) seq[k] = 20 + (st + k) % 4; }
            else if (u < 0.9) { sceneType = 3; for (int k = 0; k < 5; k++) seq[k] = 24 + RW.Next(4); }
            else sceneType = 4;
        }
        void Present(out int sight, out int sound)
        {
            sight = -1; sound = -1; int seg = Math.Min(4, ((int)T - sceneStart) / 10);
            switch (sceneType)
            {
                case 0: sight = sceneObj; sound = sceneSnd; break;
                case 1: sight = seq[seg]; break;
                case 2: case 3: sound = seq[seg]; break;
            }
        }
        double[] Observe(int src) { var o = new double[D]; for (int k = 0; k < D; k++) o[k] = Pat[src][k] + 0.05 * Gauss(RW); return o; }

        // ---------- v0.4 section 1.2: arrival traces, running averages, evidence; no random numbers ----------
        void UpdateStats(Dictionary<int, double> I, List<int> live)
        {
            var b = new bool[N];
            foreach (var kv in I) b[kv.Key] = true;
            for (int pass = 0; pass < 4; pass++)
                foreach (int i in live)
                    if (Ch[i] == NODE && !b[i]) foreach (int m in Members[i]) if (b[m]) { b[i] = true; break; }
            var arr = new List<int>(); var nz = new List<int>();
            foreach (int i in live)
            {
                Tau[i] = 0.8 * Tau[i] + (b[i] ? 1.0 : 0.0); if (Tau[i] < 0.01) Tau[i] = 0;
                Pm[i] = (1 - Alpha) * Pm[i] + Alpha * Tau[i];
                PmL[i] = (1 - AlphaL) * PmL[i] + AlphaL * Tau[i];   // v0.8 section 2
                if (b[i]) { ArrT[i].Add((int)T); arr.Add(i); }
                if (Tau[i] > 0) nz.Add(i);
            }
            for (int p = 0; p < arr.Count; p++) for (int q = p + 1; q < arr.Count; q++) { long k = Key(arr[p], arr[q]); int c; Jn.TryGetValue(k, out c); Jn[k] = c + 1; }
            for (int p = 0; p < nz.Count; p++)
                for (int q = p + 1; q < nz.Count; q++)
                {
                    int i = nz[p], j = nz[q]; long k = Key(i, j); double v; long dt = 0;
                    if (Pp.TryGetValue(k, out v)) { dt = T - PpT[k]; v *= Math.Pow(1 - Alpha, T - PpT[k]); } else v = 0;
                    Pp[k] = v + Alpha * Tau[i] * Tau[j];
                    double vl; if (PpL.TryGetValue(k, out vl)) vl *= Math.Pow(1 - AlphaL, dt); else vl = 0;   // v0.8 section 2: same timestamps as Pp
                    PpL[k] = vl + AlphaL * Tau[i] * Tau[j];
                    PpT[k] = T;
                }
            StatsT = T;
        }
        // v0.8 section 2: S_L, the lasting association: the S statistic with alpha_L (same traces, bound, evidence shrink); frozen between real steps
        public double SScoreL(int i, int j)
        {
            if (sLCacheT != StatsT) { sLCache.Clear(); sLCacheT = StatsT; }
            long key = Key(i, j); double s;
            if (sLCache.TryGetValue(key, out s)) return s;
            long t0 = Math.Max(CreatedAt[i], CreatedAt[j]);
            long ni = StatsT - CreatedAt[i] + 1, nj = StatsT - CreatedAt[j] + 1, nij = StatsT - t0 + 1;
            if (nij <= 0 || ni <= 0 || nj <= 0) s = 0;
            else
            {
                double pi = PmL[i] / (1 - Math.Pow(1 - AlphaL, ni)), pj = PmL[j] / (1 - Math.Pow(1 - AlphaL, nj));
                double v; if (PpL.TryGetValue(key, out v)) v *= Math.Pow(1 - AlphaL, StatsT - PpT[key]); else v = 0;
                double pij = v / (1 - Math.Pow(1 - AlphaL, nij));
                s = Math.Log((pij + Eps) / (pi * pj + Eps));
                if (s > SBound) s = SBound; if (s < -SBound) s = -SBound;
                int jn; Jn.TryGetValue(key, out jn);
                double m = CountSince(ArrT[i], t0) + CountSince(ArrT[j], t0) - jn;
                s *= m / (m + MEv);
            }
            sLCache[key] = s; return s;
        }
        static int CountSince(List<int> l, long t0)
        {
            int lo = 0, hi = l.Count; while (lo < hi) { int mid = (lo + hi) / 2; if (l[mid] < t0) lo = mid + 1; else hi = mid; }
            return l.Count - lo;
        }
        // S_ij: bias-corrected PMI of arrival traces, bounded to [-3, 3], shrunk by evidence m/(m + 100); frozen between real steps
        public double SScore(int i, int j)
        {
            if (sCacheT != StatsT) { sCache.Clear(); sCacheT = StatsT; }
            long key = Key(i, j); double s;
            if (sCache.TryGetValue(key, out s)) return s;
            long t0 = Math.Max(CreatedAt[i], CreatedAt[j]);
            long ni = StatsT - CreatedAt[i] + 1, nj = StatsT - CreatedAt[j] + 1, nij = StatsT - t0 + 1;
            if (nij <= 0 || ni <= 0 || nj <= 0) s = 0;
            else
            {
                double pi = Pm[i] / (1 - Math.Pow(1 - Alpha, ni)), pj = Pm[j] / (1 - Math.Pow(1 - Alpha, nj));
                double v; if (Pp.TryGetValue(key, out v)) v *= Math.Pow(1 - Alpha, StatsT - PpT[key]); else v = 0;
                double pij = v / (1 - Math.Pow(1 - Alpha, nij));
                s = Math.Log((pij + Eps) / (pi * pj + Eps));
                if (s > SBound) s = SBound; if (s < -SBound) s = -SBound;
                int jn; Jn.TryGetValue(key, out jn);
                double m = CountSince(ArrT[i], t0) + CountSince(ArrT[j], t0) - jn;
                s *= m / (m + MEv);
            }
            sCache[key] = s; return s;
        }

        // ---------- one real step (section 3) ----------
        public void Step()
        {
            if (T % SceneLen == 0)
            {
                bool wasQuietNext;
                SceneStart();
                wasQuietNext = sceneType == 4;
                if (!wasQuietNext && !FixedScene)
                {
                    var snap = Snapshot();
                    Recent.Add(snap); if (Recent.Count > 5) Recent.RemoveAt(0);
                    if (T >= 1000 && Anchor.Count < 5) Anchor.Add(snap);
                }
                if (wasQuietNext && T > 0 && !FixedScene) Consolidate();
            }
            int sight, sound; Present(out sight, out sound);
            var I = new Dictionary<int, double>();
            if (sight >= 0) Recognize(sight, Observe(sight), I);
            if (sound >= 0) Recognize(sound, Observe(sound), I);
            var live = LiveIds();
            UpdateStats(I, live);   // v0.4 section 1.6: after recognition, before the rest of the step (all laws; no randomness)
            for (int idx = 0; idx < live.Count; idx++) { int i = live[idx]; APrev[i] = A[i]; }
            // 3. activation (elementary), synchronous: previous weights and previous activations
            foreach (int i in live)
            {
                if (Ch[i] == NODE) continue;
                double inp; I.TryGetValue(i, out inp);
                double sp = Spread(i, W, Cp, APrev);
                A[i] = Math.Min(1.0, 0.8 * A[i] + inp + 0.2 * sp);
            }
            SetNodeActivations(live, A);
            FieldUpdate(live, A, Abar, Cc, Th, X, W, Cp, EhatPrev, F, RF, false, null);
            // pair locks
            UpdateLocks(live);
            // M update over all concepts: M_ij <- 0.99 M_ij + 0.01 a_i(t) a_j(t-1)
            foreach (int i in live) foreach (int j in live) M[i, j] = 0.99 * M[i, j] + 0.01 * A[i] * APrev[j];
            T++;
            if (T % 500 == 0 && !FixedScene) { famCands = CandidateFamilies(); Consolidate(); }
            if (T % 1000 == 0) WriteSeries();
            // v0.7 section 5 (observer): each pair's distance when both of its concepts first exist, after that step (as in the G2 diagnosis)
            if (!allStart)
            {
                bool all = true;
                for (int k = 0; k < 8; k++)
                {
                    if (PairStartT[k] >= 0) continue;
                    int ci = ConceptFor(k), cj = ConceptFor(8 + k);
                    if (ci < 0 || cj < 0 || ci == cj) { all = false; continue; }
                    PairStartD[k] = Dist(X[ci], X[cj]); PairStartT[k] = T;
                }
                allStart = all;
            }
        }

        void Recognize(int src, double[] o, Dictionary<int, double> I)
        {
            int ch = ChannelOf(src), best = -1; double bd = double.MaxValue;
            for (int i = 0; i < N; i++) if (Alive[i] && Ch[i] == ch) { double d = Dist(P[i], o); if (d < bd) { bd = d; best = i; } }
            int c;
            if (best >= 0 && bd < 0.5)
            {
                c = best; for (int k = 0; k < D; k++) P[c][k] += 0.02 * (o[k] - P[c][k]);
            }
            else { c = NewConcept(ch, o, o, -1); CandCreated++; }
            SrcCount[c][src]++;
            double g = Dist(X[c], F) < 0.5 ? 1.0 : 0.3;
            double prev; I.TryGetValue(c, out prev); I[c] = prev + g;
        }

        void SetNodeActivations(List<int> live, double[] a)
        {
            // deepest nodes first: repeat until stable (depth <= a few levels)
            for (int pass = 0; pass < 4; pass++)
                foreach (int i in live)
                    if (Ch[i] == NODE && Members[i].Count > 0) { double s = 0; foreach (int m in Members[i]) s += a[m]; a[i] = s / Members[i].Count; }
        }

        // the spread of step 3: v0.3 = softmax weights; v0.4 section 1.4 = positive contributions, not normalized up to 1
        double Spread(int i, Dictionary<int, double>[] w, Dictionary<int, double>[] cp, double[] aprev)
        {
            double sp = 0;
            if (Law == CTRL) { foreach (var kv in w[i]) if (Alive[kv.Key]) sp += kv.Value * aprev[kv.Key]; return sp; }
            double sc = 0;
            foreach (var kv in cp[i]) if (Alive[kv.Key] && kv.Value > 0) { sp += kv.Value * aprev[kv.Key]; sc += kv.Value; }
            return sp / Math.Max(1.0, sc);
        }

        // steps 4-9 of section 3, shared by the real step and imagination
        // returns E_t
        double FieldUpdate(List<int> live, double[] a, double[] abar, double[] cc, double[] th, double[][] x,
                           Dictionary<int, double>[] w, Dictionary<int, double>[] cp, double[] ehatPrev, double[] f, Random noise, bool imagine, HashSet<int> excluded)
        {
            var r = new Dictionary<int, double>(); var u = new Dictionary<int, double>();
            foreach (int i in live)
            {
                if (excluded != null && excluded.Contains(i)) continue;
                r[i] = a[i] - abar[i]; abar[i] = 0.9 * abar[i] + 0.1 * a[i]; cc[i] = 0.98 * cc[i] + a[i];
                u[i] = Habituation ? 1.0 / (cc[i] + 0.1) : 1.0;
            }
            // 5. attention among active siblings
            var groups = new Dictionary<int, List<int>>();
            foreach (int i in live)
            {
                if (excluded != null && excluded.Contains(i)) continue;
                w[i].Clear(); cp[i].Clear();
                if (a[i] <= 0.05) continue;
                List<int> g; if (!groups.TryGetValue(Parent[i], out g)) { g = new List<int>(); groups[Parent[i]] = g; } g.Add(i);
            }
            foreach (var kv in groups)
            {
                var g = kv.Value; if (g.Count < 2) continue;
                foreach (int i in g)
                {
                    if (Law != CTRL)
                    {
                        // v0.4 sections 1.1, 1.3, 1.4: absolute kernel k; signed contribution c = k tanh(S); side weights k u normalized
                        var ku = new double[g.Count]; double sk = 0;
                        for (int q = 0; q < g.Count; q++)
                        {
                            int j = g[q]; if (j == i) continue;
                            double d2 = 0; for (int k = 0; k < D; k++) { double e = x[i][k] - x[j][k]; d2 += e * e; }
                            double kr = Math.Exp(-d2 / (2 * Sigma * Sigma));
                            ku[q] = kr * u[j]; sk += ku[q];
                            cp[i][j] = kr * Math.Tanh(SScore(i, j));
                        }
                        for (int q = 0; q < g.Count; q++) if (g[q] != i) w[i][g[q]] = ku[q] / (sk + 1e-9);
                        continue;
                    }
                    double mx = double.NegativeInfinity; var lg = new double[g.Count];
                    for (int q = 0; q < g.Count; q++) { int j = g[q]; if (j == i) { lg[q] = double.NegativeInfinity; continue; } lg[q] = 4.0 * u[j] * Dot(x[i], x[j]); if (lg[q] > mx) mx = lg[q]; }
                    double s = 0; for (int q = 0; q < g.Count; q++) if (g[q] != i) { lg[q] = Math.Exp(lg[q] - mx); s += lg[q]; }
                    for (int q = 0; q < g.Count; q++) if (g[q] != i) w[i][g[q]] = lg[q] / s;
                }
            }
            // 6. prediction and error
            double E = 0; double sw = 0; var pull = new double[D];
            // v0.5 section 1: for the v0.4 laws, the prediction from above is the change in memory's expectation, E^(t) - E^(t-1).
            // E^ is computed for every live concept each step (M before this step's update, a(t-1)) and stored; NaN = no earlier expectation -> p_top = 0.
            Dictionary<int, double> ehatNow = null;
            if (FB && Law != CTRL)
            {
                ehatNow = new Dictionary<int, double>();
                foreach (int i in live)
                {
                    if (excluded != null && excluded.Contains(i)) continue;
                    double num = 0, den = 0;
                    foreach (int j in live) { if (excluded != null && excluded.Contains(j)) continue; num += M[i, j] * APrev[j]; den += M[i, j]; }
                    ehatNow[i] = num / (den + 1e-9);
                }
            }
            foreach (int i in live)
            {
                if (excluded != null && excluded.Contains(i)) continue;
                if (a[i] <= 0.05) continue;
                double ps = 0; foreach (var kv in w[i]) ps += kv.Value * r[kv.Key];
                double pt = 0;
                if (ehatNow != null) pt = double.IsNaN(ehatPrev[i]) ? 0.0 : ehatNow[i] - ehatPrev[i];
                else if (FB)
                {
                    double num = 0, den = 0;
                    foreach (int j in live) { if (excluded != null && excluded.Contains(j)) continue; num += M[i, j] * APrev[j]; den += M[i, j]; }
                    pt = num / (den + 1e-9) - abar[i];
                }
                double e = r[i] - (Inhibition ? 0.5 * ps : 0.0) - (FB ? 0.5 * pt : 0.0);
                double ae = Math.Abs(e); E += ae; sw += ae;
                for (int k = 0; k < D; k++) pull[k] += ae * (x[i][k] - f[k]);
            }
            if (ehatNow != null) foreach (var kv in ehatNow) ehatPrev[kv.Key] = kv.Value;
            // 7. focus
            bool frozen = FreezeFocus && !imagine;
            if (!frozen)
            {
                if (sw > 0) for (int k = 0; k < D; k++) f[k] += 0.2 * pull[k] / sw;
                for (int k = 0; k < D; k++) f[k] += 0.05 * Gauss(noise);
            }
            // 8. field motion (Amendment 1: phase-signed), then rescale to length <= 2
            var dx = new Dictionary<int, double[]>();
            foreach (int i in live)
            {
                if (excluded != null && excluded.Contains(i)) continue;
                if (a[i] <= 0.05 || w[i].Count == 0) continue;
                var v = new double[D];
                if (Law == CTRL)
                    foreach (var kv in w[i]) { int j = kv.Key; double cf = PhaseSign ? Math.Cos(th[j] - th[i]) : 1.0; for (int k = 0; k < D; k++) v[k] += 0.05 * kv.Value * cf * (x[j][k] - x[i][k]); }
                else if (Law == SUM)
                    // v0.6 section 1: resemblance k tanh(S) minus exclusion beta exp(-d^2 / 2 r0^2)
                    foreach (var kv in cp[i]) { int j = kv.Key; double cf = kv.Value - Excl(D2(x[i], x[j])); for (int k = 0; k < D; k++) v[k] += 0.05 * cf * (x[j][k] - x[i][k]); }
                else
                {
                    // v0.6 section 1: the exclusion is summed over all active siblings in the MAX arm too
                    foreach (var kv in cp[i]) { int j = kv.Key; double ex = Excl(D2(x[i], x[j])); for (int k = 0; k < D; k++) v[k] -= 0.05 * ex * (x[j][k] - x[i][k]); }
                    // MAX: the strongest positive and the most negative contribution only; ties go to the lower id
                    int jp = -1, jm = -1; double cpos = 0, cneg = 0;
                    foreach (var kv in cp[i])
                    {
                        int j = kv.Key; double c = kv.Value;
                        if (c > 0 && (c > cpos || (c == cpos && j < jp))) { cpos = c; jp = j; }
                        if (c < 0 && (c < cneg || (c == cneg && j < jm))) { cneg = c; jm = j; }
                    }
                    if (jp >= 0) for (int k = 0; k < D; k++) v[k] += 0.05 * cpos * (x[jp][k] - x[i][k]);
                    if (jm >= 0) for (int k = 0; k < D; k++) v[k] += 0.05 * cneg * (x[jm][k] - x[i][k]);
                }
                dx[i] = v;
            }
            foreach (var kv in dx)
            {
                var xi = x[kv.Key]; for (int k = 0; k < D; k++) xi[k] += kv.Value[k];
                double n = Math.Sqrt(Dot(xi, xi)); if (n > 2) for (int k = 0; k < D; k++) xi[k] *= 2 / n;
            }
            // 9. phases (active only), synchronous
            var dth = new Dictionary<int, double>();
            foreach (int i in live)
            {
                if (excluded != null && excluded.Contains(i)) continue;
                if (a[i] <= 0.05) continue;
                double s = 0;
                if (Law == CTRL) { foreach (var kv in w[i]) s += kv.Value * a[kv.Key] * Math.Sin(th[kv.Key] - th[i]); }
                else
                {
                    double sc = 0;
                    foreach (var kv in cp[i]) if (kv.Value > 0) { s += kv.Value * a[kv.Key] * Math.Sin(th[kv.Key] - th[i]); sc += kv.Value; }
                    s /= Math.Max(1.0, sc);
                }
                dth[i] = Om[i] + 0.3 * s;
            }
            foreach (var kv in dth) th[kv.Key] += kv.Value;
            if (!imagine) { SumE += E; winE += E; ETrace.Add(E); double sa = 0; foreach (int i in live) sa += a[i]; ATrace.Add(live.Count > 0 ? sa / live.Count : 0); }   // v0.8 Amendment 1 item 1: mean activation, observer
            return E;
        }

        static long Key(int i, int j) { int a = Math.Min(i, j), b = Math.Max(i, j); return ((long)a << 20) | (long)b; }
        void UpdateLocks(List<int> live)
        {
            var act = new List<int>(); foreach (int i in live) if (A[i] > 0.05) act.Add(i);
            for (int p = 0; p < act.Count; p++)
                for (int q = p + 1; q < act.Count; q++)
                {
                    int i = act[p], j = act[q]; if (Parent[i] != Parent[j]) continue;
                    long k = Key(i, j); double v; L.TryGetValue(k, out v);
                    double zr, zi; ZRe.TryGetValue(k, out zr); ZIm.TryGetValue(k, out zi);
                    LockStep(ref v, ref zr, ref zi, Th[i] - Th[j], Lambda);
                    L[k] = v; ZRe[k] = zr; ZIm[k] = zi;
                }
        }
        // v0.3's lock count L (kept, and still the rule for CTRL) and v0.8 section 3's phase-locking value Z, for one co-active step
        public static void LockStep(ref double l, ref double zr, ref double zi, double dth, double lambda)
        {
            l = Math.Cos(dth) > 0.9 ? l + 1 : 0.9 * l;
            zr = (1 - lambda) * zr + lambda * Math.Cos(dth); zi = (1 - lambda) * zi + lambda * Math.Sin(dth);
        }
        public double ZAbs(int i, int j) { long k = Key(i, j); double zr, zi; if (!ZRe.TryGetValue(k, out zr)) return 0; ZIm.TryGetValue(k, out zi); return Math.Sqrt(zr * zr + zi * zi); }

        Dictionary<int, double> Snapshot() { var s = new Dictionary<int, double>(); foreach (int i in LiveIds()) s[i] = A[i]; return s; }

        // ---------- families (section 4) ----------
        // v0.8 section 2: the association used by the family rule is the lasting one, S_L (frozen at the last real step; SOverride in T9a only)
        double FamS(int i, int j) { return SOverride != null ? SOverride(i, j) : SScoreL(i, j); }
        // an edge: CTRL, v0.3's L >= 50; SUM and MAX (v0.8 sections 2, 3), |Z| >= 0.9 and S_L > 0.5
        bool IsEdge(int i, int j)
        {
            if (Law == CTRL) { double l; return L.TryGetValue(Key(i, j), out l) && l >= 50; }
            return ZAbs(i, j) >= ZLock && FamS(i, j) > AssocT;
        }
        // the source a concept most often recognizes (ties to the lower source), or -1 for a node
        public int SrcOf(int i)
        {
            if (Ch[i] == NODE) return -1;
            int best = -1, bc = 0; for (int s = 0; s < NPat; s++) if (SrcCount[i][s] > bc) { bc = SrcCount[i][s]; best = s; }
            return best;
        }
        bool IsPartnerPair(List<int> fam)
        {
            if (fam.Count != 2) return false; int a = SrcOf(fam[0]), b = SrcOf(fam[1]);
            if (a < 0 || b < 0) return false; int lo = Math.Min(a, b), hi = Math.Max(a, b);
            return lo < 8 && hi == lo + 8;
        }
        public List<List<int>> TestFamilies() { return CandidateFamilies(); }   // T9a
        public int TestConcept() { return NewConcept(SIGHT, new double[D], new double[D], -1); }   // T9a
        public void TestSetL(int i, int j, double v) { L[Key(i, j)] = v; }   // T9a
        public void TestSetZ(int i, int j, double mag) { ZRe[Key(i, j)] = mag; ZIm[Key(i, j)] = 0; }   // T9a
        List<List<int>> CandidateFamilies()
        {
            // v0.7 section 5 (observer): from step 5000 on, how often each partner pair is an edge (siblings and an edge: v0.8, |Z| >= 0.9 and S_L > 0.5)
            if (Law != CTRL && T >= 5000 && SOverride == null)
            {
                EdgeChecks++;
                for (int k = 0; k < 8; k++) { int ci = ConceptFor(k), cj = ConceptFor(8 + k); if (ci >= 0 && cj >= 0 && ci != cj && Parent[ci] == Parent[cj] && IsEdge(ci, cj)) PairEdgeHits[k]++; }
            }
            var adj = new Dictionary<int, List<int>>();
            // CTRL walks L exactly as v0.3 did; SUM and MAX walk the pairs that have a Z (the same co-active sibling pairs)
            var pairKeys = new List<long>();
            if (Law == CTRL) { foreach (var kv in L) if (kv.Value >= 50) pairKeys.Add(kv.Key); }
            else foreach (var kv in ZRe) pairKeys.Add(kv.Key);
            foreach (long key in pairKeys)
            {
                int i = (int)(key >> 20), j = (int)(key & 0xFFFFF);
                if (!Alive[i] || !Alive[j] || Parent[i] != Parent[j]) continue;
                if (Law != CTRL && !IsEdge(i, j)) continue;   // v0.8 sections 2, 3: |Z| >= 0.9 and S_L > 0.5
                List<int> l; if (!adj.TryGetValue(i, out l)) { l = new List<int>(); adj[i] = l; } l.Add(j);
                if (!adj.TryGetValue(j, out l)) { l = new List<int>(); adj[j] = l; } l.Add(i);
            }
            var seen = new HashSet<int>(); var res = new List<List<int>>();
            var roots = new List<int>(adj.Keys); roots.Sort();
            foreach (int s in roots)
            {
                if (seen.Contains(s)) continue;
                var comp = new List<int>(); var st = new Stack<int>(); st.Push(s); seen.Add(s);
                while (st.Count > 0) { int v = st.Pop(); comp.Add(v); foreach (int nb in adj[v]) if (!seen.Contains(nb)) { seen.Add(nb); st.Push(nb); } }
                if (comp.Count < 2) continue;
                comp.Sort(); bool pf = IsPartnerPair(comp); FamFound++; if (pf) PFamFound++;
                // closure (v0.7 section 2.3; v0.8 section 2: at S_L > 0.5): held back if any live sibling outside the component is associated with a member
                if (Law != CTRL && !Closed(comp)) { FamBlocked++; if (pf) PFamBlocked++; if (FamBlockedHook != null) FamBlockedHook(new List<int>(comp)); continue; }
                res.Add(comp);
            }
            return res;
        }
        bool Closed(List<int> fam)
        {
            int par = Parent[fam[0]]; var inF = new HashSet<int>(fam);
            for (int j = 0; j < N; j++)
            {
                if (!Alive[j] || Parent[j] != par || inF.Contains(j)) continue;
                foreach (int m in fam) if (FamS(m, j) > AssocT) return false;   // v0.8 section 2: associated = S_L > 0.5
            }
            return true;
        }
        // T9b (observer): at a node's making, its members are connected by edges (v0.8: |Z| >= 0.9, S_L > 0.5) and the family is closed
        bool RuleHolds(List<int> fam)
        {
            var seen = new HashSet<int> { fam[0] }; var st = new Stack<int>(); st.Push(fam[0]);
            while (st.Count > 0) { int v = st.Pop(); foreach (int u in fam) if (!seen.Contains(u) && Parent[u] == Parent[v] && IsEdge(u, v)) { seen.Add(u); st.Push(u); } }
            return seen.Count == fam.Count && Closed(fam);
        }

        // ---------- imagination and consolidation (section 4, Amendment 1) ----------
        List<double[]> Imagine(Dictionary<int, double> ctx, HashSet<int> excluded, List<int> tied, int seed)
        {
            var live = LiveIds();
            var a = new double[Cap]; var abar = (double[])Abar.Clone(); var cc = (double[])Cc.Clone(); var th = (double[])Th.Clone();
            var x = new double[Cap][]; foreach (int i in live) x[i] = (double[])X[i].Clone();
            var w = new Dictionary<int, double>[Cap]; foreach (int i in live) w[i] = new Dictionary<int, double>();
            var cp = new Dictionary<int, double>[Cap]; foreach (int i in live) cp[i] = new Dictionary<int, double>();   // starts at zero, like w; S stays frozen
            var eh = new double[Cap]; for (int i = 0; i < Cap; i++) eh[i] = double.NaN;   // v0.5: p_top = 0 on the first imagined step; never written back
            var f = (double[])F.Clone(); var noise = new Random(seed);
            foreach (int i in live) { double v; a[i] = ctx.TryGetValue(i, out v) ? v : 0.0; }
            var aprevSave = (double[])APrev.Clone();
            var seqs = new List<double[]>();
            for (int s = 0; s < 20; s++)
            {
                foreach (int i in live) APrev[i] = a[i];
                foreach (int i in live)
                {
                    if (Ch[i] == NODE) continue; if (excluded != null && excluded.Contains(i)) { a[i] = 0; continue; }
                    double num = 0, den = 0; foreach (int j in live) { if (excluded != null && excluded.Contains(j)) continue; num += M[i, j] * APrev[j]; den += M[i, j]; }
                    double ex = num / (den + 1e-9);
                    double sp;
                    if (Law == CTRL) { sp = 0; foreach (var kv in w[i]) sp += kv.Value * APrev[kv.Key]; }   // as in v0.3 (no Alive test there)
                    else sp = Spread(i, w, cp, APrev);
                    a[i] = Math.Min(1.0, 0.8 * a[i] + ex + 0.2 * sp);
                }
                if (tied != null) { double m = 0; foreach (int t in tied) m += a[t]; m /= tied.Count; foreach (int t in tied) a[t] = m; }
                SetNodeActivations(live, a);
                FieldUpdate(live, a, abar, cc, th, x, w, cp, eh, f, noise, true, excluded);
                var snap = new double[N]; foreach (int i in live) if (excluded == null || !excluded.Contains(i)) snap[i] = a[i];
                seqs.Add(snap);
            }
            Array.Copy(aprevSave, APrev, Cap);
            return seqs;
        }
        // Amendment 2: normalized L1 distance between activation levels, excluding the candidate under test
        static double SeqDist(List<double[]> s1, List<double[]> s2, int ignore)
        {
            double tot = 0;
            for (int k = 0; k < s1.Count; k++)
            {
                double num = 0, den = 0; var a = s1[k]; var b = s2[k];
                for (int j = 0; j < a.Length; j++) { if (j == ignore) continue; num += Math.Abs(a[j] - b[j]); den += a[j] + b[j]; }
                tot += den == 0 ? 0.0 : num / den;
            }
            return tot / s1.Count;
        }
        void Consolidate()
        {
            var ctxs = new List<Dictionary<int, double>>(); ctxs.AddRange(Recent); ctxs.AddRange(Anchor);
            if (ctxs.Count == 0) return;
            int seed = 7777 + consIndex; consIndex++;
            // elementary candidates
            var cands = new List<int>(); foreach (int i in LiveIds()) if (Cand[i] && Ch[i] != NODE) cands.Add(i);
            var toDelete = new List<int>();
            foreach (int i in cands)
            {
                double d = 0; var ex = new HashSet<int> { i };
                foreach (var ctx in ctxs) { var with = Imagine(ctx, null, null, seed); var without = Imagine(ctx, ex, null, seed); d = Math.Max(d, SeqDist(with, without, i)); }
                CandRuns[i]++;
                // Amendment 2: deletion window in time (created at least 2000 steps earlier)
                if (d > 0.05) Cand[i] = false; else if (T - CreatedAt[i] >= 2000) toDelete.Add(i);
            }
            foreach (int i in toDelete) if (Alive[i]) { Delete(i); CandDeleted++; }
            // candidate families
            foreach (var fam in famCands)
            {
                bool ok = true; int par = -2; foreach (int m in fam) { if (!Alive[m]) ok = false; else if (par == -2) par = Parent[m]; else if (Parent[m] != par) ok = false; }
                if (!ok || fam.Count < 2) continue;
                // v0.6 section 2: a family that is exactly the full member set of its parent node is that node already (CTRL keeps v0.3's behaviour)
                if (Law != CTRL && par >= 0 && Members[par].Count == fam.Count) { bool all = true; foreach (int m in fam) if (!Members[par].Contains(m)) all = false; if (all) continue; }
                bool pf = IsPartnerPair(fam); FamTested++; if (pf) PFamTested++;   // v0.7 section 5 (observer)
                double d = 0;
                var dctx = new double[ctxs.Count]; int nctx = 0;
                foreach (var ctx in ctxs) { var free = Imagine(ctx, null, null, seed); var tiedS = Imagine(ctx, null, fam, seed); double dc = SeqDist(free, tiedS, -1); dctx[nctx++] = dc; d = Math.Max(d, dc); }
                if (FamTestHook != null) FamTestHook(new List<int>(fam), (double[])dctx.Clone());
                // v0.8 section 1: for SUM and MAX a node is made when tying keeps the continuation, d <= delta_c in every context;
                // CTRL keeps v0.3's test, d > delta_c
                bool make = Law == CTRL ? d > 0.05 : d <= 0.05;
                if (make)
                {
                    if (Law != CTRL && !(RuleHolds(fam) && d <= 0.05)) RuleViolations++;   // T9b (observer)
                    FamMade++; if (pf) PFamMade++;
                    MakeNode(fam, par);
                }
                else if (Law != CTRL) { FamRefused++; RefusedDSum += d; if (d > RefusedDMax) RefusedDMax = d; }   // v0.8 section 5 (observer)
            }
            famCands = new List<List<int>>();
        }
        void MakeNode(List<int> fam, int par)
        {
            var p = new double[D]; var x = new double[D]; double a = 0, ab = 0, sx = 0, sy = 0, om = 0;
            foreach (int m in fam) { for (int k = 0; k < D; k++) { p[k] += P[m][k] / fam.Count; x[k] += X[m][k] / fam.Count; } a += A[m] / fam.Count; ab += Abar[m] / fam.Count; sx += Math.Cos(Th[m]); sy += Math.Sin(Th[m]); om += Om[m] / fam.Count; }
            int nd = NewConcept(NODE, p, x, par);
            A[nd] = a; Abar[nd] = ab; Th[nd] = Math.Atan2(sy, sx); Om[nd] = om; Cand[nd] = false; NodesMade++;
            foreach (int m in fam) { Parent[m] = nd; Members[nd].Add(m); Cand[m] = false; }
            if (par >= 0) { foreach (int m in fam) Members[par].Remove(m); Members[par].Add(nd); }
            // v0.8 section 5 (observer): the step at which each partner pair is first bound
            for (int k = 0; k < 8; k++)
            {
                if (PairBoundT[k] >= 0) continue; int ci = ConceptFor(k), cj = ConceptFor(8 + k); if (ci < 0 || cj < 0 || ci == cj) continue;
                var aa = Ancestors(ci); var bb = Ancestors(cj); foreach (int v in aa) if (bb.Contains(v)) { PairBoundT[k] = T; break; }
            }
        }

        void WriteSeries()
        {
            int el = 0, ca = 0, no = 0, top = 0;
            foreach (int i in LiveIds()) { if (Ch[i] == NODE) { no++; if (Parent[i] < 0) top++; } else el++; if (Cand[i]) ca++; }
            Series.AppendLine(string.Format(IC, "{0},{1},{2},{3},{4},{5:F5}", T, el, ca, no, top, winE / 1000.0)); winE = 0;
        }

        // ---------- measures (section 6) ----------
        public int ConceptFor(int src)
        {
            int best = -1, bc = -1;
            for (int i = 0; i < N; i++) if (Alive[i] && Ch[i] != NODE && SrcCount[i][src] > bc) { bc = SrcCount[i][src]; best = i; }
            return bc > 0 ? best : -1;
        }
        HashSet<int> Ancestors(int i) { var s = new HashSet<int>(); int p = Parent[i]; while (p >= 0) { s.Add(p); p = Parent[p]; } return s; }
        public int PairsBound()
        {
            int k = 0;
            for (int o = 0; o < 8; o++)
            {
                int ci = ConceptFor(o), cj = ConceptFor(8 + o); if (ci < 0 || cj < 0) continue;
                var a = Ancestors(ci); var b = Ancestors(cj); bool share = false; foreach (int v in a) if (b.Contains(v)) share = true; if (share) k++;
            }
            return k;
        }
        public int TopNodes() { int k = 0; foreach (int i in LiveIds()) if (Ch[i] == NODE && Parent[i] < 0) k++; return k; }
        public double[,] MetaphorW(int src0)
        {
            var ids = new int[4]; for (int q = 0; q < 4; q++) ids[q] = ConceptFor(src0 + q);
            var Wm = new double[4, 4];
            for (int i = 0; i < 4; i++)
            {
                if (ids[i] < 0) return null;
                double mx = double.NegativeInfinity; var lg = new double[4];
                for (int j = 0; j < 4; j++) { if (j == i || ids[j] < 0) { lg[j] = double.NegativeInfinity; continue; } lg[j] = 4.0 * Dot(X[ids[i]], X[ids[j]]); if (lg[j] > mx) mx = lg[j]; }
                double s = 0; for (int j = 0; j < 4; j++) if (j != i) { lg[j] = Math.Exp(lg[j] - mx); s += lg[j]; }
                for (int j = 0; j < 4; j++) Wm[i, j] = j == i ? 0 : lg[j] / s;
            }
            return Wm;
        }
        public string Fingerprint()
        {
            unchecked
            {
                long h = 1469598103934665603L;
                for (int i = 0; i < N; i++) if (Alive[i]) for (int k = 0; k < D; k++) { h ^= BitConverter.DoubleToInt64Bits(X[i][k]); h *= 1099511628211L; }
                h ^= BitConverter.DoubleToInt64Bits(SumE); h *= 1099511628211L; h ^= N; return h.ToString("X16");
            }
        }
        // clusters over the existing pattern concepts, single-linkage at `link` (v0.6: 0.6; T1a keeps v0.3's 0.3)
        public int PatternClusters(out int existing, double link)
        {
            var pts = new List<double[]>(); for (int src = 0; src < NPat; src++) { int c = ConceptFor(src); if (c >= 0) pts.Add(X[c]); }
            existing = pts.Count; return Clusters(pts, link);
        }
        // v0.6 section 5: descriptive measures
        public int MaxDepth() { int mx = 0; foreach (int i in LiveIds()) { int dpt = 0, p = Parent[i]; while (p >= 0) { dpt++; p = Parent[p]; } if (dpt > mx) mx = dpt; } return mx; }
        public int SingleNodeChains() { int k = 0; foreach (int i in LiveIds()) if (Ch[i] == NODE && Members[i].Count == 1 && Ch[Members[i][0]] == NODE) k++; return k; }
        public void PairGeometry(out double meanDist, out double meanL)
        {
            meanDist = 0; meanL = 0; int n = 0;
            for (int k = 0; k < 8; k++)
            {
                int ci = ConceptFor(k), cj = ConceptFor(8 + k); if (ci < 0 || cj < 0 || ci == cj) continue;
                double l; L.TryGetValue(Key(ci, cj), out l); meanDist += Dist(X[ci], X[cj]); meanL += l; n++;
            }
            if (n > 0) { meanDist /= n; meanL /= n; } else { meanDist = double.NaN; meanL = double.NaN; }
        }
        // mean distance between ring neighbours (01,12,23,30) and between opposites (02,13); NaN if a ring concept is missing
        public void RingGeometry(int src0, out double nbr, out double opp)
        {
            var id = new int[4]; for (int q = 0; q < 4; q++) { id[q] = ConceptFor(src0 + q); if (id[q] < 0) { nbr = double.NaN; opp = double.NaN; return; } }
            nbr = 0; for (int q = 0; q < 4; q++) nbr += Dist(X[id[q]], X[id[(q + 1) % 4]]) / 4;
            opp = (Dist(X[id[0]], X[id[2]]) + Dist(X[id[1]], X[id[3]])) / 2;
        }
        // T5: S at the end for partner pairs (o_k, s_k) and object-object pairs
        public void SignStats(out int pairsPos, out int objNeg, out int objPairs, out double meanPair, out double meanObj)
        {
            pairsPos = 0; objNeg = 0; objPairs = 0; meanPair = 0; meanObj = 0; int np = 0;
            for (int k = 0; k < 8; k++)
            {
                int ci = ConceptFor(k), cj = ConceptFor(8 + k); if (ci < 0 || cj < 0 || ci == cj) continue;
                double s = SScore(ci, cj); if (s > 0) pairsPos++; meanPair += s; np++;
            }
            if (np > 0) meanPair /= np;
            for (int k = 0; k < 8; k++) for (int m = k + 1; m < 8; m++)
                {
                    int ci = ConceptFor(k), cj = ConceptFor(m); if (ci < 0 || cj < 0 || ci == cj) continue;
                    double s = SScore(ci, cj); objPairs++; if (s < 0) objNeg++; meanObj += s;
                }
            if (objPairs > 0) meanObj /= objPairs;
        }
        // ---------- v0.7 section 5 and section 6 (G6, G7) measures ----------
        public int PairsNear(double cut)
        {
            int k = 0;
            for (int q = 0; q < 8; q++) { int ci = ConceptFor(q), cj = ConceptFor(8 + q); if (ci >= 0 && cj >= 0 && ci != cj && Dist(X[ci], X[cj]) < cut) k++; }
            return k;
        }
        // groups: partner pair k (o_k, s_k) = k, ring A = 8, ring B = 9, domain C = 10
        static int GroupOf(int src) { return src < 0 ? -1 : src < 8 ? src : src < 16 ? src - 8 : src < 20 ? 8 : src < 24 ? 9 : 10; }
        void Groups(int i, HashSet<int> g) { if (Ch[i] == NODE) { foreach (int m in Members[i]) Groups(m, g); } else g.Add(GroupOf(SrcOf(i))); }
        public int MixedNodes()
        {
            int k = 0;
            foreach (int i in LiveIds()) if (Ch[i] == NODE) { var g = new HashSet<int>(); Groups(i, g); if (g.Count >= 2) k++; }
            return k;
        }
        public void CGeometry(out double mean, out double min, out double max)
        {
            var id = new int[4]; mean = 0; min = double.MaxValue; max = 0;
            for (int q = 0; q < 4; q++) { id[q] = ConceptFor(24 + q); if (id[q] < 0) { mean = min = max = double.NaN; return; } }
            for (int p = 0; p < 4; p++) for (int q = p + 1; q < 4; q++) { double d = Dist(X[id[p]], X[id[q]]); mean += d / 6; min = Math.Min(min, d); max = Math.Max(max, d); }
        }
        public void RingNorms(int src0, out double min, out double max)
        {
            min = double.MaxValue; max = 0;
            for (int q = 0; q < 4; q++) { int c = ConceptFor(src0 + q); if (c < 0) { min = max = double.NaN; return; } double n = Math.Sqrt(Dot(X[c], X[c])); min = Math.Min(min, n); max = Math.Max(max, n); }
        }
        // v0.7 section 3, reported not scored: the same read-out with the norms removed, softmax over j != i of (-2 d_ij^2)
        public double[,] MetaphorWd(int src0)
        {
            var ids = new int[4]; for (int q = 0; q < 4; q++) { ids[q] = ConceptFor(src0 + q); if (ids[q] < 0) return null; }
            var Wm = new double[4, 4];
            for (int i = 0; i < 4; i++)
            {
                double mx = double.NegativeInfinity; var lg = new double[4];
                for (int j = 0; j < 4; j++) { if (j == i) { lg[j] = double.NegativeInfinity; continue; } double d = Dist(X[ids[i]], X[ids[j]]); lg[j] = -2.0 * d * d; if (lg[j] > mx) mx = lg[j]; }
                double s = 0; for (int j = 0; j < 4; j++) if (j != i) { lg[j] = Math.Exp(lg[j] - mx); s += lg[j]; }
                for (int j = 0; j < 4; j++) Wm[i, j] = j == i ? 0 : lg[j] / s;
            }
            return Wm;
        }
        public double PairEdgeFrac() { if (EdgeChecks == 0) return double.NaN; double s = 0; for (int k = 0; k < 8; k++) s += (double)PairEdgeHits[k] / EdgeChecks; return s / 8; }
        public double StartDistMean() { double s = 0; int n = 0; for (int k = 0; k < 8; k++) if (PairStartT[k] >= 0) { s += PairStartD[k]; n++; } return n > 0 ? s / n : double.NaN; }
        static readonly string[] SrcName = { "o0","o1","o2","o3","o4","o5","o6","o7","s0","s1","s2","s3","s4","s5","s6","s7","A0","A1","A2","A3","B0","B1","B2","B3","C0","C1","C2","C3" };
        string Label(int i) { if (Ch[i] == NODE) return "N" + i; int s = SrcOf(i); return s < 0 ? "e" + i : SrcName[s]; }
        string TreeOf(int i) { if (Ch[i] != NODE) return Label(i); var parts = new List<string>(); foreach (int m in Members[i]) parts.Add(TreeOf(m)); return "N" + i + "{" + string.Join(",", parts) + "}"; }
        public string TopTree() { var parts = new List<string>(); foreach (int i in LiveIds()) if (Parent[i] < 0) parts.Add(TreeOf(i)); return string.Join("  ", parts); }
        // per pair: start step, start distance, end distance, sibling, bound, S, L, edge fraction from step 5000
        bool ShareAncestor(int i, int j) { var a = Ancestors(i); var b = Ancestors(j); foreach (int v in a) if (b.Contains(v)) return true; return false; }
        // v0.8 section 5 and Amendment 1 (10.1): the 56 cross pairs (o_k, s_j), j != k: S > 0, S_L > 0.5, and bound (the matched control of G2)
        public void CrossStats(out int sPos, out int sLPos, out int bound)
        {
            sPos = 0; sLPos = 0; bound = 0;
            for (int k = 0; k < 8; k++) for (int j = 0; j < 8; j++)
            {
                if (j == k) continue; int ci = ConceptFor(k), cj = ConceptFor(8 + j); if (ci < 0 || cj < 0 || ci == cj) continue;
                if (SScore(ci, cj) > 0) sPos++; if (SScoreL(ci, cj) > AssocT) sLPos++; if (ShareAncestor(ci, cj)) bound++;
            }
        }
        // per partner pair at the end: mean |Z| and S_L over existing pairs; mean first-bound step over bound pairs; near pairs (< 0.6) that are bound
        public void PairZS(out double zMean, out double sLMean, out double boundTMean, out int nearBound)
        {
            zMean = 0; sLMean = 0; boundTMean = 0; nearBound = 0; int n = 0, nb = 0;
            for (int k = 0; k < 8; k++)
            {
                int ci = ConceptFor(k), cj = ConceptFor(8 + k); if (ci < 0 || cj < 0 || ci == cj) continue;
                zMean += ZAbs(ci, cj); sLMean += SScoreL(ci, cj); n++;
                if (ShareAncestor(ci, cj)) { if (PairBoundT[k] >= 0) { boundTMean += PairBoundT[k]; nb++; } if (Dist(X[ci], X[cj]) < 0.6) nearBound++; }
            }
            zMean = n > 0 ? zMean / n : double.NaN; sLMean = n > 0 ? sLMean / n : double.NaN; boundTMean = nb > 0 ? boundTMean / nb : double.NaN;
        }
        public string PairTable()
        {
            var sb = new StringBuilder(); sb.AppendLine("pair,start_t,start_dist,end_dist,sib,bound,S,L,edge_frac,S_L,absZ,first_bound_t");
            for (int k = 0; k < 8; k++)
            {
                int ci = ConceptFor(k), cj = ConceptFor(8 + k);
                if (ci < 0 || cj < 0 || ci == cj) { sb.AppendLine(k + "," + PairStartT[k] + ",NaN,NaN,-,-,NaN,NaN,NaN,NaN,NaN," + PairBoundT[k]); continue; }
                bool share = ShareAncestor(ci, cj);
                double l; L.TryGetValue(Key(ci, cj), out l);
                sb.AppendLine(string.Format(IC, "{0},{1},{2:F4},{3:F4},{4},{5},{6:F4},{7:F1},{8:F3},{9:F4},{10:F4},{11}", k, PairStartT[k], PairStartD[k], Dist(X[ci], X[cj]),
                    Parent[ci] == Parent[cj] ? 1 : 0, share ? 1 : 0, SScore(ci, cj), l, EdgeChecks > 0 ? (double)PairEdgeHits[k] / EdgeChecks : double.NaN,
                    SScoreL(ci, cj), ZAbs(ci, cj), PairBoundT[k]));
            }
            sb.AppendLine("tree (top level): " + TopTree());
            return sb.ToString();
        }
    }
    // mean over the 16 entries of (W - U)+, U = 1/3 off the diagonal: the d of a ring against a uniform domain (v0.7 section 5)
    public static double DUniform(double[,] Wm)
    {
        if (Wm == null) return double.NaN; double s = 0;
        for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) if (i != j) s += Math.Max(0, Wm[i, j] - 1.0 / 3);
        return s / 16.0;
    }

    // ---------- the metaphor measure (sections 6, 9b; T4) ----------
    public static List<int[]> AllMaps()
    {
        var res = new List<int[]>();
        for (int a = 0; a < 4; a++) for (int b = 0; b < 4; b++) for (int c = 0; c < 4; c++) for (int d = 0; d < 4; d++)
                    { if (a == b || a == c || a == d || b == c || b == d || c == d) continue; res.Add(new[] { a, b, c, d }); }
        return res;   // lexicographic order of (g(1), g(2), g(3), g(4))
    }
    public static bool Dihedral(int[] g)
    {
        for (int r = 0; r < 4; r++) { bool rot = true, refl = true; for (int i = 0; i < 4; i++) { if (g[i] != (i + r) % 4) rot = false; if (g[i] != ((r - i) % 4 + 4) % 4) refl = false; } if (rot || refl) return true; }
        return false;
    }
    public static double MetaD(double[,] WA, double[,] WB, out int[] bestG)
    {
        double best = double.MaxValue; bestG = null;
        foreach (var g in AllMaps())
        {
            double s = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) s += Math.Max(0, WA[i, j] - WB[g[i], g[j]]);
            s /= 16.0; if (s < best - 1e-15) { best = s; bestG = g; }
        }
        return best;
    }
    // v0.6 section 3: the alignment succeeds only if every map at the minimum (within 1e-9) is dihedral
    public static bool AlignOK(double[,] WA, double[,] WB, out int nMin, out int nDih)
    {
        int[] g; double best = MetaD(WA, WB, out g); nMin = 0; nDih = 0;
        foreach (var m in AllMaps())
        {
            double s = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) s += Math.Max(0, WA[i, j] - WB[m[i], m[j]]);
            s /= 16.0; if (Math.Abs(s - best) <= 1e-9) { nMin++; if (Dihedral(m)) nDih++; }
        }
        return nMin > 0 && nMin == nDih;
    }
    // v0.6 section 1: the exclusion term and the two-body equilibrium distance
    // v0.7 section 1: r0 re-derived from sigma so that 1/r0^2 - 1/sigma^2 keeps v0.6's value (r0 0.3, sigma 0.5): r0 = 0.3511
    public const double Beta = 2.0, Gap = 1.0 / (0.3 * 0.3) - 1.0 / (0.5 * 0.5);
    public static readonly double R0 = 1.0 / Math.Sqrt(Gap + 1.0 / (Sigma * Sigma));
    static double D2(double[] a, double[] b) { double s = 0; for (int k = 0; k < D; k++) { double e = a[k] - b[k]; s += e * e; } return s; }
    static double Excl(double d2) { return Beta * Math.Exp(-d2 / (2 * R0 * R0)); }
    public static double PairCoef(double d2, double t) { return Math.Exp(-d2 / (2 * Sigma * Sigma)) * t - Excl(d2); }
    public static double DStar(double t) { return Math.Sqrt(2 * Math.Log(Beta / t) / (1 / (R0 * R0) - 1 / (Sigma * Sigma))); }
    static double[,] SoftW(double[][] x)
    {
        var Wm = new double[4, 4];
        for (int i = 0; i < 4; i++)
        {
            double mx = double.NegativeInfinity; var lg = new double[4];
            for (int j = 0; j < 4; j++) { if (j == i) { lg[j] = double.NegativeInfinity; continue; } lg[j] = 4.0 * Dot(x[i], x[j]); if (lg[j] > mx) mx = lg[j]; }
            double s = 0; for (int j = 0; j < 4; j++) if (j != i) { lg[j] = Math.Exp(lg[j] - mx); s += lg[j]; }
            for (int j = 0; j < 4; j++) Wm[i, j] = j == i ? 0 : lg[j] / s;
        }
        return Wm;
    }
    // isolated concepts moved by the SUM law with fixed t_ij (T6, T7); synchronous; norm bound 2
    static void MoveIsolated(double[][] x, double[,] t, int steps)
    {
        int n = x.Length;
        for (int s = 0; s < steps; s++)
        {
            var dx = new double[n][];
            for (int i = 0; i < n; i++)
            {
                dx[i] = new double[D];
                for (int j = 0; j < n; j++) { if (j == i) continue; double cf = PairCoef(D2(x[i], x[j]), t[i, j]); for (int k = 0; k < D; k++) dx[i][k] += 0.05 * cf * (x[j][k] - x[i][k]); }
            }
            for (int i = 0; i < n; i++) { for (int k = 0; k < D; k++) x[i][k] += dx[i][k]; double nn = Math.Sqrt(Dot(x[i], x[i])); if (nn > 2) for (int k = 0; k < D; k++) x[i][k] *= 2 / nn; }
        }
    }

    // ---------- runs (v0.7 section 5, on v0.6 section 5; arms as v0.4) ----------
    // arm numbers (v0.4 section 1.5): CTRL-FB+ = 0, SUM-FB+ = 1, SUM-FB- = 2, MAX-FB+ = 3
    public static readonly string[] ArmName = { "CTRL", "SUM", "SUMminus", "MAX" };
    public const double Link = 0.6;   // v0.6 section 4
    public static World RunOne(int seed, int arm, int steps, int law, bool fb, bool v03Streams)
    {
        var w = new World(seed, arm, v03Streams) { FB = fb, Law = law, PhaseSign = true, Habituation = true, Inhibition = true };
        for (int t = 0; t < steps; t++) w.Step();
        return w;
    }
    public static World RunArm(int seed, int arm, int steps)
    {
        int law = arm == 0 ? CTRL : arm == 3 ? MAX : SUM; bool fb = arm != 2;
        return RunOne(seed, arm, steps, law, fb, false);
    }
    // columns 0-30 are v0.6's, in v0.6's order; 31-55 are v0.7's (section 5, G6, G7)
    public const string SummaryHeader = "arm,seed,pairs_bound,top_nodes,meanE,cand_created,cand_deleted,nodes_made,live_concepts,live_nodes,dAB,gAB,gAB_dihedral,dAC,clusters06,pattern_concepts,pairsS_pos,objS_neg,obj_pairs,meanS_pair,meanS_obj,nmin_AB,ndih_AB,align_AB,max_depth,pair_dist,pair_L,A_nbr,A_opp,B_nbr,B_opp"
        + ",pairs_near06,mixed_nodes,fam_found,fam_blocked,fam_tested,fam_made,pfam_found,pfam_blocked,pfam_tested,pfam_made,pair_edge_frac,C_mean,C_min,C_max,dA_uniform,dB_uniform,A_norm_min,A_norm_max,B_norm_min,B_norm_max,dAB_d2,dAC_d2,align_AB_d2,start_dist_mean,rule_violations"
        // columns 56-67 are v0.8's (section 5, Amendment 1)
        + ",cross_bound,crossS_pos,crossSL_pos,fam_refused,refused_d_max,del_regular,del_ring,del_C,first_bound_mean,pair_absZ,pair_SL,near_bound";
    static string F(double v) { return double.IsNaN(v) ? "NaN" : v.ToString("F6", IC); }
    public static string Summarize(World w, string arm, int seed, string dir)
    {
        int[] g; var WA = w.MetaphorW(16); var WB = w.MetaphorW(20); var WC = w.MetaphorW(24);
        double dab = double.NaN, dac = double.NaN; bool di = false; string gs = "-"; int nmin = 0, ndih = 0; bool al = false;
        if (WA != null && WB != null) { dab = MetaD(WA, WB, out g); di = Dihedral(g); gs = string.Join("", g); al = AlignOK(WA, WB, out nmin, out ndih); }
        if (WA != null && WC != null) { int[] g2; dac = MetaD(WA, WC, out g2); }
        int live = 0, cands = 0, nodes = 0; for (int i = 0; i < w.N; i++) if (w.Alive[i]) { live++; if (w.Cand[i]) cands++; if (w.Ch[i] == NODE) nodes++; }
        int ex; int cl = w.PatternClusters(out ex, Link);
        int pp, on, op; double mp, mo; w.SignStats(out pp, out on, out op, out mp, out mo);
        double pd, pl, an, ao, bn, bo; w.PairGeometry(out pd, out pl); w.RingGeometry(16, out an, out ao); w.RingGeometry(20, out bn, out bo);
        string row = string.Join(",", new[] {
            arm, seed.ToString(), w.PairsBound().ToString(), w.TopNodes().ToString(), F(w.SumE / w.T), w.CandCreated.ToString(), w.CandDeleted.ToString(), w.NodesMade.ToString(),
            live.ToString(), nodes.ToString(), F(dab), gs, di ? "1" : "0", F(dac), cl.ToString(), ex.ToString(), pp.ToString(), on.ToString(), op.ToString(),
            mp.ToString("F4", IC), mo.ToString("F4", IC), nmin.ToString(), ndih.ToString(), al ? "1" : "0", w.MaxDepth().ToString(), F(pd), F(pl), F(an), F(ao), F(bn), F(bo) });
        // v0.7 section 5: descriptive columns, and G6, G7
        double cm, cmin, cmax, anl, anh, bnl, bnh; w.CGeometry(out cm, out cmin, out cmax); w.RingNorms(16, out anl, out anh); w.RingNorms(20, out bnl, out bnh);
        var WA2 = w.MetaphorWd(16); var WB2 = w.MetaphorWd(20); var WC2 = w.MetaphorWd(24);
        double dab2 = double.NaN, dac2 = double.NaN; bool al2 = false;
        if (WA2 != null && WB2 != null) { int[] g3; dab2 = MetaD(WA2, WB2, out g3); int n3, h3; al2 = AlignOK(WA2, WB2, out n3, out h3); }
        if (WA2 != null && WC2 != null) { int[] g4; dac2 = MetaD(WA2, WC2, out g4); }
        row += "," + string.Join(",", new[] {
            w.PairsNear(0.6).ToString(), w.MixedNodes().ToString(), w.FamFound.ToString(), w.FamBlocked.ToString(), w.FamTested.ToString(), w.FamMade.ToString(),
            w.PFamFound.ToString(), w.PFamBlocked.ToString(), w.PFamTested.ToString(), w.PFamMade.ToString(), F(w.PairEdgeFrac()), F(cm), F(cmin), F(cmax),
            F(DUniform(WA)), F(DUniform(WB)), F(anl), F(anh), F(bnl), F(bnh), F(dab2), F(dac2), al2 ? "1" : "0", F(w.StartDistMean()), w.RuleViolations.ToString() });
        int xb, xs, xl; w.CrossStats(out xs, out xl, out xb); double zm, slm, btm; int nbd; w.PairZS(out zm, out slm, out btm, out nbd);
        row += "," + string.Join(",", new[] {
            xb.ToString(), xs.ToString(), xl.ToString(), w.FamRefused.ToString(), F(w.RefusedDMax), w.DelRegular.ToString(), w.DelRing.ToString(), w.DelC.ToString(),
            F(btm), F(zm), F(slm), nbd.ToString() });
        if (dir != null)
        {
            File.WriteAllText(Path.Combine(dir, "arm" + arm + "_seed" + seed + "_series.csv"), w.Series.ToString());
            File.WriteAllText(Path.Combine(dir, "arm" + arm + "_seed" + seed + "_summary.csv"), SummaryHeader + "\n" + row + "\n");
            File.WriteAllText(Path.Combine(dir, "arm" + arm + "_seed" + seed + "_pairs.csv"), w.PairTable());
        }
        return row;
    }
    // v0.8 Amendment 1, item 10.2: the sensitivity sweep after the scored arms (not scoring, not gating). SUM-FB+, seeds 0-9, one constant
    // at a time around the scored point (alpha_L 0.0001, threshold 0.5, lambda 0.02); per setting and seed: pairs bound, cross pairs bound,
    // mixed nodes, pattern concepts alive, nodes made
    public static string Sweep(int steps, int threads)
    {
        var settings = new List<double[]> {
            new[] { 0.001, 0.5, 0.02 }, new[] { 0.0003, 0.5, 0.02 }, new[] { 0.00003, 0.5, 0.02 },
            new[] { 0.0001, 0.0, 0.02 }, new[] { 0.0001, 0.25, 0.02 }, new[] { 0.0001, 1.0, 0.02 },
            new[] { 0.0001, 0.5, 0.01 }, new[] { 0.0001, 0.5, 0.05 } };
        var rows = new string[settings.Count * 10];
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, rows.Length, opt, k =>
        {
            var st = settings[k / 10]; int seed = k % 10;
            var w = new World(seed, 1, false) { FB = true, Law = SUM, PhaseSign = true, Habituation = true, Inhibition = true, AlphaL = st[0], AssocT = st[1], Lambda = st[2] };
            for (int t = 0; t < steps; t++) w.Step();
            int ex; w.PatternClusters(out ex, Link); int xs, xl, xb; w.CrossStats(out xs, out xl, out xb);
            rows[k] = string.Format(IC, "{0},{1},{2},{3},{4},{5},{6},{7},{8}", st[0], st[1], st[2], seed, w.PairsBound(), xb, w.MixedNodes(), ex, w.NodesMade);
        });
        var sb = new StringBuilder(); sb.AppendLine("alpha_L,threshold,lambda,seed,pairs_bound,cross_bound,mixed_nodes,pattern_concepts,nodes_made");
        foreach (var r in rows) sb.AppendLine(r);
        sb.AppendLine("Summary per setting (SUM-FB+, 10 seeds): seeds with >= 6 of 8 pairs bound | mean pairs bound | mean cross pairs bound | seeds with no mixed node | seeds with all 28 concepts");
        for (int q = 0; q < settings.Count; q++)
        {
            int g2 = 0, g7 = 0, g8 = 0; double pb = 0, cb = 0;
            for (int s = 0; s < 10; s++) { var f = rows[q * 10 + s].Split(','); double b = double.Parse(f[4], IC); if (b >= 6) g2++; pb += b / 10; cb += double.Parse(f[5], IC) / 10; if (f[6] == "0") g7++; if (f[7] == "28") g8++; }
            sb.AppendLine(string.Format(IC, "  alpha_L {0}, threshold {1}, lambda {2}: {3}/10 | {4:F1} | {5:F1} | {6}/10 | {7}/10", settings[q][0], settings[q][1], settings[q][2], g2, pb, cb, g7, g8));
        }
        return sb.ToString();
    }
    public static string RunArms(int steps, string dir, int threads)
    {
        var rows = new string[40];
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, 40, opt, k =>
        {
            int arm = k / 10, seed = k % 10;
            rows[k] = Summarize(RunArm(seed, arm, steps), ArmName[arm], seed, dir);
        });
        return SummaryHeader + Environment.NewLine + string.Join(Environment.NewLine, rows) + Environment.NewLine;
    }

    // ---------- checks (v0.7 section 4; T1a-T8 as v0.6, T6 adds the start at 1.8, T9a-b new) ----------
    static int Clusters(List<double[]> pts, double link)
    {
        int n = pts.Count; var par = new int[n]; for (int i = 0; i < n; i++) par[i] = i;
        Func<int, int> find = null; find = v => par[v] == v ? v : (par[v] = find(par[v]));
        for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) if (Dist(pts[i], pts[j]) < link) par[find(i)] = find(j);
        var s = new HashSet<int>(); for (int i = 0; i < n; i++) s.Add(find(i)); return s.Count;
    }
    public static readonly int[] V03T1On = { 1, 1, 1, 1, 1, 1, 1, 1, 2, 1 };   // v0.3 run log, 2026-11-26 03:10 UTC, seeds 100-109
    static double FreezeRatio(World w, out double before, out double after)
    {
        before = 0; for (int k = w.ETrace.Count - 50; k < w.ETrace.Count; k++) before += w.ETrace[k] / 50;
        w.FixedScene = true; w.FreezeFocus = true;
        int start = w.ETrace.Count;
        for (int t = 0; t < 200; t++) w.Step();
        after = 0; for (int k = start + 150; k < start + 200; k++) after += w.ETrace[k] / 50;
        return after / before;
    }
    static double[] RandUnit(Random r) { var v = new double[D]; double n = 0; for (int k = 0; k < D; k++) { v[k] = Gauss(r); n += v[k] * v[k]; } n = Math.Sqrt(n); for (int k = 0; k < D; k++) v[k] /= n; return v; }
    public static string Checks(int steps, int threads)
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        sb.AppendLine("World OS stage 2a checks, design v0.8 section 4 (T1a, T1b, T2, T3, T4a-d, T5, T6, T7, T8, T9a, T9b, T10; T2- descriptive).");
        sb.AppendLine(string.Format(IC, "  constants: sigma = {0}, r0 = {1:F4}, beta = {2}, d*(0.98) = {3:F4}", Sigma, R0, Beta, DStar(0.98)));
        // T4a-c unchanged from v0.3; T4d the new tie rule
        {
            var rnd = new Random(4242); var Wm = new double[4, 4];
            for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) Wm[i, j] = i == j ? 0 : rnd.NextDouble();
            int[] perm = { 2, 0, 3, 1 }; var Wp = new double[4, 4];
            for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) Wp[perm[i], perm[j]] = Wm[i, j];
            int[] g; double d0 = MetaD(Wm, Wp, out g);
            bool same = g != null && g[0] == perm[0] && g[1] == perm[1] && g[2] == perm[2] && g[3] == perm[3];
            Rep(string.Format(IC, "T4a relabelled copy: min d = {0:E2} at map {1} (known map {2})", d0, string.Join("", g), string.Join("", perm)), d0 < 1e-12 && same);
            var Wr = new double[4, 4]; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) Wr[i, j] = i == j ? 0 : rnd.NextDouble();
            double minAll = double.MaxValue; foreach (var gg in AllMaps()) { double s = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) s += Math.Max(0, Wm[i, j] - Wr[gg[i], gg[j]]); minAll = Math.Min(minAll, s / 16); }
            Rep(string.Format(IC, "T4b unrelated random matrix: min d over all 24 maps = {0:F4} (> 0)", minAll), minAll > 0);
            var ring = new double[4, 4]; for (int i = 0; i < 4; i++) { ring[i, (i + 1) % 4] = 0.4; ring[i, (i + 3) % 4] = 0.4; ring[i, (i + 2) % 4] = 0.2; }
            int zeros = 0, dih = 0; foreach (var gg in AllMaps()) { double s = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) s += Math.Max(0, ring[i, j] - ring[gg[i], gg[j]]); if (s < 1e-12) { zeros++; if (Dihedral(gg)) dih++; } }
            Rep(string.Format("T4c symmetric ring against itself: {0} maps give d = 0, of which {1} dihedral (expect 8 and 8)", zeros, dih), zeros == 8 && dih == 8);
            int n1, h1, n2, h2; bool okRing = AlignOK(ring, ring, out n1, out h1);
            var uni = new double[4, 4]; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) uni[i, j] = i == j ? 0 : 1.0 / 3;
            bool okUni = AlignOK(uni, uni, out n2, out h2);
            Rep(string.Format("T4d tie rule: ring vs ring {0} minimizers ({1} dihedral) -> {2}; uniform vs uniform {3} minimizers ({4} dihedral) -> {5} (expect success 8/8, failure 24/8)",
                n1, h1, okRing ? "success" : "failure", n2, h2, okUni ? "success" : "failure"), okRing && n1 == 8 && h1 == 8 && !okUni && n2 == 24);
        }
        // T6 two-body equilibrium (known mathematics)
        {
            var info = new StringBuilder(); bool ok = true;
            foreach (double t in new[] { 0.98, 0.94, 0.80, 0.50 })
            {
                double ds = DStar(t);
                foreach (double f0 in new[] { 0.5, 1.5 })
                {
                    var e = new double[D]; e[0] = 1; var x = new double[2][]; x[0] = new double[D]; x[1] = new double[D];
                    x[0][0] = -f0 * ds / 2; x[1][0] = f0 * ds / 2;
                    var tt = new double[2, 2]; tt[0, 1] = t; tt[1, 0] = t;
                    MoveIsolated(x, tt, 20000);
                    double d = Dist(x[0], x[1]); bool good = Math.Abs(d - ds) <= 0.01 * ds; if (!good) ok = false;
                    info.Append(string.Format(IC, " t={0:F2} start {1:F2}d*: {2:F4} (d* {3:F4})", t, f0, d, ds));
                }
            }
            {
                var x = new double[2][]; x[0] = new double[D]; x[1] = new double[D]; x[0][0] = -0.15; x[1][0] = 0.15;
                var tt = new double[2, 2]; tt[0, 1] = -0.5; tt[1, 0] = -0.5; double prev = 0.3; bool grows = true;
                for (int s = 0; s < 200; s++) { MoveIsolated(x, tt, 100); double d = Dist(x[0], x[1]); if (d < prev - 1e-12) grows = false; prev = d; }
                if (!grows) ok = false; info.Append(string.Format(IC, " t=-0.50 from 0.30: {0:F4}, only grows: {1}", prev, grows));
            }
            {
                // v0.7: the reach, started 1.8 apart with t = 0.98 (computed in advance: within 1 % after 52 steps)
                double ds = DStar(0.98); var x = new double[2][]; x[0] = new double[D]; x[1] = new double[D]; x[0][0] = -0.9; x[1][0] = 0.9;
                var tt = new double[2, 2]; tt[0, 1] = 0.98; tt[1, 0] = 0.98; int first = -1;
                for (int s = 1; s <= 20000; s++) { MoveIsolated(x, tt, 1); if (first < 0 && Math.Abs(Dist(x[0], x[1]) - ds) <= 0.01 * ds) first = s; }
                double d = Dist(x[0], x[1]); bool good = Math.Abs(d - ds) <= 0.01 * ds; if (!good) ok = false;
                info.Append(string.Format(IC, " t=0.98 from 1.80: {0:F4} (d* {1:F4}), first within 1 % at step {2}", d, ds, first));
            }
            sb.AppendLine("  T6 detail:" + info);
            Rep("T6 two-body equilibrium within 1 % of d*(t) from both sides and from 1.8 apart, and t < 0 only grows", ok);
        }
        // T9a the family rule on known answers (v0.8 sections 2, 3; S_L given by hand, |Z| and L set by hand)
        {
            var info = new StringBuilder(); bool ok = true;
            Func<int, World> Make = law => new World(0, 1, false) { Law = law };
            Func<Dictionary<long, double>, Func<int, int, double>> Sfrom = d => (i, j) => { double v; return d.TryGetValue(((long)Math.Min(i, j) << 20) | (long)Math.Max(i, j), out v) ? v : 0.0; };
            Func<int, int, long> K = (i, j) => ((long)Math.Min(i, j) << 20) | (long)Math.Max(i, j);
            Func<List<List<int>>, string> Show = r => { var p = new List<string>(); foreach (var f in r) p.Add("{" + string.Join(",", f) + "}"); return r.Count == 0 ? "none" : string.Join(" ", p); };
            // (a) a locked pair (|Z| 0.95) that avoids each other (S_L -0.5): no candidate
            { var w = Make(SUM); int a = w.TestConcept(), b = w.TestConcept(); w.TestSetZ(a, b, 0.95); var S = new Dictionary<long, double>(); S[K(a, b)] = -0.5; w.SOverride = Sfrom(S);
              var r = w.TestFamilies(); bool g = r.Count == 0; if (!g) ok = false; info.Append(" (a) |Z| 0.95, S_L -0.5: " + Show(r) + (g ? " ok" : " WRONG")); }
            // (b) a locked associated pair (S_L 1), and an unlocked third sibling (|Z| 0.3) with S_L 0.8 to one member: held back by closure
            { var w = Make(SUM); int a = w.TestConcept(), b = w.TestConcept(), c = w.TestConcept(); w.TestSetZ(a, b, 0.95); w.TestSetZ(b, c, 0.3); var S = new Dictionary<long, double>(); S[K(a, b)] = 1.0; S[K(b, c)] = 0.8; S[K(a, c)] = -0.5; w.SOverride = Sfrom(S);
              var r = w.TestFamilies(); bool g = r.Count == 0 && w.FamBlocked == 1; if (!g) ok = false; info.Append(" (b) third sibling S_L 0.8: " + Show(r) + ", blocked " + w.FamBlocked + (g ? " ok" : " WRONG")); }
            // (c) the same, with that third sibling at S_L 0.3, positive but below 0.5: tested
            { var w = Make(SUM); int a = w.TestConcept(), b = w.TestConcept(), c = w.TestConcept(); w.TestSetZ(a, b, 0.95); w.TestSetZ(b, c, 0.3); var S = new Dictionary<long, double>(); S[K(a, b)] = 1.0; S[K(b, c)] = 0.3; S[K(a, c)] = -0.5; w.SOverride = Sfrom(S);
              var r = w.TestFamilies(); bool g = r.Count == 1 && r[0].Count == 2 && r[0].Contains(a) && r[0].Contains(b); if (!g) ok = false; info.Append(" (c) third sibling S_L 0.3: " + Show(r) + (g ? " ok" : " WRONG")); }
            // (d) a ring: all pairs locked; neighbours S_L 1, opposites S_L 0.3: one family of four (components, not cliques)
            { var w = Make(SUM); var id = new int[4]; for (int q = 0; q < 4; q++) id[q] = w.TestConcept(); var S = new Dictionary<long, double>();
              for (int p = 0; p < 4; p++) for (int q = p + 1; q < 4; q++) { w.TestSetZ(id[p], id[q], 0.95); S[K(id[p], id[q])] = (q - p == 2) ? 0.3 : 1.0; }
              w.SOverride = Sfrom(S); var r = w.TestFamilies(); bool g = r.Count == 1 && r[0].Count == 4; if (!g) ok = false; info.Append(" (d) ring: " + Show(r) + (g ? " ok" : " WRONG")); }
            // (e) CTRL keeps v0.3's rule: L 60 with S_L -0.5 and no Z is a candidate
            { var w = Make(CTRL); int a = w.TestConcept(), b = w.TestConcept(); w.TestSetL(a, b, 60); var S = new Dictionary<long, double>(); S[K(a, b)] = -0.5; w.SOverride = Sfrom(S);
              var r = w.TestFamilies(); bool g = r.Count == 1; if (!g) ok = false; info.Append(" (e) CTRL, L 60, S_L -0.5: " + Show(r) + (g ? " ok" : " WRONG")); }
            // (f) SUM no longer reads L: L 60 with |Z| 0.5 (unlocked) and S_L 1 is no candidate
            { var w = Make(SUM); int a = w.TestConcept(), b = w.TestConcept(); w.TestSetL(a, b, 60); w.TestSetZ(a, b, 0.5); var S = new Dictionary<long, double>(); S[K(a, b)] = 1.0; w.SOverride = Sfrom(S);
              var r = w.TestFamilies(); bool g = r.Count == 0; if (!g) ok = false; info.Append(" (f) SUM, L 60, |Z| 0.5, S_L 1: " + Show(r) + (g ? " ok" : " WRONG")); }
            sb.AppendLine("  T9a detail:" + info);
            Rep("T9a the family rule on known answers: (a) no candidate, (b) held back, (c) tested, (d) one ring family, (e) CTRL unchanged, (f) SUM reads |Z|, not L", ok);
        }
        // T10 the lock on known answers (v0.8 section 3): two oscillators under the law's phase update with fixed couplings, 2000 steps
        {
            var info = new StringBuilder(); bool ok = true;
            Func<double, double, double[]> Osc = (c, dw) =>
            {
                // the SUM law's phase step for two active siblings with positive contribution c to each other and a = 1:
                // theta_i += om_i + 0.3 c sin(theta_j - theta_i) / max(1, c); returns { |Z|, L } after 2000 steps
                double om = 2 * Math.PI / 20, t1 = 0.3, t2 = 2.5, l = 0, zr = 0, zi = 0;
                for (int s = 0; s < 2000; s++)
                {
                    double n1 = t1 + om + dw / 2 + 0.3 * c * Math.Sin(t2 - t1) / Math.Max(1.0, c), n2 = t2 + om - dw / 2 + 0.3 * c * Math.Sin(t1 - t2) / Math.Max(1.0, c);
                    t1 = n1; t2 = n2; World.LockStep(ref l, ref zr, ref zi, t1 - t2, 0.02);
                }
                return new[] { Math.Sqrt(zr * zr + zi * zi), l };
            };
            // (a) coupled, total coupling K = 2 * 0.3 c = 0.3 (c = 0.5), mismatch dw = 0.18: dw/K = 0.6, a steady offset of 36.9 degrees
            var ra = Osc(0.5, 0.18); bool ga = ra[0] >= 0.9 && ra[1] < 50; if (!ga) ok = false;
            info.Append(string.Format(IC, " (a) dw/K 0.6: |Z| {0:F3} (needs >= 0.9), v0.3's L {1:F2} (expected < 50){2}", ra[0], ra[1], ga ? " ok" : " WRONG"));
            // (b) uncoupled, dw = 0.044: drifting
            var rb = Osc(0.0, 0.044); bool gb = rb[0] < 0.9; if (!gb) ok = false;
            info.Append(string.Format(IC, " (b) uncoupled, dw 0.044: |Z| {0:F3} (needs < 0.9; expected about 0.41){1}", rb[0], gb ? " ok" : " WRONG"));
            sb.AppendLine("  T10 detail:" + info);
            Rep("T10 the lock on known answers: a steady offset counts as locked, a drift does not", ok);
        }
        // T7 a ring holds its shape (no world)
        {
            var tt = new double[4, 4];
            for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) { if (i == j) continue; int dd = (j - i + 4) % 4; tt[i, j] = dd == 2 ? -0.46 : 0.94; }
            var dihMaps = new List<int[]>(); foreach (var m in AllMaps()) if (Dihedral(m)) dihMaps.Add(m);
            int good = 0; var info = new StringBuilder();
            for (int trial = 0; trial < 10; trial++)
            {
                var W = new double[2][,]; double nb = 0, oppd = 0;
                for (int side = 0; side < 2; side++)
                {
                    var r = new Random(9000 + 2 * trial + side); var c = RandUnit(r); var x = new double[4][];
                    for (int i = 0; i < 4; i++) { var u = RandUnit(r); double rad = 0.3 * r.NextDouble(); x[i] = new double[D]; for (int k = 0; k < D; k++) x[i][k] = c[k] + rad * u[k]; }
                    MoveIsolated(x, tt, 20000);
                    W[side] = SoftW(x);
                    if (side == 0) { for (int q = 0; q < 4; q++) nb += Dist(x[q], x[(q + 1) % 4]) / 4; oppd = (Dist(x[0], x[2]) + Dist(x[1], x[3])) / 2; }
                }
                var h = dihMaps[new Random(7000 + trial).Next(dihMaps.Count)];
                var W2 = new double[4, 4]; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) W2[h[i], h[j]] = W[1][i, j];
                int nm, nd; bool ok = AlignOK(W[0], W2, out nm, out nd); if (ok) good++;
                info.Append(string.Format(IC, " {0}:{1}({2}/{3}, nbr {4:F2} opp {5:F2})", trial, ok ? "ok" : "no", nd, nm, nb, oppd));
            }
            sb.AppendLine("  T7 detail (alignment, dihedral/minimizers, ring distances):" + info);
            Rep(string.Format("T7 an isolated ring holds its shape: alignment succeeds in {0}/10 (needs >= 9)", good), good >= 9);
        }
        // T3 determinism, SUM-FB+ law
        {
            var w1 = RunArm(3, 1, 5000); var w2 = RunArm(3, 1, 5000);
            Rep(string.Format("T3 determinism, SUM-FB+, seed 3, 5000 steps, twice: {0} / {1}", w1.Fingerprint(), w2.Fingerprint()), w1.Fingerprint() == w2.Fingerprint());
        }
        // T2 retina test, SUM-FB+ law; T2- and the other arms descriptive
        {
            double b, a; var wT2 = RunArm(0, 1, 5000); double rt = FreezeRatio(wT2, out b, out a);
            Rep(string.Format(IC, "T2 SUM-FB+, frozen focus, fixed scene: mean E over steps 150-200 = {0:E3}, before freezing {1:E3} (needs < 10 %: {2:F2} %)", a, b, 100 * rt), rt < 0.1);
            {
                // v0.8 Amendment 1, item 1: mean activation of the live concepts over the same two windows (descriptive)
                int n = wT2.ATrace.Count; double ab = 0, aa = 0; for (int k = n - 250; k < n - 200; k++) ab += wT2.ATrace[k] / 50; for (int k = n - 50; k < n; k++) aa += wT2.ATrace[k] / 50;
                sb.AppendLine(string.Format(IC, "  T2 mean activation (descriptive): {0:F4} before freezing, {1:F4} over steps 150-200 after", ab, aa));
            }
            var info = new StringBuilder();
            foreach (int arm in new[] { 0, 2, 3 }) { double b2, a2; double r2 = FreezeRatio(RunArm(0, arm, 5000), out b2, out a2); info.Append(string.Format(IC, " {0}: {1:F2} % ({2:E2} -> {3:E2})", ArmName[arm], 100 * r2, b2, a2)); }
            sb.AppendLine("  T2- and the other arms (descriptive, not gating):" + info);
        }
        // T1a (CTRL, v0.3 streams, arm 3, linkage 0.3), T1b, T5, T8 (SUM-FB+, arm 1, v0.4 streams); seeds 100-109
        {
            var ctrl = new World[10]; var sum = new World[10];
            var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
            System.Threading.Tasks.Parallel.For(0, 20, opt, k =>
            {
                int s = 100 + k % 10;
                if (k < 10) ctrl[k] = RunOne(s, 3, steps, CTRL, true, true); else sum[k - 10] = RunOne(s, 1, steps, SUM, true, false);
            });
            int same = 0, kept = 0, t5 = 0, t8 = 0, t9 = 0; var i1 = new StringBuilder(); var i2 = new StringBuilder(); var i5 = new StringBuilder(); var i8 = new StringBuilder(); var i9 = new StringBuilder();
            for (int s = 0; s < 10; s++)
            {
                int ex; int cl = ctrl[s].PatternClusters(out ex, 0.3);
                if (cl == V03T1On[s]) same++; i1.Append(string.Format(" {0}:{1}(v0.3 {2})", 100 + s, cl, V03T1On[s]));
                int ex2; int cl2 = sum[s].PatternClusters(out ex2, Link);
                if (ex2 >= 20 && cl2 >= 4) kept++; i2.Append(string.Format(" {0}:{1} clusters/{2} concepts", 100 + s, cl2, ex2));
                int pp, on, op; double mp, mo; sum[s].SignStats(out pp, out on, out op, out mp, out mo);
                if (pp >= 7 && on >= 0.9 * 28) t5++;
                i5.Append(string.Format(IC, " {0}:pairs+{1}/8 obj-{2}/{3}", 100 + s, pp, on, op));
                int ch = sum[s].SingleNodeChains(); if (ch == 0) t8++;
                i8.Append(string.Format(" {0}:chains {1}, nodes {2}, depth {3}", 100 + s, ch, sum[s].NodesMade, sum[s].MaxDepth()));
                var ws = sum[s]; if (ws.RuleViolations == 0) t9++;
                i9.Append(string.Format(" {0}:violations {1}, families found/held back/tested/made {2}/{3}/{4}/{5}, mixed nodes {6}", 100 + s, ws.RuleViolations, ws.FamFound, ws.FamBlocked, ws.FamTested, ws.FamMade, ws.MixedNodes()));
            }
            sb.AppendLine("  T1a detail (CTRL clusters at 0.3):" + i1);
            sb.AppendLine("  T1b detail (SUM-FB+, clusters at 0.6):" + i2);
            sb.AppendLine("  T5 detail (SUM-FB+):" + i5);
            sb.AppendLine("  T8 detail (SUM-FB+):" + i8);
            Rep(string.Format("T1a CTRL reproduces v0.3's T1 cluster counts seed by seed in {0}/10 (needs 10)", same), same == 10);
            Rep(string.Format("T1b SUM-FB+: >= 4 clusters at 0.6 with >= 20 of 28 pattern concepts in {0}/10 (needs >= 9)", kept), kept >= 9);
            Rep(string.Format("T5 S(o_k,s_k) > 0 for >= 7 of 8 pairs and S < 0 for >= 90 % of the 28 object pairs in {0}/10 (needs >= 9)", t5), t5 >= 9);
            Rep(string.Format("T8 no node whose single member is a node in {0}/10 (needs 10)", t8), t8 == 10);
            sb.AppendLine("  T9b detail (SUM-FB+):" + i9);
            Rep(string.Format("T9b every node made in the T1b runs was connected by edges (|Z| >= 0.9, S_L > 0.5), closed at S_L > 0.5 and kept the continuation (d <= 0.05) at its making, in {0}/10 (needs 10)", t9), t9 == 10);
        }
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }

    // ---------- scoring G1-G7 and Q10 (v0.7 section 6); written before any v0.7 run ----------
    static List<string[]> ReadCsv(string path) { var rows = new List<string[]>(); var ls = File.ReadAllLines(path); for (int i = 1; i < ls.Length; i++) if (ls[i].Trim().Length > 0) rows.Add(ls[i].Split(',')); return rows; }
    static double Dd(string s) { double v; return double.TryParse(s, NumberStyles.Float, IC, out v) ? v : double.NaN; }
    // columns: 2 pairs_bound, 4 meanE, 5 created, 6 deleted, 7 nodes_made, 10 dAB, 13 dAC, 14 clusters06, 15 pattern concepts,
    //          21 nmin_AB, 22 ndih_AB, 23 align_AB, 24 max_depth, 25 pair_dist, 26 pair_L, 27 A_nbr, 28 A_opp, 29 B_nbr, 30 B_opp
    public static string Score(string dir)
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        var R = new string[4][][];
        for (int a = 0; a < 4; a++) { R[a] = new string[10][]; for (int s = 0; s < 10; s++) R[a][s] = ReadCsv(Path.Combine(dir, "arm" + ArmName[a] + "_seed" + s + "_summary.csv"))[0]; }
        Func<string[], bool> okEx = r => Dd(r[15]) >= 20;   // a seed with fewer than 20 of 28 pattern concepts counts as a failure for cluster claims
        sb.AppendLine("World OS stage 2a, design v0.8: scoring against section 6 (predictions by Milo's Claude, 2026-11-27 03:40 UTC), with Amendment 1's reading rules.");
        sb.AppendLine("Per seed, per arm: pairs_bound, meanE, created/deleted, nodes made, depth, clusters/pattern concepts, dAB, dAC, align(dihedral/minimizers), pair dist/L, A nbr/opp, B nbr/opp");
        for (int a = 0; a < 4; a++)
            for (int s = 0; s < 10; s++)
            {
                var r = R[a][s];
                sb.AppendLine(string.Format("  {0,-8} {1} | {2},{3},{4}/{5},{6},{7},{8}/{9},{10},{11},{12}({13}/{14}),{15}/{16},{17}/{18},{19}/{20}",
                    ArmName[a], s, r[2], r[4], r[5], r[6], r[7], r[24], r[14], r[15], r[10], r[13], r[23], r[22], r[21], r[25], r[26], r[27], r[28], r[29], r[30]));
            }
        {
            int ks = 0, km = 0, kc = 0;
            for (int s = 0; s < 10; s++) { if (okEx(R[1][s]) && Dd(R[1][s][14]) >= 4) ks++; if (okEx(R[3][s]) && Dd(R[3][s][14]) >= 4) km++; if (okEx(R[0][s]) && Dd(R[0][s][14]) <= 2) kc++; }
            Rep(string.Format("G1 no collapse: SUM >= 4 clusters in {0}/10, MAX in {1}/10 (each needs >= 8); CTRL <= 2 in {2}/10 (needs >= 8)", ks, km, kc), ks >= 8 && km >= 8 && kc >= 8);
        }
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(R[1][s][2]) >= 6) k++; Rep(string.Format("G2 SUM-FB+: >= 6 of 8 pairs bound in {0}/10 (needs >= 7)", k), k >= 7); }
        { int k = 0; for (int s = 0; s < 10; s++) if (okEx(R[1][s]) && okEx(R[3][s]) && Dd(R[3][s][14]) > Dd(R[1][s][14])) k++; Rep(string.Format("G3 MAX ends with more clusters than SUM in {0}/10 paired seeds (needs >= 6)", k), k >= 6); }
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(R[1][s][4]) < Dd(R[2][s][4])) k++; Rep(string.Format("G4 mean E lower in SUM-FB+ than SUM-FB- in {0}/10 paired seeds (needs >= 8)", k), k >= 8); }
        { int k = 0; for (int s = 0; s < 10; s++) { var r = R[1][s]; if (Dd(r[27]) < Dd(r[28]) && Dd(r[29]) < Dd(r[30])) k++; } Rep(string.Format("G5 SUM-FB+: both rings have neighbours closer than opposites in {0}/10 (needs >= 7)", k), k >= 7); }
        { int k = 0; for (int s = 0; s < 10; s++) if (R[1][s][23] == "1") k++; Rep(string.Format("Q10 alignment (new tie rule: every minimizer dihedral) in {0}/10 SUM-FB+ seeds (needs >= 6)", k), k >= 6); }
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(R[1][s][10]) < Dd(R[1][s][13])) k++; Rep(string.Format("Q10 control: min d(A->B) < min d(A->C) in {0}/10 SUM-FB+ seeds (needs >= 7)", k), k >= 7); }
        // v0.7 section 6: G6 and G7
        { int k = 0; var c = new StringBuilder(); for (int s = 0; s < 10; s++) { if (Dd(R[1][s][31]) >= 7) k++; c.Append(" " + R[1][s][31]); } Rep(string.Format("G6 SUM-FB+: >= 7 of 8 pairs end closer than 0.6 in {0}/10 (needs >= 8); per seed:{1}", k, c), k >= 8); }
        { int k = 0; var c = new StringBuilder(); for (int s = 0; s < 10; s++) { if (Dd(R[1][s][32]) == 0) k++; c.Append(" " + R[1][s][32]); } Rep(string.Format("G7 SUM-FB+: no node mixes groups in {0}/10 (needs >= 9); mixed nodes per seed:{1}", k, c), k >= 9); }
        // v0.8 section 6: G8
        { int k = 0; var c = new StringBuilder(); for (int s = 0; s < 10; s++) { if (Dd(R[1][s][15]) == 28) k++; c.Append(" " + R[1][s][15]); } Rep(string.Format("G8 SUM-FB+: all 28 pattern concepts alive at the end in {0}/10 (needs >= 8); per seed:{1}", k, c), k >= 8); }
        // v0.8 Amendment 1: reading rules (not scores)
        {
            sb.AppendLine("Amendment 1 reading rules (not scored), SUM-FB+ by seed: pairs bound | cross pairs bound (10.1: G2 is evidence only where <= 1) | pairs near (G6) | near pairs that are bound (10.3) | mixed nodes (G7) | pattern concepts (G8)");
            var xs = new List<double>(); var ys = new List<double>(); var ok101 = new List<string>(); var bad101 = new List<string>();
            for (int s = 0; s < 10; s++)
            {
                var r = R[1][s]; sb.AppendLine(string.Format("    {0}: {1} | {2} | {3} | {4} | {5} | {6}", s, r[2], r[56], r[31], r[67], r[32], r[15]));
                xs.Add(Dd(r[2])); ys.Add(Dd(r[31])); if (Dd(r[56]) <= 1) ok101.Add(s.ToString()); else bad101.Add(s.ToString());
            }
            double mx = 0, my = 0; for (int q = 0; q < 10; q++) { mx += xs[q] / 10; my += ys[q] / 10; }
            double sxy = 0, sxx = 0, syy = 0; for (int q = 0; q < 10; q++) { sxy += (xs[q] - mx) * (ys[q] - my); sxx += (xs[q] - mx) * (xs[q] - mx); syy += (ys[q] - my) * (ys[q] - my); }
            double rr = (sxx > 0 && syy > 0) ? sxy / Math.Sqrt(sxx * syy) : double.NaN;
            sb.AppendLine(string.Format(IC, "  10.1: seeds where G2 counts as evidence (<= 1 cross pair bound): {0}; seeds where it does not: {1}", ok101.Count == 0 ? "none" : string.Join(" ", ok101), bad101.Count == 0 ? "none" : string.Join(" ", bad101)));
            sb.AppendLine(string.Format(IC, "  10.3: Pearson r over the 10 seeds between pairs bound and pairs near: {0:F3}; G5 and Q10's alignment are one line of evidence (ring geometry)", rr));
            var del = new StringBuilder(); for (int s = 0; s < 10; s++) { var r = R[1][s]; del.Append(string.Format(" {0}:{1}/{2}/{3}", s, r[61], r[62], r[63])); }
            sb.AppendLine("  deletions by kind (regular/ring/C), SUM-FB+ by seed:" + del);
            var rf = new StringBuilder(); for (int s = 0; s < 10; s++) { var r = R[1][s]; rf.Append(string.Format(" {0}:{1} (max d {2})", s, r[59], r[60])); }
            sb.AppendLine("  families refused by the new test, SUM-FB+ by seed:" + rf);
            var cs = new StringBuilder(); for (int s = 0; s < 10; s++) { var r = R[1][s]; cs.Append(string.Format(" {0}:{1}/{2}", s, r[57], r[58])); }
            sb.AppendLine("  cross pairs with S > 0 / with S_L > 0.5 at the end (of 56), SUM-FB+ by seed:" + cs);
            var zb = new StringBuilder(); for (int s = 0; s < 10; s++) { var r = R[1][s]; zb.Append(string.Format(" {0}:|Z| {1}, S_L {2}, first bound at {3}", s, r[65], r[66], r[64])); }
            sb.AppendLine("  partner pairs at the end, SUM-FB+ by seed (means):" + zb);
        }
        {
            var f4 = new StringBuilder(); for (int s = 0; s < 10; s++) { double c = Dd(R[1][s][5]), d = Dd(R[1][s][6]); f4.Append(string.Format(IC, " {0}:{1:F2}", s, c > 0 ? d / c : double.NaN)); }
            sb.AppendLine("  F4 (descriptive, not scored): share of candidates deleted unconsolidated, SUM-FB+ by seed:" + f4);
        }
        // v0.7 section 5: descriptive, not scored
        sb.AppendLine("Descriptive (v0.7 section 5, not scored), per arm and seed: pairs <0.6, mixed nodes, families found/held back/tested/made, partner-pair families found/held back/tested/made, pair edge fraction from step 5000, start distance mean, rule violations");
        for (int a = 0; a < 4; a++)
            for (int s = 0; s < 10; s++)
            {
                var r = R[a][s];
                sb.AppendLine(string.Format("  {0,-8} {1} | {2}, {3}, {4}/{5}/{6}/{7}, {8}/{9}/{10}/{11}, {12}, {13}, {14}", ArmName[a], s, r[31], r[32], r[33], r[34], r[35], r[36], r[37], r[38], r[39], r[40], r[41], r[54], r[55]));
            }
        sb.AppendLine("  Geometry, SUM-FB+ by seed: C mean/min/max | d(A->uniform), d(B->uniform) | A norms min-max, B norms min-max");
        for (int s = 0; s < 10; s++) { var r = R[1][s]; sb.AppendLine(string.Format("    {0}: {1}/{2}/{3} | {4}, {5} | {6}-{7}, {8}-{9}", s, r[42], r[43], r[44], r[45], r[46], r[47], r[48], r[49], r[50])); }
        foreach (int a in new[] { 1, 2, 3 })
        {
            int al = 0, ct = 0; for (int s = 0; s < 10; s++) { if (R[a][s][53] == "1") al++; if (Dd(R[a][s][51]) < Dd(R[a][s][52])) ct++; }
            sb.AppendLine(string.Format("  Q10 under softmax(-2 d^2) (reported, not scored), {0}: alignment {1}/10, control {2}/10", ArmName[a], al, ct));
        }
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }
}
