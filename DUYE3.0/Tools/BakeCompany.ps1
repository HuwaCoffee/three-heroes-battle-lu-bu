param([string]$Destination=(Join-Path $PSScriptRoot '..\Assets\Resources\Company'))
$ErrorActionPreference='Stop'
$source=('SwordBake.cs','FieldBake.cs','CompanyBake.cs','Foundry.cs','Habits.cs' | ForEach-Object {
    Get-Content -LiteralPath (Join-Path $PSScriptRoot $_) -Encoding UTF8 -Raw
}) -join [Environment]::NewLine
Add-Type -TypeDefinition $source -CompilerOptions '/optimize'
[SwordBake]::BakeCompany([IO.Path]::GetFullPath($Destination))
