// Tests for PartsProof. No argument: made-up parts. "real": reads this computer twice and compares.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using PcPartsCheck;

static class Tests
{
    static int failed, count;
    static Dictionary<string, List<Rec>> pc;
    static string battery;

    static Rec O(params object[] a) { var r = new Rec(); for (int i = 0; i < a.Length; i += 2) r[(string)a[i]] = a[i + 1]; return r; }
    static List<Rec> L(params Rec[] r) { return r.ToList(); }
    static ushort[] U(string s) { return s.Select(c => (ushort)c).ToArray(); }
    static Rec Ram(string serial, string slot) { return O("Manufacturer", "Example", "PartNumber", "RAM", "SerialNumber", serial, "Capacity", 8589934592UL, "Speed", 3200u, "DeviceLocator", slot); }
    static Rec Disk(string serial, int hours, int bus) { return O("BusType", bus, "FriendlyName", "Example SSD", "SerialNumber", serial, "Size", 512000000000UL, "HealthStatus", 0, "rel.PowerOnHours", hours); }
    static string Bat(string serial) { return "<BatteryReport xmlns=\"http://schemas.microsoft.com/battery/2012\"><Batteries><Battery><Id>BAT-51</Id><Manufacturer>Example</Manufacturer><SerialNumber>" + serial + "</SerialNumber><DesignCapacity>50000</DesignCapacity><FullChargeCapacity>41000</FullChargeCapacity></Battery></Batteries></BatteryReport>"; }

    static void Reset()
    {
        battery = Bat("7788A");
        pc = new Dictionary<string, List<Rec>> {
            { "Win32_ComputerSystem", L(O("PCSystemType", 2)) },
            { "Win32_ComputerSystemProduct", L(O("Vendor", "Example", "Name", "Laptop 14", "IdentifyingNumber", "SYS123A")) },
            { "Win32_OperatingSystem", L(O("Caption", "Windows", "Version", "10")) },
            { "Win32_SystemEnclosure", L(O("ChassisTypes", new ushort[] { 10 })) },
            { "Win32_BaseBoard", L(O("Manufacturer", "Example", "Product", "B1", "SerialNumber", "MB998877")) },
            { "Win32_Processor", L(O("Name", "Example CPU", "NumberOfCores", 8u)) },
            { "Win32_PhysicalMemory", L(Ram("1A2B3C4D", "slot A"), Ram("5E6F7A8B", "slot B")) },
            { "MSFT_PhysicalDisk", L(Disk("0025_38B1.", 5000, 17), Disk("U1234567", 5, 7)) },
            { "Win32_VideoController", L(O("Name", "Example GPU", "PNPDeviceID", @"PCI\VEN_10DE&DEV_1F99&SUBSYS_12345678&REV_A1\4")) },
            { "MSFT_NetAdapter", L(O("HardwareInterface", true, "PnPDeviceID", @"PCI\VEN_8086&DEV_2723&SUBSYS_00848086&REV_1A\3", "InterfaceDescription", "Example Wi-Fi", "PermanentAddress", "A0B1C2D3E4F5")) },
            { "WmiMonitorConnectionParams", L(O("VideoOutputTechnology", 2147483648u, "InstanceName", "m1")) },
            { "WmiMonitorID", L(O("InstanceName", "m1", "ManufacturerName", U("BOE\0"), "ProductCodeID", U("08"), "SerialNumberID", U("0"))) },
            { "Win32_PnPEntity", L(O("PNPClass", "Camera", "Present", true, "Name", "Example camera", "PNPDeviceID", @"USB\1"), O("PNPClass", "Net", "PNPDeviceID", @"PCI\VEN_8086&DEV_2723&SUBSYS_00848086&REV_1A\3")) },
        };
    }
    static List<Rec> Fake(string ns, string cls, string rel) { List<Rec> r; if (!pc.TryGetValue(cls, out r)) throw new Exception("not available"); return r; }

    static void Ok(string name, bool good, string got)
    {
        count++; if (!good) failed++;
        Console.WriteLine((good ? "PASS " : "FAIL ") + name + (good ? "" : "  got: " + got));
    }
    // Changes the made-up computer, then expects this result for one part and no alarm for the others.
    static void Swap(string name, string type, string want, Action change)
    {
        Reset(); var old = Hw.Take("", null); change();
        var rows = Comparer.Compare(old, Hw.Take("", null));
        string got = string.Join(",", rows.Where(x => x.Type == type).Select(x => x.Status.ToString()).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        int other = rows.Count(x => x.Type != type && x.Bad);
        Ok(name, got == want && other == 0, got + ", other alarms " + other);
    }

    static int Main(string[] a)
    {
        if (a.Length > 0 && a[0] == "real") return Real();
        Hw.Query = Fake; Hw.BatteryXml = () => battery;
        string mem = "Win32_PhysicalMemory", disk = "MSFT_PhysicalDisk";

        Swap("nothing changed", "RAM", "Match,Match", () => { });
        Swap("RAM moved to the other slot", "RAM", "Match,Match", () => pc[mem].Reverse());
        Swap("RAM removed", "RAM", "Match,Missing", () => pc[mem].RemoveAt(1));
        Swap("RAM swapped, same model", "RAM", "Changed,Match", () => pc[mem][1] = Ram("99998888", "slot B"));
        Swap("RAM added", "RAM", "Match,Match,New", () => pc[mem].Add(Ram("77776666", "slot C")));
        Swap("RAM smaller, same serial", "RAM", "Changed,Match", () => pc[mem][1]["Capacity"] = 4294967296UL);
        Swap("RAM could not be read", "RAM", "Check", () => pc.Remove(mem));
        Swap("drive swapped, same model", "Drive", "Changed", () => pc[disk][0] = Disk("ZZ11YY22", 5000, 17));
        Swap("drive removed", "Drive", "Missing", () => pc[disk].RemoveAt(0));
        Swap("drive hours went down", "Drive", "Changed", () => pc[disk][0] = Disk("0025_38B1.", 10, 17));
        Swap("USB stick unplugged is ignored", "Drive", "Match", () => pc[disk].RemoveAt(1));
        Swap("battery swapped", "Battery", "Changed", () => battery = Bat("9911B"));
        Swap("battery removed", "Battery", "Missing", () => { battery = null; pc["Win32_Battery"] = L(); });
        Swap("motherboard swapped", "Motherboard", "Changed", () => pc["Win32_BaseBoard"][0]["SerialNumber"] = "MB111222");
        Swap("motherboard serial blank after", "Motherboard", "Check", () => pc["Win32_BaseBoard"][0]["SerialNumber"] = "Default string");
        Swap("processor swapped", "Processor", "Changed", () => pc["Win32_Processor"][0]["Name"] = "Other CPU");
        Swap("graphics driver renamed", "Graphics", "SameModel", () => pc["Win32_VideoController"][0]["Name"] = "Microsoft Basic Display Adapter");
        Swap("Wi-Fi driver missing, card inside", "Network card", "Check", () => pc["MSFT_NetAdapter"].Clear());
        Swap("Wi-Fi card swapped", "Network card", "Changed", () => pc["MSFT_NetAdapter"][0]["PermanentAddress"] = "001122334455");
        Swap("screen without a serial", "Screen panel", "Check", () => { });
        Swap("camera not found", "Camera", "Check", () => pc["Win32_PnPEntity"].RemoveAt(0));

        // Saving: every language, a changed file, and where records are kept.
        string temp = Path.Combine(Path.GetTempPath(), "pp" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temp);
        Store.Folder = temp; Reset();
        foreach (string lang in new[] { "en-US", "bn-BD", "ar-SA", "th-TH", "tr-TR", "fa-IR" })
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(lang);
            var s = Store.SaveBefore(Hw.Take("Job <1> & " + lang, null));
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            var back = Store.Load(s.File);
            bool same = back.Code == s.Code && back.Snap.Job == s.Snap.Job && back.Snap.Date.StartsWith(DateTime.Now.Year + "-") && !Comparer.Compare(back.Snap, Hw.Take("", null)).Any(x => x.Bad);
            Ok("save and load in " + lang, same, back.Snap.Date);
            Thread.Sleep(1100);     // file names hold the second
        }
        Ok("all records listed", Store.All().Count == 6, "" + Store.All().Count);
        var one = Store.All()[0]; File.WriteAllText(one.File, File.ReadAllText(one.File).Replace("5E6F7A8B", "00FF00FF"));
        Ok("an edited record gets another code", Store.Load(one.File).Code != one.Code, one.Code);
        File.WriteAllText(Path.Combine(temp, "Before_x.pcparts"), "broken");
        Ok("a broken record is skipped", Store.All().Count == 6, "" + Store.All().Count);

        string usb = Path.Combine(temp, "usb"), exe = Path.Combine(temp, "p.exe"); Directory.CreateDirectory(usb); File.WriteAllText(exe, "x");
        Store.CopyTo(usb, exe); Store.CopyTo(usb, exe);
        Ok("copy to USB stick", File.Exists(Path.Combine(usb, "PartsProof.exe")) && Directory.GetFiles(Path.Combine(usb, Store.FolderName), "*.pcparts").Length == 7, "");

        string docs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), Store.FolderName);
        string stick = Path.Combine(Path.GetPathRoot(Environment.CurrentDirectory), "SomeFolder");
        Ok("portable: records beside the program", Store.FolderFor(stick) == Path.Combine(stick, Store.FolderName), Store.FolderFor(stick));
        string store = @"C:\Program Files\WindowsApps\PartsProof_1\";
        Ok("Microsoft Store: records in Documents", Store.FolderFor(store) == docs, Store.FolderFor(store));
        Ok("opened from a zip: records in Documents", Store.FolderFor(temp) == docs, Store.FolderFor(temp));
        Directory.Delete(temp, true);

        Console.WriteLine(count - failed + " of " + count + " passed");
        return failed == 0 ? 0 : 1;
    }

    static int Real()
    {
        var one = Hw.Take("", null); var two = Hw.Take("", null);
        foreach (string t in Comparer.Types) Console.WriteLine(t + ": " + (one.Errors.Contains(t) ? "READ ERROR" : one.Of(t).Count + " found") + string.Concat(one.Of(t).Select(p => " | " + p.Name + ", serial " + (Hw.GoodSerial(p.Serial) ? "usable" : "not usable") + (p.Hours >= 0 ? ", hours known" : "")).ToArray()));
        Console.WriteLine("Laptop: " + one.Laptop + ", drives from " + one.DriveSource + ", battery from " + one.BatterySource + ", network from " + one.NetworkSource);
        var rows = Comparer.Compare(one, two);
        foreach (var r in rows) Console.WriteLine("  " + r.Status + " " + r.Type + ": " + r.Why);
        Ok("every part could be read", one.Errors.Count == 0, string.Join(",", one.Errors.ToArray()));
        Ok("no false alarm on an unchanged computer", !rows.Any(x => x.Bad), "");
        Ok("processor, RAM and drive found", one.Of("Processor").Count > 0 && one.Of("RAM").Count > 0 && one.Of("Drive").Count > 0, "");
        return failed == 0 ? 0 : 1;
    }
}
