# Installs PartsProof on a clean Windows computer, uses it like a person would, then removes it.
# Meant for a throwaway computer. Run: tests\sandbox.ps1 -Setup PartsProof-Setup.exe -Portable PartsProof.exe
param([string]$Setup, [string]$Portable, [string]$Shots = 'shots')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Windows.Forms, System.Drawing
$null = New-Item -ItemType Directory -Force $Shots
$script:bad = 0
function Ok($name, $good) { if ($good) { "PASS $name" } else { $script:bad++; "FAIL $name" } }
function Shot($name) {
  $b = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $m = New-Object Drawing.Bitmap $b.Width, $b.Height
  $g = [Drawing.Graphics]::FromImage($m); $g.CopyFromScreen(0, 0, 0, 0, $m.Size); $m.Save((Join-Path (Resolve-Path $Shots) "$name.png")); $g.Dispose()
}
$A = [Windows.Automation.AutomationElement]; $T = [Windows.Automation.TreeScope]::Descendants
function Window($process) {
  foreach ($i in 1..60) { $process.Refresh(); if ($process.MainWindowHandle -ne 0) { return $A::FromHandle($process.MainWindowHandle) }; Start-Sleep -Milliseconds 500 }
  throw 'The window did not open.'
}
function Named($w, $like) { foreach ($e in $w.FindAll($T, [Windows.Automation.Condition]::TrueCondition)) { if ($e.Current.Name -like $like) { return $e } } }
Add-Type -Namespace Native -Name User -MemberDefinition '[DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);'
function Press($w, $name) { $null = [Native.User]::PostMessage([IntPtr](Named $w $name).Current.NativeWindowHandle, 0xF5, 0, 0) }   # BM_CLICK
function WaitFor($w, $like) { foreach ($i in 1..240) { $e = Named $w $like; if ($e) { return $e.Current.Name }; Start-Sleep -Milliseconds 500 }; Shot 'stuck'; throw "Never saw: $like" }
function Entry { Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*' -ErrorAction SilentlyContinue | Where-Object DisplayName -eq 'PartsProof' }
$records = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'PartsProof Records'
$links = @((Join-Path ([Environment]::GetFolderPath('Programs')) 'PartsProof.lnk'), (Join-Path ([Environment]::GetFolderPath('Desktop')) 'PartsProof.lnk'))

"--- $((Get-CimInstance Win32_OperatingSystem).Caption), $env:PROCESSOR_ARCHITECTURE"
"--- Install"
$p = Start-Process $Setup '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -Wait -PassThru
Ok 'setup finished' ($p.ExitCode -eq 0)
$entry = Entry
Ok 'listed in Windows installed apps' ($null -ne $entry)
$exe = Join-Path $entry.InstallLocation 'PartsProof.exe'
Ok 'program is there' (Test-Path $exe)
Ok 'program does not ask for administrator permission' ([IO.File]::ReadAllText($exe) -match 'level="asInvoker"')
Ok 'Start menu and desktop shortcuts' (-not ($links | Where-Object { -not (Test-Path $_) }))

"--- Before service"
$p = Start-Process $exe -PassThru; $w = Window $p; Shot '1-open'
$area = [Windows.Forms.Screen]::PrimaryScreen.WorkingArea; $r = $w.Current.BoundingRectangle
"    window $($r.Width)x$($r.Height), screen $($area.Width)x$($area.Height)"
Ok 'window fits the screen' ($r.Width -le $area.Width -and $r.Height -le $area.Height -and $r.Top -ge $area.Top)
$h = (Named $w '1.*Before service*').Current.BoundingRectangle.Height; "    main button $h high"
Ok 'buttons leave room for the results' ($h -lt $r.Height / 6)
Press $w '1.*Before service*'
$said = WaitFor $w 'Saved. Record code:*'; "    $said"; Start-Sleep 1; Shot '2-before'
$file = @(Get-ChildItem $records -Filter 'Before_*.pcparts')
Ok 'list saved in Documents' ($file.Count -eq 1)
Ok 'report saved' (@(Get-ChildItem $records -Filter 'Before_*.html').Count -eq 1)

"--- After service, nothing changed"
Press $w '2.*After service*'
foreach ($i in 1..240) { $e = Named $w 'No differences found*'; if (-not $e) { $e = Named $w '* found. Ask the service centre*' }; if ($e) { break }; Start-Sleep -Milliseconds 500 }
$said = $e.Current.Name; "    $said"; Start-Sleep 1; Shot '3-after-same'
Ok 'no false alarm' ($said -like 'No differences found*')

"--- Uninstall is refused while the program is open"
$un = $entry.UninstallString.Trim('"')
$q = Start-Process $un '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -Wait -PassThru
Start-Sleep 3
Ok 'still installed' (Test-Path $exe)
$null = $p.CloseMainWindow(); Ok 'program closes' ($p.WaitForExit(15000))

"--- After service, processor swapped"
[xml]$x = Get-Content $file[0].FullName; ($x.Snapshot.Parts.Part | Where-Object Type -eq 'Processor' | Select-Object -First 1).Name = 'Another processor'; $x.Save($file[0].FullName)
$p = Start-Process $exe -PassThru; $w = Window $p
Press $w '2.*After service*'
$said = WaitFor $w '* found. Ask the service centre*'; "    $said"; Start-Sleep 1; Shot '4-after-swapped'
Ok 'swap found' ($said -like '1 difference found*')
$null = $p.CloseMainWindow(); $null = $p.WaitForExit(15000)

"--- Install again over the old one, then uninstall"
$q = Start-Process $Setup '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -Wait -PassThru
Ok 'second setup finished' ($q.ExitCode -eq 0 -and @(Entry).Count -eq 1)
$q = Start-Process $un '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -Wait -PassThru
foreach ($i in 1..40) { if (-not (Test-Path (Split-Path $exe))) { break }; Start-Sleep -Milliseconds 500 }
Ok 'program folder gone' (-not (Test-Path (Split-Path $exe)))
Ok 'shortcuts gone' (-not ($links | Where-Object { Test-Path $_ }))
Ok 'no longer in installed apps' ($null -eq (Entry))
Ok 'saved lists kept' (Test-Path $file[0].FullName)

"--- Portable copy"
$dir = Join-Path $env:SystemDrive 'stick'; $null = New-Item -ItemType Directory -Force $dir; Copy-Item $Portable "$dir\PartsProof.exe"
$p = Start-Process "$dir\PartsProof.exe" -PassThru; $w = Window $p
Press $w '1.*Before service*'; $null = WaitFor $w 'Saved. Record code:*'
Ok 'portable list saved beside the program' (@(Get-ChildItem "$dir\PartsProof Records" -Filter 'Before_*.pcparts').Count -eq 1)
$null = $p.CloseMainWindow(); $null = $p.WaitForExit(15000)

"--- Uninstall and delete the lists"
$null = Start-Process $Setup '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -Wait -PassThru
$note = Join-Path $records 'my own note.txt'; Set-Content $note 'keep me'
$q = Start-Process $un '/SILENT /NORESTART' -PassThru; $yes = $null
foreach ($i in 1..60) {
  foreach ($e in $A::RootElement.FindAll([Windows.Automation.TreeScope]::Children, [Windows.Automation.Condition]::TrueCondition)) { if ($e.Current.Name -like '*Uninstall*' -or $e.Current.Name -eq 'PartsProof') { $yes = Named $e 'Yes' } ; if ($yes) { break } }
  if ($yes) { break }; Start-Sleep -Milliseconds 500
}
Shot '5-delete-lists'
Ok 'asks about saved lists' ($null -ne $yes)
if ($yes) { $null = [Native.User]::PostMessage([IntPtr]$yes.Current.NativeWindowHandle, 0xF5, 0, 0) }
foreach ($i in 1..40) { if (-not (Get-ChildItem $records -Filter '*.pcparts')) { break }; Start-Sleep -Milliseconds 500 }
Ok 'lists deleted after Yes' (-not (Get-ChildItem $records | Where-Object Name -match '^(Before|After)_'))
Ok 'other files in that folder are left alone' (Test-Path $note)

if ($script:bad) { "$script:bad FAILED"; exit 1 } else { 'All passed' }
