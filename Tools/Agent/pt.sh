#!/bin/sh
# Recompila e roda testes PlayMode (filtro opcional) no Editor aberto; espera e mostra o resumo e as falhas.
cd /c/Users/topri/Documents/Unity/Kanban
U="/c/Users/topri/AppData/Local/Unity/bin/unity.exe"
err=$("$U" recompile --project-path "$PWD" 2>&1 | grep -E "^error" | head -20)
if [ -n "$err" ]; then echo "$err"; exit 1; fi
"$U" status --until-ready >/dev/null 2>&1
"$U" command test run --project-path "$PWD" --result-only -- --mode playmode --async_tests true ${1:+--filter "$1"} > /dev/null 2>&1
for i in $(seq 1 80); do
  sleep 10
  s=$("$U" command test status --project-path "$PWD" 2>&1 | tail -1)
  echo "$s" | grep -q "completed\|failed\|aprovados" && break
done
echo "$s"
"$U" command test status --project-path "$PWD" --result-only > "$TMP/pt.json" 2>&1
tr -d '\r' < "$TMP/pt.json" | grep -B2 -A3 '"Status": "Failed"' | grep -E 'FullName|Message' | sed 's/^ *//' | cut -c1-20000
