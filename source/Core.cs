// PartsProof - hardware reader, comparer and reports.
// Uses only components that ship with Windows (.NET Framework 4, WMI, powercfg).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

[assembly: AssemblyTitle("PartsProof")]
[assembly: AssemblyProduct("PartsProof")]
[assembly: AssemblyDescription("Did your repair shop change your PC parts? Find out.")]
[assembly: AssemblyVersion("1.0.2.0")]
[assembly: AssemblyFileVersion("1.0.2.0")]
[assembly: AssemblyInformationalVersion("1.0.2")]

namespace PcPartsCheck
{
    public class Part
    {
        public string Type = "", Name = "", Serial = "", Size = "", Note = "", Id = "";
        public long Hours = -1;                 // -1 = not reported

        public string Text()
        {
            string t = Name == "" ? "(no name reported)" : Name;
            if (Size != "") t += ", " + Size;
            if (Serial != "") t += ", S/N " + Serial;
            if (Note != "") t += " (" + Note + ")";
            return t;
        }
        public string ModelKey() { return ((Id != "" ? Id : Name) + "|" + Size).ToUpperInvariant(); }
    }

    public class Snapshot
    {
        public string AppVersion = "1.0.2", Date = "", Job = "", Computer = "", Model = "", SystemSerial = "", Windows = "";
        public string DriveSource = "", BatterySource = "", NetworkSource = "";
        public bool Laptop;
        public List<Part> Parts = new List<Part>();
        public List<string> Errors = new List<string>();
        public List<string> PciIds = new List<string>();
        public List<Part> Of(string type) { return Parts.Where(p => p.Type == type).ToList(); }
    }

    public enum Status { Missing, Changed, New, Check, SameModel, Match }

    public class Row
    {
        public Status Status; public string Type, Before, After, Why;
        public bool Bad { get { return Status == Status.Missing || Status == Status.Changed || Status == Status.New; } }
    }

    public class Rec : Dictionary<string, object>
    {
        public Rec() : base(StringComparer.OrdinalIgnoreCase) { }
        public string S(string k) { object v; return TryGetValue(k, out v) ? Hw.Clean(v) : ""; }
        public long N(string k) { long n; return long.TryParse(S(k), out n) ? n : 0; }
        public bool B(string k, bool missing) { string s = S(k); return s == "" ? missing : s.Equals("True", StringComparison.OrdinalIgnoreCase); }
    }

    /// Reads the parts of this computer.
    public static class Hw
    {
        const string Cim = @"root\cimv2", Wmi = @"root\wmi", Storage = @"root\Microsoft\Windows\Storage", NetNs = @"root\StandardCimv2";

        // Replaceable so the logic can be tested without real hardware.
        public static Func<string, string, string, List<Rec>> Query = WmiQuery;
        public static Func<string> BatteryXml = PowercfgXml;

        static List<Rec> WmiQuery(string ns, string cls, string related)
        {
            var list = new List<Rec>();
            var opt = new System.Management.EnumerationOptions { Timeout = TimeSpan.FromSeconds(40), ReturnImmediately = false };
            using (var s = new ManagementObjectSearcher(new ManagementScope(ns), new ObjectQuery("SELECT * FROM " + cls), opt))
            using (var col = s.Get())
                foreach (ManagementObject o in col)
                {
                    var r = new Rec();
                    foreach (PropertyData p in o.Properties) r[p.Name] = p.Value;
                    if (related != null)
                        try
                        {
                            foreach (ManagementObject c in o.GetRelated(related))
                                foreach (PropertyData p in c.Properties) r["rel." + p.Name] = p.Value;
                        }
                        catch { }       // needs administrator rights; optional
                    list.Add(r);
                    o.Dispose();
                }
            return list;
        }

        // Windows 8 and later. Returns null when this Windows has no battery report.
        static string PowercfgXml()
        {
            string f = Path.Combine(Path.GetTempPath(), "ppc" + Guid.NewGuid().ToString("N") + ".xml");
            try
            {
                var si = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "powercfg.exe"), "/batteryreport /xml /output \"" + f + "\"");
                si.UseShellExecute = false; si.CreateNoWindow = true;
                using (var p = Process.Start(si)) if (!p.WaitForExit(40000)) { p.Kill(); return null; }
                return File.Exists(f) ? File.ReadAllText(f) : null;
            }
            finally { try { File.Delete(f); } catch { } }
        }

        public static string Clean(object v)
        {
            if (v == null) return "";
            var a = v as ushort[];
            string s = a != null ? new string(a.Where(c => c > 0).Select(c => (char)c).ToArray()) : v.ToString();
            var b = new StringBuilder();
            foreach (char c in s) if (c >= ' ' && c < 0xD800) b.Append(c);
            return Regex.Replace(b.ToString(), @"\s+", " ").Trim();
        }
        public static string NormSerial(string s) { return Regex.Replace(s ?? "", "[^A-Za-z0-9]", "").ToUpperInvariant(); }

        static readonly Regex Fake = new Regex(@"^(0?123456789.*|1234|12345|123456|1234567|12345678|TOBEFILLED.*|DEFAULTSTRING|SYSTEMSERIALNUMBER|BASEBOARDSERIALNUMBER|CHASSISSERIALNUMBER|NOTSPECIFIED|NOTAVAILABLE|NOTAPPLICABLE|SERNUM\d*|SERIALNUMBER|SERIAL|NONE|NULL|UNKNOWN|EMPTY|INVALID|OEM|XXXX.*)$");
        /// True only if the serial looks real. Many cheap parts report placeholders.
        public static bool GoodSerial(string s)
        {
            string n = NormSerial(s);
            return n.Length >= 4 && n.Distinct().Count() > 1 && !Fake.IsMatch(n);
        }
        static string PciId(string pnp)
        {
            var m = Regex.Match(pnp.ToUpperInvariant(), "VEN_[0-9A-F]{4}&DEV_[0-9A-F]{4}(&SUBSYS_[0-9A-F]{8})?");
            return m.Success ? m.Value : "";
        }
        static bool IsPci(string pnp) { return pnp.StartsWith(@"PCI\", StringComparison.OrdinalIgnoreCase); }
        static string GB(long b, double unit) { return b > 0 ? Math.Round(b / unit) + " GB" : ""; }
        static string Join(params string[] a) { return string.Join(" ", a.Where(x => x != "").ToArray()); }

        // A failed reader is recorded, so it is never mistaken for a missing part.
        static void Read(Snapshot s, string type, Func<IEnumerable<Part>> f)
        {
            try { foreach (var p in f().ToList()) { p.Type = type; s.Parts.Add(p); } }
            catch { s.Errors.Add(type); }
        }

        public static Snapshot Take(string job, Action<string> progress)
        {
            var s = new Snapshot { Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), Job = Clean(job), Computer = Environment.MachineName };
            Action<string> say = progress ?? (x => { });
            say("Reading the motherboard and processor...");
            try { s.Laptop = Query(Cim, "Win32_ComputerSystem", null)[0].N("PCSystemType") == 2; } catch { }
            try { var r = Query(Cim, "Win32_ComputerSystemProduct", null)[0]; s.Model = Join(r.S("Vendor"), r.S("Name")); s.SystemSerial = r.S("IdentifyingNumber"); } catch { }
            try { var r = Query(Cim, "Win32_OperatingSystem", null)[0]; s.Windows = Join(r.S("Caption"), r.S("Version")); } catch { }
            try { s.Laptop |= Query(Cim, "Win32_SystemEnclosure", null).Any(r => { object v; var t = r.TryGetValue("ChassisTypes", out v) ? v as ushort[] : null; return t != null && t.Any(x => new[] { 8, 9, 10, 14, 30, 31, 32 }.Contains((int)x)); }); } catch { }

            Read(s, "Motherboard", () => Query(Cim, "Win32_BaseBoard", null).Select(r => new Part { Name = Join(r.S("Manufacturer"), r.S("Product")), Serial = r.S("SerialNumber") }));
            Read(s, "Processor", () => Query(Cim, "Win32_Processor", null).Select(r => new Part { Name = r.S("Name"), Note = r.N("NumberOfCores") + " cores" }));
            say("Reading the RAM...");
            Read(s, "RAM", () => Query(Cim, "Win32_PhysicalMemory", null).Select(r => new Part { Name = Join(r.S("Manufacturer"), r.S("PartNumber")), Serial = r.S("SerialNumber"), Size = GB(r.N("Capacity"), 1073741824), Note = Join(r.N("Speed") > 0 ? r.S("Speed") + " MHz" : "", r.S("DeviceLocator")) }));
            say("Reading the drives...");
            Read(s, "Drive", () => Drives(s));
            say("Reading the battery...");
            Read(s, "Battery", () => Batteries(s));
            say("Reading graphics, network and screen...");
            Read(s, "Graphics", () => Query(Cim, "Win32_VideoController", null).Where(r => IsPci(r.S("PNPDeviceID"))).Select(r => new Part { Name = r.S("Name"), Id = PciId(r.S("PNPDeviceID")) }));
            Read(s, "Network card", () => Network(s));
            if (s.Laptop)
            {
                Read(s, "Screen panel", () =>
                {
                    var inside = Query(Wmi, "WmiMonitorConnectionParams", null).Where(r => new[] { 6L, 11L, 13L, 2147483648L }.Contains(r.N("VideoOutputTechnology") & 0xFFFFFFFFL)).Select(r => r.S("InstanceName")).ToList();
                    return Query(Wmi, "WmiMonitorID", null).Where(r => inside.Contains(r.S("InstanceName"))).Select(r => new Part { Name = Join(r.S("ManufacturerName"), r.S("ProductCodeID"), r.S("UserFriendlyName")), Serial = r.S("SerialNumberID") });
                });
            }
            try
            {
                var pnp = Query(Cim, "Win32_PnPEntity", null);
                s.PciIds = pnp.Select(r => r.S("PNPDeviceID")).Where(IsPci).Select(PciId).Where(x => x != "").Distinct().ToList();
                if (s.Laptop) foreach (var r in pnp.Where(r => r.S("PNPClass") == "Camera" && r.B("Present", true))) s.Parts.Add(new Part { Type = "Camera", Name = r.S("Name") });
            }
            catch { if (s.Laptop) s.Errors.Add("Camera"); }
            return s;
        }

        static IEnumerable<Part> Drives(Snapshot s)
        {
            List<Rec> d = null;
            try { d = Query(Storage, "MSFT_PhysicalDisk", "MSFT_StorageReliabilityCounter"); } catch { }
            if (d != null && d.Count > 0)               // Windows 8 and later
            {
                s.DriveSource = "storage";
                var external = new[] { 7L, 9L, 12L, 14L, 15L };     // USB, iSCSI, SD card, virtual
                return d.Where(r => !external.Contains(r.N("BusType"))).Select(r =>
                {
                    long h = r.N("rel.PowerOnHours");
                    long health = r.N("HealthStatus");
                    return new Part { Name = r.S("FriendlyName"), Serial = r.S("SerialNumber"), Size = GB(r.N("Size"), 1e9), Hours = h > 0 ? h : -1, Note = Join(h > 0 ? h + " hours used" : "", health == 1 ? "HEALTH WARNING" : health == 2 ? "UNHEALTHY" : "") };
                });
            }
            s.DriveSource = "classic";                   // Windows 7
            return Query(Cim, "Win32_DiskDrive", null).Where(r => r.S("InterfaceType") != "USB" && !r.S("MediaType").StartsWith("Removable"))
                .Select(r => new Part { Name = r.S("Model"), Serial = r.S("SerialNumber"), Size = GB(r.N("Size"), 1e9) });
        }

        static IEnumerable<Part> Batteries(Snapshot s)
        {
            string xml = null;
            try { xml = BatteryXml(); } catch { }
            var list = new List<Part>();
            if (xml != null)                             // Windows 8 and later
            {
                s.BatterySource = "report";
                var x = new XmlDocument { XmlResolver = null }; x.LoadXml(xml.TrimStart('\uFEFF'));
                foreach (XmlNode b in x.SelectNodes("//*[local-name()='Batteries']/*[local-name()='Battery']"))
                {
                    Func<string, string> g = k => { var n = b.SelectSingleNode("*[local-name()='" + k + "']"); return n == null ? "" : Clean(n.InnerText); };
                    long des, full; long.TryParse(g("DesignCapacity"), out des); long.TryParse(g("FullChargeCapacity"), out full);
                    list.Add(new Part { Name = Join(g("Manufacturer"), g("Id")), Serial = g("SerialNumber"), Size = des > 0 ? des + " mWh" : "", Note = des > 0 && full > 0 ? "holds " + Math.Round(100.0 * full / des) + "% of original charge" : "" });
                }
                return list;
            }
            s.BatterySource = "classic";                 // Windows 7, or no battery (powercfg then makes no report)
            if (Query(Cim, "Win32_Battery", null).Count == 0) { s.BatterySource = "none"; return list; }
            return Query(Wmi, "BatteryStaticData", null).Select(r => new Part { Name = Join(r.S("ManufactureName"), r.S("DeviceName")), Serial = r.S("SerialNumber"), Size = r.N("DesignedCapacity") > 0 ? r.N("DesignedCapacity") + " mWh" : "" });
        }

        static IEnumerable<Part> Network(Snapshot s)
        {
            List<Rec> a = null;
            try { a = Query(NetNs, "MSFT_NetAdapter", null); } catch { }
            if (a != null)
            {
                s.NetworkSource = "netadapter";
                return a.Where(r => r.B("HardwareInterface", false) && IsPci(r.S("PnPDeviceID"))).Select(r => new Part { Name = r.S("InterfaceDescription"), Serial = r.S("PermanentAddress"), Id = PciId(r.S("PnPDeviceID")) });
            }
            s.NetworkSource = "classic";
            return Query(Cim, "Win32_NetworkAdapter", null).Where(r => r.B("PhysicalAdapter", false) && IsPci(r.S("PNPDeviceID"))).Select(r => new Part { Name = r.S("Name"), Serial = r.S("MACAddress"), Id = PciId(r.S("PNPDeviceID")) });
        }
    }

    public static class Comparer
    {
        public static readonly string[] Types = { "Motherboard", "Processor", "RAM", "Drive", "Battery", "Graphics", "Network card", "Screen panel", "Camera" };
        static readonly string[] NoSerial = { "Processor", "Graphics", "Camera" };   // Windows cannot read a serial for these
        static readonly string[] Expected = { "Motherboard", "Processor", "RAM", "Drive", "Graphics" };
        static readonly string[] Unsure = { "Screen panel", "Camera" };              // a closed lid or missing driver can hide these

        static Row R(Status st, string type, Part b, Part a, string why) { return new Row { Status = st, Type = type, Before = b == null ? "-" : b.Text(), After = a == null ? "-" : a.Text(), Why = why }; }
        static bool HoursFell(Part b, Part a) { return b.Hours >= 0 && a.Hours >= 0 && a.Hours < b.Hours; }

        public static List<Row> Compare(Snapshot old, Snapshot now)
        {
            const string fell = "Hours used went down. That should not happen on the same drive.";
            var rows = new List<Row>();
            foreach (string type in Types)
            {
                var b = old.Of(type); var a = now.Of(type);
                if (old.Errors.Contains(type) || now.Errors.Contains(type)) { rows.Add(R(Status.Check, type, b.FirstOrDefault(), a.FirstOrDefault(), "Windows could not read this part in at least one check. Please check it by hand.")); continue; }
                if (b.Count == 0 && a.Count == 0)
                {
                    if (Expected.Contains(type) || (type == "Battery" && (old.Laptop || now.Laptop))) rows.Add(R(Status.Check, type, null, null, "Not detected in either check. Please check it by hand."));
                    continue;
                }
                bool otherReader = (type == "Drive" && old.DriveSource != now.DriveSource) || (type == "Battery" && old.BatterySource != now.BatterySource && old.BatterySource != "none" && now.BatterySource != "none") || (type == "Network card" && old.NetworkSource != now.NetworkSource);

                // 1. same real serial number
                foreach (var p in b.Where(x => Hw.GoodSerial(x.Serial)).ToList())
                {
                    var m = a.FirstOrDefault(x => Hw.NormSerial(x.Serial) == Hw.NormSerial(p.Serial));
                    if (m == null) continue;
                    b.Remove(p); a.Remove(m);
                    if (HoursFell(p, m)) rows.Add(R(Status.Changed, type, p, m, fell));
                    else if (p.Size != m.Size) rows.Add(R(type == "Battery" ? Status.Check : Status.Changed, type, p, m, "Same serial number but a different size."));
                    else rows.Add(R(Status.Match, type, p, m, "Same serial number."));
                }
                // 2. same model, but no serial to prove it on at least one side
                foreach (var p in b.ToList())
                {
                    var m = a.FirstOrDefault(x => x.ModelKey() == p.ModelKey() && !(Hw.GoodSerial(p.Serial) && Hw.GoodSerial(x.Serial)));
                    if (m == null) continue;
                    b.Remove(p); a.Remove(m);
                    if (HoursFell(p, m)) rows.Add(R(Status.Changed, type, p, m, fell));
                    else if (NoSerial.Contains(type)) rows.Add(R(Status.SameModel, type, p, m, "Same model. Windows cannot read a serial number for this kind of part."));
                    else rows.Add(R(Status.Check, type, p, m, "Same model, but no usable serial number to prove it is the same piece. " + (type == "Screen panel" ? "Look at the screen and compare it with your photo." : "Compare the sticker with your photo.")));
                }
                // 3. the card is inside, only its driver is missing (common after Windows is reinstalled)
                foreach (var p in b.Where(x => x.Id != "" && !a.Any(y => y.Id == x.Id) && now.PciIds.Contains(x.Id)).ToList()) { b.Remove(p); rows.Add(R(Status.Check, type, p, null, "The same model is still inside, but its driver is not installed. Install the driver and check again.")); }
                foreach (var p in a.Where(x => x.Id != "" && !old.Of(type).Any(y => y.Id == x.Id) && old.PciIds.Contains(x.Id)).ToList()) { a.Remove(p); rows.Add(R(Status.Check, type, null, p, "This model was already inside before, but its driver was not installed then.")); }
                // 4. whatever is left is different, gone or new
                while (b.Count > 0 && a.Count > 0)
                {
                    var p = b[0]; var m = a.FirstOrDefault(x => x.ModelKey() == p.ModelKey()) ?? a[0];
                    b.Remove(p); a.Remove(m);
                    if (otherReader) rows.Add(R(Status.Check, type, p, m, "Windows was changed or upgraded and reports this part differently. Compare the sticker with your photo."));
                    else rows.Add(R(Status.Changed, type, p, m, p.ModelKey() == m.ModelKey() ? "Same model, but a different serial number, so it looks like another piece." : "A different part is installed now."));
                }
                bool unsure = Unsure.Contains(type) || otherReader;
                foreach (var p in b) rows.Add(R(unsure ? Status.Check : Status.Missing, type, p, null, "It was detected before service but not now." + (unsure ? " Please check it by hand." : "")));
                foreach (var p in a) rows.Add(R(unsure ? Status.Check : Status.New, type, null, p, "It was not detected before service." + (unsure ? " Please check it by hand." : "")));
            }
            return rows.OrderBy(r => (int)r.Status).ToList();
        }

        /// Parts the software cannot fully track. The owner should photograph them before service.
        public static List<string> Weak(Snapshot s)
        {
            var w = s.Parts.Where(p => !NoSerial.Contains(p.Type) && !Hw.GoodSerial(p.Serial)).Select(p => p.Type + ": " + p.Text()).ToList();
            w.AddRange(s.Errors.Select(e => e + ": Windows could not read it"));
            foreach (string t in Expected.Concat(s.Laptop ? new[] { "Battery", "Screen panel" } : new string[0]))
                if (!s.Errors.Contains(t) && s.Of(t).Count == 0) w.Add(t + ": not detected");
            return w;
        }
        public static string Label(Status s)
        {
            switch (s) { case Status.Missing: return "Missing"; case Status.Changed: return "Changed"; case Status.New: return "New part"; case Status.Check: return "Check by hand"; case Status.SameModel: return "Same model"; default: return "Match"; }
        }
    }

    public static class Reports
    {
        public static readonly string[] ByHand = { "Charger and cable", "Screen: scratches, spots, brightness", "Keyboard and touchpad: press every key", "Speakers, microphone and camera", "All ports: USB, HDMI, headphone, charging", "Fan noise and heat after 10 minutes", "Wi-Fi and Bluetooth", "Body, hinges and all screws" };
        const string Css = "body{font:16px/1.5 'Segoe UI',Arial,sans-serif;color:#1c2430;background:#f5f6f8;margin:0;padding:24px}.m{max-width:960px;margin:auto}.brand{font-weight:700;color:#1854a0;margin:0 0 12px}h1{font-size:26px;margin:0 0 4px}h2{font-size:19px;margin:28px 0 8px}.box{padding:14px 18px;border-radius:8px;margin:16px 0;font-size:18px;font-weight:600}.bad{background:#fde3e1;color:#8c1d18}.warn{background:#fff0cc;color:#6b4700}.good{background:#dcf3e3;color:#14532d}.grey{background:#e6e9ee;color:#39424e}table{width:100%;border-collapse:collapse;background:#fff}th,td{text-align:left;vertical-align:top;padding:10px;border-bottom:1px solid #dfe3e8;word-wrap:break-word}td b{white-space:nowrap;padding:3px 8px;border-radius:5px;font-size:14px}.sign{margin-top:48px}.sign td{border:0;border-top:1px solid #39424e;width:50%}@media print{body{background:#fff;padding:0}*{-webkit-print-color-adjust:exact;print-color-adjust:exact}tr{page-break-inside:avoid}}";
        static string E(string s) { return WebUtility.HtmlEncode(s ?? ""); }
        static string List(IEnumerable<string> l) { return "<ul>" + string.Concat(l.Select(x => "<li>" + E(x) + "</li>").ToArray()) + "</ul>"; }
        static string Page(string title, string body)
        {
            return "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><title>" + "PartsProof: " + E(title) + "</title><style>" + Css + "</style></head><body><div class=\"m\"><p class=\"brand\">PartsProof</p>" + body
                + "<h2>Always check these by hand</h2><p>No software can confirm them.</p>" + List(ByHand) + "<table class=\"sign\"><tr><td>Customer signature</td><td>Service centre signature</td></tr></table></div></body></html>";
        }
        static string Head(string h, Snapshot s) { return "<h1>" + E(h) + "</h1><p>" + (s.Job != "" ? "<strong>" + E(s.Job) + "</strong><br>" : "") + E(s.Model) + ", " + E(s.Computer) + (Hw.GoodSerial(s.SystemSerial) ? ", S/N " + E(s.SystemSerial) : "") + "<br>"; }

        public static string Before(Snapshot s, string code)
        {
            var o = new StringBuilder(Head("Before service", s) + E(s.Date) + "</p><div class=\"box grey\">Record code: " + E(code) + "<br>Take a photo of this code.</div><h2>Parts found</h2><table><tr><th>Part</th><th>Details</th></tr>");
            foreach (var p in s.Parts) o.Append("<tr><td>" + E(p.Type) + "</td><td>" + E(p.Text()) + "</td></tr>");
            o.Append("</table>");
            var w = Comparer.Weak(s);
            if (w.Count > 0) o.Append("<div class=\"box warn\">Photograph these parts or their stickers now. The software cannot fully track them.</div>" + List(w));
            return Page("Before service", o.ToString());
        }
        public static string After(Snapshot old, Snapshot now, List<Row> rows, string code)
        {
            int bad = rows.Count(r => r.Bad), chk = rows.Count(r => r.Status == Status.Check);
            var o = new StringBuilder(Head("After service", now) + "Before: " + E(old.Date) + ". After: " + E(now.Date) + ".<br>Before record code: <strong>" + E(code) + "</strong>. It should match the code photographed before service.</p>");
            if (OtherPc(old, now)) o.Append("<div class=\"box bad\">This may be a different computer. Before: " + E(old.Model) + ". Now: " + E(now.Model) + ".</div>");
            if (bad > 0) o.Append("<div class=\"box bad\">" + bad + (bad == 1 ? " difference" : " differences") + " found. Ask the service centre.</div>");
            if (chk > 0) o.Append("<div class=\"box warn\">" + chk + (chk == 1 ? " part needs" : " parts need") + " a manual check.</div>");
            if (bad + chk == 0) o.Append("<div class=\"box good\">No differences found in the parts the software can read.</div>");
            o.Append("<h2>Part by part</h2><table><tr><th>Result</th><th>Part</th><th>Before</th><th>After</th><th>Meaning</th></tr>");
            foreach (var r in rows) o.Append("<tr><td><b class=\"" + (r.Bad ? "bad" : r.Status == Status.Check ? "warn" : r.Status == Status.Match ? "good" : "grey") + "\">" + Comparer.Label(r.Status) + "</b></td><td>" + E(r.Type) + "</td><td>" + E(r.Before) + "</td><td>" + E(r.After) + "</td><td>" + E(r.Why) + "</td></tr>");
            return Page("After service", o + "</table><p>A change is not always wrong. A repair can replace a part, so compare this with the bill.</p>");
        }
        public static bool OtherPc(Snapshot a, Snapshot b) { return a.Model != "" && b.Model != "" && a.Model != b.Model; }
    }

    public class Saved { public string File; public Snapshot Snap; public string Html, Code; public override string ToString() { return Snap.Date + "   " + (Snap.Job != "" ? Snap.Job : Snap.Computer); } }

    public static class Store
    {
        public const string FolderName = "PartsProof Records";
        static readonly string Here = AppDomain.CurrentDomain.BaseDirectory;
        static readonly string Documents = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), FolderName);
        public static string Folder = FolderFor(Here);
        static readonly XmlSerializer Ser = new XmlSerializer(typeof(Snapshot));

        /// Beside the program, so a USB stick carries the records. In Documents when the program is installed
        /// (uninstalling must not take the records away) or opened from inside a zip (Windows clears that place).
        public static string FolderFor(string programFolder)
        {
            bool installed = File.Exists(Path.Combine(programFolder, "unins000.exe")) || programFolder.IndexOf(@"\WindowsApps\", StringComparison.OrdinalIgnoreCase) >= 0;   // setup program or Microsoft Store
            bool temporary = programFolder.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase);
            return installed || temporary ? Documents : Path.Combine(programFolder, FolderName);
        }
        public static void Prepare()
        {
            try { Directory.CreateDirectory(Folder); string t = Path.Combine(Folder, "write.tmp"); File.WriteAllText(t, ""); File.Delete(t); }
            catch { Folder = Documents; Directory.CreateDirectory(Folder); }   // a read-only place
        }
        public static List<DriveInfo> Sticks()
        {
            return DriveInfo.GetDrives().Where(d => { try { return d.DriveType == DriveType.Removable && d.IsReady; } catch { return false; } }).ToList();
        }
        public static bool OnStick() { return Sticks().Any(d => Here.StartsWith(d.Name, StringComparison.OrdinalIgnoreCase)); }
        /// Copies the program and every saved record, so the comparison still works if the drive is replaced.
        public static void CopyTo(string root, string program)
        {
            string to = Path.Combine(root, FolderName);
            Directory.CreateDirectory(to);
            File.Copy(program, Path.Combine(root, "PartsProof.exe"), true);
            foreach (string f in Directory.GetFiles(Folder)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
        }
        public static string Code(byte[] b) { using (var h = SHA256.Create()) { string s = BitConverter.ToString(h.ComputeHash(b)).Replace("-", ""); return s.Substring(0, 4) + "-" + s.Substring(4, 4); } }
        static string Name(string kind, Snapshot s) { return Path.Combine(Folder, kind + "_" + Regex.Replace(s.Computer, @"[^\w-]", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)); }

        public static Saved SaveBefore(Snapshot s)
        {
            byte[] data;
            using (var ms = new MemoryStream()) { Ser.Serialize(ms, s); data = ms.ToArray(); }
            string f = Name("Before", s);
            File.WriteAllBytes(f + ".pcparts", data);
            var r = new Saved { File = f + ".pcparts", Snap = s, Html = f + ".html", Code = Code(data) };
            File.WriteAllText(r.Html, Reports.Before(s, r.Code), new UTF8Encoding(true));
            return r;
        }
        public static Saved Load(string f)
        {
            byte[] d = File.ReadAllBytes(f);
            using (var ms = new MemoryStream(d))
            using (var x = XmlReader.Create(ms, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit }))
                return new Saved { File = f, Snap = (Snapshot)Ser.Deserialize(x), Code = Code(d) };
        }
        public static List<Saved> All()
        {
            var l = new List<Saved>();
            var folders = new List<string> { Folder };
            folders.AddRange(Sticks().Select(d => Path.Combine(d.Name, FolderName)));
            foreach (string folder in folders.Distinct(StringComparer.OrdinalIgnoreCase))
                try
                {
                    foreach (string f in Directory.GetFiles(folder, "Before_*.pcparts"))
                        try { var r = Load(f); if (!l.Any(x => x.Code == r.Code)) l.Add(r); } catch { }
                }
                catch { }       // no records there
            string me = Environment.MachineName;
            return l.OrderByDescending(x => x.Snap.Computer == me).ThenByDescending(x => x.Snap.Date).ToList();
        }
        public static string SaveAfter(Saved old, Snapshot now, List<Row> rows)
        {
            string f = Name("After", now) + ".html";
            File.WriteAllText(f, Reports.After(old.Snap, now, rows, old.Code), new UTF8Encoding(true));
            return f;
        }
    }
}
