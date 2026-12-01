// NessToy.cs - World OS, NESS base layer: the toy checks TN1-TN6 (design v0.1, section 7b, registered 2026-11-28 04:05 UTC).
// Known answers only: each check compares an estimator on a simulated run with an exact value.
// C# 5 (compiled by Windows PowerShell's Add-Type); no external libraries. Run via world-os\run\run-ness-toy.ps1.
using System;
using System.Text;

public static class NessToy
{
    static double Gauss(Random r) { double u1 = 1.0 - r.NextDouble(), u2 = r.NextDouble(); return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2); }
    static int Poisson(Random r, double lam) { if (lam <= 0) return 0; double L = Math.Exp(-lam), p = 1.0; int k = 0; do { k++; p *= r.NextDouble(); } while (p > L); return k - 1; }
    static string Verdict(bool ok) { return ok ? "PASS" : "FAIL"; }
    static string F(double x) { return x.ToString("G6", System.Globalization.CultureInfo.InvariantCulture); }

    // TN1: 3-state ring, rates kf = 2 (s -> s+1), kb = 0.5 (s -> s-1); fine and coarse-grained entropy production
    public static string TN1(int seed)
    {
        var r = new Random(seed);
        double kf = 2.0, kb = 0.5, ktot = kf + kb, T = 1e5, t = 0, s = 0; int st = 0;
        long nAB = 0, nBA = 0;
        while (true)
        {
            double w = -Math.Log(1.0 - r.NextDouble()) / ktot;
            if (t + w > T) break;
            t += w;
            int nx;
            if (r.NextDouble() < kf / ktot) { nx = (st + 1) % 3; s += Math.Log(kf / kb); } else { nx = (st + 2) % 3; s -= Math.Log(kf / kb); }
            bool inA = st != 2, nxA = nx != 2;
            if (inA && !nxA) nAB++; if (!inA && nxA) nBA++;
            st = nx;
        }
        double exact = 3 * 0.5 * Math.Log(4.0), sig = s / T;
        double sigc = (nAB > 0 && nBA > 0) ? (nAB - nBA) * Math.Log((double)nAB / nBA) / T : double.NaN;
        bool okA = Math.Abs(sig - exact) / exact < 0.03, okB = Math.Abs(sigc) < 0.02;
        return "TN1a  3-state ring: exact sigma = " + F(exact) + ", estimate = " + F(sig) + "  (rel. err " + F((sig - exact) / exact) + ")  " + Verdict(okA) + "\r\n"
             + "TN1b  coarse {0,1}|{2}: n_AB = " + nAB + ", n_BA = " + nBA + ", sigma_c = " + F(sigc) + " (must be |.| < 0.02)  " + Verdict(okB) + "\r\n";
    }

    // TN2: free noisy rotor
    public static string TN2(int seed)
    {
        var r = new Random(seed);
        double om = 2 * Math.PI / 20.0, D = 0.05, dt = 0.01, T = 1e4; long n = (long)(T / dt); double th = 0, sq = Math.Sqrt(2 * D * dt);
        for (long i = 0; i < n; i++) th += om * dt + sq * Gauss(r);
        double exact = om * om / D, sig = om * th / (D * T);
        bool ok = Math.Abs(sig - exact) / exact < 0.03;
        return "TN2   free rotor: exact sigma = " + F(exact) + ", estimate = " + F(sig) + "  (rel. err " + F((sig - exact) / exact) + ")  " + Verdict(ok) + "\r\n";
    }

    // exact stationary current for V(x) = -2K cos x - F x on a ring of length 2*pi, diffusion D (midpoint double quadrature)
    public static double ExactCurrent(double F_, double K, double D, int N)
    {
        double L = 2 * Math.PI, h = L / N, sum = 0;
        for (int i = 0; i < N; i++)
        {
            double x = (i + 0.5) * h, Vx = -2 * K * Math.Cos(x) - F_ * x;
            for (int j = 0; j < N; j++)
            {
                double y = x + (j + 0.5) * h, Vy = -2 * K * Math.Cos(y) - F_ * y;
                sum += Math.Exp((Vy - Vx) / D);
            }
        }
        sum *= h * h;
        return D * (1 - Math.Exp(-L * F_ / D)) / sum;
    }

    // TN3: Adler pair, relative phase; one case
    static string TN3Case(string name, double dw, double K, double Dp, int seed, bool drifting)
    {
        var r = new Random(seed);
        double dt = 0.01, T = 1e5; long n = (long)(T / dt); double psi = 0, sq = Math.Sqrt(2 * Dp * dt);
        for (long i = 0; i < n; i++) psi += (dw - 2 * K * Math.Sin(psi)) * dt + sq * Gauss(r);
        double sig = (dw * psi + 2 * K * (Math.Cos(psi) - Math.Cos(0.0))) / (Dp * T);
        double J = ExactCurrent(dw, K, Dp, 2000), exact = J * 2 * Math.PI * dw / Dp, free = dw * dw / Dp;
        var sb = new StringBuilder();
        sb.Append("TN3   " + name + ": exact J = " + F(J) + ", exact sigma = " + F(exact) + ", estimate = " + F(sig));
        bool ok;
        if (drifting)
        {
            double Jdet = Math.Sqrt(dw * dw - 4 * K * K) / (2 * Math.PI);
            bool okS = Math.Abs(sig - exact) / exact < 0.05, okJ = Math.Abs(J - Jdet) / Jdet < 0.10;
            sb.Append("  (rel. err " + F((sig - exact) / exact) + "); J vs deterministic limit " + F(Jdet) + " (rel. " + F((J - Jdet) / Jdet) + ")");
            ok = okS && okJ;
        }
        else
        {
            ok = Math.Abs(sig - exact) < 0.01 * free;
            sb.Append("  (|diff| = " + F(Math.Abs(sig - exact)) + ", limit 1% of free-rotor " + F(free) + " = " + F(0.01 * free) + ")");
        }
        sb.Append("  " + Verdict(ok) + "\r\n");
        return sb.ToString();
    }
    public static string TN3(int seed)
    {
        return TN3Case("drifting (dw=0.1)", 0.1, 0.02, 0.002, seed, true) + TN3Case("locked (dw=0.03)", 0.03, 0.02, 0.002, seed + 1, false);
    }

    // TN4: gradient drive in steady state
    public static string TN4(int seed)
    {
        var r = new Random(seed);
        double D = 0.3, dt = 0.005, T = 2e4; long n = (long)(T / dt); double x = 0, sq = Math.Sqrt(2 * D * dt);
        Func<double, double> U = z => z * z * z * z / 4 - z * z / 2;
        double x0 = x;
        for (long i = 0; i < n; i++) x += (-(x * x * x) + x) * dt + sq * Gauss(r);
        double sig = -(U(x) - U(x0)) / (D * T);
        bool ok = Math.Abs(sig) < 0.01;
        return "TN4   gradient drive: exact sigma = 0, estimate = " + F(sig) + "  " + Verdict(ok) + "\r\n";
    }

    // TN5: mean lifetime of an OU process killed at |x| >= a, started at 0
    public static string TN5(int seed)
    {
        double D = 0.3, a = 1.5; int N = 200000; double h = a / N, inner = 0, outer = 0;
        for (int i = 0; i < N; i++)
        {
            double y = (i + 0.5) * h;
            inner += Math.Exp(-y * y / (2 * D)) * h;          // cumulative inner integral, midpoint
            outer += Math.Exp(y * y / (2 * D)) * (inner - 0.5 * Math.Exp(-y * y / (2 * D)) * h) * h;
        }
        double exact = outer / D;
        var r = new Random(seed);
        int W = 4000; double dt = 2e-4, sq = Math.Sqrt(2 * D * dt), sum = 0;
        for (int w = 0; w < W; w++)
        {
            double x = 0, t = 0;
            while (Math.Abs(x) < a) { x += -x * dt + sq * Gauss(r); t += dt; }
            sum += t;
        }
        double est = sum / W;
        bool ok = Math.Abs(est - exact) / exact < 0.05;
        return "TN5   killed OU: exact mean lifetime = " + F(exact) + ", estimate = " + F(est) + "  (rel. err " + F((est - exact) / exact) + ")  " + Verdict(ok) + "\r\n";
    }

    // TN6: maintenance factor of a store with upkeep; exact by absorbing Markov chain
    static int StoreStep(int e, int k, int cap) { int v = e + k; if (v > cap) v = cap; return v - 1; }
    public static double ExactPersist(double lam, int e0, int cap)
    {
        int n = cap + 1;                                       // states 0..cap; absorbing when the next value < 0
        var A = new double[n, n + 1];
        int kmax = 60; var pk = new double[kmax + 1]; pk[0] = Math.Exp(-lam);
        for (int k = 1; k <= kmax; k++) pk[k] = pk[k - 1] * lam / k;
        for (int e = 0; e < n; e++)
        {
            A[e, e] += 1.0; A[e, n] = 1.0;                      // h(e) - sum_k p_k h(e') = 1
            for (int k = 0; k <= kmax; k++) { int v = StoreStep(e, k, cap); if (v >= 0) A[e, v] -= pk[k]; }
        }
        for (int c = 0; c < n; c++)                             // Gauss-Jordan with partial pivoting
        {
            int p = c; for (int i = c + 1; i < n; i++) if (Math.Abs(A[i, c]) > Math.Abs(A[p, c])) p = i;
            for (int j = 0; j <= n; j++) { double t = A[c, j]; A[c, j] = A[p, j]; A[p, j] = t; }
            for (int i = 0; i < n; i++) if (i != c) { double f = A[i, c] / A[c, c]; for (int j = c; j <= n; j++) A[i, j] -= f * A[c, j]; }
        }
        return A[e0, n] / A[e0, e0];
    }
    static double SimLife(Random r, double lam, int e0, int cap)
    {
        int e = e0; long t = 0;
        while (true) { t++; int v = StoreStep(e, Poisson(r, lam), cap); if (v < 0) return t; e = v; }
    }
    public static string TN6(int seed)
    {
        int e0 = 10, cap = 20; double lam = 0.9;
        double persistExact = ExactPersist(lam, e0, cap), relaxExact = 11, Mexact = Math.Log(persistExact / relaxExact);
        var r = new Random(seed);
        double sp = 0; for (int i = 0; i < 20000; i++) sp += SimLife(r, lam, e0, cap);
        double sr = 0; for (int i = 0; i < 1000; i++) sr += SimLife(r, 0.0, e0, cap);
        double tp = sp / 20000, tr = sr / 1000, M = Math.Log(tp / tr);
        bool ok = Math.Abs(M - Mexact) / Mexact < 0.03;
        return "TN6   store with upkeep: exact tau_persist = " + F(persistExact) + ", tau_relax = " + F(relaxExact) + ", M = " + F(Mexact)
             + "; estimates " + F(tp) + ", " + F(tr) + ", M = " + F(M) + "  (rel. err " + F((M - Mexact) / Mexact) + ")  " + Verdict(ok) + "\r\n";
    }

    public static string RunAll(int seed)
    {
        var sb = new StringBuilder();
        sb.Append("NESS toy checks TN1-TN6 (design v0.1 section 7b), base seed " + seed + "\r\n\r\n");
        sb.Append(TN1(seed)); sb.Append(TN2(seed + 10)); sb.Append(TN3(seed + 20)); sb.Append(TN4(seed + 30)); sb.Append(TN5(seed + 40)); sb.Append(TN6(seed + 50));
        return sb.ToString();
    }
}
