using System.Diagnostics;
using System.Management;
using System.Net.NetworkInformation;
namespace SharpiesMenu.Services;
public sealed class SystemMonitor
{
 private readonly PerformanceCounter _cpu=new("Processor","% Processor Time","_Total");
 public SystemMonitor(){try{_cpu.NextValue();}catch{}}
 public (string cpu,string ram,string disk,string uptime,string net) Snapshot(){double cpu=0;try{cpu=_cpu.NextValue();}catch{};var mem=GC.GetGCMemoryInfo();var total=0d;var used=0d;try{using var search=new ManagementObjectSearcher("SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem");foreach(ManagementObject m in search.Get()){total=Convert.ToDouble(m["TotalVisibleMemorySize"]);used=total-Convert.ToDouble(m["FreePhysicalMemory"]);break;}}catch{};var ram=total>0?$"{used/1024/1024:0.0} / {total/1024/1024:0.0} GB ({used/total*100:0}%)":"Unavailable";var d=DriveInfo.GetDrives().FirstOrDefault(x=>x.IsReady&&x.Name.StartsWith(Path.GetPathRoot(Environment.SystemDirectory)!,StringComparison.OrdinalIgnoreCase));var disk=d!=null?$"{(d.TotalSize-d.AvailableFreeSpace)/1e9:0.0} / {d.TotalSize/1e9:0.0} GB":"Unavailable";var up=TimeSpan.FromMilliseconds(Environment.TickCount64);var net=NetworkInterface.GetIsNetworkAvailable()?"Connected":"Offline";return($"{cpu:0}%",ram,disk,$"{(int)up.TotalDays}d {up.Hours}h {up.Minutes}m",net);}
 public List<string> Hardware(){var lines=new List<string>();foreach(var (label,query,field) in new[]{("CPU","SELECT Name FROM Win32_Processor","Name"),("GPU","SELECT Name FROM Win32_VideoController","Name"),("Motherboard","SELECT Manufacturer,Product FROM Win32_BaseBoard","Product"),("Windows","SELECT Caption FROM Win32_OperatingSystem","Caption")}){try{using var s=new ManagementObjectSearcher(query);foreach(ManagementObject m in s.Get())lines.Add($"{label}: {m[field]}");}catch{lines.Add(label+": Not available");}}return lines;}
 public List<string> Processes(){var a=new List<string>();foreach(var p in Process.GetProcesses().OrderByDescending(p=>SafeMemory(p)).Take(25)){try{a.Add($"{p.ProcessName}  |  PID {p.Id}  |  {SafeMemory(p)/1024/1024} MB");}catch{}}return a;}
 private static long SafeMemory(Process p){try{return p.WorkingSet64;}catch{return 0;}}
}
