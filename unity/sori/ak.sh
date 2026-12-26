#!/bin/bash
# 음악 견본을 나눠서 한꺼번에 뽑음: ./ak.sh <나올 폴더(드라이브 이름부터)> [방향,방향] [곡,곡]
PY="/c/Program Files/Blender Foundation/Blender 5.3/5.3/python/bin/python.exe"; D="$(cd "$(dirname "$0")" && pwd -W)"; T="$(mktemp -d)"
for w in $(echo "${2:-ga,na,da}" | tr , ' '); do for k in $(echo "${3:-nori,noeul,hanpan+win+lose}" | tr , ' '); do echo "$w ${k//+/,}"; done; done | xargs -P 5 -L 1 bash -c '"$0" -X utf8 "$1/ak.py" "$2" "$4" "$5" > "$3/$4_$5.txt" 2>&1' "$PY" "$D" "$1" "$T"
cat "$T"/*.txt; rm -r "$T"
