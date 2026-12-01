// Q10Ties.cs - helper for run-2a-v05-q10-ties.ps1 (diagnosis only): counts tied maps in the metaphor measure. Compiled together with src/WorldOS2a5.cs.
using System; using System.Text; using System.Globalization;
public static class Q10Ties
{
    static string Mat(double[,] W) { if (W == null) return "missing"; var sb = new StringBuilder(); for (int i = 0; i < 4; i++) { sb.Append("["); for (int j = 0; j < 4; j++) sb.Append(W[i, j].ToString("F2", CultureInfo.InvariantCulture) + (j < 3 ? " " : "")); sb.Append("]"); } return sb.ToString(); }
    static string Ties(double[,] WA, double[,] WB)
    {
        if (WA == null || WB == null) return "n/a";
        int[] g; double best = WorldOS2a5.MetaD(WA, WB, out g); int n = 0, nd = 0;
        foreach (var m in WorldOS2a5.AllMaps()) { double s = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) s += Math.Max(0, WA[i, j] - WB[m[i], m[j]]); s /= 16.0; if (Math.Abs(s - best) < 1e-9) { n++; if (WorldOS2a5.Dihedral(m)) nd++; } }
        return string.Format(CultureInfo.InvariantCulture, "min {0:F4}, maps at the minimum {1} (dihedral {2}), chosen {3}", best, n, nd, string.Join("", g));
    }
    public static string Run(int threads)
    {
        var rows = new string[10];
        System.Threading.Tasks.Parallel.For(0, 10, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads }, s =>
        {
            var w = WorldOS2a5.RunArm(s, 1, 50000);
            var WA = w.MetaphorW(16); var WB = w.MetaphorW(20); var WC = w.MetaphorW(24);
            rows[s] = "  seed " + s + "\r\n    A->B: " + Ties(WA, WB) + "\r\n    A->C: " + Ties(WA, WC) + "\r\n    W_A " + Mat(WA) + "\r\n    W_B " + Mat(WB) + "\r\n    W_C " + Mat(WC);
        });
        return string.Join("\r\n", rows);
    }
}
