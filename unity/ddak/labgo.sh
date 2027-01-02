#!/bin/bash
# 고무 딱지 규칙(Rule.cs)을 유니티 없이 돌림. ddak/labgo.sh 나갈폴더 판수
cd "$(dirname "$0")/.."; mkdir -p "$1"; sed 's/Quaternion/Qn/g' Assets/Scripts/Ddak/Rule.cs > "$1/RuleQ.cs"; ./ruleab.sh "$1" ddak/LabGo.cs "$1/RuleQ.cs" -- "$2"
