# Import optional character, environment and audio from a separate local DUYE4.0 project.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$SourceProject)
$ErrorActionPreference='Stop'
$source=(Resolve-Path -LiteralPath (Join-Path $SourceProject 'Assets')).Path
$target=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\Assets')).Path
if ($source -eq $target) { throw 'Source and destination must be different.' }
$items=@('Raw','Raw.meta','HeroMaterials','HeroMaterials.meta','Resources\Juggernaut.prefab','Resources\Juggernaut.prefab.meta','Resources\Motions','Resources\Motions.meta','Resources\Court.png','Resources\Court.png.meta')
$items+=Get-ChildItem -Path (Join-Path $source 'Resources\*.wav*') -File | ForEach-Object {'Resources\'+$_.Name}
foreach ($name in $items) {
    if (!(Test-Path -LiteralPath (Join-Path $source $name))) {throw "Missing source: $name"}
    if (Test-Path -LiteralPath (Join-Path $target $name)) {throw "Refusing to overwrite: $name"}
}
foreach ($name in $items) {
    Copy-Item -LiteralPath (Join-Path $source $name) -Destination (Join-Path $target $name) -Recurse
}
Write-Output 'Local art installed. Reopen the project in Unity.'
