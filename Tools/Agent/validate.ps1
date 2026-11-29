[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidateSet('Golden', 'EditMode', 'PlayMode')]
    [string] $Mode,
    [string] $Filter,
    [ValidateRange(15, 1800)]
    [int] $TimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$runId = [guid]::NewGuid().ToString('N')
$log = Join-Path $project "Logs/validation-$Mode-$runId.log"
$clock = [Diagnostics.Stopwatch]::StartNew()
$script:failureCode = 1

function Invoke-Unity {
    param([string[]] $Arguments)
    $raw = & unity @Arguments 2>> $log
    $exitCode = $LASTEXITCODE
    $raw | Add-Content -LiteralPath $log -Encoding UTF8
    if ($exitCode -ne 0) { throw "Unity CLI retornou código $exitCode." }
    return ($raw -join [Environment]::NewLine)
}

Push-Location $project
try {
    New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null
    $revision = & git rev-parse --short HEAD
    $localChanges = @(& git status --porcelain).Count
    $version = Select-String -Path 'Assets/_Project/Scripts/Core/GameVersion.cs' -Pattern 'const string Current = "([^"]+)"'
    $version = $version.Matches[0].Groups[1].Value
    Write-Output "$Mode | $version | $revision | $localChanges entradas locais"

    if ($Mode -eq 'Golden') {
        if ($Filter) { throw 'O comparador Golden verifica todos os cenários.' }
        $output = & dotnet run --project Tools/Simulator -- check 2>> $log
        $code = $LASTEXITCODE
        $output | Tee-Object -FilePath $log -Append
        if ($code -ne 0) { throw 'A comparação dos cenários de referência falhou.' }
        return
    }

    $editorMode = if ($Mode -eq 'PlayMode') { 'playmode' } else { 'editor' }
    Invoke-Unity -Arguments @('recompile', '--project-path', $project) | Out-Null
    Invoke-Unity -Arguments @('status', '--project-path', $project, '--until-ready') | Out-Null

    $arguments = @('command', 'test', 'run', '--project-path', $project, '--timeout', "$TimeoutSeconds", '--result-only', '--', '--mode', $editorMode)
    if ($Filter) { $arguments += @('--filter', $Filter) }
    if ($Mode -eq 'PlayMode') { $arguments += @('--async_tests', 'true') }
    $result = Invoke-Unity -Arguments $arguments | ConvertFrom-Json

    if ($result.result -eq 'running') {
        $deadline = [DateTime]::UtcNow.AddSeconds($TimeoutSeconds)
        do {
            Start-Sleep -Seconds 2
            $result = Invoke-Unity -Arguments @('command', 'test', 'status', '--project-path', $project, '--result-only') | ConvertFrom-Json
        } while ($result.status -eq 'running' -and [DateTime]::UtcNow -lt $deadline)

        if ($result.status -eq 'running') {
            $script:failureCode = 124
            throw "PlayMode excedeu ${TimeoutSeconds}s. Consulte a execução no Editor antes de iniciar outra."
        }
        if ($result.status -ne 'completed') { throw "PlayMode terminou com estado $($result.status). $($result.message)" }
    }

    $summary = $result.Summary
    if ($null -eq $summary -or $summary.Total -eq 0) {
        $script:failureCode = 2
        throw "Nenhum teste foi executado. $($result.message)"
    }
    Write-Output "$($summary.Passed)/$($summary.Total) aprovados | $($summary.Failed) com falha | $($summary.Skipped) ignorados | $($summary.Inconclusive) inconclusivos"
    if ($summary.Passed -eq 0 -or $summary.Failed -gt 0 -or $summary.Inconclusive -gt 0 -or $result.success -eq $false) {
        $result.Results | Where-Object Status -ne 'Passed' | Select-Object -First 3 | ForEach-Object {
            Write-Output "$($_.FullName) $($_.Status) $($_.Message)"
        }
        throw 'A suíte não passou.'
    }
}
catch {
    [Console]::Error.WriteLine($_.Exception.Message)
    exit $script:failureCode
}
finally {
    Pop-Location
    Write-Output ("{0:N1}s | {1}" -f $clock.Elapsed.TotalSeconds, $log)
}
