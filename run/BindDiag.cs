// BindDiag.cs - diagnosis only (not scoring) of G2's failure in stage 2a v0.7 (2026-11-27): pairs are captured (G6 8/10) but not bound (G2 0/10).
// It reruns the 10 SUM-FB+ arms (seeds 0-9; deterministic, so the same worlds as the scored runs, checked against runs.txt) and asks three things:
//  (A) the continuation test: for every family that reached it, d in each context, for partner-pair families and for the others;
//  (B) closure: for every partner-pair component held back, which sibling(s) outside it had S > 0 with a member;
//  (C) phase locks: for each pair, from step 5000 on, while both concepts are active siblings: how often cos(dtheta) > 0.9, the frequency
//      mismatch |dOm|, and the phase coupling the pair gets, K = 0.3 c+_ij a_j / max(1, sum c+_i) summed over both members.
// Uses the observer-only hooks FamTestHook and FamBlockedHook of world-os\src\WorldOS2a7.cs (added after the runs; null in every run).
// Compiled with WorldOS2a7.cs by world-os\run\run-2a-v07-diagnose-binding.ps1. Nothing in the world is changed.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

public static class BindDiag
{
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;
    static readonly string[] SrcName = {
        "o0","o1","o2","o3","o4","o5","o6","o7","s0","s1","s2","s3","s4","s5","s6","s7",
        "A0","A1","A2","A3","B0","B1","B2","B3","C0","C1","C2","C3" };
    static string Lab(WorldOS2a7.World w, int i) { if (w.Ch[i] == WorldOS2a7.NODE) return "N" + i; int s = w.SrcOf(i); return s < 0 ? "e" + i : SrcName[s]; }
    static int PairOf(WorldOS2a7.World w, List<int> fam)
    {
        if (fam.Count != 2) return -1; int a = w.SrcOf(fam[0]), b = w.SrcOf(fam[1]); if (a < 0 || b < 0) return -1;
        int lo = Math.Min(a, b), hi = Math.Max(a, b); return lo < 8 && hi == lo + 8 ? lo : -1;
    }
    class PairRec { public long Co, Locked, Solo; public double CosSum, KSum; }
    public class Agg
    {
        public List<double> PairD = new List<double>(), OtherD = new List<double>();
        public List<int> PairCtxOver = new List<int>();
        public Dictionary<string, int> Blockers = new Dictionary<string, int>(); public int BlockedPairFams = 0, BlockerCand = 0, BlockerTotal = 0;
        public List<double[]> Locks = new List<double[]>();   // end dist, lock fraction, |dOm|, mean K, co-active steps
        public int Match = 0;
    }
    static double Med(List<double> v) { if (v.Count == 0) return double.NaN; var s = v.OrderBy(x => x).ToList(); return s[s.Count / 2]; }
    static string Dist(List<double> v)
    {
        if (v.Count == 0) return "none";
        int le01 = v.Count(x => x <= 0.01), le05 = v.Count(x => x <= 0.05);
        return string.Format(IC, "n {0}, min {1:F4}, median {2:F4}, max {3:F4}; d <= 0.01 in {4}, d <= 0.05 in {5} ({6:F0} %)", v.Count, v.Min(), Med(v), v.Max(), le01, le05, 100.0 * le05 / v.Count);
    }
    static double D(double[] a, double[] b) { double s = 0; for (int k = 0; k < a.Length; k++) { double e = a[k] - b[k]; s += e * e; } return Math.Sqrt(s); }
    static string One(int seed, int steps, string[] row, Agg agg)
    {
        var w = new WorldOS2a7.World(seed, 1, false) { FB = true, Law = WorldOS2a7.SUM, PhaseSign = true, Habituation = true, Inhibition = true };
        var pairD = new List<double>(); var otherD = new List<double>(); var made = new List<string>(); var pairCtx = new List<int>();
        var blk = new Dictionary<string, int>(); int blockedPairs = 0, bCand = 0, bTot = 0;
        w.FamTestHook = (fam, dc) =>
        {
            double d = dc.Length == 0 ? 0 : dc.Max(); int over = dc.Count(x => x > 0.05);
            if (PairOf(w, fam) >= 0) { pairD.Add(d); pairCtx.Add(over); } else otherD.Add(d);
            if (d > 0.05) made.Add("{" + string.Join(",", fam.Select(i => Lab(w, i))) + "}@" + w.T + (PairOf(w, fam) >= 0 ? "" : "") );
        };
        w.FamBlockedHook = fam =>
        {
            int k = PairOf(w, fam); if (k < 0) return; blockedPairs++;
            int par = w.Parent[fam[0]];
            for (int j = 0; j < w.N; j++)
            {
                if (!w.Alive[j] || w.Parent[j] != par || fam.Contains(j)) continue;
                bool pos = false; foreach (int m in fam) if (w.SScore(m, j) > 0) pos = true;
                if (!pos) continue;
                int s = w.SrcOf(j); string cat;
                if (w.Ch[j] == WorldOS2a7.NODE) cat = "a node";
                else if (s == k || s == 8 + k) cat = "a second concept of the same source";
                else if (s < 8) cat = "another object"; else if (s < 16) cat = "another sound"; else if (s < 20) cat = "ring A"; else if (s < 24) cat = "ring B"; else cat = "domain C";
                int c; blk.TryGetValue(cat, out c); blk[cat] = c + 1; bTot++; if (w.Cand[j]) bCand++;
            }
        };
        var rec = new PairRec[8]; for (int k = 0; k < 8; k++) rec[k] = new PairRec();
        for (int t = 0; t < steps; t++)
        {
            w.Step();
            if (w.T < 5000) continue;
            for (int k = 0; k < 8; k++)
            {
                int ci = w.ConceptFor(k), cj = w.ConceptFor(8 + k); if (ci < 0 || cj < 0 || ci == cj || w.Parent[ci] != w.Parent[cj]) continue;
                bool ai = w.A[ci] > 0.05, aj = w.A[cj] > 0.05; var r = rec[k];
                if (ai != aj) { r.Solo++; continue; }
                if (!ai) continue;
                r.Co++; double cs = Math.Cos(w.Th[ci] - w.Th[cj]); r.CosSum += cs; if (cs > 0.9) r.Locked++;
                double kij = 0;
                foreach (var pr in new[] { new[] { ci, cj }, new[] { cj, ci } })
                {
                    int i = pr[0], j = pr[1]; double c; if (!w.Cp[i].TryGetValue(j, out c) || c <= 0) continue;
                    double sc = 0; foreach (var kv in w.Cp[i]) if (kv.Value > 0) sc += kv.Value;
                    kij += 0.3 * c * w.A[j] / Math.Max(1.0, sc);
                }
                r.KSum += kij;
            }
        }
        // the same world as the scored run?
        int pp; double pd, pl; w.PairGeometry(out pd, out pl); pp = w.PairsBound();
        string mine = string.Join("|", new[] { pp.ToString(), pd.ToString("F6", IC), pl.ToString("F6", IC), w.FamFound.ToString(), w.FamBlocked.ToString(), w.FamTested.ToString(), w.FamMade.ToString(), w.PFamFound.ToString(), w.PFamBlocked.ToString(), w.PFamTested.ToString(), w.PFamMade.ToString() });
        string theirs = row == null ? "?" : string.Join("|", new[] { row[2], row[25], row[26], row[33], row[34], row[35], row[36], row[37], row[38], row[39], row[40] });
        bool same = mine == theirs; if (same) lock (agg) agg.Match++;
        var sb = new StringBuilder();
        sb.AppendLine(string.Format("  seed {0}: {1} (bound|pair_dist|pair_L|families found|held back|tested|made|pair families found|held back|tested|made: {2})", seed, same ? "same world as the scored run" : "DIFFERENT from the scored run: " + theirs, mine));
        sb.AppendLine("    (A) partner-pair families tested: " + Dist(pairD) + (pairCtx.Count > 0 ? string.Format(IC, "; contexts with d > 0.05, mean {0:F2} of 10", pairCtx.Average()) : ""));
        sb.AppendLine("        other families tested: " + Dist(otherD));
        sb.AppendLine("        made into nodes: " + (made.Count == 0 ? "none" : string.Join(" ", made)));
        sb.AppendLine("    (B) partner-pair components held back by closure: " + blockedPairs + "; the siblings with S > 0 that held them back: " + (bTot == 0 ? "none" : string.Join(", ", blk.OrderByDescending(kv => kv.Value).Select(kv => kv.Key + " " + kv.Value))) + string.Format(IC, " ({0} of {1} were candidates)", bCand, bTot));
        sb.AppendLine("    (C) pair | end dist, end L, S | from step 5000: co-active sibling steps, locked (cos > 0.9) share, mean cos, steps with only one active | |dOm|, mean K (both members), |dOm| / K");
        for (int k = 0; k < 8; k++)
        {
            int ci = w.ConceptFor(k), cj = w.ConceptFor(8 + k); var r = rec[k];
            if (ci < 0 || cj < 0 || ci == cj) { sb.AppendLine("      " + k + " | absent at the end"); continue; }
            double l; w.L.TryGetValue(Key(ci, cj), out l); double dist = D(w.X[ci], w.X[cj]); double dom = Math.Abs(w.Om[ci] - w.Om[cj]);
            double lf = r.Co > 0 ? (double)r.Locked / r.Co : double.NaN, mk = r.Co > 0 ? r.KSum / r.Co : double.NaN;
            sb.AppendLine(string.Format(IC, "      {0} | {1:F3}, {2:F1}, {3:F2} | {4}, {5:F2}, {6:F2}, {7} | {8:F4}, {9:F3}, {10:F2}", k, dist, l, w.SScore(ci, cj), r.Co, lf, r.Co > 0 ? r.CosSum / r.Co : double.NaN, r.Solo, dom, mk, dom / mk));
            lock (agg) agg.Locks.Add(new[] { dist, lf, dom, mk, r.Co });
        }
        sb.AppendLine("    tree (top level): " + w.TopTree());
        lock (agg)
        {
            agg.PairD.AddRange(pairD); agg.OtherD.AddRange(otherD); agg.PairCtxOver.AddRange(pairCtx);
            foreach (var kv in blk) { int c; agg.Blockers.TryGetValue(kv.Key, out c); agg.Blockers[kv.Key] = c + kv.Value; }
            agg.BlockedPairFams += blockedPairs; agg.BlockerCand += bCand; agg.BlockerTotal += bTot;
        }
        return sb.ToString();
    }
    static long Key(int i, int j) { int a = Math.Min(i, j), b = Math.Max(i, j); return ((long)a << 20) | (long)b; }
    public static string Run(int threads, int steps, string runsPath)
    {
        var rows = new string[10][];
        if (File.Exists(runsPath)) foreach (var line in File.ReadAllLines(runsPath)) { var f = line.Split(','); if (f.Length > 40 && f[0] == "SUM") { int s; if (int.TryParse(f[1], out s) && s >= 0 && s < 10) rows[s] = f; } }
        var res = new string[10]; var agg = new Agg();
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, 10, opt, s => { res[s] = One(s, steps, rows[s], agg); });
        var sb = new StringBuilder(); sb.Append(string.Join("", res));
        sb.AppendLine("Pooled over the 10 SUM-FB+ seeds:");
        sb.AppendLine("  (A) partner-pair families at the continuation test: " + Dist(agg.PairD) + (agg.PairCtxOver.Count > 0 ? string.Format(IC, "; contexts with d > 0.05, mean {0:F2} of 10", agg.PairCtxOver.Average()) : ""));
        sb.AppendLine("      other families at the continuation test: " + Dist(agg.OtherD));
        sb.AppendLine("  (B) partner-pair components held back by closure: " + agg.BlockedPairFams + "; held back by: " + string.Join(", ", agg.Blockers.OrderByDescending(kv => kv.Value).Select(kv => kv.Key + " " + kv.Value)) + string.Format(IC, " ({0} of {1} blockers were candidates)", agg.BlockerCand, agg.BlockerTotal));
        sb.AppendLine("  (C) phase locks of pairs, by |dOm| / K (pairs with at least 100 co-active steps from step 5000): bin, pairs, mean locked share, mean end L is not pooled");
        var L = agg.Locks.Where(v => v[4] >= 100).ToList();
        foreach (var b in new[] { new[] { 0.0, 0.25 }, new[] { 0.25, 0.5 }, new[] { 0.5, 1.0 }, new[] { 1.0, 2.0 }, new[] { 2.0, 1e9 } })
        {
            var g = L.Where(v => v[2] / v[3] >= b[0] && v[2] / v[3] < b[1]).ToList();
            sb.AppendLine(string.Format(IC, "      |dOm|/K in [{0}, {1}): {2} pairs, mean locked share {3}", b[0], b[1] > 1e8 ? "inf" : b[1].ToString(IC), g.Count, g.Count > 0 ? g.Average(v => v[1]).ToString("F2", IC) : "-"));
        }
        var near = L.Where(v => v[0] < 0.6).ToList();
        sb.AppendLine(string.Format(IC, "      captured pairs (end dist < 0.6): {0}; locked share < 0.5 in {1}; their mean K {2:F3} and mean |dOm| {3:F4}",
            near.Count, near.Count(v => v[1] < 0.5), near.Count > 0 ? near.Average(v => v[3]) : double.NaN, near.Count > 0 ? near.Average(v => v[2]) : double.NaN));
        sb.AppendLine("  reruns identical to the scored runs: " + agg.Match + " of 10");
        return sb.ToString();
    }
}
