// G2Diag.cs - helper for run-2a-v06-diagnose-G2.ps1 (diagnosis only, not scoring). Compiled together with src/WorldOS2a6.cs.
// Reruns SUM-FB+ (arm 1) exactly as RunArm does, steps it one step at a time, and follows each partner pair (o_k, s_k), k = 0..7:
// are the two concepts siblings (same parent, so they feel each other's pull), when were they first split, by which node,
// how far apart are they while siblings and while split. It reads the world's state only; S is read at checkpoints and at the end
// (SScore is a pure function of the statistics, so reading it does not change the run). The end state is compared with runs.txt.
using System; using System.Collections.Generic; using System.Text; using System.Globalization; using System.IO;
public static class G2Diag
{
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;
    static double Dist(double[] a, double[] b) { double s = 0; for (int k = 0; k < a.Length; k++) { double e = a[k] - b[k]; s += e * e; } return Math.Sqrt(s); }
    static long Key(int i, int j) { int a = Math.Min(i, j), b = Math.Max(i, j); return ((long)a << 20) | (long)b; }
    static readonly string[] SrcName = {
        "o0","o1","o2","o3","o4","o5","o6","o7","s0","s1","s2","s3","s4","s5","s6","s7",
        "A0","A1","A2","A3","B0","B1","B2","B3","C0","C1","C2","C3" };
    static string Label(WorldOS2a6.World w, int i)
    {
        if (i < 0) return "top";
        if (w.Ch[i] == WorldOS2a6.NODE) return "N" + i;
        int best = -1, bc = 0; for (int s = 0; s < WorldOS2a6.NPat; s++) if (w.SrcCount[i][s] > bc) { bc = w.SrcCount[i][s]; best = s; }
        return best < 0 ? "e" + i : SrcName[best];
    }
    static string Tree(WorldOS2a6.World w, int i)
    {
        if (w.Ch[i] != WorldOS2a6.NODE) return Label(w, i);
        var parts = new List<string>(); foreach (int m in w.Members[i]) parts.Add(Tree(w, m));
        return "N" + i + "{" + string.Join(",", parts) + "}";
    }
    static string Members(WorldOS2a6.World w, int p)
    {
        if (p < 0) return "top";
        var parts = new List<string>(); foreach (int m in w.Members[p]) parts.Add(Label(w, m));
        return "N" + p + "{" + string.Join(",", parts) + "}";
    }
    static bool ShareAncestor(WorldOS2a6.World w, int i, int j)
    {
        var a = new HashSet<int>(); int p = w.Parent[i]; while (p >= 0) { a.Add(p); p = w.Parent[p]; }
        p = w.Parent[j]; while (p >= 0) { if (a.Contains(p)) return true; p = w.Parent[p]; }
        return false;
    }
    static string F(double v, string f) { return double.IsNaN(v) ? "NaN" : v.ToString(f, IC); }

    // one pair's record over a run
    class Rec
    {
        public long FirstSplit = -1; public string SplitBy = ""; public double DistAtSplit = double.NaN; public long CoSibBefore = 0;
        public int Splits = 0, Rejoins = 0; public bool PrevSib = true; public bool Seen = false;
        public long SibSteps = 0, SplitSteps = 0, CoSibSteps = 0; public double SibDistSum = 0, SplitDistSum = 0;
        public StringBuilder Cps = new StringBuilder();
        public double D0 = double.NaN, D1k = double.NaN, D5k = double.NaN; public long T0 = -1;   // -Start: distance when both first exist, at step 1000, at step 5000
    }

    public class Out { public string Text; public string StartText; public List<double[]> Start = new List<double[]>(); public int[] Cls = new int[4]; public double[] ClsDist = new double[4]; public double[] ClsGap = new double[4]; public List<long> SplitTimes = new List<long>(); public int Match; }

    static Out One(int seed, int steps, string[] runRow)
    {
        var w = new WorldOS2a6.World(seed, 1, false) { FB = true, Law = WorldOS2a6.SUM, PhaseSign = true, Habituation = true, Inhibition = true };
        var rec = new Rec[8]; for (int k = 0; k < 8; k++) rec[k] = new Rec();
        for (int t = 0; t < steps; t++)
        {
            w.Step();
            for (int k = 0; k < 8; k++)
            {
                int ci = w.ConceptFor(k), cj = w.ConceptFor(8 + k); if (ci < 0 || cj < 0 || ci == cj) continue;
                var r = rec[k]; bool sib = w.Parent[ci] == w.Parent[cj]; double d = Dist(w.X[ci], w.X[cj]);
                if (!r.Seen) { r.Seen = true; r.PrevSib = sib; r.D0 = d; r.T0 = w.T; }
                if (w.T == 1000) r.D1k = d; if (w.T == 5000) r.D5k = d;
                if (sib) { r.SibSteps++; r.SibDistSum += d; if (w.A[ci] > 0.05 && w.A[cj] > 0.05) { r.CoSibSteps++; if (r.FirstSplit < 0) r.CoSibBefore++; } }
                else { r.SplitSteps++; r.SplitDistSum += d; }
                if (r.PrevSib && !sib)
                {
                    r.Splits++;
                    if (r.FirstSplit < 0) { r.FirstSplit = w.T; r.DistAtSplit = d; r.SplitBy = Label(w, ci) + " in " + Members(w, w.Parent[ci]) + ", " + Label(w, cj) + " in " + Members(w, w.Parent[cj]); }
                }
                if (!r.PrevSib && sib) r.Rejoins++;
                r.PrevSib = sib;
                if (w.T % 5000 == 0)
                {
                    double s = w.SScore(ci, cj), tt = Math.Tanh(s);
                    r.Cps.Append(string.Format(IC, " {0}k:{1}{2:F2}/t{3:F2}", w.T / 1000, sib ? "sib " : "split ", d, tt));
                }
            }
        }
        var o = new Out(); var sb = new StringBuilder();
        sb.AppendLine("  seed " + seed);
        // end state
        int bound = w.PairsBound(); double pd, pl; w.PairGeometry(out pd, out pl);
        int sPos, oNeg, oPairs; double mP, mO; w.SignStats(out sPos, out oNeg, out oPairs, out mP, out mO);
        string cmp = "runs.txt row missing";
        if (runRow != null)
        {
            bool m1 = runRow[2] == bound.ToString(), m2 = runRow[25] == pd.ToString("F6", IC), m3 = runRow[26] == pl.ToString("F6", IC), m4 = runRow[19] == mP.ToString("F4", IC);
            o.Match = (m1 && m2 && m3 && m4) ? 1 : 0;
            cmp = (o.Match == 1 ? "same world as the scored run" : "DIFFERS from the scored run") + string.Format(IC, " (pairs_bound {0}/{1}, pair_dist {2:F6}/{3}, pair_L {4:F6}/{5}, meanS_pair {6:F4}/{7})", bound, runRow[2], pd, runRow[25], pl, runRow[26], mP, runRow[19]);
        }
        sb.AppendLine("    end check: " + cmp);
        var tops = new List<string>(); for (int i = 0; i < w.N; i++) if (w.Alive[i] && w.Parent[i] < 0) tops.Add(Tree(w, i));
        sb.AppendLine("    tree at the end (top level): " + string.Join("  ", tops));
        sb.AppendLine("    pair | end: sib/split, bound, dist, d*(tanh S), S, L | first split at, dist then, co-active sibling steps before, by | splits/rejoins | mean dist sib/split (steps) | every 5000 steps");
        for (int k = 0; k < 8; k++)
        {
            int ci = w.ConceptFor(k), cj = w.ConceptFor(8 + k); var r = rec[k];
            if (ci < 0 || cj < 0 || ci == cj) { sb.AppendLine("    " + k + " | missing"); continue; }
            bool sib = w.Parent[ci] == w.Parent[cj]; bool bd = ShareAncestor(w, ci, cj);
            double d = Dist(w.X[ci], w.X[cj]); double s = w.SScore(ci, cj); double tt = Math.Tanh(s);
            double ds = tt > 0 ? WorldOS2a6.DStar(tt) : double.NaN; double l; w.L.TryGetValue(Key(ci, cj), out l);
            int cls = sib ? 0 : (bd ? 1 : 2);   // 0 siblings, 1 split but share an ancestor, 2 split and no common ancestor
            o.Cls[cls]++; o.ClsDist[cls] += d; if (!double.IsNaN(ds)) o.ClsGap[cls] += d - ds;
            if (r.FirstSplit >= 0) o.SplitTimes.Add(r.FirstSplit);
            sb.AppendLine(string.Format(IC, "    {0} | {1}, {2}, {3:F3}, {4}, {5:F2}, {6:F0} | {7}, {8}, {9}, {10} | {11}/{12} | {13}/{14} ({15}/{16}) |{17}",
                k, sib ? "sib" : "split", bd ? "bound" : "unbound", d, F(ds, "F3"), s, l,
                r.FirstSplit < 0 ? "never" : r.FirstSplit.ToString(), F(r.DistAtSplit, "F3"), r.CoSibBefore, r.FirstSplit < 0 ? "-" : r.SplitBy,
                r.Splits, r.Rejoins,
                r.SibSteps > 0 ? (r.SibDistSum / r.SibSteps).ToString("F3", IC) : "-", r.SplitSteps > 0 ? (r.SplitDistSum / r.SplitSteps).ToString("F3", IC) : "-", r.SibSteps, r.SplitSteps, r.Cps.ToString()));
        }
        o.Text = sb.ToString();
        // -Start: where each pair began, against where it ended
        var st = new StringBuilder(); st.AppendLine("  seed " + seed + "  (pair: first both exist at step, distance then, kernel k = e^(-2d^2) then, distance at 1000, at 5000, at the end, sib/split at the end)");
        for (int k = 0; k < 8; k++)
        {
            int ci = w.ConceptFor(k), cj = w.ConceptFor(8 + k); var r = rec[k];
            if (ci < 0 || cj < 0 || ci == cj) { st.AppendLine("    " + k + " | missing"); continue; }
            double d = Dist(w.X[ci], w.X[cj]); bool sib = w.Parent[ci] == w.Parent[cj];
            st.AppendLine(string.Format(IC, "    {0} | {1}, {2:F3}, {3:F4}, {4}, {5}, {6:F3}, {7}", k, r.T0, r.D0, Math.Exp(-2 * r.D0 * r.D0), F(r.D1k, "F3"), F(r.D5k, "F3"), d, sib ? "sib" : "split"));
            o.Start.Add(new[] { r.D0, r.D1k, r.D5k, d });
        }
        o.StartText = st.ToString();
        return o;
    }

    public static string Run(int threads, int steps, string runsPath) { return Run(threads, steps, runsPath, false); }
    public static string Run(int threads, int steps, string runsPath, bool start)
    {
        var rows = new Dictionary<int, string[]>();
        if (File.Exists(runsPath)) foreach (var line in File.ReadAllLines(runsPath)) { var c = line.Split(','); int s; if (c.Length > 26 && c[0] == "SUM" && int.TryParse(c[1], out s)) rows[s] = c; }
        var outs = new Out[10];
        System.Threading.Tasks.Parallel.For(0, 10, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads }, s =>
        {
            string[] rr; rows.TryGetValue(s, out rr); outs[s] = One(s, steps, rr);
        });
        var sb = new StringBuilder();
        if (start)
        {
            // far = more than 1.2 apart at the end (d* is about 0.45)
            foreach (var o in outs) sb.Append(o.StartText);
            var far0 = new List<double>(); var near0 = new List<double>(); int smatch = 0;
            foreach (var o in outs) { smatch += o.Match; foreach (var v in o.Start) (v[3] > 1.2 ? far0 : near0).Add(v[0]); }
            far0.Sort(); near0.Sort();
            Func<List<double>, double> mean = l => { double s = 0; foreach (var v in l) s += v; return l.Count > 0 ? s / l.Count : double.NaN; };
            sb.AppendLine("Pooled over the 8 pairs x 10 seeds (far = more than 1.2 apart at the end):");
            sb.AppendLine(string.Format(IC, "  far at the end: {0} pairs; starting distance mean {1:F3}, range {2:F3}-{3:F3}", far0.Count, mean(far0), far0.Count > 0 ? far0[0] : double.NaN, far0.Count > 0 ? far0[far0.Count - 1] : double.NaN));
            sb.AppendLine(string.Format(IC, "  near at the end: {0} pairs; starting distance mean {1:F3}, range {2:F3}-{3:F3}", near0.Count, mean(near0), near0.Count > 0 ? near0[0] : double.NaN, near0.Count > 0 ? near0[near0.Count - 1] : double.NaN));
            foreach (double cut in new[] { 1.2, 1.3, 1.4, 1.5, 1.6 })
            {
                int fa = 0, fb = 0, na = 0, nb = 0; foreach (var v in far0) { if (v >= cut) fa++; else fb++; } foreach (var v in near0) { if (v >= cut) na++; else nb++; }
                sb.AppendLine(string.Format(IC, "  starting distance >= {0:F1}: {1} far, {2} near; below {0:F1}: {3} far, {4} near", cut, fa, na, fb, nb));
            }
            sb.AppendLine("  reruns identical to the scored runs (pairs_bound, pair_dist, pair_L, meanS_pair): " + smatch + " of 10");
            return sb.ToString();
        }
        foreach (var o in outs) sb.Append(o.Text);
        // pooled over the 80 pairs
        var n = new int[3]; var dsum = new double[3]; var gap = new double[3]; int match = 0; var times = new List<long>();
        foreach (var o in outs) { for (int c = 0; c < 3; c++) { n[c] += o.Cls[c]; dsum[c] += o.ClsDist[c]; gap[c] += o.ClsGap[c]; } match += o.Match; times.AddRange(o.SplitTimes); }
        string[] cn = { "siblings at the end", "split, but share an ancestor (counted bound)", "split, no common ancestor (unbound)" };
        sb.AppendLine("Pooled over the 8 pairs x 10 seeds:");
        for (int c = 0; c < 3; c++) sb.AppendLine(string.Format(IC, "  {0}: {1} pairs, mean distance {2}, mean (distance - d*) {3}", cn[c], n[c], n[c] > 0 ? (dsum[c] / n[c]).ToString("F3", IC) : "-", n[c] > 0 ? (gap[c] / n[c]).ToString("F3", IC) : "-"));
        times.Sort(); int e5 = 0, e20 = 0, late = 0; foreach (var t in times) { if (t <= 5000) e5++; else if (t <= 20000) e20++; else late++; }
        sb.AppendLine(string.Format(IC, "  pairs ever split: {0} of 80; first split by step 5000: {1}, 5001-20000: {2}, later: {3}; median first split: {4}", times.Count, e5, e20, late, times.Count > 0 ? times[times.Count / 2].ToString() : "-"));
        sb.AppendLine("  reruns identical to the scored runs (pairs_bound, pair_dist, pair_L, meanS_pair): " + match + " of 10");
        return sb.ToString();
    }
}
