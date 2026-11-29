# Servidor estático mínimo para testar o build WebGL sem Python ou Node.
# Uso: powershell -ExecutionPolicy Bypass -File Tools\serve-webgl.ps1   (abre em http://localhost:8137)
param([string]$Root = (Join-Path $PSScriptRoot "..\Builds\WebGL"), [int]$Port = 8137)
$types = @{ '.html'='text/html; charset=utf-8'; '.js'='application/javascript'; '.css'='text/css'; '.ttf'='font/ttf'; '.png'='image/png'; '.ico'='image/x-icon'; '.wasm'='application/wasm'; '.unityweb'='application/octet-stream'; '.json'='application/json' }
$l = New-Object System.Net.HttpListener
$l.Prefixes.Add("http://localhost:$Port/")
$l.Start()
Write-Host "serving $Root on $Port"
while ($l.IsListening) {
  $c = $l.GetContext()
  $p = [Uri]::UnescapeDataString($c.Request.Url.AbsolutePath.TrimStart('/'))
  if ($p -eq '') { $p = 'index.html' }
  $f = Join-Path $Root $p
  if (Test-Path $f -PathType Leaf) {
    $b = [IO.File]::ReadAllBytes($f)
    $e = [IO.Path]::GetExtension($f).ToLower()
    $c.Response.ContentType = $(if ($types.ContainsKey($e)) { $types[$e] } else { 'application/octet-stream' })
    $c.Response.ContentLength64 = $b.Length
    $c.Response.OutputStream.Write($b, 0, $b.Length)
  } else { $c.Response.StatusCode = 404 }
  $c.Response.Close()
  Write-Host "$($c.Response.StatusCode) /$p"
}
