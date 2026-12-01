// T5Diag.cs - diagnosis only (not scoring) of check T5's failure in stage 2a v0.7 (2026-11-27 01:20 UTC): T5 passed 8/10, needing 9.
// It reruns T1b's SUM-FB+ worlds (seeds 100-109, v0.4 streams, arm 1; deterministic, so the same worlds as the check) and reports:
//  - which pattern sources have no live concept at the end, and how often each source's concepts were deleted, with the last deletion step;
//  - for every pair (o_k, s_k) that exists at the end, S; for every object pair that exists, whether S < 0;
//  - T5's own counts (SignStats), to compare with checks.txt.
// Compiled with world-os\src\WorldOS2a7.cs by world-os\run\run-2a-v07-diagnose-T5.ps1. Nothing in the world is changed.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public static class T5Diag
{
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;
    static readonly string[] SrcName = {
        "o0","o1","o2","o3","o4","o5","o6","o7","s0","s1","s2","s3","s4","s5","s6","s7",
        "A0","A1","A2","A3","B0","B1","B2","B3","C0","C1","C2","C3" };
    static string One(int seed, int steps)
    {
        var w = new WorldOS2a7.World(seed, 1, false) { FB = true, Law = WorldOS2a7.SUM, PhaseSign = true, Habituation = true, Inhibition = true };
        var wasAlive = new bool[WorldOS2a7.Cap]; var dels = new int[WorldOS2a7.NPat]; var lastDel = new long[WorldOS2a7.NPat]; int nodeDels = 0;
        for (int t = 0; t < steps; t++)
        {
            w.Step();
            for (int i = 0; i < w.N; i++)
            {
                if (wasAlive[i] && !w.Alive[i]) { int s = w.SrcOf(i); if (s >= 0) { dels[s]++; lastDel[s] = w.T; } else nodeDels++; }
                wasAlive[i] = w.Alive[i];
            }
        }
        var sb = new StringBuilder();
        int pp, on, op; double mp, mo; w.SignStats(out pp, out on, out op, out mp, out mo);
        int ex; w.PatternClusters(out ex, WorldOS2a7.Link);
        sb.AppendLine(string.Format(IC, "  seed {0}: T5 counts pairs+{1}/8, obj-{2}/{3}; pattern concepts {4}/28; nodes made {5}; node deletions {6}", seed, pp, on, op, ex, w.NodesMade, nodeDels));
        var miss = new List<string>(); for (int s = 0; s < WorldOS2a7.NPat; s++) if (w.ConceptFor(s) < 0) miss.Add(SrcName[s]);
        sb.AppendLine("    sources with no live concept at the end: " + (miss.Count == 0 ? "none" : string.Join(" ", miss)));
        var dl = new List<string>(); for (int s = 0; s < WorldOS2a7.NPat; s++) if (dels[s] > 0) dl.Add(SrcName[s] + " x" + dels[s] + " (last " + lastDel[s] + ")");
        sb.AppendLine("    deletions by source: " + (dl.Count == 0 ? "none" : string.Join(", ", dl)));
        var pr = new List<string>();
        for (int k = 0; k < 8; k++)
        {
            int ci = w.ConceptFor(k), cj = w.ConceptFor(8 + k);
            if (ci < 0 || cj < 0 || ci == cj) { pr.Add(k + ":absent"); continue; }
            pr.Add(string.Format(IC, "{0}:S {1:F2}{2}", k, w.SScore(ci, cj), w.Cand[ci] || w.Cand[cj] ? " (a candidate)" : ""));
        }
        sb.AppendLine("    pairs: " + string.Join(", ", pr));
        int objPos = 0; var objPosL = new List<string>();
        for (int a = 0; a < 8; a++) for (int b = a + 1; b < 8; b++) { int ci = w.ConceptFor(a), cj = w.ConceptFor(b); if (ci < 0 || cj < 0 || ci == cj) continue; if (w.SScore(ci, cj) >= 0) { objPos++; objPosL.Add("o" + a + "-o" + b); } }
        sb.AppendLine("    object pairs with S >= 0: " + (objPos == 0 ? "none" : string.Join(" ", objPosL)));
        return sb.ToString();
    }
    public static string Run(int threads, int steps)
    {
        var res = new string[10];
        var opt = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
        System.Threading.Tasks.Parallel.For(0, 10, opt, k => { res[k] = One(100 + k, steps); });
        return string.Join("", res);
    }
}
