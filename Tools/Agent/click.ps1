param([string]$name = '', [int]$wait = 2)
$p = 'C:\Users\topri\Documents\Unity\Kanban'
function E([string]$code) {
  $r = & unity command script eval --caller plugin --skill unity-cli --project-path $p --no-banner --format json -- --code $code 2>&1 | Where-Object { $_ -notmatch 'claude-code-hint|At line|CategoryInfo|FullyQualified|~~~|^\s*\+ ' }
  try { $j = ($r -join "`n") | ConvertFrom-Json; $res = $j.data.result; if ($res.diagnostics) { $res.diagnostics | ForEach-Object { 'DIAG: ' + ($_ | ConvertTo-Json -Compress) } }; $res.result } catch { $r | Select-Object -Last 3 }
}
if ($name) {
  # Clica no botão visível com esse nome (onClick), como o jogador faria.
  $code = 'foreach (var b in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(UnityEngine.FindObjectsInactive.Exclude)) if (b.name == \"' + $name + '\" && b.interactable) { b.onClick.Invoke(); return \"clicou ' + $name + '\"; } return \"nao achou ' + $name + '\";'
  E $code
  Start-Sleep $wait
}
$list = 'var sb = new System.Text.StringBuilder(); foreach (var b in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(UnityEngine.FindObjectsInactive.Exclude)) { var t = b.GetComponentInChildren<UnityEngine.UI.Text>(); sb.Append(b.name + (char)61 + (t ? t.text.Replace((char)10, (char)32) : string.Empty) + (b.interactable ? string.Empty : \"(off)\") + \" | \"); } return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + \" :: \" + sb.ToString();'
E $list
