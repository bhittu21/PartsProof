# Makes out\PartsProof.msix, the package for the Microsoft Store. Build source\PartsProof.exe first.
# identity.json holds the values from Partner Center (Product identity). They are public and must match exactly.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$id = Get-Content "$PSScriptRoot\identity.json" -Raw | ConvertFrom-Json
$version = (Get-Item "$root\source\PartsProof.exe").VersionInfo.FileVersion
$dir = Join-Path $env:TEMP 'partsproof-msix'
if (Test-Path $dir) { Remove-Item $dir -Recurse }
$null = New-Item -ItemType Directory $dir
Copy-Item "$root\source\PartsProof.exe", "$root\LICENSE" $dir
Copy-Item "$PSScriptRoot\Assets" $dir -Recurse
$xml = (Get-Content "$PSScriptRoot\AppxManifest.xml" -Raw).Replace('"NAME"', "`"$($id.name)`"").Replace('"PUBLISHER"', "`"$($id.publisher)`"").Replace('"VERSION"', "`"$version`"").Replace('PUBLISHER_LABEL', $id.publisherLabel)
[IO.File]::WriteAllText("$dir\AppxManifest.xml", $xml)
$tool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.*\x64\makeappx.exe" | Sort-Object FullName | Select-Object -Last 1
$null = New-Item -ItemType Directory -Force "$root\out"
& $tool.FullName pack /o /d $dir /p "$root\out\PartsProof.msix"
if ($LASTEXITCODE) { exit 1 }
