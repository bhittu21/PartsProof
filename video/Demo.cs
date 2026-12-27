// Example parts for the how-to video. The window, the saved list and the comparison are the real program.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading;
namespace PcPartsCheck {
  public static class Demo {
    static Rec O(params object[] a) { var r = new Rec(); for (int i = 0; i < a.Length; i += 2) r[(string)a[i]] = a[i + 1]; return r; }
    static List<Rec> L(params Rec[] r) { return r.ToList(); }
    static ushort[] U(string s) { return s.Select(c => (ushort)c).ToArray(); }
    static Rec Ram(string serial, string slot) { return O("Manufacturer", "Example", "PartNumber", "RAM", "SerialNumber", serial, "Capacity", 8589934592UL, "Speed", 3200u, "DeviceLocator", slot); }
    public static void Use(bool after) {
      var pc = new Dictionary<string, List<Rec>> {
        { "Win32_ComputerSystem", L(O("PCSystemType", 2)) },
        { "Win32_ComputerSystemProduct", L(O("Vendor", "Example", "Name", "Laptop 14", "IdentifyingNumber", "SYS123A")) },
        { "Win32_OperatingSystem", L(O("Caption", "Windows", "Version", "11")) },
        { "Win32_SystemEnclosure", L(O("ChassisTypes", new ushort[] { 10 })) },
        { "Win32_BaseBoard", L(O("Manufacturer", "Example", "Product", "B1", "SerialNumber", "MB998877")) },
        { "Win32_Processor", L(O("Name", "Example CPU", "NumberOfCores", 8u)) },
        { "Win32_PhysicalMemory", after ? L(Ram("1A2B3C4D", "slot A")) : L(Ram("1A2B3C4D", "slot A"), Ram("5E6F7A8B", "slot B")) },
        { "MSFT_PhysicalDisk", L(O("BusType", 17, "FriendlyName", "Example SSD", "SerialNumber", after ? "ZZ11YY22" : "0025AA38B1", "Size", 512000000000UL, "HealthStatus", 0)) },
        { "Win32_VideoController", L(O("Name", "Example GPU", "PNPDeviceID", @"PCI\VEN_10DE&DEV_1F99&SUBSYS_12345678&REV_A1\4")) },
        { "MSFT_NetAdapter", L(O("HardwareInterface", true, "PnPDeviceID", @"PCI\VEN_8086&DEV_2723&SUBSYS_00848086&REV_1A\3", "InterfaceDescription", "Example Wi-Fi", "PermanentAddress", "A0B1C2D3E4F5")) },
        { "WmiMonitorConnectionParams", L(O("VideoOutputTechnology", 2147483648u, "InstanceName", "m1")) },
        { "WmiMonitorID", L(O("InstanceName", "m1", "ManufacturerName", U("Example"), "ProductCodeID", U("08"), "SerialNumberID", U("0"))) },
        { "Win32_PnPEntity", L(O("PNPClass", "Camera", "Present", true, "Name", "Example camera", "PNPDeviceID", @"USB\1"), O("PNPClass", "Net", "PNPDeviceID", @"PCI\VEN_8086&DEV_2723&SUBSYS_00848086&REV_1A\3")) },
      };
      Hw.Query = (ns, cls, rel) => { Thread.Sleep(220); List<Rec> r; if (!pc.TryGetValue(cls, out r)) throw new Exception("not available"); return r; };
      Hw.BatteryXml = () => { Thread.Sleep(300); return "<BatteryReport xmlns=\"http://schemas.microsoft.com/battery/2012\"><Batteries><Battery><Id>BAT-51</Id><Manufacturer>Example</Manufacturer><SerialNumber>7788A</SerialNumber><DesignCapacity>50000</DesignCapacity><FullChargeCapacity>41000</FullChargeCapacity></Battery></Batteries></BatteryReport>"; };
    }
  }
}
