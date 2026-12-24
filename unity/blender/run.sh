#!/bin/bash
# 여러 개를 한꺼번에 돌리기: ./run.sh shop.py shop shop_sign ...   (미리 보기는 PV=폴더 를 앞에 붙이기)
B="/c/Program Files/Blender Foundation/Blender 5.3/blender.exe"; L="${LOGS:-${TEMP:-/tmp}/mc_logs}"; mkdir -p "$L"; f=$1; shift; N=${JOBS:-3}
for w in "$@"; do
  while [ "$(jobs -rp | wc -l)" -ge "$N" ]; do sleep .3; done
  ( s=$SECONDS; if [ -n "$PV" ]; then timeout ${T:-300} "$B" -b --factory-startup --python-exit-code 3 --python "$f" -- preview "$w" "$PV/$w.png" > "$L/$w.log" 2>&1; else timeout ${T:-600} "$B" -b --factory-startup --python-exit-code 3 --python "$f" -- "$w" > "$L/$w.log" 2>&1; fi
    c=$?; echo "$w: exit $c, $((SECONDS-s))s $(grep -h '\[kit\]' "$L/$w.log" | tr -d '\r' | tr '\n' ' ')"; [ $c -ne 0 ] && grep -vE 'HIP|^$' "$L/$w.log" | tail -12 ) &
done; wait
