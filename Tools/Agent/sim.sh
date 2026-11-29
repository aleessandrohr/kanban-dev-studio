#!/bin/sh
# Simula a fase com equipe em várias sementes. $1 = lista de dificuldades C# (ex.: Facil,Normal).
cd /c/Users/topri/Documents/Unity/Kanban
U="/c/Users/topri/AppData/Local/Unity/bin/unity.exe"
D=$(echo "${1:-Facil,Normal,Dificil}" | sed 's/\([A-Za-z]*\)/KanbanFactory.Gameplay.Difficulty.\1/g')
CODE="var sb=new System.Text.StringBuilder(); foreach (var diff in new[]{$D}) { int ok=0, days=0, rejs=0, bugs=0; for(int seed=1;seed<=${2:-20};seed++){ var def=KanbanFactory.Gameplay.Difficulties.Apply(KanbanFactory.Gameplay.TeamContent.Create(), diff); def.seed=seed; var s=new KanbanFactory.Gameplay.GameState(def); var r=KanbanFactory.Gameplay.AutoPlayer.PlayToEnd(s); foreach(var c in s.Board.AllCards) rejs+=c.Rejections; if(r.Reason==KanbanFactory.Gameplay.EndReason.AllDelivered){ok++; days+=s.Day;} bugs+=r.NewBugs; } sb.Append(diff+\": entregou \"+ok+\"/${2:-20}, dia medio \"+(ok>0?days/(double)ok:0).ToString(\"0.0\")+\", reprovacoes \"+rejs+\", bugs \"+bugs+\"\n\"); } return sb.ToString();"
"$U" command script eval --project-path "$PWD" --result-only -- --code "$CODE" 2>&1 | tr -d "" | head -c 1500
