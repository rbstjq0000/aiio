#!/bin/bash
# 장면 다시 짜고 사진 찍기: ./shot.sh build 폴더 [ref,street]   사람이랑 색만 다시: ./shot.sh retouch 폴더 [이름]   사진만: ./shot.sh shot 폴더 [이름,이름]   켜 볼 파일: ./shot.sh game -   시험용: ./shot.sh test -   놀이 모음: ./shot.sh nori -   놀이 시험용: ./shot.sh noritest -   문방구 앞: ./shot.sh mun 폴더   교실: ./shot.sh gyo 폴더   놀이터: ./shot.sh nol 폴더 (앞에 QUICK=1을 붙이면 빛은 두고 사람이랑 놀이만 다시)
U="/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe"; H=$(cd "$(dirname "$0")" && pwd -W); L="${LOGS:-$H/Logs}/$1.log"
case "$1" in build) M=BuildSuper.Run;; retouch) M=BuildSuper.Retouch;; game) M=BuildGame.Run;; test) M=BuildGame.Run; D=1;; mun) M=BuildPlaces.Mun;; gyo) M=BuildPlaces.Gyo;; nol) M=BuildPlaces.Nol;; lab) M=MatdaeLab.Run;; nori) M=BuildNori.Run;; noritest) M=BuildNori.Run; D=1;; gait) M=Shot.Gait;; things) M=Shot.Things;; *) M=Shot.Run;; esac
"$U" -batchmode -projectPath "$H" -executeMethod $M -out "$2" -only "${3:-all}" -quick "${QUICK:-0}" -gi "${GI:-1}" -scene "${SCENE:-Assets/Scenes/Super.unity}" -dev "${D:-0}" -logFile "$L"; echo "exit $?"
grep -hE "error CS|Exception|\[Build\]|\[Shot\]|\[Game\]|\[Bake\]|없음|뼈|Shader error|Shader warning" "$L" | sort -u | head -30
