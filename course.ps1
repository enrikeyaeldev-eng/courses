# Course CLI wrapper (Windows PowerShell). Linux/macOS: ./course
$ErrorActionPreference = "Stop"
$Root = $PSScriptRoot
$Proj = Join-Path $Root "tools/Course.Cli"
$Bin = Join-Path $Proj "bin/Release/net10.0/course.dll"
$newer = $false
if (Test-Path $Bin) { $t = (Get-Item $Bin).LastWriteTime; $newer = [bool](Get-ChildItem $Proj -Recurse -Filter *.cs | Where-Object { $_.LastWriteTime -gt $t } | Select-Object -First 1) }
if (-not (Test-Path $Bin) -or $newer) { dotnet build $Proj -c Release -v q -nologo | Out-Null }
Set-Location $Root
dotnet $Bin @args
exit $LASTEXITCODE
