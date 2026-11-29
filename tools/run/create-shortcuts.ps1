# Creates "Blackhood" (start) and "Stop Blackhood" shortcuts on your desktop,
# with a small hood-and-candle icon drawn here. Safe to run again.

Add-Type -AssemblyName System.Drawing
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$icon = Join-Path $PSScriptRoot 'blackhood.ico'

# ---- draw the icon (64×64): a dark hood with two ember eyes ----
$bmp = New-Object System.Drawing.Bitmap 64, 64
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'
$g.Clear([System.Drawing.Color]::FromArgb(18, 11, 7))
$hood = New-Object System.Drawing.Drawing2D.GraphicsPath
$hood.AddBezier(32, 6, 14, 6, 10, 26, 10, 38)
$hood.AddLine(10, 38, 10, 60)
$hood.AddLine(10, 60, 54, 60)
$hood.AddLine(54, 60, 54, 38)
$hood.AddBezier(54, 38, 54, 26, 50, 6, 32, 6)
$g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(42, 26, 18))), $hood)
$g.DrawPath((New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(217, 138, 58)), 2), $hood)
$g.FillEllipse((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(5, 3, 2))), 20, 20, 24, 30)
$ember = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 90, 42))
$g.FillEllipse($ember, 25, 32, 5, 5)
$g.FillEllipse($ember, 34, 32, 5, 5)
$g.Dispose()
$handle = $bmp.GetHicon()
$ico = [System.Drawing.Icon]::FromHandle($handle)
$fs = [System.IO.File]::Create($icon)
$ico.Save($fs)
$fs.Close()
$bmp.Dispose()

# ---- the shortcuts ----
$desktop = [Environment]::GetFolderPath('Desktop')
$shell = New-Object -ComObject WScript.Shell

$start = $shell.CreateShortcut((Join-Path $desktop 'Blackhood.lnk'))
$start.TargetPath = Join-Path $root 'Start Blackhood.cmd'
$start.WorkingDirectory = $root
$start.IconLocation = $icon
$start.Description = 'Start Blackhood (API + client) and open the game'
$start.WindowStyle = 7  # minimised console
$start.Save()

$stop = $shell.CreateShortcut((Join-Path $desktop 'Stop Blackhood.lnk'))
$stop.TargetPath = Join-Path $root 'Stop Blackhood.cmd'
$stop.WorkingDirectory = $root
$stop.IconLocation = "$env:SystemRoot\System32\imageres.dll,93"
$stop.Description = 'Stop the Blackhood API and client'
$stop.WindowStyle = 7
$stop.Save()

Write-Host "Shortcuts created on $desktop"
