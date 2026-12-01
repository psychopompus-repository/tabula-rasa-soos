// WorldMain.cs - console entry point for World OS on the dedicated Linux machine (and on Windows under .NET).
// Written 2026-11-23. It only CALLS WorldOS.cs (stages 0-1); it changes nothing in it, so the world's code
// is the same file that made the plumbing test and the sealed stage 1 runs.
// Design: world-os\linux\LINUX-IMAGE_design_v0.1_2026-11-23.md
// Build: world-os\linux\build-payload.ps1 (C# 5, compiled against the .NET 10 runtime's assemblies).
//
// Commands (the output folder is created if missing):
//   sanity   <outdir>                    sanity checks S1-S3 plus a speed test -> sanity.txt
//   selftest <outdir> <referencedir>     re-runs the plumbing test (30 runs x 2e7 units) and compares it with the
//                                        reference files made on Windows on 2026-11-22 -> selftest.txt; exit 0 only if equal
//   run      <outdir> <units> <threads>  the 30 stage 1 runs (arms A, B, C x seeds 0-9) -> arm*_seed*.csv, runs.txt
//   score    <outdir>                    scores P1-P7 over existing outputs -> verdicts.txt
//                                        (does NOT check a seal: for the sealed Windows runs use run-stage1.ps1 -ScoreOnly)
//   platform                             prints the runtime and OS, for the logs
// Added 2026-11-28 for stage 1N-L (world-os\NESS-longrun_design_v0.1_2026-11-28.md); these call WorldOS1N.cs + WorldOS1NLong.cs:
//   checks1n   <outdir>                  stage 1N checks N-S1-N-S5 -> checks1n.txt; exit 0 only if 0 fail
//   equiv      <outdir>                  check C1 in one process (checkpoint, restore, run on, against straight) -> equiv.txt
//   selftest1n <outdir> <referencedir>   the 7 registered worlds for 2 epochs of 2.5e7 units, compared with reference files -> selftest1n.txt
//   longrun    <outdir> <threads>        THE open-ended run of the registered set; resumes from its checkpoint; exit 10 = paused
//   longtest   <outdir> <threads> <epochlength> <maxepochs> <flag>   test only, not a queue job: flag none|t1|t2|t3
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public static class WorldMain
{
    static readonly Encoding Utf8 = new UTF8Encoding(false);

    public static int Main(string[] args)
    {
        try
        {
            if (args.Length == 0) { Usage(); return 2; }
            string cmd = args[0];
            if (cmd == "platform") { Console.WriteLine(Platform()); return 0; }
            if (args.Length < 2) { Usage(); return 2; }
            string outDir = Path.GetFullPath(args[1]);
            Directory.CreateDirectory(outDir);
            Directory.SetCurrentDirectory(outDir);
            if (cmd == "sanity")
            {
                string text = Platform() + "\n" + WorldOS.Sanity() + "\nSpeed test (1e8 world time units per arm, seed 9):\n" + WorldOS.Speed(100000000L) + Stamp();
                File.WriteAllText(Path.Combine(outDir, "sanity.txt"), text, Utf8);
                Console.Write(text);
                return text.Contains("0 fail") ? 0 : 1;
            }
            if (cmd == "selftest")
            {
                if (args.Length < 3) { Usage(); return 2; }
                return SelfTest(outDir, Path.GetFullPath(args[2]));
            }
            if (cmd == "run")
            {
                if (args.Length < 4) { Usage(); return 2; }
                long units = long.Parse(args[2], CultureInfo.InvariantCulture);
                int threads = int.Parse(args[3], CultureInfo.InvariantCulture);
                DateTime t0 = DateTime.UtcNow;
                string runs = WorldOS.RunAll(units, outDir, threads);
                runs = "Stage 1 runs, " + units + " world time units each, started " + t0.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) +
                       ", finished " + DateTime.UtcNow.ToString("HH:mm 'UTC'", CultureInfo.InvariantCulture) + "\n" + Platform() + "\n" + runs;
                File.WriteAllText(Path.Combine(outDir, "runs.txt"), runs, Utf8);
                Console.Write(runs);
                return 0;
            }
            if (cmd == "checks1n")
            {
                string text = Platform() + "\n" + WorldOS1N.Checks1N() + Stamp();
                File.WriteAllText(Path.Combine(outDir, "checks1n.txt"), text, Utf8);
                Console.Write(text);
                return text.Contains(" pass, 0 fail.") ? 0 : 1;
            }
            if (cmd == "equiv")
            {
                var sb = new StringBuilder(); sb.Append(Platform() + "\nRandom layout: " + WorldOS1N.RandomLayout() + "\n");
                sb.Append(WorldOS1N.CheckpointEquivalence(0, 2, 0, 0.002, 30000000L) + "\n");
                sb.Append(WorldOS1N.CheckpointEquivalence(0, 3, 1, 0.002, 30000000L) + "\n");
                sb.Append(WorldOS1N.CheckpointEquivalence(0, 2, 1, 0.0, 30000000L) + "\n");
                sb.Append(WorldOS1N.CheckpointEquivalence(1, 2, 3, 0.002, 30000000L) + "\n");
                sb.Append(WorldOS1N.CheckpointEquivalence(2, 2, 4, 0.002, 30000000L) + "\n");
                sb.Append(Stamp());
                File.WriteAllText(Path.Combine(outDir, "equiv.txt"), sb.ToString(), Utf8);
                Console.Write(sb.ToString());
                return sb.ToString().Contains("FAIL") ? 1 : 0;
            }
            if (cmd == "selftest1n")
            {
                if (args.Length < 3) { Usage(); return 2; }
                return SelfTest1N(outDir, Path.GetFullPath(args[2]));
            }
            if (cmd == "longrun")
            {
                if (args.Length < 3) { Usage(); return 2; }
                int threads = int.Parse(args[2], CultureInfo.InvariantCulture);
                Console.WriteLine(Platform());
                return WorldOS1N.LongRun(outDir, threads, new WorldOS1N.LongOptions());
            }
            if (cmd == "longtest")
            {
                if (args.Length < 6) { Usage(); return 2; }
                var o = new WorldOS1N.LongOptions();
                int threads = int.Parse(args[2], CultureInfo.InvariantCulture);
                o.EpochLength = long.Parse(args[3], CultureInfo.InvariantCulture); o.MaxEpochs = long.Parse(args[4], CultureInfo.InvariantCulture);
                o.Horizons = new long[] { 2 };
                string flag = args[5];
                if (flag == "t1") o.TestCorruptAfterEpoch1 = true;
                else if (flag == "t2") o.DiskMinBytes = long.MaxValue;
                else if (flag == "t3") { o.T3RelaxRounds = 0.0; o.T3Epochs = 2; }
                else if (flag != "none") { Usage(); return 2; }
                Console.WriteLine(Platform() + "; TEST run, flag " + flag);
                return WorldOS1N.LongRun(outDir, threads, o);
            }
            if (cmd == "score")
            {
                string v = WorldOS.Score(outDir);
                File.WriteAllText(Path.Combine(outDir, "verdicts.txt"), v, Utf8);
                Console.Write(v);
                return 0;
            }
            Usage(); return 2;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("world: " + e);
            return 3;
        }
    }

    static void Usage()
    {
        Console.Error.WriteLine("usage: world sanity <outdir> | selftest <outdir> <referencedir> | run <outdir> <units> <threads> | score <outdir> | platform");
        Console.Error.WriteLine("       world checks1n <outdir> | equiv <outdir> | selftest1n <outdir> <referencedir> | longrun <outdir> <threads>");
        Console.Error.WriteLine("       world longtest <outdir> <threads> <epochlength> <maxepochs> none|t1|t2|t3   (test only)");
    }

    // The 1N-L self-test: the registered 7 worlds for 2 epochs of 2.5e7 units, against reference files made on Windows under .NET 10.
    // Compared after two format-only normalisations: line endings, and epochs.csv's last column ("seconds", wall-clock time).
    public static readonly string[] SelfTest1NFiles = BuildSelfTest1NFiles();
    static string[] BuildSelfTest1NFiles()
    {
        var l = new List<string>();
        foreach (var w in WorldOS1N.RegisteredSet()) foreach (string k in new[] { "samples", "energy", "switches" }) l.Add(w.Name + "_" + k + ".csv");
        l.Add("epochs.csv"); return l.ToArray();
    }
    static int SelfTest1N(string outDir, string refDir)
    {
        var sb = new StringBuilder();
        sb.Append("World OS 1N-L self-test: the 7 registered worlds, 2 epochs of 2.5e7 units, compared with the reference.\n" + Platform() + "\nReference: " + refDir + "\n");
        DateTime t0 = DateTime.UtcNow;
        var o = new WorldOS1N.LongOptions(); o.EpochLength = 25000000L; o.MaxEpochs = 2; o.Horizons = new long[0];
        int rc = WorldOS1N.LongRun(outDir, Math.Max(1, Environment.ProcessorCount - 1), o);
        int same = 0, differ = 0, missing = 0; var notes = new List<string>();
        foreach (string name in SelfTest1NFiles)
        {
            string a = Path.Combine(refDir, name), b = Path.Combine(outDir, name);
            if (!File.Exists(a) || !File.Exists(b)) { missing++; notes.Add("MISSING " + name); continue; }
            bool drop = name == "epochs.csv";
            string ta = Norm(File.ReadAllText(a, Utf8), drop), tb = Norm(File.ReadAllText(b, Utf8), drop);
            if (ta == tb) same++; else { differ++; notes.Add("DIFFERENT " + name + FirstDiff(ta, tb)); }
        }
        int n = SelfTest1NFiles.Length;
        sb.Append(string.Format(CultureInfo.InvariantCulture, "Long-run exit code {0}. Files identical after normalisation: {1} of {2}; different: {3}; missing: {4}.\n", rc, same, n, differ, missing));
        foreach (string s in notes) sb.Append("  " + s + "\n");
        bool ok = same == n && rc == 0;
        sb.Append(ok ? "RESULT: PASS. This machine reproduces the 1N-L reference worlds.\n"
                     : "RESULT: FAIL. This machine does not reproduce the 1N-L reference worlds; its long runs are valid worlds but not comparable with Windows runs.\n");
        sb.Append("Started " + t0.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) + ". " + Stamp());
        File.WriteAllText(Path.Combine(outDir, "selftest1n.txt"), sb.ToString(), Utf8);
        Console.Write(sb.ToString());
        return ok ? 0 : 1;
    }

    static string Platform()
    {
        return "Runtime: " + RuntimeInformation.FrameworkDescription + "; OS: " + RuntimeInformation.OSDescription +
               "; arch: " + RuntimeInformation.ProcessArchitecture + "; cores: " + Environment.ProcessorCount;
    }

    static string Stamp() { return "Run at " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) + "\n"; }

    // The plumbing test of 2026-11-22 (design section 10b): all 30 cells at 2e7 units, made on Windows with
    // .NET Framework 4.8 (PowerShell Add-Type). Re-running it here tests whether this runtime and OS give the
    // same worlds. Compared after two format-only normalisations, both stated in the report:
    //   (1) line endings: CRLF and LF count as the same (StringBuilder.AppendLine uses the OS's newline);
    //   (2) the summary's last column, "seconds", is wall-clock time and is left out.
    // Everything else must be identical, character for character.
    static int SelfTest(string outDir, string refDir)
    {
        var sb = new StringBuilder();
        sb.Append("World OS self-test: re-run of the 2026-11-22 plumbing test, compared with the Windows reference.\n");
        sb.Append(Platform() + "\n");
        sb.Append("Reference: " + refDir + "\n");
        DateTime t0 = DateTime.UtcNow;
        WorldOS.RunAll(20000000L, outDir, Math.Max(1, Environment.ProcessorCount - 1));
        int same = 0, differ = 0, missing = 0;
        var notes = new List<string>();
        foreach (string arm in WorldOS.ArmNames)
            for (int seed = 0; seed < 10; seed++)
                foreach (string kind in new[] { "samples", "switches", "summary" })
                {
                    string name = "arm" + arm + "_seed" + seed + "_" + kind + ".csv";
                    string a = Path.Combine(refDir, name), b = Path.Combine(outDir, name);
                    if (!File.Exists(a) || !File.Exists(b)) { missing++; notes.Add("MISSING " + name); continue; }
                    string ta = Norm(File.ReadAllText(a, Utf8), kind == "summary"), tb = Norm(File.ReadAllText(b, Utf8), kind == "summary");
                    if (ta == tb) same++;
                    else { differ++; notes.Add("DIFFERENT " + name + FirstDiff(ta, tb)); }
                }
        sb.Append(string.Format(CultureInfo.InvariantCulture, "Files identical after normalisation: {0} of 90; different: {1}; missing: {2}.\n", same, differ, missing));
        foreach (string n in notes) sb.Append("  " + n + "\n");
        bool ok = same == 90;
        sb.Append(ok ? "RESULT: PASS. This machine reproduces the Windows worlds; its runs can be compared with runs made there.\n"
                     : "RESULT: FAIL. This machine does not reproduce the Windows worlds. Its runs are still valid worlds, but they are NOT\n" +
                       "the same worlds as those made on Windows, and must not be pooled with them or used to check them.\n");
        sb.Append("Started " + t0.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) + ". " + Stamp());
        File.WriteAllText(Path.Combine(outDir, "selftest.txt"), sb.ToString(), Utf8);
        Console.Write(sb.ToString());
        return ok ? 0 : 1;
    }

    static string Norm(string t, bool dropLastColumn)
    {
        t = t.Replace("\r\n", "\n");
        if (!dropLastColumn) return t;
        var outLines = new List<string>();
        foreach (string line in t.Split('\n'))
        {
            int k = line.LastIndexOf(',');
            outLines.Add(k < 0 ? line : line.Substring(0, k));
        }
        return string.Join("\n", outLines.ToArray());
    }

    static string FirstDiff(string a, string b)
    {
        string[] la = a.Split('\n'), lb = b.Split('\n');
        int n = Math.Min(la.Length, lb.Length);
        for (int i = 0; i < n; i++)
            if (la[i] != lb[i]) return " (first at line " + (i + 1) + ": reference \"" + Cut(la[i]) + "\" vs here \"" + Cut(lb[i]) + "\")";
        return " (line counts " + la.Length + " vs " + lb.Length + ")";
    }

    static string Cut(string s) { return s.Length <= 120 ? s : s.Substring(0, 120) + "..."; }
}
