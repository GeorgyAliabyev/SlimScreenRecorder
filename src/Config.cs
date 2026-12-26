using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.IO.Pipes;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

class Config {
 public int Language {get;set;}=1;
 public int Audio {get;set;}=0;
 public int Mode {get;set;}=0;
 public string Monitor {get;set;}="";
 public string Mic {get;set;}="";
 public string Output {get;set;}=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),"Slim Screen Recorder");
 public int Fps {get;set;}=30;
 public string Encoder {get;set;}="libx264";
 public int Quality {get;set;}=23;
 public int AudioRate {get;set;}=192;
 public int Channels {get;set;}=2;
 public int MicGainDb {get;set;}=6;
 public int SysGainDb {get;set;}=0;
 public string Resolution {get;set;}="1920x1080";
 public string Format {get;set;}="mp4";
 public bool PauseOnClose {get;set;}=true;
 public bool Countdown {get;set;}=true;
 public bool AutoPauseOnLock {get;set;}=true;
 public bool HideOnClose {get;set;}=true;
 public int ShotKey {get;set;}=123;
 public int[] Keys {get;set;}=[116,117,118,119,120,121];
 public bool Hotkeys {get;set;}=true;
 public bool Speak {get;set;}=true;
 public bool InterruptSpeech {get;set;}=true;
 public bool Beep {get;set;}=false;
 public bool SapiFallback {get;set;}=true;
}
static class Loc {
 public static string L(Config c,string en,string ru,string kk,string uk)=>new[]{en,ru,kk,uk}[Math.Clamp(c.Language,0,3)];
}
record GainItem(int Db){public override string ToString()=>Db>0?"+"+Db+" dB":Db+" dB";}
record MonitorItem(string Device,string Label){public override string ToString()=>Label;}
