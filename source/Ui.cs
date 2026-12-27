using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace PcPartsCheck
{
    public class MainForm : Form
    {
        static readonly Color Ink = Color.FromArgb(28, 36, 48), Blue = Color.FromArgb(24, 84, 160), Soft = Color.FromArgb(245, 246, 248);
        static readonly Color BadB = Color.FromArgb(253, 227, 225), BadF = Color.FromArgb(140, 29, 24), WarnB = Color.FromArgb(255, 240, 204), WarnF = Color.FromArgb(107, 71, 0), GoodB = Color.FromArgb(220, 243, 227), GoodF = Color.FromArgb(20, 83, 45), GreyB = Color.FromArgb(230, 233, 238);
        readonly TextBox job = new TextBox();
        readonly ComboBox records = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        readonly Button before, after, report, folder, stick;
        readonly Label banner = new Label();
        readonly DataGridView grid = new DataGridView();
        readonly BackgroundWorker worker = new BackgroundWorker { WorkerReportsProgress = true };
        string lastReport;

        public MainForm()
        {
            // Windows scales the window once. Everything must be in place by then, or only the text grows and gets cut off.
            SuspendLayout();
            Text = "PartsProof 1.0.2";
            Font = new Font("Segoe UI", 10f); ForeColor = Ink; BackColor = Soft;
            AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(980, 700); MinimumSize = new Size(820, 600); StartPosition = FormStartPosition.CenterScreen;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 5 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var top = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, RowCount = 3, Margin = new Padding(0) };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            before = Btn("1.  Before service: save parts", true); after = Btn("2.  After service: compare", true);
            top.Controls.Add(Lbl("Customer or job name (optional)"), 0, 0); top.Controls.Add(Lbl("Compare with this saved record"), 1, 0);
            foreach (Control c in new Control[] { job, records, before, after }) { c.Dock = DockStyle.Fill; c.Margin = new Padding(4, 2, 4, 8); }
            top.Controls.Add(job, 0, 1); top.Controls.Add(records, 1, 1); top.Controls.Add(before, 0, 2); top.Controls.Add(after, 1, 2);

            banner.Dock = DockStyle.Fill; banner.AutoSize = true; banner.Padding = new Padding(12); banner.Margin = new Padding(4, 4, 4, 10); banner.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            grid.Dock = DockStyle.Fill; grid.Margin = new Padding(4, 0, 4, 8); grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false; grid.AllowUserToResizeRows = false; grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.GridColor = GreyB;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True; grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0); grid.DefaultCellStyle.Font = Font; grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold); grid.ScrollBars = ScrollBars.Vertical; grid.SizeChanged += (s, e) => FitRows(); grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 228, 246); grid.DefaultCellStyle.SelectionForeColor = Ink;

            var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0) };
            report = Btn("Open or print report", false); folder = Btn("Open records folder", false); report.Enabled = false;
            stick = Btn("Copy to USB stick", false); stick.Visible = !Store.OnStick();
            bottom.Controls.Add(report); bottom.Controls.Add(stick); bottom.Controls.Add(folder);
            var head = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2, Margin = new Padding(0, 0, 0, 12) };
            var name = Lbl("PartsProof"); name.Font = new Font("Segoe UI", 18f, FontStyle.Bold); name.ForeColor = Blue;
            var tag = Lbl("Did your repair shop change your PC parts? Find out."); tag.Font = new Font("Segoe UI", 11f);
            head.Controls.Add(name, 0, 0); head.Controls.Add(tag, 0, 1);
            root.Controls.Add(head, 0, 0); root.Controls.Add(top, 0, 1); root.Controls.Add(banner, 0, 2); root.Controls.Add(grid, 0, 3); root.Controls.Add(bottom, 0, 4);
            Controls.Add(root);
            ResumeLayout(false); PerformAutoScale();

            before.Click += (s, e) => Start(null);
            after.Click += (s, e) => { var r = records.SelectedItem as Saved; if (r != null) Start(r); };
            report.Click += (s, e) => Open(lastReport);
            folder.Click += (s, e) => Open(Store.Folder);
            stick.Click += (s, e) => CopyToStick();
            worker.DoWork += Work; worker.RunWorkerCompleted += Done;
            worker.ProgressChanged += (s, e) => Say((string)e.UserState, GreyB, Ink);
            FormClosing += (s, e) => { if (worker.IsBusy) e.Cancel = true; };
            Store.Prepare(); Refill(null);
            Say(records.Items.Count == 0 ? "Start with step 1, before you hand over the computer." : "Before service, use step 1. After service, choose the saved record and use step 2.", GreyB, Ink);
        }

        // Large Windows text (125%, 150%) can make the window taller than a small laptop screen, hiding the bottom buttons.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var area = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
            Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
        }

        void CopyToStick()
        {
            var sticks = Store.Sticks();
            if (sticks.Count == 0) { MessageBox.Show(this, "Plug in a USB stick, wait a few seconds, then press this button again.", "PartsProof", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            foreach (var d in sticks)
            {
                string name = d.Name + (d.VolumeLabel == "" ? "" : " (" + d.VolumeLabel + ")");
                if (MessageBox.Show(this, "Copy PartsProof and your saved lists to " + name + "?", "PartsProof", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) continue;
                try { Store.CopyTo(d.Name, Application.ExecutablePath); Say("Copied to " + name + ". Take the stick out and keep it at home during the repair.", GoodB, GoodF); }
                catch (Exception x) { Say("Could not copy to " + name + ": " + x.Message, BadB, BadF); }
                return;
            }
        }

        static Label Lbl(string t) { return new Label { Text = t, AutoSize = true, Margin = new Padding(4, 0, 4, 0) }; }
        static Button Btn(string t, bool main)
        {
            var b = new Button { Text = t, FlatStyle = FlatStyle.Flat, AutoSize = true, Padding = new Padding(10, main ? 8 : 3, 10, main ? 8 : 3), Margin = new Padding(4), BackColor = main ? Blue : Color.White, ForeColor = main ? Color.White : Ink };
            // A fixed height: with AutoSize, Windows measures the text wrapped in a narrow column and makes the button several lines tall.
            if (main) { b.AutoSize = false; b.Height = 48; b.Font = new Font("Segoe UI", 11f, FontStyle.Bold); b.FlatAppearance.BorderSize = 0; } else b.FlatAppearance.BorderColor = Color.FromArgb(170, 178, 190);
            b.EnabledChanged += (s, e) => { if (main) b.BackColor = b.Enabled ? Blue : Color.FromArgb(205, 211, 220); };
            return b;
        }
        void Say(string t, Color back, Color fore) { banner.Text = t; banner.BackColor = back; banner.ForeColor = fore; }
        void Open(string p) { try { Process.Start(p); } catch (Exception x) { MessageBox.Show(this, x.Message + "\n\n" + p, Text); } }
        void Refill(string select)
        {
            records.Items.Clear();
            foreach (var r in Store.All()) { records.Items.Add(r); if (r.File == select) records.SelectedItem = r; }
            if (records.SelectedIndex < 0 && records.Items.Count > 0) records.SelectedIndex = 0;
            after.Enabled = records.Items.Count > 0;
        }

        class Result { public Saved Before, Old; public Snapshot Now; public List<Row> Rows; public string Html; }
        public void Start(Saved old)
        {
            if (worker.IsBusy) return;
            before.Enabled = after.Enabled = report.Enabled = stick.Enabled = records.Enabled = job.Enabled = false; grid.Rows.Clear(); UseWaitCursor = true;
            Say("Reading the parts...", GreyB, Ink);
            worker.RunWorkerAsync(new object[] { old, job.Text });
        }
        void Work(object sender, DoWorkEventArgs e)
        {
            var a = (object[])e.Argument; var old = (Saved)a[0]; string name = (string)a[1];
            var snap = Hw.Take(old != null && name.Trim() == "" ? old.Snap.Job : name, t => worker.ReportProgress(0, t));
            var r = new Result { Now = snap, Old = old };
            if (old == null) { r.Before = Store.SaveBefore(snap); r.Html = r.Before.Html; }
            else { r.Rows = Comparer.Compare(old.Snap, snap); r.Html = Store.SaveAfter(old, snap, r.Rows); }
            e.Result = r;
        }
        void Cols(params string[] c)
        {
            grid.Rows.Clear(); grid.Columns.Clear();
            int[] w = c.Length == 5 ? new[] { 14, 13, 26, 26, 30 } : new[] { 16, 60, 34 };
            for (int i = 0; i < c.Length; i++) { int n = grid.Columns.Add("c" + i, c[i]); grid.Columns[n].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; grid.Columns[n].FillWeight = w[i]; grid.Columns[n].SortMode = DataGridViewColumnSortMode.NotSortable; }
        }
        // Row heights are measured here so long text always wraps and is never cut off.
        void FitRows()
        {
            using (var bold = new Font("Segoe UI", 10f, FontStyle.Bold))
                foreach (DataGridViewRow row in grid.Rows)
                {
                    int h = 0;
                    foreach (DataGridViewCell c in row.Cells)
                        h = Math.Max(h, TextRenderer.MeasureText(Convert.ToString(c.Value), bold, new Size(Math.Max(40, c.OwningColumn.Width - 16), 10000), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height);
                    row.Height = h + 12;
                }
        }
        void Tint(int row, int col, Color b, Color f) { var s = grid.Rows[row].Cells[col].Style; s.BackColor = b; s.ForeColor = f; s.Font = new Font("Segoe UI", 10f, FontStyle.Bold); }

        void Done(object sender, RunWorkerCompletedEventArgs e)
        {
            UseWaitCursor = false; before.Enabled = stick.Enabled = records.Enabled = job.Enabled = true; after.Enabled = records.Items.Count > 0;
            if (e.Error != null) { Say("The check did not finish: " + e.Error.Message, BadB, BadF); return; }
            var r = (Result)e.Result; lastReport = r.Html; report.Enabled = true;
            if (r.Before != null) ShowBefore(r); else ShowAfter(r);
            FitRows(); grid.ClearSelection();
        }
        void ShowBefore(Result r)
        {
            Refill(r.Before.File);
            Cols("Part", "Details", "What to do now");
            foreach (var p in r.Now.Parts)
            {
                bool weak = Comparer.Weak(new Snapshot { Parts = { p } }).Any(x => x.StartsWith(p.Type + ": ") && !x.EndsWith(": not detected"));
                int n = grid.Rows.Add(p.Type, p.Text(), weak ? (p.Type == "Screen panel" ? "Photograph the screen while it is on" : "Photograph the part or its sticker") : "Recorded");
                if (weak) Tint(n, 2, WarnB, WarnF);
            }
            foreach (string w in Comparer.Weak(r.Now).Where(x => x.EndsWith(": not detected") || x.EndsWith(": Windows could not read it")))
            { int i = w.IndexOf(": "); int n = grid.Rows.Add(w.Substring(0, i), w.Substring(i + 2), "Photograph the part or its sticker"); Tint(n, 2, WarnB, WarnF); }
            Say("Saved. Record code: " + r.Before.Code + ". Photograph this code. " + (Store.OnStick() ? "Keep the USB stick at home during the repair." : "Then press Copy to USB stick and keep the stick at home."), GoodB, GoodF);
        }
        void ShowAfter(Result r)
        {
            Cols("Result", "Part", "Before", "After", "Meaning");
            foreach (var x in r.Rows)
            {
                int n = grid.Rows.Add(Comparer.Label(x.Status), x.Type, x.Before, x.After, x.Why);
                if (x.Bad) Tint(n, 0, BadB, BadF); else if (x.Status == Status.Check) Tint(n, 0, WarnB, WarnF); else if (x.Status == Status.Match) Tint(n, 0, GoodB, GoodF); else Tint(n, 0, GreyB, Ink);
            }
            int bad = r.Rows.Count(x => x.Bad), chk = r.Rows.Count(x => x.Status == Status.Check);
            string t = bad > 0 ? bad + (bad == 1 ? " difference" : " differences") + " found. Ask the service centre." : "No differences found in the parts the software can read.";
            if (chk > 0) t += "  " + chk + (chk == 1 ? " part needs" : " parts need") + " a manual check.";
            bool other = Reports.OtherPc(r.Old.Snap, r.Now);
            if (other) t = "This may be a different computer from the saved record.  " + t;
            t += "  Record code: " + r.Old.Code + ".";
            if (bad > 0 || other) { Say(t, BadB, BadF); SystemSounds.Exclamation.Play(); }
            else if (chk > 0) Say(t, WarnB, WarnF); else Say(t, GoodB, GoodF);
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            // The uninstaller looks for this name and asks to close the program first. Everyone may see it, because
            // the program may have been started as administrator while the uninstaller was not.
            var rule = new MutexSecurity(); bool first;
            rule.AddAccessRule(new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), MutexRights.Synchronize, AccessControlType.Allow));
            rule.AddAccessRule(new MutexAccessRule(WindowsIdentity.GetCurrent().User, MutexRights.FullControl, AccessControlType.Allow));
            Mutex open = null;
            try { open = new Mutex(false, "PartsProofIsOpen", out first, rule); } catch (UnauthorizedAccessException) { }
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new MainForm());
            GC.KeepAlive(open);
        }
    }
}
