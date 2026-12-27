using System;using System.Collections.Generic;using System.Linq;using System.Threading;using System.Windows.Forms;using PcPartsCheck;
static class Demo{
 static Rec O(params object[] a){var r=new Rec();for(int i=0;i<a.Length;i+=2)r[(string)a[i]]=a[i+1];return r;}
 static Dictionary<string,List<Rec>> M;
 static ushort[] U(string s){return s.Select(c=>(ushort)c).ToArray();}
 static void Reset(){M=new Dictionary<string,List<Rec>>{
 {"Win32_ComputerSystem",new List<Rec>{O("PCSystemType",2)}},{"Win32_ComputerSystemProduct",new List<Rec>{O("Vendor","Example","Name","Laptop 14","IdentifyingNumber","SYS123A")}},
 {"Win32_OperatingSystem",new List<Rec>{O("Caption","Windows","Version","1")}},{"Win32_SystemEnclosure",new List<Rec>()},
 {"Win32_BaseBoard",new List<Rec>{O("Manufacturer","Example","Product","B1","SerialNumber","MB998877")}},
 {"Win32_Processor",new List<Rec>{O("Name","Example CPU","NumberOfCores",8)}},
 {"Win32_PhysicalMemory",new List<Rec>{Ram("1A2B3C4D","slot A"),Ram("5E6F7A8B","slot B")}},
 {"MSFT_PhysicalDisk",new List<Rec>{Disk("0025AA38B1",5000)}},
 {"Win32_VideoController",new List<Rec>{O("Name","Example GPU","PNPDeviceID",@"PCI\VEN_10DE&DEV_1F99&SUBSYS_12345678&REV_A1\4")}},
 {"MSFT_NetAdapter",new List<Rec>{O("HardwareInterface",true,"PnPDeviceID",@"PCI\VEN_8086&DEV_2723&SUBSYS_00848086\3","InterfaceDescription","Example Wi-Fi 6","PermanentAddress","A0B1C2D3E4F5")}},
 {"WmiMonitorConnectionParams",new List<Rec>{O("VideoOutputTechnology",2147483648L,"InstanceName","m1")}},
 {"WmiMonitorID",new List<Rec>{O("InstanceName","m1","ManufacturerName",U("Example"),"ProductCodeID",U("08"),"SerialNumberID",U("0"))}},
 {"Win32_PnPEntity",new List<Rec>{O("PNPClass","Camera","Present",true,"Name","Example camera","PNPDeviceID",@"USB\1")}}};}
 static Rec Ram(string s,string d){return O("Manufacturer","Example","PartNumber","RAM","SerialNumber",s,"Capacity",8589934592L,"Speed",3200,"DeviceLocator",d);}
 static Rec Disk(string s,int h){return O("BusType",17,"FriendlyName","Example SSD","SerialNumber",s,"Size",512000000000L,"HealthStatus",0,"rel.PowerOnHours",h);}
 static void T(string n,string type,string want,Action f){Reset();var o=Hw.Take("",null);f();var r=Comparer.Compare(o,Hw.Take("",null));
  var g=string.Join(",",r.Where(x=>x.Type==type).Select(x=>x.Status.ToString()).OrderBy(x=>x).ToArray());int other=r.Count(x=>x.Type!=type&&x.Bad);Console.WriteLine((g==want&&other==0?"PASS ":"FAIL ")+n+": "+g);}
 [STAThread] static void Main(string[] a){
  Hw.Query=(n,c,r)=>M[c];Hw.BatteryXml=()=>"<B><Batteries><Battery><Id>BAT-51</Id><Manufacturer>Example</Manufacturer><SerialNumber>7788A</SerialNumber><DesignCapacity>50000</DesignCapacity><FullChargeCapacity>41000</FullChargeCapacity></Battery></Batteries></B>";
  if(a.Length==0){
  T("nothing changed","RAM","Match,Match",()=>{});T("RAM removed","RAM","Match,Missing",()=>M["Win32_PhysicalMemory"].RemoveAt(1));
  T("RAM swapped same model","RAM","Changed,Match",()=>M["Win32_PhysicalMemory"][1]=Ram("99998888","slot B"));
  T("RAM added","RAM","Match,Match,New",()=>M["Win32_PhysicalMemory"].Add(Ram("77776666","slot C")));
  T("drive swapped","Drive","Changed",()=>M["MSFT_PhysicalDisk"][0]=Disk("ZZ11YY22",5000));
  T("drive hours fell","Drive","Changed",()=>M["MSFT_PhysicalDisk"][0]=Disk("0025AA38B1",10));
  T("board swapped","Motherboard","Changed",()=>M["Win32_BaseBoard"][0]["SerialNumber"]="MB111222");
  T("screen has no serial","Screen panel","Check",()=>{});T("GPU model only","Graphics","SameModel",()=>{});
  T("camera gone","Camera","Check",()=>M["Win32_PnPEntity"].Clear());return;}
  Reset();Store.Folder=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"demo records");
  Application.EnableVisualStyles();var f=new MainForm();f.TopMost=true;f.Shown+=(s,e)=>{var t=new System.Windows.Forms.Timer{Interval=5000};int k=0;t.Tick+=(x,y)=>{k++;if(k==1)f.Start(null);if(k==2)Snap(f,"one");if(k==3){M["Win32_PhysicalMemory"].RemoveAt(1);M["MSFT_PhysicalDisk"][0]=Disk("ZZ11YY22",5000);f.Start(Store.All()[0]);}if(k==4){Snap(f,"two");Environment.Exit(0);}};t.Start();};
  Application.Run(f);}
 struct R{public int L,T,Ri,B;}
 [System.Runtime.InteropServices.DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h,int a,out R r,int n);
 static void Snap(Form f,string n){R r;DwmGetWindowAttribute(f.Handle,9,out r,16);using(var b=new System.Drawing.Bitmap(r.Ri-r.L,r.B-r.T))using(var g=System.Drawing.Graphics.FromImage(b)){g.CopyFromScreen(r.L,r.T,0,0,b.Size);b.Save(n+".png");}}
}
