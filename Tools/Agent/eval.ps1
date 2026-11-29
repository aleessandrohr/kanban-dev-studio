param([string]$code)
# Roda C# no Editor aberto e mostra só o resultado. Aspas no código: use \" .
$p = 'C:\Users\topri\Documents\Unity\Kanban'
$r = & unity command script eval --caller plugin --skill unity-cli --project-path $p --no-banner --format json -- --code $code 2>&1 | Where-Object { $_ -notmatch 'claude-code-hint|At line|CategoryInfo|FullyQualified|~~~|^\s*\+ ' }
try { $j = ($r -join "`n") | ConvertFrom-Json; $res = $j.data.result; if ($res.diagnostics) { $res.diagnostics | ForEach-Object { 'DIAG: ' + ($_ | ConvertTo-Json -Compress) } }; $res.result } catch { $r | Select-Object -Last 3 }
