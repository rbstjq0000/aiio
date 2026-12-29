#!/bin/bash
# 오징어 규칙만 유니티 없이 돌려 보기. ./oj/lab.sh 300 이면 솜씨 짝마다 삼백 번. ./oj/lab.sh 1 t 씨앗 이면 한 번을 글로
E="C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data"; cd "$(dirname "$0")/.."; O="${TEMP//\\//}/ojlab"; mkdir -p "$O"
C=$(ls -d "$E"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll "$E"/DotNetSdkRoslyn/csc.dll 2>/dev/null | head -1); D=$(ls "$E"/DotNetSdk/dotnet.exe "$E"/NetCoreRuntime/dotnet.exe 2>/dev/null | head -1)
M="$E/MonoBleedingEdge/lib/mono/4.8-api"; U="$E/Managed/UnityEngine"
"$D" "$C" -nologo -langversion:9 -optimize -nostdlib -out:"$O/lab.exe" -r:"$M/mscorlib.dll" -r:"$M/System.dll" -r:"$M/System.Core.dll" -r:"$M/Facades/netstandard.dll" -r:"$U/UnityEngine.CoreModule.dll" oj/Lab.cs Assets/Scripts/Ttwi/OjRule.cs Assets/Scripts/Ttwi/OjMind.cs | grep -v warning
cp -u "$U/UnityEngine.CoreModule.dll" "$O/"; ls "$U"/UnityEngine.SharedInternalsModule.dll >/dev/null 2>&1 && cp -u "$U/UnityEngine.SharedInternalsModule.dll" "$O/"
"$E/MonoBleedingEdge/bin/mono.exe" "$O/lab.exe" "$@"
