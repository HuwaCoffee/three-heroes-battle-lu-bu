# Run with Unity closed. Copy only the pre-converted local roster pack.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$SourceProject)
$ErrorActionPreference='Stop'
$from=(Resolve-Path -LiteralPath (Join-Path $SourceProject 'Assets')).Path
$to=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\Assets')).Path
foreach($path in 'LocalRoster.meta','LocalRoster\Resources\Cast\drow.prefab','LocalRoster\Resources\Cast\dawnbreaker.prefab','LocalRoster\Resources\Cast\drow\attack01_anim.anim','LocalRoster\Resources\Cast\dawnbreaker\dawnbreaker_attack_overhead_right.anim','LocalRoster\Raw\drow_econ.fbx','LocalRoster\Raw\dawnbreaker_econ.fbx'){
    if(!(Test-Path -LiteralPath (Join-Path $from $path) -PathType Leaf)){throw "Missing required asset: $path"}
}
foreach($name in 'LocalRoster','LocalRoster.meta'){
    if(Test-Path -LiteralPath (Join-Path $to $name)){throw "Will not overwrite existing $name"}
}
foreach($name in 'LocalRoster','LocalRoster.meta'){
    Copy-Item -LiteralPath (Join-Path $from $name) -Destination $to -Recurse
}
Write-Output "Roster copied. Open the target project in Unity and use Ash > Build."
