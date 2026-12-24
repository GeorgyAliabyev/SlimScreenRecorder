using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.IO.Pipes;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

static class Program {
 [STAThread] static void Main(){
  using var mutex=new Mutex(true,"Local\\SlimScreenRecorder.SingleInstance",out bool firstInstance);
  if(!firstInstance){RestoreExisting();return;}
  ApplicationConfiguration.Initialize();
  Application.Run(new MainForm());
 }
 static void RestoreExisting(){
  for(int i=0;i<40;i++){
   var h=Native.FindWindow(null,MainForm.WindowTitle);
   if(h!=Native.InvalidHandle){
    if(Native.IsIconic(h))Native.ShowWindow(h,9);else Native.ShowWindow(h,5);
    Native.SetForegroundWindow(h);
    return;
   }
   Thread.Sleep(100);
  }
 }
}
static class Native {
 public delegate bool EnumProc(IntPtr h,IntPtr l);
 [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb,IntPtr l);
 [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
 [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h,StringBuilder b,int n);
 [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr FindWindow(string? className,string? windowTitle);
 [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h,int cmd);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out RECT r);
 [StructLayout(LayoutKind.Sequential)] public struct RECT{public int Left,Top,Right,Bottom;}
 [DllImport("wtsapi32.dll")] public static extern bool WTSRegisterSessionNotification(IntPtr h,uint flags);
 [DllImport("wtsapi32.dll")] public static extern bool WTSUnRegisterSessionNotification(IntPtr h);
 public static readonly IntPtr InvalidHandle=new(-1);
}
