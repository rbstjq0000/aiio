#!/bin/bash
# 게임 둘(SARAM=4면 넷, 여덟까지)을 한꺼번에 켜서 이어 보기. 창은 안 뜸. 먼저 켠 쪽이 방장. 셋째부터는 손님 인자를 같이 쓰고 그림을 안 그림(그래픽 메모리가 모자라서). 사진은 0, 1번 것만
#   ./duri.sh 초 hot글자 나갈폴더 "방장 인자" "손님 인자"      사진은 나갈폴더/0, 나갈폴더/1. 둘 다 저절로 -pan 동네
cd "$(dirname "$0")"; T=$1; B=$2; O=$3; A0=$4; A1=$5; L=${LOCK:-Builds/lock_test}; i=0; while ! mkdir "$L" 2>/dev/null; do sleep 2; i=$((i+1)); [ $i -gt 200 ] && { rm -rf "$L"; i=0; }; done; trap 'rm -rf "$L"' EXIT
rm -rf "$O"; mkdir -p "$O/0" "$O/1"; H=$(pwd -W)
Kyeo() { eval "python -X utf8 quiet.py $2 \"$H/Builds/hot/$B/Iyagi.exe\" -geurim \"$H/Assets/Resources\" -daebon \"$H/Assets/Resources/Iyagi\" -iyagi \"$O/$1\" -logFile \"$O/$1/log.txt\" -screen-width ${W:-960} -screen-height ${HH:-540} -screen-fullscreen 0 $([ -z "$CCKKEO" ] && echo -cctv $1) -pan 동네 $3" > /dev/null 2>&1; }
SA=${SARAM:-2}; for ((k=2;k<SA;k++)); do mkdir -p "$O/$k"; done
Kyeo 0 $T "$A0" & sleep ${TEUM:-5}; for ((k=1;k<SA;k++)); do Kyeo $k $((T - ${TEUM:-5} - k * 2 + 2 + ${DEO:-0})) "$A1 $([ $k -gt 1 ] && echo -batchmode -nographics)" & sleep 2; done; wait
for ((k=0;k<SA;k++)); do echo "== $k"; grep -a "이야기\]\|Exception" "$O/$k/log.txt" | cut -c1-240 | tail -${N:-14}; [ -s "$O/$k/errors.txt" ] && { echo 오류:; head -c 1500 "$O/$k/errors.txt"; }; ls "$O/$k"/*.png 2>/dev/null | wc -l; done
