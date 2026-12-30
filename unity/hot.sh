#!/bin/bash
# 코드만 고쳤을 때 유니티 안 켜고 10초 만에 켜 보기. 이야기 파일(./shot.sh iyagi -)을 한 번 뽑아 둔 다음부터 됨
#   ./hot.sh a                                                     묶어서 끼우기만. Builds/hot/a/Iyagi.exe
#   ./hot.sh a 70 -pan 과자 -skill .6 -jjik 4 -jang 1200            끼우고 그 놀이만 켜서 이어 찍기. 낱장은 Builds/hot/a_찍음/jj_*.jpg(초당 15장)
#   ./hot.sh a 100 -pan 과자 -skill .3 -beon 8 -ppalli -batchmode -nographics      창 없이 여러 판. 판마다 요약 한 줄
#   -jeong "Gwaja.hard=.5;Gwaja.kind=1"                             놀이 숫자(static 칸) 바꿔 보기
#   JAK=폴더                                                        그 폴더 cs를 같은 이름 대신 씀. 여럿이 따로 고칠 때
# 못 하는 것: 장면, 모델, 그림, 셰이더가 바뀐 것. 그림은 -geurim Assets/Resources를 저절로 붙여서 png는 바로 보임. 모아 보기는 moa.py
cd "$(dirname "$0")"; H=$(pwd -W); N=$1; shift; SRC="Builds/이야기"; D="Builds/hot/$N"; [ -e "$SRC/Iyagi.exe" ] || { echo "이야기 파일이 없음. ./shot.sh iyagi - 부터"; exit 1; }
# 큰 파일은 하드링크라 자리를 안 먹음. 그 안의 파일을 바로 덮어쓰면 원본이 바뀌니 지우고 새로 쓸 것
if [ ! -e "$D/Iyagi.exe" ] || [ "$SRC/Iyagi_Data/data.unity3d" -nt "$D/stamp" ]; then rm -rf "$D"; mkdir -p "$D/Iyagi_Data"; for f in "$SRC"/*; do case "$(basename "$f")" in *.jpg|*BackUp*|Iyagi_Data) ;; *) cp -rl "$f" "$D/";; esac; done; for f in "$SRC/Iyagi_Data"/*; do [ "$(basename "$f")" = Managed ] && cp -r "$f" "$D/Iyagi_Data/" || cp -rl "$f" "$D/Iyagi_Data/"; done; touch "$D/stamp"; fi
E="C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data"; C=$(ls -d "$E"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll | head -1); O="Builds/hot/tmp_$N"; mkdir -p "$O"; A=$(grep -l "define:IYAGI" Library/Bee/artifacts/*.dag/Assembly-CSharp.rsp | xargs grep -L "UNITY_EDITOR$" | head -1); [ -n "$A" ] || { echo "묶는 설정이 없음. ./shot.sh iyagi - 부터"; exit 1; }
grep -vE '^[-/](out|refout|analyzer|additionalfile)|^"?Assets/' "$A" > "$O/a.rsp"; find Assets -name '*.cs' | grep -v '/Editor/' | grep -v TextMesh | LC_ALL=C sort > "$O/s.txt"
# 차례를 유니티랑 똑같이(글자 차례) 둘 것. 나눠 쓴 클래스(partial)는 차례가 바뀌면 장면에 적힌 값이 엉뚱한 칸에 들어감
[ -n "$JAK" ] && for f in "$JAK"/*.cs; do b=$(basename "$f"); m=$(cygpath -m "$f"); if grep -q "/$b\$" "$O/s.txt"; then sed -i "s|^.*/$b\$|$m|" "$O/s.txt"; else echo "$m" >> "$O/s.txt"; fi; done; sed 's/.*/"&"/' "$O/s.txt" >> "$O/a.rsp"; rm -f "$O/Assembly-CSharp.dll"
"$E/DotNetSdk/dotnet.exe" "$C" @"$O/a.rsp" -out:"$O/Assembly-CSharp.dll" -nologo 2>&1 | grep error | sort -u | cut -c1-300 | head -25; [ -s "$O/Assembly-CSharp.dll" ] || { echo "안 됨"; exit 1; }
rm -f "$D/Iyagi_Data/Managed/Assembly-CSharp.dll"; cp "$O/Assembly-CSharp.dll" "$D/Iyagi_Data/Managed/"; echo "끼움 $D"; [ -z "$1" ] && exit 0
P="$H/Builds/hot/${N}_찍음"; T=$1; shift; mkdir -p "$P"; rm -f "$P"/jj_*.jpg "$P"/*.png; : > "$P/errors.txt"
python -X utf8 quiet.py $T "$H/$D/Iyagi.exe" -geurim "$H/Assets/Resources" -daebon "$H/Assets/Resources/Iyagi" -iyagi "$P" -logFile "$P/log.txt" -screen-width 960 -screen-height 540 -screen-fullscreen 0 "$@"; echo "exit $?"
grep -a "이야기\]" "$P/log.txt" | cut -c1-300 | tail -24; [ -s "$P/errors.txt" ] && { echo "오류:"; head -c 1800 "$P/errors.txt"; }; echo "찍은 것 $(ls "$P" | grep -c jj_) $P"
