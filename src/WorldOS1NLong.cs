// WorldOS1NLong.cs - World OS, stage 1N-L: open-ended NESS worlds with epochs, checkpoints and an automatic pause.
// Design (written before this code): world-os\NESS-longrun_design_v0.1_2026-11-28.md
// The world's rules are WorldOS1N.cs, unchanged (it only gained the keyword "partial", so this file can reach its state).
// Nothing here feeds back into a world: epochs end at round boundaries, checkpoints copy state, M is measured on a copy.
// Plain C# 5. Compile together with WorldOS1N.cs (PowerShell Add-Type -Path both, or csc with WorldMain.cs for the payload).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

public static partial class WorldOS1N
{
    public partial class World
    {
        // 1N-L: run whole rounds until Clock >= target. The same round as Run(), but it never stops mid-round.
        public void RunRounds(long target)
        {
            if (!Energy) throw new InvalidOperationException("long runs need the energy layer");
            RunLength = long.MaxValue;
            while (Clock < target && Pop > 0)
            {
                EnergyRound(); if (Pop == 0) break;
                int n = Orgs.Count;
                for (int i = 0; i < n; i++)
                {
                    var o = Orgs[i]; if (!o.Alive) continue;
                    RunSlice(o);
                    while (Clock >= NextSwitch) { LogSwitch(); Ctx ^= 1; Switches++; NextSwitch = DrawDwell(); }
                    while (Clock >= NextSample) { Sample(); NextSample += SampleEvery; }
                }
                Orgs.RemoveAll(x => !x.Alive);
                CheckLedger(); Round++;
            }
            if (Pop == 0) Extinct = true;
        }

        // ---- the full state, by reflection over every instance field, so that no field can be missed silently:
        // an unknown field type throws. Field names are written too, and checked when reading.
        static List<FieldInfo> StateFields(Type t)
        {
            var chain = new List<Type>(); for (var x = t; x != null && x != typeof(object); x = x.BaseType) chain.Insert(0, x);
            var fs = new List<FieldInfo>();
            foreach (var x in chain)
            {
                var own = new List<FieldInfo>(x.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
                own.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
                fs.AddRange(own);
            }
            return fs;
        }

        public byte[] SaveState()
        {
            foreach (var o in Orgs) if (!o.Alive) throw new InvalidOperationException("save only at a round boundary");
            if (Samples.Length > 0 || EnergySamples.Length > 0 || SwitchLog.Length > 0) throw new InvalidOperationException("flush the sample text before saving");
            var ms = new MemoryStream(); var bw = new BinaryWriter(ms);
            var index = new Dictionary<Org, int>(); for (int i = 0; i < Orgs.Count; i++) index[Orgs[i]] = i;
            foreach (var f in StateFields(typeof(World)))
            {
                bw.Write(f.Name); object v = f.GetValue(this); Type ft = f.FieldType;
                if (ft == typeof(Dictionary<string, int[]>)) continue;                 // the sandbox memo cache: recomputed identically
                if (ft == typeof(StringBuilder)) continue;                             // checked empty above
                if (ft == typeof(Random)) { WriteFields(bw, v, v.GetType(), 0); continue; }
                if (ft == typeof(List<Org>)) { var l = (List<Org>)v; bw.Write(l.Count); foreach (var o in l) WriteOrg(bw, o); continue; }
                if (ft == typeof(Queue<Org>))
                {
                    var alive = new List<int>(); foreach (var o in (Queue<Org>)v) if (o.Alive) alive.Add(index[o]);   // dead entries are skipped by Oldest() anyway
                    bw.Write(alive.Count); foreach (int k in alive) bw.Write(k); continue;
                }
                if (ft == typeof(SortedList<int, int>)) { var s = (SortedList<int, int>)v; bw.Write(s.Count); foreach (var kv in s) { bw.Write(kv.Key); bw.Write(kv.Value); } continue; }
                if (ft == typeof(List<byte[]>)) { var l = (List<byte[]>)v; bw.Write(l.Count); foreach (var b in l) { bw.Write(b.Length); bw.Write(b); } continue; }
                if (ft == typeof(List<long>)) { var l = (List<long>)v; bw.Write(l.Count); foreach (long x in l) bw.Write(x); continue; }
                WriteScalar(bw, ft, v, f.Name);
            }
            bw.Flush(); return ms.ToArray();
        }

        public static World LoadState(byte[] data)
        {
            var w = new World(0, 0, 0.0, 1L, true, 2, false);
            w.Samples.Clear(); w.EnergySamples.Clear(); w.SwitchLog.Clear();
            var br = new BinaryReader(new MemoryStream(data));
            List<Org> orgs = null;
            foreach (var f in StateFields(typeof(World)))
            {
                string name = br.ReadString(); if (name != f.Name) throw new InvalidDataException("field order: expected " + f.Name + ", found " + name);
                Type ft = f.FieldType;
                if (ft == typeof(Dictionary<string, int[]>)) continue;
                if (ft == typeof(StringBuilder)) continue;
                if (ft == typeof(Random)) { object r = f.GetValue(w); ReadFields(br, r, r.GetType(), 0); continue; }
                if (ft == typeof(List<Org>)) { int n = br.ReadInt32(); orgs = new List<Org>(n); for (int i = 0; i < n; i++) orgs.Add(ReadOrg(br)); f.SetValue(w, orgs); continue; }
                if (ft == typeof(Queue<Org>))
                {
                    if (orgs == null) throw new InvalidDataException("byBirth read before Orgs");
                    int n = br.ReadInt32(); var q = new Queue<Org>(); for (int i = 0; i < n; i++) q.Enqueue(orgs[br.ReadInt32()]); f.SetValue(w, q); continue;
                }
                if (ft == typeof(SortedList<int, int>)) { int n = br.ReadInt32(); var s = new SortedList<int, int>(); for (int i = 0; i < n; i++) { int k = br.ReadInt32(); s.Add(k, br.ReadInt32()); } f.SetValue(w, s); continue; }
                if (ft == typeof(List<byte[]>)) { int n = br.ReadInt32(); var l = new List<byte[]>(); for (int i = 0; i < n; i++) { int len = br.ReadInt32(); l.Add(br.ReadBytes(len)); } f.SetValue(w, l); continue; }
                if (ft == typeof(List<long>)) { int n = br.ReadInt32(); var l = new List<long>(n); for (int i = 0; i < n; i++) l.Add(br.ReadInt64()); f.SetValue(w, l); continue; }
                f.SetValue(w, ReadScalar(br, ft, f.Name));
            }
            if (br.BaseStream.Position != br.BaseStream.Length) throw new InvalidDataException("trailing bytes in world state");
            return w;
        }

        static void WriteOrg(BinaryWriter bw, Org o)
        {
            foreach (var f in StateFields(typeof(Org))) { bw.Write(f.Name); WriteScalar(bw, f.FieldType, f.GetValue(o), f.Name); }
        }
        static Org ReadOrg(BinaryReader br)
        {
            var o = new Org();
            foreach (var f in StateFields(typeof(Org)))
            {
                string name = br.ReadString(); if (name != f.Name) throw new InvalidDataException("org field order: expected " + f.Name + ", found " + name);
                f.SetValue(o, ReadScalar(br, f.FieldType, f.Name));
            }
            return o;
        }
    }

    // ---- scalars, and the random generators' private state (generic walk; fragile across runtimes, so a layout
    // signature is saved with every checkpoint and checked on load) ----
    static void WriteScalar(BinaryWriter bw, Type t, object v, string name)
    {
        if (t == typeof(int)) bw.Write((int)v);
        else if (t == typeof(long)) bw.Write((long)v);
        else if (t == typeof(double)) bw.Write((double)v);
        else if (t == typeof(bool)) bw.Write((bool)v);
        else if (t == typeof(uint)) bw.Write((uint)v);
        else if (t == typeof(ulong)) bw.Write((ulong)v);
        else if (t == typeof(string)) { bw.Write(v != null); if (v != null) bw.Write((string)v); }
        else if (t == typeof(byte[])) { bw.Write(v != null); if (v != null) { var b = (byte[])v; bw.Write(b.Length); bw.Write(b); } }
        else if (t == typeof(int[])) { bw.Write(v != null); if (v != null) { var a = (int[])v; bw.Write(a.Length); foreach (int x in a) bw.Write(x); } }
        else throw new NotSupportedException("state field " + name + " has an unsupported type " + t.FullName);
    }
    static object ReadScalar(BinaryReader br, Type t, string name)
    {
        if (t == typeof(int)) return br.ReadInt32();
        if (t == typeof(long)) return br.ReadInt64();
        if (t == typeof(double)) return br.ReadDouble();
        if (t == typeof(bool)) return br.ReadBoolean();
        if (t == typeof(uint)) return br.ReadUInt32();
        if (t == typeof(ulong)) return br.ReadUInt64();
        if (t == typeof(string)) return br.ReadBoolean() ? br.ReadString() : null;
        if (t == typeof(byte[])) { if (!br.ReadBoolean()) return null; int n = br.ReadInt32(); return br.ReadBytes(n); }
        if (t == typeof(int[])) { if (!br.ReadBoolean()) return null; int n = br.ReadInt32(); var a = new int[n]; for (int i = 0; i < n; i++) a[i] = br.ReadInt32(); return a; }
        throw new NotSupportedException("state field " + name + " has an unsupported type " + t.FullName);
    }
    static bool IsScalar(Type t)
    {
        return t == typeof(int) || t == typeof(long) || t == typeof(double) || t == typeof(bool) || t == typeof(uint) || t == typeof(ulong) ||
               t == typeof(string) || t == typeof(byte[]) || t == typeof(int[]);
    }
    static List<FieldInfo> AllFields(Type t)
    {
        var chain = new List<Type>(); for (var x = t; x != null && x != typeof(object) && x != typeof(ValueType); x = x.BaseType) chain.Insert(0, x);
        var fs = new List<FieldInfo>();
        foreach (var x in chain)
        {
            var own = new List<FieldInfo>(x.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
            own.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            fs.AddRange(own);
        }
        return fs;
    }
    static void WriteFields(BinaryWriter bw, object o, Type t, int depth)
    {
        if (depth > 6) throw new NotSupportedException("random generator state nested too deep");
        foreach (var f in AllFields(t))
        {
            bw.Write(f.Name); Type ft = f.FieldType; object v = f.GetValue(o);
            if (IsScalar(ft)) { WriteScalar(bw, ft, v, f.Name); continue; }
            if (ft == typeof(Random) || typeof(Random).IsAssignableFrom(ft)) throw new NotSupportedException("random generator refers to a generator: " + f.Name);
            if (ft.IsValueType) { WriteFields(bw, v, ft, depth + 1); continue; }
            bw.Write(v != null); if (v == null) continue;
            bw.Write(v.GetType().FullName); WriteFields(bw, v, v.GetType(), depth + 1);
        }
    }
    static void ReadFields(BinaryReader br, object o, Type t, int depth)
    {
        foreach (var f in AllFields(t))
        {
            string name = br.ReadString(); if (name != f.Name) throw new InvalidDataException("random state field: expected " + f.Name + ", found " + name);
            Type ft = f.FieldType;
            if (IsScalar(ft)) { f.SetValue(o, ReadScalar(br, ft, f.Name)); continue; }
            if (ft.IsValueType) { object boxed = f.GetValue(o); ReadFields(br, boxed, ft, depth + 1); f.SetValue(o, boxed); continue; }
            bool has = br.ReadBoolean(); object cur = f.GetValue(o);
            if (!has) { if (cur != null) throw new InvalidDataException("random state: " + f.Name + " is null in the file only"); continue; }
            string tn = br.ReadString();
            if (cur == null || cur.GetType().FullName != tn) throw new InvalidDataException("random state: " + f.Name + " has type " + tn + " in the file, " + (cur == null ? "null" : cur.GetType().FullName) + " here");
            ReadFields(br, cur, cur.GetType(), depth + 1);
        }
    }
    // the generator's field layout on this runtime, e.g. "_impl:System.Random+Net5CompatSeedImpl{_prng{_inext:Int32,_inextp:Int32,_seedArray:Int32[]}}"
    public static string RandomLayout()
    {
        var sb = new StringBuilder(); Layout(sb, new Random(1), typeof(Random), 0); return sb.ToString();
    }
    static void Layout(StringBuilder sb, object o, Type t, int depth)
    {
        if (depth > 6) { sb.Append("..."); return; }
        bool first = true;
        foreach (var f in AllFields(t))
        {
            if (!first) sb.Append(","); first = false;
            sb.Append(f.Name);
            Type ft = f.FieldType; object v = o == null ? null : f.GetValue(o);
            if (IsScalar(ft)) { sb.Append(":" + ft.Name); continue; }
            if (ft.IsValueType) { sb.Append("{"); Layout(sb, v, ft, depth + 1); sb.Append("}"); continue; }
            if (v == null) { sb.Append(":null"); continue; }
            sb.Append(":" + v.GetType().FullName + "{"); Layout(sb, v, v.GetType(), depth + 1); sb.Append("}");
        }
    }

    // ================= the long run (design sections 2-6) =================
    public class LongWorld { public string Name; public int Arm, Source, Seed; public double Mu; }
    public static List<LongWorld> RegisteredSet()
    {
        var l = new List<LongWorld>();
        Action<string, int, int, double> A = (n, src, seed, mu) => l.Add(new LongWorld { Name = n, Arm = 0, Source = src, Seed = seed, Mu = mu });
        A("L-NA-s0", 2, 0, Mu); A("L-NA-s1", 2, 1, Mu); A("L-NA-s2", 2, 2, Mu);
        A("L-NA3-s0", 3, 0, Mu); A("L-NA3-s1", 3, 1, Mu);
        A("L-null-s0", 2, 0, 0.0); A("L-null-s1", 2, 1, 0.0);
        return l;
    }

    public class LongOptions
    {
        public long EpochLength = RunLength1N;        // one stage 1N run length
        public long MaxEpochs = long.MaxValue;        // open-ended unless a test sets it
        public long DiskMinBytes = 2000000000L;       // T2
        public double T3RelaxRounds = 10.0;           // T3: tau_relax >= this ...
        public double T3Lifespan = 600.0;             // ... or the epoch's mean lifespan >= this ...
        public int T3Epochs = 3;                      // ... for this many epochs in a row, in any evolving world
        public long[] Horizons = { 10, 100, 1000, 10000 };
        public bool TestCorruptAfterEpoch1;           // C3 negative control for T1 (test command only)
        public List<LongWorld> Worlds;                // null: the registered set
    }

    const string CkptMagic = "WorldOS-1N-L checkpoint v1";
    static readonly string EpochHeader = "world,epoch,clock,round,births,N,extinct,deaths_exhaust,deaths_errors,deaths_reaper,mean_lifespan,tau_persist,tau_relax,M,mean_store,mean_len,ledger_max_abs,min_store,fingerprint,seconds";

    class Slot
    {
        public LongWorld Def; public World W; public int T3Run;
        public long BirthsAt, RoundAt, DEAt, DErrAt, DRAt;
        public string[] Files;   // samples, energy, switches
    }

    static void Log(string dir, string line)
    {
        string s = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'", IC) + " " + line + "\n";
        File.AppendAllText(Path.Combine(dir, "progress.txt"), s, new UTF8Encoding(false));
        Console.Write(s);
    }
    static void AppendText(string path, string text) { if (text.Length > 0) File.AppendAllText(path, text.Replace("\r\n", "\n"), new UTF8Encoding(false)); }
    static void Truncate(string path, long len)
    {
        if (!File.Exists(path)) { if (len == 0) return; throw new IOException("missing output file " + path); }
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Write))
        {
            if (fs.Length < len) throw new IOException(path + " is shorter (" + fs.Length + ") than the checkpoint says (" + len + ")");
            fs.SetLength(len);
        }
    }
    static long Len(string path) { return File.Exists(path) ? new FileInfo(path).Length : 0; }

    // checkpoint file: magic, layout, epoch, epochs.csv length, then per world: name, T3 run, 3 file lengths, state; then SHA-256 of all of it
    static byte[] BuildCheckpoint(long epoch, string dir, List<Slot> slots, List<byte[]> blobs)
    {
        var ms = new MemoryStream(); var bw = new BinaryWriter(ms);
        bw.Write(CkptMagic); bw.Write(RandomLayout()); bw.Write(epoch); bw.Write(Len(Path.Combine(dir, "epochs.csv")));
        bw.Write(slots.Count);
        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i]; bw.Write(s.Def.Name); bw.Write(s.T3Run);
            foreach (var f in s.Files) bw.Write(Len(f));
            bw.Write(blobs[i].Length); bw.Write(blobs[i]);
        }
        bw.Flush(); byte[] body = ms.ToArray();
        byte[] h; using (var sha = SHA256.Create()) h = sha.ComputeHash(body);
        var all = new byte[body.Length + 32]; Array.Copy(body, all, body.Length); Array.Copy(h, 0, all, body.Length, 32);
        return all;
    }
    class Ckpt { public long Epoch, EpochsLen; public List<string> Names = new List<string>(); public List<int> T3 = new List<int>(); public List<long[]> Lens = new List<long[]>(); public List<byte[]> Blobs = new List<byte[]>(); }
    static Ckpt ParseCheckpoint(byte[] all)
    {
        if (all.Length < 40) throw new InvalidDataException("checkpoint too short");
        byte[] body = new byte[all.Length - 32]; Array.Copy(all, body, body.Length);
        byte[] h; using (var sha = SHA256.Create()) h = sha.ComputeHash(body);
        for (int i = 0; i < 32; i++) if (h[i] != all[body.Length + i]) throw new InvalidDataException("checkpoint checksum mismatch");
        var br = new BinaryReader(new MemoryStream(body));
        if (br.ReadString() != CkptMagic) throw new InvalidDataException("not a 1N-L checkpoint");
        string layout = br.ReadString();
        if (layout != RandomLayout()) throw new InvalidDataException("checkpoint made under a different runtime (random generator layout " + layout + "; here " + RandomLayout() + ")");
        var c = new Ckpt(); c.Epoch = br.ReadInt64(); c.EpochsLen = br.ReadInt64(); int n = br.ReadInt32();
        for (int i = 0; i < n; i++)
        {
            c.Names.Add(br.ReadString()); c.T3.Add(br.ReadInt32());
            c.Lens.Add(new[] { br.ReadInt64(), br.ReadInt64(), br.ReadInt64() });
            int len = br.ReadInt32(); c.Blobs.Add(br.ReadBytes(len));
        }
        return c;
    }
    static void WriteAtomic(string path, byte[] data)
    {
        string tmp = path + ".tmp";
        using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { fs.Write(data, 0, data.Length); fs.Flush(true); }
        string prev = Path.Combine(Path.GetDirectoryName(path), "checkpoint.prev.bin");
        if (File.Exists(path)) { if (File.Exists(prev)) File.Delete(prev); File.Move(path, prev); }
        File.Move(tmp, path);
    }
    static bool SameBytes(byte[] a, byte[] b) { if (a.Length != b.Length) return false; for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false; return true; }

    // returns 0: finished (MaxEpochs reached, or every world extinct); 10: paused (or waiting for a review)
    public static int LongRun(string dir, int threads, LongOptions opt)
    {
        Directory.CreateDirectory(dir); Directory.CreateDirectory(Path.Combine(dir, "archive"));
        string paused = Path.Combine(dir, "PAUSED.txt"), reviewed = Path.Combine(dir, "REVIEWED.txt");
        string ck = Path.Combine(dir, "checkpoint.bin"), ckPrev = Path.Combine(dir, "checkpoint.prev.bin"), epochsCsv = Path.Combine(dir, "epochs.csv");
        bool resetT3 = false;
        if (File.Exists(paused))
        {
            if (!File.Exists(reviewed)) { Log(dir, "PAUSED and not reviewed: write REVIEWED.txt (resume, resume with a change, or end) before starting again. Not started."); return 10; }
            string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", IC);
            File.Move(paused, Path.Combine(dir, "paused_" + stamp + ".txt")); File.Move(reviewed, Path.Combine(dir, "reviewed_" + stamp + ".txt"));
            Log(dir, "review found; PAUSED.txt and REVIEWED.txt kept as paused_" + stamp + ".txt and reviewed_" + stamp + ".txt; T3 counters reset");
            resetT3 = true;
        }
        var defs = opt.Worlds ?? RegisteredSet();
        var slots = new List<Slot>(); long epoch;
        foreach (var d in defs)
            slots.Add(new Slot { Def = d, Files = new[] { Path.Combine(dir, d.Name + "_samples.csv"), Path.Combine(dir, d.Name + "_energy.csv"), Path.Combine(dir, d.Name + "_switches.csv") } });

        if (File.Exists(ck) || File.Exists(ckPrev))
        {
            Ckpt c = null; string used = null;
            foreach (var p in new[] { ck, ckPrev })
            {
                if (!File.Exists(p)) continue;
                try { c = ParseCheckpoint(File.ReadAllBytes(p)); used = p; break; }
                catch (Exception e) { Log(dir, "checkpoint " + Path.GetFileName(p) + " unusable: " + e.Message); }
            }
            if (c == null) throw new InvalidDataException("no usable checkpoint in " + dir);
            if (c.Names.Count != slots.Count) throw new InvalidDataException("checkpoint holds " + c.Names.Count + " worlds, the set has " + slots.Count);
            for (int i = 0; i < slots.Count; i++)
            {
                if (c.Names[i] != slots[i].Def.Name) throw new InvalidDataException("checkpoint world " + i + " is " + c.Names[i] + ", expected " + slots[i].Def.Name);
                slots[i].W = World.LoadState(c.Blobs[i]); slots[i].T3Run = resetT3 ? 0 : c.T3[i];
                for (int k = 0; k < 3; k++) Truncate(slots[i].Files[k], c.Lens[i][k]);
            }
            Truncate(epochsCsv, c.EpochsLen); epoch = c.Epoch;
            Log(dir, "resumed from " + Path.GetFileName(used) + " at epoch " + epoch + "; output files cut back to that checkpoint");
            if (used == ckPrev) { File.Copy(ckPrev, ck, true); Log(dir, "checkpoint.bin replaced by checkpoint.prev.bin"); }
        }
        else
        {
            foreach (var s in slots)
            {
                s.W = new World(s.Def.Arm, s.Def.Seed, s.Def.Mu, long.MaxValue, true, s.Def.Source, false);
                File.WriteAllText(s.Files[0], s.W.Samples.ToString().Replace("\r\n", "\n"), new UTF8Encoding(false)); s.W.Samples.Clear();
                File.WriteAllText(s.Files[1], s.W.EnergySamples.ToString().Replace("\r\n", "\n"), new UTF8Encoding(false)); s.W.EnergySamples.Clear();
                File.WriteAllText(s.Files[2], s.W.SwitchLog.ToString().Replace("\r\n", "\n"), new UTF8Encoding(false)); s.W.SwitchLog.Clear();
            }
            File.WriteAllText(epochsCsv, EpochHeader + "\n", new UTF8Encoding(false));
            epoch = 0;
            var blobs0 = new List<byte[]>(); foreach (var s in slots) blobs0.Add(s.W.SaveState());
            WriteAtomic(ck, BuildCheckpoint(0, dir, slots, blobs0));
            Log(dir, "started: " + slots.Count + " worlds, epoch length " + opt.EpochLength + " units, " + threads + " threads; random layout " + RandomLayout());
        }

        var popt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, threads) };
        while (epoch < opt.MaxEpochs)
        {
            bool anyAlive = false; foreach (var s in slots) if (!s.W.Extinct && s.W.Pop > 0) anyAlive = true;
            if (!anyAlive) { Log(dir, "every world is extinct; the run ends (level 0: state and records kept)"); return 0; }
            long target = (epoch + 1) * opt.EpochLength;
            var sw = Stopwatch.StartNew();
            foreach (var s in slots) { s.BirthsAt = s.W.Births; s.RoundAt = s.W.Round; s.DEAt = s.W.DeathExhaust; s.DErrAt = s.W.DeathErrors; s.DRAt = s.W.DeathReaper; }
            System.Threading.Tasks.Parallel.For(0, slots.Count, popt, i => { var w = slots[i].W; if (!w.Extinct && w.Pop > 0) w.RunRounds(target); });
            epoch++;

            // observer: the epoch's numbers, then flush text and clear the per-death lists
            var blobs = new List<byte[]>(); var stats = new List<double[]>();
            foreach (var s in slots)
            {
                var w = s.W; double ls = 0; long ln = 0, r0 = s.RoundAt, r1 = w.Round, from = r0 + (r1 - r0) * 9 / 10; double ps = 0; long pn = 0;
                for (int k = 0; k < w.Lifespans.Count; k++) { ls += w.Lifespans[k]; ln++; if (w.LifeRound[k] >= from) { ps += w.Lifespans[k]; pn++; } }
                double st = 0, len = 0; foreach (var o in w.Orgs) if (o.Alive) { st += o.Store; len += o.Len; }
                stats.Add(new[] { ln == 0 ? double.NaN : ls / ln, pn == 0 ? double.NaN : ps / pn, w.Pop == 0 ? double.NaN : st / w.Pop, w.Pop == 0 ? double.NaN : len / w.Pop });
                w.Lifespans.Clear(); w.LifeRound.Clear();
                AppendText(s.Files[0], w.Samples.ToString()); w.Samples.Clear();
                AppendText(s.Files[1], w.EnergySamples.ToString()); w.EnergySamples.Clear();
                AppendText(s.Files[2], w.SwitchLog.ToString()); w.SwitchLog.Clear();
                blobs.Add(w.SaveState());
            }
            // T1 in memory: every state reads back to the same bytes
            string t1 = null;
            for (int i = 0; i < slots.Count; i++) if (!SameBytes(World.LoadState(blobs[i]).SaveState(), blobs[i])) t1 = "world " + slots[i].Def.Name + ": its state does not read back to the same bytes";
            // M on copies: cut the source and relax (the world itself is not touched)
            var tauR = new double[slots.Count];
            System.Threading.Tasks.Parallel.For(0, slots.Count, popt, i =>
            {
                var w = slots[i].W; if (w.Extinct || w.Pop == 0) { tauR[i] = double.NaN; return; }
                var c = World.LoadState(blobs[i]); c.CutSource(); c.RunRelaxation(200000L);
                double tr = 0; foreach (var x in c.RelaxTimes) tr += x; tauR[i] = c.RelaxTimes.Count == 0 ? double.NaN : tr / c.RelaxTimes.Count;
            });
            sw.Stop();
            var rows = new StringBuilder();
            for (int i = 0; i < slots.Count; i++)
            {
                var s = slots[i]; var w = s.W; var x = stats[i];
                rows.Append(string.Format(IC, "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10:F3},{11:F3},{12:F4},{13:F4},{14:F2},{15:F3},{16},{17},{18},{19:F1}\n",
                    s.Def.Name, epoch, w.Clock, w.Round, w.Births - s.BirthsAt, w.Pop, w.Extinct ? 1 : 0, w.DeathExhaust - s.DEAt, w.DeathErrors - s.DErrAt, w.DeathReaper - s.DRAt,
                    x[0], x[1], tauR[i], Math.Log(x[1] / tauR[i]), x[2], x[3], w.LedgerMaxAbs, w.MinStore == long.MaxValue ? 0 : w.MinStore, w.Fingerprint(), sw.Elapsed.TotalSeconds));
            }
            AppendText(epochsCsv, rows.ToString());

            // stop conditions (design section 4), checked every epoch
            var reasons = new List<string>();
            if (t1 != null) reasons.Add("T1 integrity: " + t1);
            for (int i = 0; i < slots.Count; i++)
            {
                var w = slots[i].W;
                if (w.LedgerMaxAbs != 0) reasons.Add("T1 integrity: " + slots[i].Def.Name + " ledger residual " + w.LedgerMaxAbs);
                if (w.MinStore != long.MaxValue && w.MinStore < 0) reasons.Add("T1 integrity: " + slots[i].Def.Name + " negative store " + w.MinStore);
                if (slots[i].Def.Mu > 0 && !w.Extinct)
                {
                    bool hit = (!double.IsNaN(tauR[i]) && tauR[i] >= opt.T3RelaxRounds) || (!double.IsNaN(stats[i][0]) && stats[i][0] >= opt.T3Lifespan);
                    slots[i].T3Run = hit ? slots[i].T3Run + 1 : 0;
                    if (slots[i].T3Run >= opt.T3Epochs)
                        reasons.Add(string.Format(IC, "T3 unexpected maintenance: {0} for {1} epochs in a row (this epoch: tau_relax {2:F2} rounds, mean lifespan {3:F1} rounds; thresholds {4} and {5})",
                            slots[i].Def.Name, slots[i].T3Run, tauR[i], stats[i][0], opt.T3RelaxRounds, opt.T3Lifespan));
                }
            }
            // the checkpoint, then read it back from disk (T1)
            byte[] ckBytes = BuildCheckpoint(epoch, dir, slots, blobs);
            WriteAtomic(ck, ckBytes);
            if (opt.TestCorruptAfterEpoch1 && epoch == 1) { var b = File.ReadAllBytes(ck); b[b.Length / 2] ^= 0x01; File.WriteAllBytes(ck, b); }
            if (!SameBytes(File.ReadAllBytes(ck), ckBytes))
            {
                string bad = Path.Combine(dir, "checkpoint.bad-E" + epoch + ".bin");
                if (File.Exists(bad)) File.Delete(bad);
                File.Move(ck, bad); if (File.Exists(ckPrev)) File.Copy(ckPrev, ck, true);
                reasons.Add("T1 integrity: the checkpoint of epoch " + epoch + " did not read back from disk (kept as " + Path.GetFileName(bad) + "; the run will resume from the epoch before)");
            }
            long free = -1; try { free = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(dir))).AvailableFreeSpace; } catch (Exception) { }
            if (free >= 0 && free < opt.DiskMinBytes) reasons.Add("T2 disk: " + free + " bytes free, below " + opt.DiskMinBytes);
            var line = new StringBuilder(); line.Append(string.Format(IC, "epoch {0} done in {1:F0} s;", epoch, sw.Elapsed.TotalSeconds));
            for (int i = 0; i < slots.Count; i++) line.Append(string.Format(IC, " {0} N {1} len {2:F1} M {3:F2}{4};", slots[i].Def.Name, slots[i].W.Pop, stats[i][3], Math.Log(stats[i][1] / tauR[i]), slots[i].W.Extinct ? " EXTINCT" : ""));
            Log(dir, line.ToString());
            foreach (long hz in opt.Horizons)
                if (hz == epoch && File.Exists(ck))
                {
                    File.Copy(ck, Path.Combine(dir, "archive", "checkpoint_E" + epoch + ".bin"), true);
                    File.WriteAllText(Path.Combine(dir, "HORIZON_E" + epoch + ".txt"), "Horizon E" + epoch + " reached " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'", IC) +
                        "; checkpoint archived as archive\\checkpoint_E" + epoch + ".bin. The run goes on.\n", new UTF8Encoding(false));
                    Log(dir, "horizon E" + epoch + " reached; checkpoint archived");
                }
            if (reasons.Count > 0)
            {
                var p = new StringBuilder();
                p.Append("PAUSED by the run itself at the end of epoch " + epoch + ", " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'", IC) + " (welfare protocol v0.1, section 4.2).\n");
                foreach (var r in reasons) p.Append("  " + r + "\n");
                p.Append("Readouts: the last rows of epochs.csv; the state is in checkpoint.bin. Nothing was deleted.\n");
                p.Append("To go on: review, then write REVIEWED.txt here with the decision (resume, resume with a change, or end), and queue the job again.\n");
                File.WriteAllText(paused, p.ToString(), new UTF8Encoding(false));
                Log(dir, "PAUSED: " + string.Join(" | ", reasons.ToArray()));
                return 10;
            }
        }
        Log(dir, "reached " + opt.MaxEpochs + " epochs; stopped (test runs only; the registered run has no end)");
        return 0;
    }

    // ---- check helpers ----
    // C1 in one process: a world run straight to 2T, against the same world run to T, saved, restored and run on to 2T
    public static string CheckpointEquivalence(int arm, int source, int seed, double mu, long t)
    {
        var a = new World(arm, seed, mu, long.MaxValue, true, source, false); a.RunRounds(2 * t);
        var b = new World(arm, seed, mu, long.MaxValue, true, source, false); b.RunRounds(t);
        string sb1 = b.Samples.ToString(), eb1 = b.EnergySamples.ToString(), wb1 = b.SwitchLog.ToString();
        b.Samples.Clear(); b.EnergySamples.Clear(); b.SwitchLog.Clear();
        byte[] blob = b.SaveState(); var c = World.LoadState(blob);
        bool round = SameBytes(c.SaveState(), blob);
        c.RunRounds(2 * t);
        bool same = a.Fingerprint() == c.Fingerprint() && a.Samples.ToString() == sb1 + c.Samples.ToString() &&
                    a.EnergySamples.ToString() == eb1 + c.EnergySamples.ToString() && a.SwitchLog.ToString() == wb1 + c.SwitchLog.ToString() &&
                    a.Births == c.Births && a.Round == c.Round && a.LedgerMaxAbs == c.LedgerMaxAbs;
        return string.Format(IC, "C1 arm {0} S{1} seed {2} mu {3}: T = {4}, state {5} bytes, read-back identical {6}; straight {7} (round {8}, births {9}) vs restored {10} (round {11}, births {12}): {13}",
            arm, source, seed, mu, t, blob.Length, round, a.Fingerprint(), a.Round, a.Births, c.Fingerprint(), c.Round, c.Births, (same && round) ? "PASS" : "FAIL");
    }
}
