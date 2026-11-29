param([string]$body)
# Roda C# com "s" = GameState da tela de jogo (pego por reflexão no GameScreen). Aspas: use \" no corpo.
$p = 'C:\Users\topri\Documents\Unity\Kanban'
$prefix = 'var gs = UnityEngine.Object.FindAnyObjectByType<KanbanFactory.UI.GameScreen>(); var s = (KanbanFactory.Gameplay.GameState)typeof(KanbanFactory.UI.GameScreen).GetField(\"state\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(gs); '
$r = & unity command script eval --caller plugin --skill unity-cli --project-path $p --no-banner --format json -- --code ($prefix + $body) 2>&1 | Where-Object { $_ -notmatch 'claude-code-hint|At line|CategoryInfo|FullyQualified|~~~|^\s*\+ ' }
try { $j = ($r -join "`n") | ConvertFrom-Json; $res = $j.data.result; if ($res.diagnostics) { $res.diagnostics | ForEach-Object { 'DIAG: ' + ($_ | ConvertTo-Json -Compress) } }; $res.result } catch { $r | Select-Object -Last 3 }
