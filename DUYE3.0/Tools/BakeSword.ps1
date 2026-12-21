# Run from PowerShell 7.4 or later. Bakes images only. Unity owns their .meta files.
param([string]$Destination=(Join-Path $PSScriptRoot '..\Assets\Resources\Knight'),[switch]$Preview)
$ErrorActionPreference='Stop'
$source=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'SwordBake.cs') -Raw -Encoding UTF8
$source+=[Environment]::NewLine+(Get-Content -LiteralPath (Join-Path $PSScriptRoot 'FieldBake.cs') -Raw -Encoding UTF8)
$source+=[Environment]::NewLine+(Get-Content -LiteralPath (Join-Path $PSScriptRoot 'CompanyBake.cs') -Raw -Encoding UTF8)
$source+=[Environment]::NewLine+(Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Foundry.cs') -Raw -Encoding UTF8)
$source+=[Environment]::NewLine+(Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Habits.cs') -Raw -Encoding UTF8)
Add-Type -TypeDefinition $source -CompilerOptions '/optimize'
[SwordBake]::Run([IO.Path]::GetFullPath($Destination),$Preview.IsPresent)
