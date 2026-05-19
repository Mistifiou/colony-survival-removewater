#Requires -Version 5.1
param(
    [Parameter(Mandatory)]
    [string]$Author,
    [string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Colony Survival"
)

$ErrorActionPreference = "Stop"

$GameModsDir = Join-Path $GameDir "gamedata\mods\$Author\RemoveWater"
$SourceDll   = "$PSScriptRoot\bin\Release\net472\RemoveWater.dll"
$SourceJson  = "$PSScriptRoot\modInfo.json"

if (-not (Test-Path $SourceDll)) {
    Write-Error "DLL introuvable : $SourceDll -- lancez 'dotnet build -c Release' d'abord."
}

if (-not (Test-Path $GameModsDir)) {
    New-Item -ItemType Directory -Force -Path $GameModsDir | Out-Null
}

Copy-Item -Path $SourceDll  -Destination $GameModsDir -Force
Copy-Item -Path $SourceJson -Destination $GameModsDir -Force

Write-Host ""
Write-Host "Deploiement termine dans : $GameModsDir" -ForegroundColor Green
Write-Host "Fichiers deployes :" -ForegroundColor Green
Get-ChildItem $GameModsDir | ForEach-Object { Write-Host "  $($_.Name)" -ForegroundColor Green }
