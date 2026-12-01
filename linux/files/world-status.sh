#!/bin/sh
# world-status - shows what the World OS machine is doing. Written 2026-11-23. Installed to /usr/local/bin.
W=/var/lib/world
echo "== service"; systemctl is-active world.service; systemctl is-enabled world.service
echo "== network (should show only lo, or nothing up)"
if command -v ip >/dev/null 2>&1; then ip -brief link | grep -v '^lo ' | grep ' UP ' || echo "no interface up besides lo"
else echo "'ip' is not installed; check with: ls /sys/class/net ; cat /sys/class/net/*/operstate"; fi
echo "== running"; ls "$W/running" 2>/dev/null
echo "== waiting"; ls "$W/queue" 2>/dev/null
echo "== done (exit codes)"; for f in "$W"/done/*.exit; do [ -e "$f" ] && echo "$(basename "$f" .exit): $(cat "$f")"; done
[ -f "$W/results/000-selftest/selftest.txt" ] && { echo "== self-test"; grep -E '^(Runtime|Files|RESULT)' "$W/results/000-selftest/selftest.txt"; }
[ -f "$W/results/001-selftest1n/selftest1n.txt" ] && { echo "== 1N-L self-test"; grep -E '^(Long-run|RESULT)' "$W/results/001-selftest1n/selftest1n.txt"; }
[ -f "$W/results/002-checks1n/checks1n.txt" ] && { echo "== 1N checks"; grep -E '^Totals' "$W/results/002-checks1n/checks1n.txt"; }
for p in "$W"/results/*/PAUSED.txt; do [ -e "$p" ] && { echo "== PAUSED, waiting for a review: $p"; head -n 6 "$p"; }; done
for g in "$W"/results/*/epochs.csv; do [ -e "$g" ] && { echo "== long run $(dirname "$g")"; tail -n 1 "$(dirname "$g")/progress.txt"; }; done
echo "== last events"; tail -n 8 "$W/log/queue.log" 2>/dev/null
echo "== disk"; df -h "$W" | tail -n 1
echo "== clock (no network, so no time sync: this is the machine's own clock)"; date -u
