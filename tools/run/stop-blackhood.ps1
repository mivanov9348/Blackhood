# Stops whatever is serving Blackhood on the API (5125) and client (5173) ports,
# including the windows opened by start-blackhood.ps1.

$ports = 5125, 5173
$stopped = 0
foreach ($port in $ports) {
    $owners = Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique
    foreach ($id in $owners) {
        try {
            $p = Get-Process -Id $id -ErrorAction Stop
            Write-Host "  stopping $($p.ProcessName) (port $port)"
            Stop-Process -Id $id -Force -ErrorAction Stop
            $stopped++
        } catch { }
    }
}

# Close the helper windows the start script opened.
Get-Process powershell -ErrorAction SilentlyContinue |
    Where-Object { $_.MainWindowTitle -in 'Blackhood API', 'Blackhood client' } |
    ForEach-Object { Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue }

if ($stopped -eq 0) { Write-Host '  Nothing was running.' } else { Write-Host '  Blackhood stopped.' -ForegroundColor Green }
Start-Sleep -Seconds 2
