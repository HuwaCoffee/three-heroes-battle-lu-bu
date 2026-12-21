param([string]$Destination=(Join-Path $PSScriptRoot '..\Assets\Resources'))
$ErrorActionPreference='Stop'
$source=('SwordBake.cs','FieldBake.cs','CompanyBake.cs','Foundry.cs','Habits.cs','TableBake.cs' | ForEach-Object {
    Get-Content -LiteralPath (Join-Path $PSScriptRoot $_) -Encoding UTF8 -Raw
}) -join [Environment]::NewLine
Add-Type -TypeDefinition $source -CompilerOptions '/optimize','/define:COUNCIL'
[SwordBake]::BakeTable([IO.Path]::GetFullPath($Destination))
