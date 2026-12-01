// WorldOS2a.cs - World OS stage 2a: a weight-free concept field with a retina-like sandbox (feedback from above),
// families by synchrony, consolidation by the continuation test, and the metaphor measure.
// Design (frozen before this code): world-os\STAGE-2_design_v0.3_2026-11-26.md, sections 2-7 and Amendment 1.
// Plain C# 5; compile with PowerShell Add-Type (see world-os\run\run-2a-checks.ps1, run-2a.ps1).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public static class WorldOS2a
{
    public const int D = 16, SceneLen = 50, Cap = 1024, NPat = 28;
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
        public int Seed, Arm;
        public Random R;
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
        public List<double> ETrace = new List<double>();

        public World(int seed, int arm)
        {
            Seed = seed; Arm = arm; R = new Random(1000003 * (seed + 1) + 17 * arm);
            for (int s = 0; s < NPat; s++)
            {
                var v = new double[D]; double n = 0;
                for (int k = 0; k < D; k++) { v[k] = Gauss(R); n += v[k] * v[k]; }
                n = Math.Sqrt(n); for (int k = 0; k < D; k++) v[k] /= n; Pat[s] = v;
            }
            Series.AppendLine("t,elementary,candidates,nodes,top_nodes,meanE_last1000");
        }

        List<int> LiveIds() { var l = new List<int>(); for (int i = 0; i < N; i++) if (Alive[i]) l.Add(i); return l; }

        int NewConcept(int ch, double[] p, double[] x, int parent)
        {
            if (N >= Cap) throw new Exception("concept capacity exceeded");
            int i = N++;
            Ch[i] = ch; Parent[i] = parent; Alive[i] = true; Cand[i] = true; CandRuns[i] = 0; CreatedAt[i] = T;
            P[i] = (double[])p.Clone(); X[i] = (double[])x.Clone();
            A[i] = 0; Abar[i] = 0; Cc[i] = 0; Th[i] = 2 * Math.PI * R.NextDouble(); Om[i] = (2 * Math.PI / 20.0) * (1 + 0.1 * Gauss(R));
            Members[i] = new List<int>(); SrcCount[i] = new int[NPat]; W[i] = new Dictionary<int, double>();
            return i;
        }

        void Delete(int i)
        {
            Alive[i] = false;
            for (int j = 0; j < N; j++) { M[i, j] = 0; M[j, i] = 0; }
            W[i].Clear(); foreach (int j in LiveIds()) W[j].Remove(i);
            var keys = new List<long>(); foreach (var k in L.Keys) if ((int)(k >> 20) == i || (int)(k & 0xFFFFF) == i) keys.Add(k); foreach (var k in keys) L.Remove(k);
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
            double u = R.NextDouble();
            if (u < 0.6) { sceneType = 0; sceneObj = R.Next(8); sceneSnd = R.NextDouble() < 0.8 ? 8 + sceneObj : 8 + R.Next(8); }
            else if (u < 0.7) { sceneType = 1; int st = R.Next(4); for (int k = 0; k < 5; k++) seq[k] = 16 + (st + k) % 4; }
            else if (u < 0.8) { sceneType = 2; int st = R.Next(4); for (int k = 0; k < 5; k++) seq[k] = 20 + (st + k) % 4; }
            else if (u < 0.9) { sceneType = 3; for (int k = 0; k < 5; k++) seq[k] = 24 + R.Next(4); }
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
        double[] Observe(int src) { var o = new double[D]; for (int k = 0; k < D; k++) o[k] = Pat[src][k] + 0.05 * Gauss(R); return o; }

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
            for (int idx = 0; idx < live.Count; idx++) { int i = live[idx]; APrev[i] = A[i]; }
            // 3. activation (elementary), synchronous: previous weights and previous activations
            foreach (int i in live)
            {
                if (Ch[i] == NODE) continue;
                double inp; I.TryGetValue(i, out inp);
                double sp = 0; foreach (var kv in W[i]) if (Alive[kv.Key]) sp += kv.Value * APrev[kv.Key];
                A[i] = Math.Min(1.0, 0.8 * A[i] + inp + 0.2 * sp);
            }
            SetNodeActivations(live, A);
            FieldUpdate(live, A, Abar, Cc, Th, X, W, F, R, false, null);
            // pair locks
            UpdateLocks(live);
            // M update over all concepts: M_ij <- 0.99 M_ij + 0.01 a_i(t) a_j(t-1)
            foreach (int i in live) foreach (int j in live) M[i, j] = 0.99 * M[i, j] + 0.01 * A[i] * APrev[j];
            T++;
            if (T % 500 == 0 && !FixedScene) { famCands = CandidateFamilies(); Consolidate(); }
            if (T % 1000 == 0) WriteSeries();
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

        // steps 4-9 of section 3, shared by the real step and imagination
        // returns E_t
        double FieldUpdate(List<int> live, double[] a, double[] abar, double[] cc, double[] th, double[][] x,
                           Dictionary<int, double>[] w, double[] f, Random noise, bool imagine, HashSet<int> excluded)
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
                w[i].Clear();
                if (a[i] <= 0.05) continue;
                List<int> g; if (!groups.TryGetValue(Parent[i], out g)) { g = new List<int>(); groups[Parent[i]] = g; } g.Add(i);
            }
            foreach (var kv in groups)
            {
                var g = kv.Value; if (g.Count < 2) continue;
                foreach (int i in g)
                {
                    double mx = double.NegativeInfinity; var lg = new double[g.Count];
                    for (int q = 0; q < g.Count; q++) { int j = g[q]; if (j == i) { lg[q] = double.NegativeInfinity; continue; } lg[q] = 4.0 * u[j] * Dot(x[i], x[j]); if (lg[q] > mx) mx = lg[q]; }
                    double s = 0; for (int q = 0; q < g.Count; q++) if (g[q] != i) { lg[q] = Math.Exp(lg[q] - mx); s += lg[q]; }
                    for (int q = 0; q < g.Count; q++) if (g[q] != i) w[i][g[q]] = lg[q] / s;
                }
            }
            // 6. prediction and error
            double E = 0; double sw = 0; var pull = new double[D];
            foreach (int i in live)
            {
                if (excluded != null && excluded.Contains(i)) continue;
                if (a[i] <= 0.05) continue;
                double ps = 0; foreach (var kv in w[i]) ps += kv.Value * r[kv.Key];
                double pt = 0;
                if (FB)
                {
                    double num = 0, den = 0;
                    foreach (int j in live) { if (excluded != null && excluded.Contains(j)) continue; num += M[i, j] * APrev[j]; den += M[i, j]; }
                    pt = num / (den + 1e-9) - abar[i];
                }
                double e = r[i] - (Inhibition ? 0.5 * ps : 0.0) - (FB ? 0.5 * pt : 0.0);
                double ae = Math.Abs(e); E += ae; sw += ae;
                for (int k = 0; k < D; k++) pull[k] += ae * (x[i][k] - f[k]);
            }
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
                foreach (var kv in w[i]) { int j = kv.Key; double cf = PhaseSign ? Math.Cos(th[j] - th[i]) : 1.0; for (int k = 0; k < D; k++) v[k] += 0.05 * kv.Value * cf * (x[j][k] - x[i][k]); }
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
                double s = 0; foreach (var kv in w[i]) s += kv.Value * a[kv.Key] * Math.Sin(th[kv.Key] - th[i]);
                dth[i] = Om[i] + 0.3 * s;
            }
            foreach (var kv in dth) th[kv.Key] += kv.Value;
            if (!imagine) { SumE += E; winE += E; ETrace.Add(E); }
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
                    v = Math.Cos(Th[i] - Th[j]) > 0.9 ? v + 1 : 0.9 * v; L[k] = v;
                }
        }

        Dictionary<int, double> Snapshot() { var s = new Dictionary<int, double>(); foreach (int i in LiveIds()) s[i] = A[i]; return s; }

        // ---------- families (section 4) ----------
        List<List<int>> CandidateFamilies()
        {
            var adj = new Dictionary<int, List<int>>();
            foreach (var kv in L)
            {
                if (kv.Value < 50) continue;
                int i = (int)(kv.Key >> 20), j = (int)(kv.Key & 0xFFFFF);
                if (!Alive[i] || !Alive[j] || Parent[i] != Parent[j]) continue;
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
                if (comp.Count >= 2) { comp.Sort(); res.Add(comp); }
            }
            return res;
        }

        // ---------- imagination and consolidation (section 4, Amendment 1) ----------
        List<double[]> Imagine(Dictionary<int, double> ctx, HashSet<int> excluded, List<int> tied, int seed)
        {
            var live = LiveIds();
            var a = new double[Cap]; var abar = (double[])Abar.Clone(); var cc = (double[])Cc.Clone(); var th = (double[])Th.Clone();
            var x = new double[Cap][]; foreach (int i in live) x[i] = (double[])X[i].Clone();
            var w = new Dictionary<int, double>[Cap]; foreach (int i in live) w[i] = new Dictionary<int, double>();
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
                    double sp = 0; foreach (var kv in w[i]) sp += kv.Value * APrev[kv.Key];
                    a[i] = Math.Min(1.0, 0.8 * a[i] + ex + 0.2 * sp);
                }
                if (tied != null) { double m = 0; foreach (int t in tied) m += a[t]; m /= tied.Count; foreach (int t in tied) a[t] = m; }
                SetNodeActivations(live, a);
                FieldUpdate(live, a, abar, cc, th, x, w, f, noise, true, excluded);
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
                double d = 0;
                foreach (var ctx in ctxs) { var free = Imagine(ctx, null, null, seed); var tiedS = Imagine(ctx, null, fam, seed); d = Math.Max(d, SeqDist(free, tiedS, -1)); }
                if (d > 0.05) MakeNode(fam, par);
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

    // ---------- runs ----------
    public static World RunOne(int seed, int arm, int steps, bool fb, bool phaseSign, bool hab, bool inhib)
    {
        var w = new World(seed, arm) { FB = fb, PhaseSign = phaseSign, Habituation = hab, Inhibition = inhib };
        for (int t = 0; t < steps; t++) w.Step();
        return w;
    }
    public static string Summarize(World w, string arm, int seed, string dir)
    {
        int[] g; var WA = w.MetaphorW(16); var WB = w.MetaphorW(20); var WC = w.MetaphorW(24);
        double dab = double.NaN, dac = double.NaN; bool di = false; string gs = "-";
        if (WA != null && WB != null) { dab = MetaD(WA, WB, out g); di = Dihedral(g); gs = string.Join("", g); }
        if (WA != null && WC != null) { int[] g2; dac = MetaD(WA, WC, out g2); }
        int live = 0, cands = 0, nodes = 0; for (int i = 0; i < w.N; i++) if (w.Alive[i]) { live++; if (w.Cand[i]) cands++; if (w.Ch[i] == NODE) nodes++; }
        string row = string.Format(IC, "{0},{1},{2},{3},{4:F6},{5},{6},{7},{8},{9},{10:F6},{11},{12},{13:F6}",
            arm, seed, w.PairsBound(), w.TopNodes(), w.SumE / w.T, w.CandCreated, w.CandDeleted, w.NodesMade, live, nodes, dab, gs, di ? 1 : 0, dac);
        if (dir != null)
        {
            File.WriteAllText(Path.Combine(dir, "arm" + arm + "_seed" + seed + "_series.csv"), w.Series.ToString());
            File.WriteAllText(Path.Combine(dir, "arm" + arm + "_seed" + seed + "_summary.csv"),
                "arm,seed,pairs_bound,top_nodes,meanE,cand_created,cand_deleted,nodes_made,live_concepts,live_nodes,dAB,gAB,gAB_dihedral,dAC\n" + row + "\n");
        }
        return row;
    }
    public static string RunArms(int steps, string dir, int threads)
    {
        var rows = new string[20];
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, 20, opt, k =>
        {
            int arm = k / 10, seed = k % 10; bool fb = arm == 0;
            var w = RunOne(seed, arm, steps, fb, true, true, true);
            rows[k] = Summarize(w, fb ? "FBplus" : "FBminus", seed, dir);
        });
        return string.Join(Environment.NewLine, rows) + Environment.NewLine;
    }

    // ---------- checks T1-T4 (section 5) ----------
    static int Clusters(List<double[]> pts, double link)
    {
        int n = pts.Count; var par = new int[n]; for (int i = 0; i < n; i++) par[i] = i;
        Func<int, int> find = null; find = v => par[v] == v ? v : (par[v] = find(par[v]));
        for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) if (Dist(pts[i], pts[j]) < link) par[find(i)] = find(j);
        var s = new HashSet<int>(); for (int i = 0; i < n; i++) s.Add(find(i)); return s.Count;
    }
    public static string Checks(int steps, int threads)
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        sb.AppendLine("World OS stage 2a checks (design v0.3, section 5, with Amendment 1).");
        // T4 first (no world)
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
            // a symmetric ring: every dihedral map gives d = 0
            var ring = new double[4, 4]; for (int i = 0; i < 4; i++) { ring[i, (i + 1) % 4] = 0.4; ring[i, (i + 3) % 4] = 0.4; ring[i, (i + 2) % 4] = 0.2; }
            int zeros = 0, dih = 0; foreach (var gg in AllMaps()) { double s = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) s += Math.Max(0, ring[i, j] - ring[gg[i], gg[j]]); if (s < 1e-12) { zeros++; if (Dihedral(gg)) dih++; } }
            Rep(string.Format("T4c symmetric ring against itself: {0} maps give d = 0, of which {1} dihedral (expect 8 and 8)", zeros, dih), zeros == 8 && dih == 8);
        }
        // T3 determinism
        {
            var w1 = RunOne(3, 0, 5000, true, true, true, true); var w2 = RunOne(3, 0, 5000, true, true, true, true);
            Rep(string.Format("T3 determinism, seed 3, 5000 steps, twice: {0} / {1}", w1.Fingerprint(), w2.Fingerprint()), w1.Fingerprint() == w2.Fingerprint());
        }
        // T2 retina test
        {
            var w = RunOne(0, 0, 5000, true, true, true, true);
            double before = 0; for (int k = w.ETrace.Count - 50; k < w.ETrace.Count; k++) before += w.ETrace[k] / 50;
            w.FixedScene = true; w.FreezeFocus = true;
            int start = w.ETrace.Count;
            for (int t = 0; t < 200; t++) w.Step();
            double after = 0; for (int k = start + 150; k < start + 200; k++) after += w.ETrace[k] / 50;
            Rep(string.Format(IC, "T2 frozen focus, fixed scene: mean E over steps 150-200 = {0:E3}, before freezing {1:E3} (needs < 10 %: {2:F2} %)", after, before, 100 * after / before), after < 0.1 * before);
        }
        // T1 known mathematics, seeds 100-109, both conditions
        {
            var off = new World[10]; var on = new World[10];
            var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
            System.Threading.Tasks.Parallel.For(0, 20, opt, k =>
            {
                int s = 100 + k % 10;
                // Amendment 1: "off" = phase factor replaced by 1 and u = 1; the inhibition stays as in the main law
                if (k < 10) off[k] = RunOne(s, 2, steps, true, false, false, true); else on[k - 10] = RunOne(s, 3, steps, true, true, true, true);
            });
            int merged = 0, kept = 0; var info = new StringBuilder();
            for (int s = 0; s < 10; s++)
            {
                foreach (var pair in new[] { new { W = off[s], Off = true }, new { W = on[s], Off = false } })
                {
                    var pts = new List<double[]>(); for (int src = 0; src < NPat; src++) { int c = pair.W.ConceptFor(src); if (c >= 0) pts.Add(pair.W.X[c]); }
                    if (pair.Off)
                    {
                        var cen = new double[D]; foreach (var p in pts) for (int q = 0; q < D; q++) cen[q] += p[q] / pts.Count;
                        double mx = 0; foreach (var p in pts) mx = Math.Max(mx, Dist(p, cen));
                        if (mx < 0.1 && pts.Count == NPat) merged++; info.Append(string.Format(IC, " off{0}:{1:F3}", s, mx));
                    }
                    else { int cl = Clusters(pts, 0.3); if (cl >= 4) kept++; info.Append(" on" + s + ":" + cl); }
                }
            }
            sb.AppendLine("  T1 detail (off: max distance to the common centre; on: clusters at 0.3):" + info);
            Rep(string.Format("T1 off: all 28 within 0.1 of a common point in {0}/10 (needs >= 9)", merged), merged >= 9);
            Rep(string.Format("T1 on: at least 4 clusters in {0}/10 (needs >= 9)", kept), kept >= 9);
        }
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }

    // ---------- scoring F1-F4 and Q10 (section 7); written before any scored run ----------
    static List<string[]> ReadCsv(string path) { var rows = new List<string[]>(); var ls = File.ReadAllLines(path); for (int i = 1; i < ls.Length; i++) if (ls[i].Trim().Length > 0) rows.Add(ls[i].Split(',')); return rows; }
    static double Dd(string s) { double v; return double.TryParse(s, NumberStyles.Float, IC, out v) ? v : double.NaN; }
    public static string Score(string dir)
    {
        var sb = new StringBuilder(); int pass = 0, fail = 0;
        Action<string, bool> Rep = (t, ok) => { sb.AppendLine("  " + t + " " + (ok ? "PASS" : "FAIL")); if (ok) pass++; else fail++; };
        var P = new string[10][]; var Mn = new string[10][];
        for (int s = 0; s < 10; s++) { P[s] = ReadCsv(Path.Combine(dir, "armFBplus_seed" + s + "_summary.csv"))[0]; Mn[s] = ReadCsv(Path.Combine(dir, "armFBminus_seed" + s + "_summary.csv"))[0]; }
        sb.AppendLine("World OS stage 2a: scoring against design v0.3 section 7 (predictions by Milo's Claude, 2026-11-26 02:31 UTC).");
        sb.AppendLine("Per seed (FB+ | FB-): pairs_bound, top_nodes, meanE, cand created/deleted, dAB, gAB, dihedral, dAC");
        for (int s = 0; s < 10; s++)
            sb.AppendLine(string.Format("  {0} | {1},{2},{3},{4}/{5},{6},{7},{8},{9} | {10},{11},{12}", s, P[s][2], P[s][3], P[s][4], P[s][5], P[s][6], P[s][10], P[s][11], P[s][12], P[s][13], Mn[s][2], Mn[s][3], Mn[s][4]));
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(P[s][2]) >= 6) k++; Rep(string.Format("F1 FB+: >= 6 of 8 pairs bound in {0}/10 seeds (needs >= 8)", k), k >= 8); }
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(P[s][3]) >= 4) k++; Rep(string.Format("F2 FB+: >= 4 top-level families in {0}/10 seeds (needs 10)", k), k == 10); }
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(P[s][4]) < Dd(Mn[s][4])) k++; Rep(string.Format("F3 mean E lower in FB+ than FB- in {0}/10 paired seeds (needs >= 8)", k), k >= 8); }
        { int k = 0; for (int s = 0; s < 10; s++) { double c = Dd(P[s][5]), d = Dd(P[s][6]); if (c > 0 && d / c >= 0.5) k++; } Rep(string.Format("F4 FB+: >= half of candidates deleted unconsolidated in {0}/10 seeds (needs >= 8)", k), k >= 8); }
        { int k = 0; for (int s = 0; s < 10; s++) if (P[s][12] == "1") k++; Rep(string.Format("Q10 alignment: best map for d(A->B) dihedral in {0}/10 FB+ seeds (needs >= 7; chance 8/24)", k), k >= 7); }
        { int k = 0; for (int s = 0; s < 10; s++) if (Dd(P[s][10]) < Dd(P[s][13])) k++; Rep(string.Format("Q10 control: min d(A->B) < min d(A->C) in {0}/10 FB+ seeds (needs >= 8)", k), k >= 8); }
        sb.AppendLine(string.Format("Totals: {0} pass, {1} fail.", pass, fail));
        return sb.ToString();
    }
}
