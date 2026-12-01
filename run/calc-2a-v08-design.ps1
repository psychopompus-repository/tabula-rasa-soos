# calc-2a-v08-design.ps1 - the design calculations of STAGE-2_design_v0.8 (2026-11-27). No field and no world: only
#  1. the association statistic S of v0.4 section 1.2 (bias-corrected EMAs of arrival traces, PMI, bounded, shrunk by evidence),
#     computed on the full stage 2a scene schedule (v0.3 section 2: regular 0.6, domain A 0.1, domain B 0.1, domain C 0.1, quiet 0.1),
#     for the forgetting rates alpha = 0.001 (the law's, v0.4) and alpha = 0.0001. For each, from step 5000 to 50000 at every family
#     computation (every 500 steps), by class of pair: how often S > 0, and the 5th, 50th, 95th and 99th percentiles of S;
#     and how often a partner pair would pass closure if a sibling blocks only with S > S_c, for S_c = 0, 0.5, 1.0 (all 26 other concepts).
#     10 schedule seeds. (An earlier version of this script, 03:36 UTC, covered the regular scenes only; its numbers are in the v0.8 design.)
#  2. the phase lock on known answers: two oscillators with total coupling K and mismatch dw settle at psi* = asin(dw/K).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\calc-2a-v08-design.ps1"
# Output: world-os\results\stage2a-v08\design-calcs.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v08"
if (-not (Test-Path $out)) { New-Item -ItemType Directory -Path $out | Out-Null }
$src = @'
using System; using System.Collections.Generic; using System.Text; using System.Globalization; using System.Linq;
public static class SCalc
{
    const double Eps = 1e-4, SBound = 3.0, MEv = 100.0; const int N = 28;
    static long Key(int i, int j) { int a = Math.Min(i, j), b = Math.Max(i, j); return ((long)a << 20) | (long)b; }
    public static readonly string[] Cls = { "partner (o_k, s_k)", "cross (o_k, s_j)", "object-object", "sound-sound", "ring neighbours", "ring opposites", "domain C pairs", "between groups" };
    static int ClassOf(int i, int j)
    {
        if (i > j) { int t = i; i = j; j = t; }
        if (i < 8 && j == i + 8) return 0; if (i < 8 && j >= 8 && j < 16) return 1; if (j < 8) return 2; if (i >= 8 && j < 16) return 3;
        bool ring = (i >= 16 && j < 20) || (i >= 20 && i < 24 && j < 24); if (ring) return ((j - i) % 4 == 2) ? 5 : 4;
        if (i >= 24) return 6; return 7;
    }
    public static void One(int seed, double alpha, int steps, List<double>[] vals, long[] closed, long[] closedChecks)
    {
        var rw = new Random(1000003 * (seed + 1));
        var tau = new double[N]; var pm = new double[N]; var created = new long[N]; for (int i = 0; i < N; i++) created[i] = -1;
        var arr = new List<int>[N]; for (int i = 0; i < N; i++) arr[i] = new List<int>();
        var pp = new Dictionary<long, double>(); var ppt = new Dictionary<long, long>(); var jn = new Dictionary<long, int>();
        int type = 4, obj = -1, snd = -1, start = 0; var seq = new int[5];
        for (long T = 0; T < steps; T++)
        {
            if (T % 50 == 0)
            {
                start = (int)T; double u = rw.NextDouble();
                if (u < 0.6) { type = 0; obj = rw.Next(8); snd = rw.NextDouble() < 0.8 ? 8 + obj : 8 + rw.Next(8); }
                else if (u < 0.7) { type = 1; int st = rw.Next(4); for (int k = 0; k < 5; k++) seq[k] = 16 + (st + k) % 4; }
                else if (u < 0.8) { type = 2; int st = rw.Next(4); for (int k = 0; k < 5; k++) seq[k] = 20 + (st + k) % 4; }
                else if (u < 0.9) { type = 3; for (int k = 0; k < 5; k++) seq[k] = 24 + rw.Next(4); }
                else type = 4;
            }
            var b = new bool[N]; int seg = Math.Min(4, ((int)T - start) / 10);
            if (type == 0) { b[obj] = true; b[snd] = true; } else if (type < 4) b[seq[seg]] = true;
            var arrL = new List<int>(); var nz = new List<int>();
            for (int i = 0; i < N; i++)
            {
                if (b[i] && created[i] < 0) created[i] = T;
                if (created[i] < 0) continue;
                tau[i] = 0.8 * tau[i] + (b[i] ? 1.0 : 0.0); if (tau[i] < 0.01) tau[i] = 0;
                pm[i] = (1 - alpha) * pm[i] + alpha * tau[i];
                if (b[i]) { arr[i].Add((int)T); arrL.Add(i); }
                if (tau[i] > 0) nz.Add(i);
            }
            for (int p = 0; p < arrL.Count; p++) for (int q = p + 1; q < arrL.Count; q++) { long k = Key(arrL[p], arrL[q]); int c; jn.TryGetValue(k, out c); jn[k] = c + 1; }
            for (int p = 0; p < nz.Count; p++) for (int q = p + 1; q < nz.Count; q++)
            {
                int i = nz[p], j = nz[q]; long k = Key(i, j); double v;
                if (pp.TryGetValue(k, out v)) v *= Math.Pow(1 - alpha, T - ppt[k]); else v = 0;
                pp[k] = v + alpha * tau[i] * tau[j]; ppt[k] = T;
            }
            long Tn = T + 1;
            if (Tn % 500 != 0 || Tn < 5000) continue;
            var S = new double[N, N];
            for (int i = 0; i < N; i++) for (int j = i + 1; j < N; j++)
            {
                double s = double.NaN;
                if (created[i] >= 0 && created[j] >= 0)
                {
                    long t0 = Math.Max(created[i], created[j]); long ni = T - created[i] + 1, nj = T - created[j] + 1, nij = T - t0 + 1;
                    double pi = pm[i] / (1 - Math.Pow(1 - alpha, ni)), pj = pm[j] / (1 - Math.Pow(1 - alpha, nj));
                    long k = Key(i, j); double v; if (pp.TryGetValue(k, out v)) v *= Math.Pow(1 - alpha, T - ppt[k]); else v = 0;
                    double pij = v / (1 - Math.Pow(1 - alpha, nij));
                    s = Math.Log((pij + Eps) / (pi * pj + Eps)); if (s > SBound) s = SBound; if (s < -SBound) s = -SBound;
                    int jj; jn.TryGetValue(k, out jj);
                    double m = Count(arr[i], t0) + Count(arr[j], t0) - jj; s *= m / (m + MEv);
                    vals[ClassOf(i, j)].Add(s);
                }
                S[i, j] = s; S[j, i] = s;
            }
            double[] th = { 0.0, 0.5, 1.0 };
            for (int k = 0; k < 8; k++)
            {
                if (created[k] < 0 || created[8 + k] < 0) continue;
                for (int q = 0; q < th.Length; q++)
                {
                    bool ok = true;
                    for (int j = 0; j < N && ok; j++) { if (j == k || j == 8 + k || created[j] < 0) continue; if (S[k, j] > th[q] || S[8 + k, j] > th[q]) ok = false; }
                    closedChecks[q]++; if (ok) closed[q]++;
                }
            }
        }
    }
    static int Count(List<int> l, long t0) { int lo = 0, hi = l.Count; while (lo < hi) { int mid = (lo + hi) / 2; if (l[mid] < t0) lo = mid + 1; else hi = mid; } return l.Count - lo; }
    static double Q(List<double> s, double q) { return s.Count == 0 ? double.NaN : s[Math.Min(s.Count - 1, (int)(q * s.Count))]; }
    public static string Run()
    {
        var IC = CultureInfo.InvariantCulture; var sb = new StringBuilder();
        sb.AppendLine("1. S on the full 2a scene schedule, seeds 0-9, at every 500th step from 5000 to 50000");
        foreach (double a in new[] { 0.001, 0.0001 })
        {
            var vals = new List<double>[Cls.Length]; for (int c = 0; c < Cls.Length; c++) vals[c] = new List<double>();
            var closed = new long[3]; var checks = new long[3];
            for (int s = 0; s < 10; s++) One(s, a, 50000, vals, closed, checks);
            sb.AppendLine(string.Format(IC, "   alpha = {0}: class | S > 0 | percentiles 5, 50, 95, 99 of S", a));
            for (int c = 0; c < Cls.Length; c++)
            {
                var v = vals[c].OrderBy(x => x).ToList(); double pos = v.Count == 0 ? double.NaN : 100.0 * v.Count(x => x > 0) / v.Count;
                sb.AppendLine(string.Format(IC, "     {0,-20} | {1,5:F1} % | {2:F2}, {3:F2}, {4:F2}, {5:F2}", Cls[c], pos, Q(v, 0.05), Q(v, 0.5), Q(v, 0.95), Q(v, 0.99)));
            }
            sb.AppendLine(string.Format(IC, "     a partner pair passes closure (no other concept with S > S_c to either): S_c = 0: {0:F1} %, S_c = 0.5: {1:F1} %, S_c = 1.0: {2:F1} %",
                100.0 * closed[0] / checks[0], 100.0 * closed[1] / checks[1], 100.0 * closed[2] / checks[2]));
        }
        sb.AppendLine("2. The phase lock (two oscillators, total coupling K, mismatch dw): psi* = asin(dw/K), and cos(psi*)");
        foreach (double r in new[] { 0.1, 0.25, 0.35, 0.44, 0.6, 0.8 }) { double psi = Math.Asin(r); sb.AppendLine(string.Format(IC, "   dw/K = {0:F2}: psi* = {1:F1} deg, cos = {2:F3}{3}", r, psi * 180 / Math.PI, Math.Cos(psi), Math.Cos(psi) > 0.9 ? "" : "  (not locked under cos > 0.9)")); }
        return sb.ToString();
    }
}
'@
Add-Type -TypeDefinition $src -Language CSharp -IgnoreWarnings
$text = "Design calculations for stage 2a v0.8 (no field, no world)`r`n" + [SCalc]::Run() + "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + "`r`n"
[IO.File]::WriteAllText((Join-Path $out "design-calcs.txt"), $text, (New-Object Text.UTF8Encoding($false)))
$text
