WORLD OS - INSTALLING THE DEDICATED MACHINE (v0.1, 2026-11-23)
================================================================
Design and reasons: world-os/linux/LINUX-IMAGE_design_v0.1_2026-11-23.md
Not yet tried on a real machine. If a step does not match what you see, stop and note what you saw.

WHAT YOU NEED
- The machine for the world: any 64-bit PC (x86-64), 2+ cores, 4+ GB RAM. ITS DISK WILL BE ERASED.
- USB stick 1 (1 GB+): the official Debian installer. Nothing on it is changed by us.
- USB stick 2 (any size, FAT32 or exFAT): the World OS payload. (Or reuse stick 1 after the install.)

A. ON WINDOWS: MAKE THE TWO STICKS
 1. Download the Debian 13 "netinst" ISO for amd64 from https://www.debian.org/CD/netinst/
    and SHA512SUMS from the same folder. Check it in PowerShell:
        Get-FileHash .\debian-13.*-amd64-netinst.iso -Algorithm SHA512
    The hash must equal the ISO's line in SHA512SUMS.
 2. Write the ISO to stick 1 with Rufus (choose "DD Image mode" when it asks) or balenaEtcher.
 3. Run world-os\linux\fetch-runtime.ps1, then world-os\linux\build-payload.ps1.
    BUILD-INFO.txt must NOT say "MISSING".
 4. Copy the whole folder world-os\linux\build\world-os-payload to stick 2.

B. ON THE WORLD MACHINE: INSTALL DEBIAN (no network, ever)
 1. Unplug the network cable. (If you can, also switch the network card off in the BIOS.)
    In the BIOS, optionally set "Restore on AC power loss" = On, so the world restarts after a power cut.
 2. Boot from stick 1. Choose "Install" (the text one is fine).
 3. Network: "Do not configure the network at this time". Hostname: world. Domain: empty.
 4. Root password and your user: your choice. Write them down somewhere safe; nobody else has them.
 5. Partitioning: "Guided - use entire disk" -> the machine's INTERNAL disk (not the USB stick!)
    -> "All files in one partition" -> "Finish" -> "Yes". This erases that disk.
 6. "Scan extra installation media?" No. "Use a network mirror?" No.
 7. Software selection: untick EVERYTHING (desktop, GNOME, SSH server, standard system utilities).
 8. Install GRUB to the internal disk. Remove the stick and reboot.

C. INSTALL WORLD OS
 1. Log in as root (or log in as your user and type: su -).
 2. Plug in stick 2 and find it:            lsblk
    (usually sdb1; the internal disk is sda or nvme0n1)
 3. mount /dev/sdb1 /mnt
    cd /mnt/world-os-payload
    sh install-world.sh
 4. It must end with "Installed." Then:     cd / ; umount /mnt ; reboot

D. AFTER BOOT
 - The world starts by itself. Its first jobs are three self-tests (10-30 minutes in all). Check with:
       world-status
 - "RESULT: PASS" = this machine makes exactly the same worlds as Windows did.
   "RESULT: FAIL" = it makes valid but different worlds; do not mix its runs with the Windows runs.
 - Add a job (as root). Example, the stage 1 runs on this machine, 4 threads:
       echo "run 2000000000 4" > /var/lib/world/queue/010-stage1-linux.job
   Jobs run one after another in name order. Allowed lines: selftest | sanity | run UNITS THREADS | score JOBNAME
   | checks1n | selftest1n | longrun THREADS  (the last three added 2026-11-28; see F)
 - Copy results out (as root), with a stick plugged in:
       mount /dev/sdb1 /mnt ; cp -r /var/lib/world/results /var/lib/world/log /mnt/ ; umount /mnt
 - The machine has no network, so its clock is never corrected. Times in its logs are its own clock (UTC).

F. THE LONG RUN (stage 1N-L, added 2026-11-28; design world-os/NESS-longrun_design_v0.1_2026-11-28.md)
 - First read the three self-tests with world-status. All three should say PASS:
   "self-test" (stage 1, 90 files), "1N-L self-test" (22 files) and "1N checks" (5 pass, 0 fail).
   If a self-test FAILS, the long run is still a valid world but not comparable with Windows runs: note it.
 - Start it (as root). The number is the threads: use the machine's cores minus 1, at most 7:
       echo "longrun 3" > /var/lib/world/queue/100-longrun.job
       chown world:world /var/lib/world/queue/100-longrun.job
   It has NO END TIME. While it runs, no other job runs. Its folder: /var/lib/world/results/100-longrun/
   (progress.txt = one line per epoch; epochs.csv; the three csv files per world; checkpoint.bin; HORIZON_E*.txt).
 - Stop it at any time:  systemctl stop world   (it resumes from its last checkpoint at the next start or boot;
   at most one epoch of work is lost). Start again:  systemctl start world
 - IT CAN PAUSE ITSELF (welfare protocol v0.1, section 4.2). world-status then shows "PAUSED, waiting for a review".
   Read results/100-longrun/PAUSED.txt (the trigger and the readouts) and the last rows of epochs.csv.
   Decide in writing: resume, resume with a change, or end. To resume:
       echo "Reviewed <date>: <decision and why>" > /var/lib/world/results/100-longrun/REVIEWED.txt
       echo "longrun 3" > /var/lib/world/queue/100-longrun.job ; chown world:world /var/lib/world/queue/100-longrun.job
   Nothing is ever deleted: PAUSED.txt and REVIEWED.txt are kept, renamed with the time.
 - Copy results out as in D. The checkpoints (checkpoint*.bin, archive/) are the worlds' state: keep them on the
   machine or a private stick; they never go to GitHub.

E. IF SOMETHING GOES WRONG
 - "Payload check FAILED": the copy on stick 2 is damaged. Copy the folder again.
 - "No .NET runtime tarball": step A3 was skipped (BUILD-INFO.txt says MISSING).
 - The service log:   journalctl -u world.service -n 50
