#!/bin/sh
# world-queue.sh - the World OS job loop. Run by world.service as user "world". Written 2026-11-23.
# A job is a one-line text file in /var/lib/world/queue/NAME.job. Jobs run one at a time, in name order.
# Allowed lines (anything else is refused, never executed):
#   selftest                     re-run the 2026-11-22 plumbing test and compare with the Windows reference
#   sanity                       sanity checks S1-S3 and a speed test
#   run UNITS THREADS            the 30 stage 1 runs, UNITS world time units each (stage 1 used 2000000000)
#   score JOBNAME                score P1-P7 over the outputs of an earlier "run" job
# Added 2026-11-28 for stage 1N-L (world-os/NESS-longrun_design_v0.1_2026-11-28.md):
#   checks1n                     the stage 1N checks N-S1-N-S5 on this machine
#   selftest1n                   the 7 long-run worlds for 2 short epochs, compared with the Windows .NET 10 reference
#   longrun THREADS              THE open-ended run (no end time). It resumes from its own checkpoint after a reboot.
#                                Exit 10 = it PAUSED ITSELF (see results/NAME/PAUSED.txt). To go on: a person reviews,
#                                writes results/NAME/REVIEWED.txt with the decision, and queues the same job name again.
# Output of job NAME: /var/lib/world/results/NAME/ ; console output: /var/lib/world/log/NAME.out ;
# exit code: /var/lib/world/done/NAME.exit ; one line per event: /var/lib/world/log/queue.log
set -u
W=/var/lib/world
DOTNET=/opt/world/dotnet/dotnet
DLL=/opt/world/bin/world.dll
REF=/opt/world/reference/plumbing-test_2026-11-22
REF1N=/opt/world/reference/longrun-selftest_2026-11-28
log() { echo "$(date -u '+%Y-%m-%d %H:%M:%S UTC') $*" >> "$W/log/queue.log"; }
isnum() { case "$1" in ''|*[!0-9]*) return 1;; *) return 0;; esac; }
isname() { case "$1" in ''|*[!A-Za-z0-9._-]*|.*) return 1;; *) return 0;; esac; }

# A job left in running/ means the machine stopped during it. Stage 1 has no checkpoints, so it starts again from zero;
# a longrun job resumes from its last checkpoint (at most one epoch is lost).
for j in "$W"/running/*.job; do
  [ -e "$j" ] || continue
  log "interrupted earlier, will run again from the start: $(basename "$j")"
  mv "$j" "$W/queue/"
done
log "queue started ($("$DOTNET" "$DLL" platform 2>&1))"

while :; do
  j=$(ls "$W"/queue/ 2>/dev/null | grep '\.job$' | sort | head -n 1)
  if [ -z "$j" ]; then sleep 60; continue; fi
  name=${j%.job}
  mv "$W/queue/$j" "$W/running/$j"
  if ! isname "$name"; then log "REFUSED $j: bad name"; mv "$W/running/$j" "$W/done/$j"; echo 2 > "$W/done/$name.exit"; continue; fi
  out="$W/results/$name"
  set -f   # no filename expansion of the job's words
  # shellcheck disable=SC2046
  set -- $(head -n 1 "$W/running/$j" | tr -d '\r')
  set +f
  args=""
  case "${1:-}" in
    selftest) [ $# -eq 1 ] && args="selftest $out $REF" ;;
    sanity)   [ $# -eq 1 ] && args="sanity $out" ;;
    run)      [ $# -eq 3 ] && isnum "$2" && isnum "$3" && args="run $out $2 $3" ;;
    score)    [ $# -eq 2 ] && isname "$2" && [ -d "$W/results/$2" ] && args="score $W/results/$2" ;;
    checks1n) [ $# -eq 1 ] && args="checks1n $out" ;;
    selftest1n) [ $# -eq 1 ] && args="selftest1n $out $REF1N" ;;
    longrun)  [ $# -eq 2 ] && isnum "$2" && [ "$2" -ge 1 ] && [ "$2" -le 256 ] && args="longrun $out $2" ;;
  esac
  if [ -z "$args" ]; then
    log "REFUSED $j: not an allowed job line: $*"
    mv "$W/running/$j" "$W/done/$j"; echo 2 > "$W/done/$name.exit"; continue
  fi
  log "start $j: $*"
  rc=0
  # $args holds only fixed words, checked numbers and checked names, so splitting it is safe
  # shellcheck disable=SC2086
  nice -n 5 "$DOTNET" "$DLL" $args > "$W/log/$name.out" 2>&1 || rc=$?
  mv "$W/running/$j" "$W/done/$j"
  echo "$rc" > "$W/done/$name.exit"
  if [ "$rc" -eq 10 ]; then log "PAUSED $j: exit 10; it waits for a review (see $out/PAUSED.txt; to go on, write $out/REVIEWED.txt and queue $j again)"
  else log "end $j: exit $rc"; fi
done
