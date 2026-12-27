// Opens the real window with made-up parts at the current Windows text size and checks that no words are cut off.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using PcPartsCheck;

static class Scaling
{
    static readonly Dictionary<string, List<Rec>> Pc = new Dictionary<string, List<Rec>>();
    static int failures;

    static Rec Item(params object[] a) { var r = new Rec(); for (int i = 0; i < a.Length; i += 2) r[(string)a[i]] = a[i + 1]; return r; }
    static Rec Ram(string serial, string slot) { return Item("Manufacturer", "Example", "PartNumber", "RAM", "SerialNumber", serial, "Capacity", 8589934592L, "Speed", 3200, "DeviceLocator", slot); }
    static Rec Disk(string serial) { return Item("BusType", 17, "FriendlyName", "Example SSD", "SerialNumber", serial, "Size", 512000000000L, "HealthStatus", 0, "rel.PowerOnHours", 5000); }

    [STAThread]
    static int Main(string[] args)
    {
        int percent = int.Parse(args[0]); string picture = args[1];
        Pc["Win32_BaseBoard"] = new List<Rec> { Item("Manufacturer", "Example", "Product", "B1", "SerialNumber", "MB998877") };
        Pc["Win32_Processor"] = new List<Rec> { Item("Name", "Example CPU", "NumberOfCores", 8) };
        Pc["Win32_PhysicalMemory"] = new List<Rec> { Ram("1A2B3C4D", "slot A"), Ram("5E6F7A8B", "slot B") };
        Pc["MSFT_PhysicalDisk"] = new List<Rec> { Disk("0025AA38B1") };
        Hw.Query = (scope, name, related) => Pc.ContainsKey(name) ? Pc[name] : new List<Rec>();
        Hw.BatteryXml = () => null;
        Store.Folder = Path.Combine(Path.GetTempPath(), "PartsProof scaling " + Guid.NewGuid().ToString("N"));

        Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
        using (var g = Graphics.FromHwnd(IntPtr.Zero))
            Check(Math.Round(g.DpiX / 96 * 100) == percent, "Windows shows text at " + percent + "%, measured " + Math.Round(g.DpiX / 96 * 100) + "%");
        var form = new MainForm { TopMost = true };
        int step = 0; var timer = new Timer { Interval = 3000 };
        timer.Tick += (s, e) =>
        {
            step++;
            if (step == 1) { Look(form, "start"); form.Start(null); }
            else if (step == 2)
            {
                Look(form, "before"); Snap(form, picture + "-before.png");
                Pc["Win32_PhysicalMemory"].RemoveAt(1); Pc["MSFT_PhysicalDisk"][0] = Disk("ZZ11YY22");
                form.Start(Store.All()[0]);
            }
            else { timer.Stop(); Look(form, "after"); Snap(form, picture + "-after.png"); form.Close(); }
        };
        form.Shown += (s, e) => timer.Start();
        Application.Run(form);
        try { Directory.Delete(Store.Folder, true); } catch (IOException) { }
        return failures == 0 ? 0 : 1;
    }

    static void Check(bool ok, string what) { Console.WriteLine((ok ? "PASS " : "FAIL ") + what); if (!ok) failures++; }

    static IEnumerable<Control> All(Control c) { return c.Controls.Cast<Control>().SelectMany(x => new[] { x }.Concat(All(x))); }

    static void Look(Form form, string screen)
    {
        var area = Screen.FromControl(form).WorkingArea;
        Check(area.Contains(form.Bounds), screen + ": the window " + form.Width + "x" + form.Height + " fits the screen " + area.Width + "x" + area.Height);
        foreach (var c in All(form).Where(x => x.Visible && (x is Button || x is Label)))
        {
            // Labels may wrap onto more lines; buttons may not.
            int room = c.ClientSize.Width - c.Padding.Horizontal, tall = c.ClientSize.Height - c.Padding.Vertical;
            var need = c is Label ? TextRenderer.MeasureText(c.Text, c.Font, new Size(room, 10000), TextFormatFlags.WordBreak) : TextRenderer.MeasureText(c.Text, c.Font, Size.Empty, TextFormatFlags.NoPadding);
            if (c is Button) need.Height += 6;   // Windows keeps a small edge inside a button
            var seen = form.RectangleToClient(c.Parent.RectangleToScreen(c.Bounds));
            Check(need.Height <= tall && need.Width <= room + 1 && form.ClientRectangle.Contains(seen),
                screen + ": \"" + (c.Text.Length > 32 ? c.Text.Substring(0, 32) + "..." : c.Text) + "\" needs " + need.Width + "x" + need.Height + ", has " + room + "x" + tall);
        }
        var grid = All(form).OfType<DataGridView>().First();
        foreach (DataGridViewRow row in grid.Rows)
            foreach (DataGridViewCell cell in row.Cells)
            {
                int widest = Convert.ToString(cell.Value).Split(' ').Max(w => TextRenderer.MeasureText(w, cell.InheritedStyle.Font, Size.Empty, TextFormatFlags.NoPadding).Width), space = cell.Size.Width - cell.InheritedStyle.Padding.Horizontal;
                if (widest > space) Check(false, screen + ": the longest word in \"" + cell.Value + "\" needs " + widest + ", has " + space);
            }
        int least = grid.ColumnHeadersHeight + (grid.Rows.Count > 0 ? grid.Rows[0].Height : 0);
        Check(grid.Height >= least, screen + ": the table shows at least one row, needs " + least + ", has " + grid.Height);
    }

    struct Edges { public int Left, Top, Right, Bottom; }
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out Edges value, int size);
    static void Snap(Form form, string file)
    {
        Edges r; DwmGetWindowAttribute(form.Handle, 9, out r, 16);
        using (var b = new Bitmap(r.Right - r.Left, r.Bottom - r.Top))
        using (var g = Graphics.FromImage(b)) { g.CopyFromScreen(r.Left, r.Top, 0, 0, b.Size); b.Save(file); }
    }
}
