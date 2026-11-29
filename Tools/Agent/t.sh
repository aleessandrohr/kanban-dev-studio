#!/bin/sh
# Recompila no Editor aberto e roda os testes EditMode; mostra só o resumo e as falhas.
cd /c/Users/topri/Documents/Unity/Kanban
U="/c/Users/topri/AppData/Local/Unity/bin/unity.exe"
"$U" recompile --project-path "$PWD" 2>&1 | grep -E "^error" | head -20
"$U" status --until-ready >/dev/null 2>&1
"$U" command test run --project-path "$PWD" --result-only -- --mode editor ${1:+--filter "$1"} > "$TMP/tr.json" 2>&1
tr -d '\r' < "$TMP/tr.json" | grep -A4 '"Summary"' | tr -d ' \n'; echo
tr -d '\r' < "$TMP/tr.json" | grep -B2 -A3 '"Status": "Failed"' | grep -E 'FullName|Message' | sed 's/\r\n/ | /g; s/^ *//' | cut -c1-300
