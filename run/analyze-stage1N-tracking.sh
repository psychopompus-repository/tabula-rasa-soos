#!/bin/sh
# analyze-stage1N-tracking.sh - stage 1N, descriptive and NOT scored (written 2026-12-06, after scoring, while auditing an article).
# Question: does tracking (the b-fraction following the context) explain H7's failure?
# For each N-A seed and the no-evolution control: the mean median replication time in each context's OWN dwells
# (tL over samples taken in L, tH over samples taken in H; rows 11+), the ratio own-H / own-L, the mean b-fraction rise per H dwell,
# and the occupancy gap H - L (rows 11+, as in analyze-stage1N-context.ps1). Then Spearman's rho between ratio and gap over the 10 seeds.
# Run: sh world-os/run/analyze-stage1N-tracking.sh        Output: world-os/results/stage1N/tracking.txt
cd "$(dirname "$0")/../results/stage1N" || exit 1
{
echo "Stage 1N: tracking and H7 (descriptive, not scored), $(date -u '+%Y-%m-%d %H:%M UTC')"
echo "run | own-L tL | own-H tH | ratio H/L | mean b-rise per H dwell | occupancy gap H-L"
for f in N-A_seed0 N-A_seed1 N-A_seed2 N-A_seed3 N-A_seed4 N-A_seed5 N-A_seed6 N-A_seed7 N-A_seed8 N-A_seed9 N-A_null-mu0_seed0; do
  own=$(awk -F, 'NR>11 && $7!="Infinity" && $8!="Infinity"{n[$19]++; tl[$19]+=$7; th[$19]+=$8} END{printf "%.1f %.1f %.3f", tl["L"]/n["L"], th["H"]/n["H"], (th["H"]/n["H"])/(tl["L"]/n["L"])}' "${f}_samples.csv")
  rise=$(awk -F, 'NR>1{c[NR]=$2; b[NR]=$3} END{for(i=2;i<NR;i++) if(c[i]=="L" && c[i+1]=="H"){s+=b[i+1]-b[i]; n++} if(n) printf "%.3f", s/n; else printf "NA"}' "${f}_switches.csv")
  gap=$(awk -F, 'NR>11{n[$14]++; o[$14]+=$5} END{printf "%.4f", o["H"]/n["H"]-o["L"]/n["L"]}' "${f}_energy.csv")
  echo "$f | $own | $rise | $gap"
done
} > tracking.txt
# Spearman over the 10 evolving seeds (average ranks for ties)
grep "^N-A_seed" tracking.txt | awk -F'|' '{split($2,a," "); r[NR]=a[3]; g[NR]=$4+0; n=NR}
  function rank(v, out,   i,j,c,s){ for(i=1;i<=n;i++){c=0;s=0; for(j=1;j<=n;j++){ if(v[j]<v[i])c++; if(v[j]==v[i])s++ } out[i]=c+(s+1)/2 } }
  END{ rank(r,rr); rank(g,rg); for(i=1;i<=n;i++){mr+=rr[i]; mg+=rg[i]} mr/=n; mg/=n;
       for(i=1;i<=n;i++){sxy+=(rr[i]-mr)*(rg[i]-mg); sxx+=(rr[i]-mr)^2; syy+=(rg[i]-mg)^2}
       printf "Spearman rho (own-context cost ratio H/L vs occupancy gap H-L, 10 N-A seeds) = %.3f\n", sxy/sqrt(sxx*syy) }' >> tracking.txt
cat tracking.txt
# timing of the final snapshot: how far into its dwell the last sample of each N-A seed was taken (added 2026-12-06)
{
echo "Final snapshot timing (N-A): last sample clock; previous switch; share of a mean dwell (5 555 566 units) since it; context; faster in"
for k in 0 1 2 3 4 5 6 7 8 9; do
  s=$(tail -1 N-A_seed${k}_samples.csv | cut -d, -f1)
  line=$(tail -1 N-A_seed${k}_samples.csv | awk -F, '{printf "ctx %s, faster in %s", $19, ($7<$8)?"L":"H"}')
  awk -F, -v s=$s -v k=$k -v l="$line" 'NR>1 && $1<=s {last=$1} END{printf "  seed %d: %d; %d; %.0f%%; %s\n", k, s, last, (s-last)/5555566*100, l}' N-A_seed${k}_switches.csv
done
} >> tracking.txt
tail -11 tracking.txt
