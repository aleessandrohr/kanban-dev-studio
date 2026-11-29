param([string]$shot = 'shot', [int]$wait = 3, [switch]$noStart)
$p = 'C:\Users\topri\Documents\Unity\Kanban'
function U { & unity @args --project-path $p --no-banner 2>&1 | Where-Object { $_ -notmatch 'claude-code-hint|At line|CategoryInfo|FullyQualified|~~~|^\s*\+ ' } }
if (-not $noStart) {
  U command editor set_auto_tick --caller plugin --skill unity-cli | Select-Object -Last 1
  U command editor.playmode start --caller plugin --skill unity-cli | Select-Object -Last 1
  & unity status --until-ready --project-path $p --no-banner --format json 2>&1 | Select-String '"frameCount"|"playerLoopTicking"' | Select-Object -First 2 | ForEach-Object { $_.Line.Trim() }
}
Start-Sleep $wait
U command capture game_view --caller plugin --skill unity-cli -- --source screen --save_path "Shots~/$shot.png" | Select-Object -Last 1
$r = U command console get --caller plugin --skill unity-cli --format json -- --tail 20 --level error
try { $j = ($r -join "`n") | ConvertFrom-Json; $e = $j.data.result.entries; "ERROS: $(@($e).Count)"; $e | ForEach-Object { '  ' + $_.message.Split("`n")[0] } } catch { $r | Select-Object -Last 3 }
