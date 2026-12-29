#!/bin/bash
# Dùng: tools/unity.sh test [lọc] | setup | shots | win | ios | android | webgl
export PYTHONIOENCODING=utf-8
cd "$(dirname "$0")/.."
U="/c/Program Files/Unity/Hub/Editor/6000.6.6f1/Editor/Unity.exe"
P="$(pwd -W 2>/dev/null || pwd)"; mkdir -p Logs
case "$1" in
  test) rm -f Logs/tests.xml; "$U" -batchmode -nographics -projectPath "$P" -runTests -testPlatform EditMode ${2:+-testFilter "$2"} -testResults "$P/Logs/tests.xml" -logFile "$P/Logs/test.log"; R=$?
        grep -aE 'error CS|\[STATS\]' Logs/test.log | sort -u
        python - <<'PY'
import xml.etree.ElementTree as E
try:
    r=E.parse('Logs/tests.xml').getroot(); print('total',r.get('total'),'passed',r.get('passed'),'failed',r.get('failed'))
    for t in r.iter('test-case'):
        if t.get('result')!='Passed': print('FAIL',t.get('name'),(t.findtext('.//message') or '')[:400])
except Exception as e: print('no results',e)
PY
        exit $R;;
  setup|win|ios|android|aab|webgl) "$U" -batchmode -quit -projectPath "$P" -executeMethod "Pickle.EditorTools.Builder.$1" -logFile "$P/Logs/$1.log"; R=$?
        grep -aE 'error CS|warning CS0|Shader error|\[BUILD\]|Exception|executeMethod' "Logs/$1.log" | sort -u | head -30; exit $R;;
  shots) rm -f Shots/*.png; "$U" -batchmode -projectPath "$P" -executeMethod Pickle.EditorTools.Builder.shots -shots "$P/Shots" -logFile "$P/Logs/shots.log"; R=$?
        grep -aE 'error CS|Shader error|Exception|\[SHOT\]|^  at Pickle|\(at Assets' Logs/shots.log | sort -u | head -40; exit $R;;
esac
