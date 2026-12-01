# World OS: the dedicated Linux machine, design v0.1

*23 November 2026. Written by Claude at Milo's request ("Build the Linux image"), from the plan agreed on 2026-11-22: a dedicated minimal Linux, networking off, the world starting at boot and writing to its own disk, the live USB only as the installer.*

## 1. What was decided, and why

**No custom ISO. The official Debian 13 installer, unmodified, plus a payload folder.**
- The USB stick is "the carriable installer, as any Linux distro", as Milo put it. Debian's own netinst ISO does that job already, and anyone can check it against Debian's published SHA-512 sums. A rebuilt ISO would be ours to trust instead.
- This Windows machine has no Linux build tools (no WSL distribution, Docker or QEMU) and about 8 GB free. A custom ISO could not be built or boot-tested here.
- The human chooses the disk to erase and the passwords during the install. An automated (preseeded) install that erases a disk unasked is the most dangerous thing this design could do, so v0.1 does not do it. A one-stick automated install is a possible v0.2, once v0.1 has worked once by hand.

**Debian, not NixOS.** Both were on the table. Debian's installer can make a minimal system with no network at all, and its plain files are easy to read and audit. NixOS's reproducible configuration is a real advantage, but its installer and package model normally expect a network.

**The world's code is the code that made the results.** `src\WorldOS.cs` is not changed (SHA-256 `a7c5071c…05ef`, the file of the plumbing test and of the sealed stage 1 runs). A new file, `src\WorldMain.cs`, only gives it a command line: `sanity`, `selftest`, `run`, `score`, `platform`. It is compiled with Windows' own C# 5 compiler against the .NET 10 runtime's assemblies, so no SDK is needed. On Linux it runs on the official .NET 10 runtime for linux-x64, unpacked into `/opt/world/dotnet` (no package manager, no network).

## 2. Containment, in layers

1. **No network at install.** Cable unplugged; "Do not configure the network"; no mirror; no SSH server.
2. **Network services disabled and masked** by `install-world.sh` (networking, systemd-networkd, NetworkManager, wpa_supplicant, ModemManager, ssh, avahi).
3. **The world's service has no network even if the machine had one:** `PrivateNetwork=yes`. It also cannot write outside `/var/lib/world`, cannot gain privileges, and sees no devices (`ProtectSystem=strict`, `NoNewPrivileges`, `PrivateDevices`, and the rest in `files\world.service`).
4. **Data leaves only by a person with a USB stick.** There is no other way out.
5. **Jobs are data, not commands.** The queue accepts four job lines (`selftest`, `sanity`, `run UNITS THREADS`, `score JOBNAME`), checks numbers and names, and refuses everything else without running it.

What this does not contain: a person at the keyboard with the root password. That is intended.

## 3. What runs, and how it grows

- `world.service` starts at boot, as the system user `world`, and runs `world-queue.sh`. That script runs one job at a time from `/var/lib/world/queue/`, in name order. Results go to `/var/lib/world/results/<job>/`, console output to `log/<job>.out`, and one line per event to `log/queue.log`.
- The first job, queued by the installer, is the self-test (§4).
- If the machine stops mid-job, the job runs again from the start at the next boot, and this is logged. Stage 1 has no checkpoints, and adding them would change `WorldOS.cs`.
- **The "unlimited" growth Milo meant (the whole disk, runs of weeks) is not in stage 1's code.** Stage 1 is a fixed-length experiment: 30 worlds of 2 × 10⁹ units, about 15 minutes. Open-ended runs need two things that belong to the next stage's code, each pre-registered:
  - a mode with no end time;
  - checkpoints, so a run survives a reboot.

  They will be a new versioned file, not an edit of `WorldOS.cs`.

## 4. The self-test: does the machine make the same worlds?

The Linux machine changes two things at once: the runtime (.NET Framework 4.8 → .NET 10) and the OS, with its maths library (Windows → Linux/glibc). The world's dynamics use `Math.Log`, so in principle a last-digit difference could change a world.

The self-test re-runs the 2026-11-22 plumbing test (30 worlds × 2 × 10⁷ units, made on Windows under .NET Framework, already disclosed in the stage 0–1 design §10b, not scored). It then compares all 90 files with the Windows originals that ship in the payload. Two normalisations, both format only, are applied and reported:
- line endings (CRLF = LF);
- the summary's wall-clock "seconds" column is left out.

Every other character must match.
- **PASS:** that machine's runs can be compared with, and used to check, runs made on Windows.
- **FAIL:** its worlds are valid but different. They must not be pooled with the Windows runs, and the failure is reported, not hidden.

## 5. What has been checked, and what has not

**Checked on this Windows machine, 2026-11-23:**
- **The Linux runtime, downloaded 2026-11-23 20:05 UTC** with Milo's OK, by `fetch-runtime.ps1`:
  - the file is `dotnet-runtime-10.0.7-linux-x64.tar.gz` (35 MB), the same patch as the runtime tested here;
  - its SHA-512 matches Microsoft's releases.json; its SHA-256 is `825c0e34…3f87`;
  - it holds 200 entries, with the `dotnet` host at its root (`downloads\fetch-log.txt`).
- **The payload is complete:** `build-payload.ps1` makes 101 files (35 MB) plus SHA256SUMS. The `.sh` and `.service` files have no CR characters.
- **The runtime change: PASS.** Under .NET 10.0.7 on Windows, the self-test reproduced all 90 plumbing-test files (`results\selftest-windows-net10_2026-11-23\selftest.txt`). The final build was tested at 20:06 UTC; earlier builds gave the same result at 20:00 and 20:04. This is the same code on the same machine, so it checks the .NET Framework → .NET 10 change only.
- **The self-test can fail.** A negative control changes one number in one reference file (`negative-control-selftest.ps1`): 89 of 90, RESULT: FAIL, exit 1, with the file and line named (`results\selftest-negative-control_2026-11-23\`). My first try at this control changed nothing, because the files have only three lines, so that "pass" was empty. The script now refuses to run a tamper that changes nothing.
- **Sanity under .NET 10:** S1–S3, 6 of 6 pass, with the same S2 fingerprints in both runs. Speed is about 0.8–1.4 × 10⁷ units/s per world (`results\sanity-windows-net10_2026-11-23\sanity.txt`).
- **The reference is short:** 2 × 10⁷ units, 2 samples per world, plus the switch logs and the end counts (clock, births, N, gate tests, and so on). A divergence early in a run would almost surely show in the end counts; one that starts later than 2 × 10⁷ units would not be seen. A longer reference is possible: for example, re-running stage 1 itself on both machines, after the seal is lifted.

**Not checked: nothing on Linux has run yet.**
- **The OS change** (glibc's `log`) is tested only by the self-test on the real machine.
- The shell scripts and the systemd unit have not been run or linted: there is no shell here to run them.
- The Debian installer steps in `README-INSTALL.txt` are written from Debian's documented installer, not from a session on the actual machine.
- A minimal Debian is assumed to have the few libraries the .NET runtime needs (glibc, libstdc++, libgcc, zlib) with globalization switched off. If `install-world.sh`'s last check ("platform") fails, that assumption is wrong.

## 6. Still open (Milo's decisions)

1. **Which machine?** Its CPU and cores set the speed: the stage 1 runs took about 15 minutes on 7 threads here.
2. ~~**The download.**~~ Done on 2026-11-23 (§5). 10.0.7 dates from April 2026, and newer patches may exist. It was kept because it matches the tested Windows runtime, and security patches matter less on a machine with no network.
3. **What the machine runs first, after the self-test.** One option is a Linux re-run of stage 1 (a new job, new outputs; the sealed Windows outputs stay sealed). If the self-test passes, the Linux outputs should be byte-identical to the sealed ones apart from line endings and seconds. Checking that would mean comparing hashes, which touches the seal, so it waits for Alisha like the scoring does.
4. **v0.2:** a one-stick automated install (preseed), and the open-ended mode with checkpoints, with the stage 2 code.

## 7. Files

All in `world-os\linux\`:
- `build-payload.ps1`
- `fetch-runtime.ps1`
- `test-payload-windows.ps1`
- `negative-control-selftest.ps1`
- `README-INSTALL.txt`
- `files\install-world.sh`
- `files\world-queue.sh`
- `files\world.service`
- `files\world-status.sh`
- `build\world-os-payload\`, generated; don't edit by hand

The new entry point is `world-os\src\WorldMain.cs`.

## 8. Addendum, 2026-11-28: payload v0.2, stage 1N-L long runs

- **What changed:** the payload now also carries the stage 1N world (`WorldOS1N.cs`, which gained only `partial`) and the long-run code (`WorldOS1NLong.cs`). Design: `world-os\NESS-longrun_design_v0.1_2026-11-28.md`. This is §6.4's "open-ended mode with checkpoints", for the NESS world.
- **New job lines:**
  - `checks1n`;
  - `selftest1n`;
  - `longrun THREADS`: open-ended. It resumes from its own checkpoint after a reboot, and pauses itself with exit 10, waiting for `REVIEWED.txt`.
- **The installer** now queues three self-tests (000, 001, 002). The long run is queued by a person (README part F).
- **Checked on Windows under .NET 10,** 2026-11-28 07:14 UTC: the stage 1 selftest 90/90, selftest1n 22/22, checks1n 5/5. The shell scripts pass `sh -n` (syntax only).
- **Still not checked: nothing has run on Linux,** and the machine is not chosen.
