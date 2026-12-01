#!/bin/sh
# install-world.sh - installs World OS on a fresh, minimal Debian 13 (amd64). Written 2026-11-23.
# Design: world-os/linux/LINUX-IMAGE_design_v0.1_2026-11-23.md
# Run as root from the payload folder (for example from a USB stick):   sh install-world.sh
# It needs no network. It changes only: user "world", /opt/world, /var/lib/world, /usr/local/bin/world-status,
# /etc/systemd/system/world.service, and it disables and masks the network services.
set -eu
HERE=$(cd "$(dirname "$0")" && pwd)
cd "$HERE"
[ "$(id -u)" = "0" ] || { echo "Run this as root (su -, then sh install-world.sh)."; exit 1; }

echo "1/7 Checking every payload file against SHA256SUMS"
sha256sum -c --quiet SHA256SUMS || { echo "Payload check FAILED: a file is damaged or changed. Nothing installed."; exit 1; }
RT=$(ls dotnet/dotnet-runtime-*-linux-x64.tar.gz 2>/dev/null | head -n 1 || true)
[ -n "$RT" ] || { echo "No .NET runtime tarball in dotnet/ (see README-INSTALL.txt). Nothing installed."; exit 1; }

echo "2/7 System user 'world' (no login)"
id world >/dev/null 2>&1 || useradd --system --home-dir /var/lib/world --shell /usr/sbin/nologin world

echo "3/7 Program files in /opt/world"
rm -rf /opt/world.new
install -d -m 0755 /opt/world.new /opt/world.new/dotnet /opt/world.new/bin /opt/world.new/src /opt/world.new/reference
tar -xzf "$RT" -C /opt/world.new/dotnet
cp bin/* /opt/world.new/bin/
cp src/* /opt/world.new/src/
cp -R reference/. /opt/world.new/reference/
cp SHA256SUMS BUILD-INFO.txt /opt/world.new/
install -m 0755 world-queue.sh /opt/world.new/world-queue.sh
chmod -R a+rX,go-w /opt/world.new
if [ -d /opt/world ]; then rm -rf /opt/world.old; mv /opt/world /opt/world.old; fi
mv /opt/world.new /opt/world
install -m 0755 world-status.sh /usr/local/bin/world-status

echo "4/7 Data folders in /var/lib/world (results are kept across reinstalls)"
for d in "" queue running done results log; do install -d -o world -g world -m 0755 "/var/lib/world/$d"; done

echo "5/7 First jobs: the self-tests (does this machine reproduce the Windows worlds, stage 1 and 1N-L?)"
for pair in "000-selftest:selftest" "001-selftest1n:selftest1n" "002-checks1n:checks1n"; do
  jn=${pair%%:*}; jl=${pair#*:}
  if [ ! -e "/var/lib/world/done/$jn.job" ] && [ ! -e "/var/lib/world/queue/$jn.job" ]; then
    echo "$jl" > "/var/lib/world/queue/$jn.job"
    chown world:world "/var/lib/world/queue/$jn.job"
  fi
done
# The long run is NOT queued here: a person queues it after reading the three self-test results (README-INSTALL.txt, part F).

echo "6/7 Network off (the world's own service also runs with PrivateNetwork=yes)"
for u in networking.service systemd-networkd.service systemd-networkd.socket NetworkManager.service \
         wpa_supplicant.service ModemManager.service ssh.service avahi-daemon.service; do
  systemctl disable --now "$u" >/dev/null 2>&1 || true
  systemctl mask "$u" >/dev/null 2>&1 || true
done

echo "7/7 The world service, started at every boot"
install -m 0644 world.service /etc/systemd/system/world.service
systemctl daemon-reload
systemctl enable world.service
/opt/world/dotnet/dotnet /opt/world/bin/world.dll platform || { echo "The .NET runtime does not start on this machine."; exit 1; }

echo
echo "Installed. Reboot now (reboot). After boot three self-tests run first (about 10-30 minutes in all);"
echo "then type: world-status"
