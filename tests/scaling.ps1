# Opens the program at different screen sizes and Windows text sizes, and checks that no words are cut off.
# This changes the screen settings, so run it only on a throwaway computer.
$ErrorActionPreference = 'Stop'
Add-Type -Namespace Win -Name Screen -MemberDefinition '[DllImport("user32.dll", SetLastError = true)] public static extern bool SystemParametersInfo(int action, int value, IntPtr pointer, int flags);'
& "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /main:Scaling /win32manifest:source\app.manifest /win32icon:source\app.ico /out:Scaling.exe /r:System.Management.dll source\Core.cs source\Ui.cs tests\Scaling.cs
if ($LASTEXITCODE) { exit 1 }
$null = mkdir shots -Force
$steps = 100, 125, 150, 175, 200, 225, 250
$bad = 0
Add-Type -ReferencedAssemblies System.Windows.Forms -TypeDefinition 'using System; using System.Runtime.InteropServices; public static class Modes { [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplaySettingsW(string d, int n, byte[] m); public static string All() { var b = new byte[220]; b[68] = 220; string s = ""; for (int i = 0; EnumDisplaySettingsW(null, i, b); i++) { string x = " " + BitConverter.ToInt32(b, 172) + "x" + BitConverter.ToInt32(b, 176); if (!s.Contains(x)) s += x; } return s; } }'
"MODES failed?" + [Modes]::All()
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
