# Starts Blackhood for local testing with one click:
#   - the API (dotnet run, http://localhost:5125) in a minimised window
#   - the React client (npm run dev, http://localhost:5173) in a minimised window
#   - then opens the game in your default browser.
# Anything already running (e.g. the API started from Visual Studio) is reused, not started twice.
# Close the two windows (or run stop-blackhood.ps1) to stop everything.

param([switch]$NoBrowser)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$apiPort = 5125
$webPort = 5173
$url = "http://localhost:$webPort"

function Test-Port([int]$port) {
    # Vite may listen only on IPv6 (::1) and dotnet only on IPv4 — try both.
    foreach ($address in '127.0.0.1', '::1') {
        $ip = [System.Net.IPAddress]::Parse($address)
        $client = New-Object System.Net.Sockets.TcpClient($ip.AddressFamily)
        try { $client.Connect($ip, $port); return $true } catch { } finally { $client.Dispose() }
    }
    return $false
}

function Start-Window([string]$title, [string]$command) {
    $script = "`$Host.UI.RawUI.WindowTitle = '$title'; Set-Location '$root'; $command"
    Start-Process powershell -WindowStyle Minimized -ArgumentList '-NoExit', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-Command', $script | Out-Null
}

Write-Host ''
Write-Host '  B L A C K H O O D' -ForegroundColor DarkYellow
Write-Host '  lighting the candles...' -ForegroundColor DarkGray
Write-Host ''

if (Test-Port $apiPort) {
    Write-Host "  API      already running on port $apiPort" -ForegroundColor DarkGray
} else {
    Write-Host '  API      starting (dotnet run)...'
    Start-Window 'Blackhood API' 'dotnet run --project src/Blackhood.Api --launch-profile http'
}

if (Test-Port $webPort) {
    Write-Host "  Client   already running on port $webPort" -ForegroundColor DarkGray
} else {
    Write-Host '  Client   starting (npm run dev)...'
    $install = if (Test-Path (Join-Path $root 'client\node_modules')) { '' } else { 'npm install; ' }
    Start-Window 'Blackhood client' "Set-Location client; ${install}npm run dev"
}

# Wait until both answer (the first build can take a minute).
$deadline = (Get-Date).AddMinutes(3)
while (-not ((Test-Port $apiPort) -and (Test-Port $webPort))) {
    if ((Get-Date) -gt $deadline) {
        Write-Host ''
        Write-Host '  Timed out. Open the "Blackhood API" / "Blackhood client" windows to see what went wrong.' -ForegroundColor Red
        Read-Host '  Press Enter to close'
        exit 1
    }
    Start-Sleep -Milliseconds 700
}

Write-Host ''
Write-Host "  Ready. Opening $url" -ForegroundColor Green
if (-not $NoBrowser) { Start-Process $url }
Start-Sleep -Seconds 2
