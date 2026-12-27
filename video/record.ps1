# Films the real program on a throwaway Windows computer, for the how-to video.
$ErrorActionPreference = 'Stop'; $root = Split-Path $PSScriptRoot; $out = "$root\rec"; $null = mkdir $out -Force
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Windows.Forms, System.Drawing
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class N {
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)] public struct DM { [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string name; public short sv, dv, size, extra; public int fields; public int x, y, o, fo; public short c, d, yr, tt, col; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string form; public short lp; public int bpp, w, h, fl, fr, a, b, m, t, r1, r2, pw, ph; }
  [DllImport("user32.dll")] public static extern int EnumDisplaySettings(string d, int m, ref DM dm);
  [DllImport("user32.dll")] public static extern int ChangeDisplaySettings(ref DM dm, int f);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(int f, int x, int y, int d, int e);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool SystemParametersInfo(int a, int b, string c, int d);
  [DllImport("user32.dll")] public static extern bool SetSysColors(int n, int[] e, int[] c);
  public static int Res(int w, int h) { var d = new DM(); d.size = (short)Marshal.SizeOf(typeof(DM)); EnumDisplaySettings(null, -1, ref d); d.w = w; d.h = h; d.fields = 0x180000; return ChangeDisplaySettings(ref d, 0); }
}
'@
$null = [N]::SetProcessDPIAware(); "resolution: $([N]::Res(1920,1080))"; Start-Sleep 2
"screen $([Windows.Forms.Screen]::PrimaryScreen.Bounds)"
# plain desktop
$null = [N]::SystemParametersInfo(20, 0, '', 3); $null = [N]::SetSysColors(1, @(1), @(0xF6B27C))
Remove-Item C:\Users\Public\Desktop\*.lnk, "$([Environment]::GetFolderPath('Desktop'))\*.lnk" -ErrorAction SilentlyContinue
$sh = New-Object -ComObject Shell.Application; $sh.MinimizeAll(); Start-Sleep 1

$A = [Windows.Automation.AutomationElement]; $T = [Windows.Automation.TreeScope]::Descendants; $any = [Windows.Automation.Condition]::TrueCondition
function Win($like) { foreach ($i in 1..60) { foreach ($e in $A::RootElement.FindAll([Windows.Automation.TreeScope]::Children, $any)) { if ($e.Current.Name -like $like) { return $e } }; Start-Sleep -Milliseconds 300 }; throw "no window $like" }
function Named($w, $like) { foreach ($i in 1..80) { foreach ($e in $w.FindAll($T, $any)) { if ($e.Current.Name -like $like -and -not $e.Current.IsOffscreen) { return $e } }; Start-Sleep -Milliseconds 250 }; throw "never saw $like" }
foreach ($e in $A::RootElement.FindAll([Windows.Automation.TreeScope]::Children, $any)) { if ($e.Current.Name -eq 'System Properties') { $e.GetCurrentPattern([Windows.Automation.WindowPattern]::Pattern).Close() } }
Start-Sleep 2; Get-Process SystemProperties* -ErrorAction SilentlyContinue | Stop-Process -Force
foreach ($e in $A::RootElement.FindAll([Windows.Automation.TreeScope]::Children, $any)) { "window: $($e.Current.Name) $((Get-Process -Id $e.Current.ProcessId).Name)"; if ($e.Current.Name -eq 'Performance Options') { $e.GetCurrentPattern([Windows.Automation.WindowPattern]::Pattern).Close() } }
$script:t0 = $null; $script:log = New-Object Collections.ArrayList; $script:x = 1700; $script:y = 900
function Mark($n, $r) { $o = @{ take = $script:take; name = $n; t = [math]::Round(([DateTime]::UtcNow - $script:t0).TotalSeconds, 2) }; if ($r) { $o.box = @([int]$r.X, [int]$r.Y, [int]$r.Width, [int]$r.Height) }; $null = $script:log.Add($o) }
function Glide($tx, $ty) { $sx = $script:x; $sy = $script:y; foreach ($i in 1..40) { $p = $i / 40; $k = $p * $p * (3 - 2 * $p); $null = [N]::SetCursorPos([int]($sx + ($tx - $sx) * $k), [int]($sy + ($ty - $sy) * $k)); Start-Sleep -Milliseconds 15 }; $script:x = $tx; $script:y = $ty }
function Click($n, $r) { Glide ([int]($r.X + $r.Width * .55)) ([int]($r.Y + $r.Height * .6)); Start-Sleep -Milliseconds 350; Mark $n $r; [N]::mouse_event(2, 0, 0, 0, 0); Start-Sleep -Milliseconds 90; [N]::mouse_event(4, 0, 0, 0, 0) }
function Take($name, [scriptblock]$do) {
  $script:take = $name
  $i = New-Object Diagnostics.ProcessStartInfo "$env:FF", "-hide_banner -loglevel warning -y -f gdigrab -framerate 30 -draw_mouse 1 -i desktop -c:v libx264 -preset ultrafast -crf 6 -pix_fmt yuv420p `"$out\$name.raw.mkv`""
  $i.UseShellExecute = $false; $i.RedirectStandardInput = $true; $p = [Diagnostics.Process]::Start($i)
  foreach ($k in 1..100) { if ((Test-Path "$out\$name.raw.mkv") -and (Get-Item "$out\$name.raw.mkv").Length -gt 0) { break }; Start-Sleep -Milliseconds 50 }
  $script:t0 = [DateTime]::UtcNow; Start-Sleep 1
  try { & $do; Start-Sleep 2 } catch { "PROBLEM in $name $_ line $($_.InvocationInfo.ScriptLineNumber)" } finally { Mark 'end'; $p.StandardInput.Write('q'); $p.StandardInput.Close(); $p.WaitForExit() }
  & $env:FF -hide_banner -loglevel error -y -i "$out\$name.raw.mkv" -r 30 -c:v libx264 -preset slow -crf 17 -pix_fmt yuv420p -movflags +faststart "$out\$name.mp4"; Remove-Item "$out\$name.raw.mkv"
  "$name $((Get-Item "$out\$name.mp4").Length)"
}

# USB stick: a small virtual drive
$v = 'C:\stick.vhd'; "create vdisk file=$v maximum=200 type=expandable`nselect vdisk file=$v`nattach vdisk`ncreate partition primary`nformat fs=fat32 label=`"USB STICK`" quick`nassign letter=U" | Set-Content C:\d.txt -Encoding ascii; diskpart /s C:\d.txt | Select-Object -Last 2
Start-Sleep 3; Get-Process explorer -ErrorAction SilentlyContinue | Out-Null; $sh.Windows() | ForEach-Object { try { $_.Quit() } catch { } }

# The program, at the size Windows shows it with 140% text, reading example parts.
$src = "$root\demo"; $null = mkdir $src -Force
$ui = Get-Content "$root\source\Ui.cs" -Raw -Encoding UTF8; $core = Get-Content "$root\source\Core.cs" -Raw -Encoding UTF8
$ui = [regex]::Replace($ui, '(new Font\("Segoe UI", )(\d+)f', { param($m) $m.Groups[1].Value + ([double]$m.Groups[2].Value * 1.4).ToString('0.0', [Globalization.CultureInfo]::InvariantCulture) + 'f' })
$ui = $ui.Replace('new SizeF(96, 96)', 'new SizeF(68.571f, 68.571f)').Replace('Text = "PartsProof 1.0.1";', 'SuspendLayout(); Text = "PartsProof 1.0.1";').Replace('Controls.Add(root);', 'Controls.Add(root); ResumeLayout(false); PerformAutoScale();').Replace('Application.EnableVisualStyles();', 'Demo.Use(Environment.GetCommandLineArgs().Contains("after")); Application.EnableVisualStyles();')
$core = $core.Replace('d.DriveType == DriveType.Removable && d.IsReady', 'd.Name == @"U:\" && d.IsReady')
Set-Content "$src\Ui.cs" $ui -Encoding UTF8; Set-Content "$src\Core.cs" $core -Encoding UTF8
$csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo /optimize /target:winexe "/out:$src\PartsProof.exe" "/win32manifest:$root\source\app.manifest" "/win32icon:$root\source\app.ico" /r:System.Management.dll "$src\Core.cs" "$src\Ui.cs" "$root\video\Demo.cs"
if ($LASTEXITCODE) { exit 1 }

# 1. the real setup program, from the public release
Invoke-WebRequest https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof-Setup.exe -OutFile C:\PartsProof-Setup.exe
Take 'install' {
  $null = Start-Process C:\PartsProof-Setup.exe; $w = Win '*Setup*PartsProof*'; Mark 'open' $w.Current.BoundingRectangle; Start-Sleep 1
  $b = Named $w 'Install'; Click 'install' $b.Current.BoundingRectangle; Start-Sleep 1
  $b = Named $w 'Finish'; Mark 'done' $w.Current.BoundingRectangle; Start-Sleep 1; Click 'finish' $b.Current.BoundingRectangle; Start-Sleep 3
}
Get-Process PartsProof -ErrorAction SilentlyContinue | ForEach-Object { $null = $_.CloseMainWindow() }; Start-Sleep 2

# 2. before
Take 'before' {
  $p = Start-Process "$src\PartsProof.exe" -PassThru; $w = Win 'PartsProof 1*'; $null = [N]::SetForegroundWindow($p.MainWindowHandle); Mark 'open' $w.Current.BoundingRectangle; Start-Sleep 1
  $e = Named $w 'Customer or job name*'; $r = $e.Current.BoundingRectangle; $r.Y += $r.Height + 12
  Click 'name' $r; Start-Sleep -Milliseconds 300; foreach ($c in 'My laptop'.ToCharArray()) { [Windows.Forms.SendKeys]::SendWait([string]$c); Start-Sleep -Milliseconds 70 }
  Click 'one' (Named $w '1.*Before*').Current.BoundingRectangle
  Mark 'saved' (Named $w 'Saved. Record code*').Current.BoundingRectangle; Start-Sleep 1; Glide 1720 900; Start-Sleep 3
  Click 'copy' (Named $w 'Copy to USB*').Current.BoundingRectangle
  $y = $null; foreach ($i in 1..40) { foreach ($d in $A::RootElement.FindAll($T, (New-Object Windows.Automation.PropertyCondition $A::NameProperty, 'Yes'))) { $y = $d }; if ($y) { break }; Start-Sleep -Milliseconds 200 }
  Start-Sleep 1; Click 'yes' $y.Current.BoundingRectangle
  Mark 'copied' (Named $w 'Copied to*').Current.BoundingRectangle; Start-Sleep 3
}
Get-Process PartsProof | ForEach-Object { $null = $_.CloseMainWindow() }; Start-Sleep 2

# 3. after: one memory stick gone, another drive
Take 'after' {
  $p = Start-Process "$src\PartsProof.exe" 'after' -PassThru; $w = Win 'PartsProof 1*'; $null = [N]::SetForegroundWindow($p.MainWindowHandle); Mark 'open' $w.Current.BoundingRectangle; Start-Sleep 1
  $r = (Named $w 'Compare with*').Current.BoundingRectangle; $r.Y += $r.Height + 12; $r.Width = 560
  Click 'list' $r; Start-Sleep 1; $r.Y += $r.Height + 1; Click 'pick' $r; Start-Sleep 1
  Click 'two' (Named $w '2.*After*').Current.BoundingRectangle
  Mark 'result' (Named $w '* found. Ask*').Current.BoundingRectangle
  foreach ($c in 'Missing','Changed','Check by hand','Same model','Match') { foreach ($e in $w.FindAll($T, $any)) { $v = $null; if ($e.TryGetCurrentPattern([Windows.Automation.ValuePattern]::Pattern, [ref]$v) -and $v.Current.Value -eq $c) { Mark $c $e.Current.BoundingRectangle; break } } }
  Start-Sleep 1; Glide 1720 900; Start-Sleep 5
  Glide 1300 760; Start-Sleep 1; Mark 'scroll'; foreach ($i in 1..8) { [N]::mouse_event(0x800, 0, 0, -120, 0); Start-Sleep -Milliseconds 180 }; Start-Sleep 2
}
ConvertTo-Json $script:log -Depth 4 | Set-Content "$out\log.json" -Encoding ascii
