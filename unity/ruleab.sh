#!/bin/bash
# 규칙 파일만 유니티 없이 돌려 보기(몇 초). ./ruleab.sh 나갈폴더 Lab.cs 규칙파일... [-- 인자]
E="C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data"; cd "$(dirname "$0")"; O=$1; shift; mkdir -p "$O"; F=(); while [ $# -gt 0 ] && [ "$1" != "--" ]; do F+=("$1"); shift; done; shift
C=$(ls -d "$E"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll "$E"/DotNetSdkRoslyn/csc.dll 2>/dev/null | head -1); D=$(ls "$E"/DotNetSdk/dotnet.exe "$E"/NetCoreRuntime/dotnet.exe 2>/dev/null | head -1); M="$E/MonoBleedingEdge/lib/mono/4.8-api"; U="$E/Managed/UnityEngine"
"$D" "$C" -nologo -langversion:9 -optimize -nostdlib -out:"$O/lab.exe" -r:"$M/mscorlib.dll" -r:"$M/System.dll" -r:"$M/System.Core.dll" -r:"$M/Facades/netstandard.dll" -r:"$U/UnityEngine.CoreModule.dll" "${F[@]}" | grep -v warning
cp -u "$U/UnityEngine.CoreModule.dll" "$O/"; [ -f "$U/UnityEngine.SharedInternalsModule.dll" ] && cp -u "$U/UnityEngine.SharedInternalsModule.dll" "$O/"
"$E/MonoBleedingEdge/bin/mono.exe" "$O/lab.exe" "$@" 2>&1 | grep -v "custom attr"
