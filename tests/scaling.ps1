# Opens the program at different screen sizes and Windows text sizes, and checks that no words are cut off.
# This changes the screen settings, so run it only on a throwaway computer.
$ErrorActionPreference = 'Stop'
Add-Type -Namespace Win -Name Screen -MemberDefinition '[DllImport("user32.dll", SetLastError = true)] public static extern bool SystemParametersInfo(int action, int value, IntPtr pointer, int flags);'
& "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /main:Scaling /win32manifest:source\app.manifest /win32icon:source\app.ico /out:Scaling.exe /r:System.Management.dll source\Core.cs source\Ui.cs tests\Scaling.cs
if ($LASTEXITCODE) { exit 1 }
$null = mkdir shots -Force
$steps = 100, 125, 150, 175, 200, 225, 250
$bad = 0
Get-DisplayResolution | Out-String
Add-Type -Name Modes -Namespace Win -MemberDefinition '[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] public struct D { [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string N; public short a, b, Size, c; public int f, x, y, o, u; public short g, h, i, j, k; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string F; public short l; public int bits, w, hh, fl, hz, m1, m2, m3, m4, m5, m6, m7, m8; } [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool EnumDisplaySettings(string d, int n, ref D m);'
$m = New-Object Win.Modes+D; $m.Size = 220; $i = 0; $all = @(); while ([Win.Modes]::EnumDisplaySettings($null, $i++, [ref]$m)) { $all += "$($m.w)x$($m.hh)" }; 'MODES failed? ' + (($all | select -Unique) -join ' ')
foreach ($t in @(1920, 1080, 100), @(1920, 1080, 125), @(1920, 1080, 150), @(1920, 1080, 175), @(2560, 1600, 200), @(2560, 1600, 225), @(1366, 768, 125)) {
  $w, $h, $percent = $t
  "== $percent% on a ${w}x$h screen"
  $null = Set-DisplayResolution -Width $w -Height $h -Force
  Start-Sleep 1
  # 0x9F sets the text size at once, counted in steps from the recommended size.
  $null = [Win.Screen]::SystemParametersInfo(0x9F, $steps.IndexOf($percent), [IntPtr]::Zero, 1)
  Start-Sleep 2
  & .\Scaling.exe $percent "shots\$percent-$w" | Out-String
  if ($LASTEXITCODE) { $bad++ }
}
$null = [Win.Screen]::SystemParametersInfo(0x9F, 0, [IntPtr]::Zero, 1)
if ($bad) { "$bad of the sizes failed"; exit 1 }
