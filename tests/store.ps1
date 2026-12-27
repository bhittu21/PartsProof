# Installs the Microsoft Store package on a throwaway computer, saves a list, and removes it.
# The Store signs the real package. Here a temporary certificate stands in for that.
param([string]$Package)
$ErrorActionPreference = 'Stop'
$script:bad = 0
function Ok($name, $good) { if ($good) { "PASS $name" } else { $script:bad++; "FAIL $name" } }
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
Add-Type -Namespace Native -Name User -MemberDefinition '[DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);'

$id = Get-Content "$PSScriptRoot\..\store\identity.json" -Raw | ConvertFrom-Json
$cert = New-SelfSignedCertificate -Type Custom -Subject $id.publisher -KeyUsage DigitalSignature -CertStoreLocation Cert:\CurrentUser\My -TextExtension '2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}'
$cer = Join-Path $env:TEMP 'partsproof-test.cer'; $null = Export-Certificate -Cert $cert -FilePath $cer
$null = Import-Certificate $cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople
$tool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.*\x64\signtool.exe" | Sort-Object FullName | Select-Object -Last 1
& $tool.FullName sign /fd SHA256 /sha1 $cert.Thumbprint $Package
if ($LASTEXITCODE) { exit 1 }

Add-AppxPackage $Package
$app = Get-AppxPackage $id.name
Ok 'installed' ($null -ne $app)
$records = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'PartsProof Records'
$before = @(Get-ChildItem $records -Filter 'Before_*.pcparts' -ErrorAction SilentlyContinue).Count
Start-Process "shell:AppsFolder\$($app.PackageFamilyName)!PartsProof"
$button = $null
foreach ($i in 1..60) {
  $p = Get-Process PartsProof -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
  if ($p) {
    $w = [Windows.Automation.AutomationElement]::FromHandle($p.MainWindowHandle)
    foreach ($e in $w.FindAll([Windows.Automation.TreeScope]::Descendants, [Windows.Automation.Condition]::TrueCondition)) { if ($e.Current.Name -like '1.*Before service*') { $button = $e } }
    if ($button) { break }
  }
  Start-Sleep -Milliseconds 500
}
Ok 'opens' ($null -ne $button)
Ok 'runs from the installed package' ($p.Path -like "$($app.InstallLocation)*")
$null = [Native.User]::PostMessage([IntPtr]$button.Current.NativeWindowHandle, 0xF5, 0, 0)
foreach ($i in 1..120) { $now = @(Get-ChildItem $records -Filter 'Before_*.pcparts' -ErrorAction SilentlyContinue).Count; if ($now -gt $before) { break }; Start-Sleep -Milliseconds 500 }
Ok 'list saved in Documents' ($now -eq $before + 1)
Start-Sleep 2; $null = $p.CloseMainWindow(); $null = $p.WaitForExit(15000)
Remove-AppxPackage $app.PackageFullName
Ok 'removed' ($null -eq (Get-AppxPackage $id.name))
Ok 'saved list kept' (@(Get-ChildItem $records -Filter 'Before_*.pcparts').Count -eq $now)
if ($script:bad) { "$script:bad FAILED"; exit 1 } else { 'All passed' }
