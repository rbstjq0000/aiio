#!/bin/bash
# 유니티를 안 켜고 컴파일만 빨리 보기(몇 초). ./chk.sh [PAENG MAKCHA_TEST ...]
cd "$(dirname "$0")"; E="C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data"; C=$(ls -d "$E"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll | head -1); O="${TEMP//\\//}/chk"; mkdir -p "$O"; A=$(ls Library/Bee/artifacts/*E.dag/Assembly-CSharp.rsp | head -1); D=""; for d in "$@"; do D="$D -define:$d"; done
one() { grep -vE '^-(out|refout|analyzer|additionalfile)|^"?Assets/|^/(out|refout|analyzer|additionalfile)' "$1" > "$O/$2.rsp"; find Assets -name '*.cs' | grep $3 '/Editor/' | grep -v TextMesh | sed 's/.*/"&"/' >> "$O/$2.rsp"; "$E/DotNetSdk/dotnet.exe" "$C" @"$O/$2.rsp" -out:"$O/$2.dll" -nologo $D 2>&1 | grep -E "error" | sort -u | head -${N:-40}; }
one "$A" game -v; echo "game 끝"
