using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.IO.Pipes;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
class StatusLabel:Label { public void NotifyChange(){AccessibilityNotifyClients(AccessibleEvents.NameChange,-1);} }
static class SpeechFeedback {
 [DllImport("nvdaControllerClient.dll", CallingConvention=CallingConvention.StdCall)] static extern int nvdaController_testIfRunning();
 [DllImport("nvdaControllerClient.dll", CallingConvention=CallingConvention.StdCall)] static extern int nvdaController_cancelSpeech();
 [DllImport("nvdaControllerClient.dll", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode)] static extern int nvdaController_speakText(string text);
 static dynamic? voice;
 static object? jaws;
 static Type? jawsType;
 public static int EstimateMs(string text)=>Math.Clamp(350+90*text.Length,600,20000);
 static bool JawsSay(string text,bool interrupt) {
  try {
   if(jaws==null||jawsType==null) {
    if(!OperatingSystem.IsWindows()||Process.GetProcessesByName("jfw").Length==0)return false;
    var type=Type.GetTypeFromProgID("FreedomSci.JawsApi")??Type.GetTypeFromProgID("jfwapi");
    if(type==null)return false;
    jaws=Activator.CreateInstance(type);
    if(jaws==null)return false;
    jawsType=type;
   }
   var r=jawsType.InvokeMember("SayString",System.Reflection.BindingFlags.InvokeMethod,null,jaws,new object[]{text,interrupt});
   if(r!=null&&Convert.ToBoolean(r))return true;
   jaws=null;jawsType=null;return false;
  } catch(Exception){jaws=null;jawsType=null;return false;}
 }
 public static void Say(string text, Config c) {
  if(!c.Speak)return;
  try { if(nvdaController_testIfRunning()==0){if(c.InterruptSpeech)nvdaController_cancelSpeech();if(nvdaController_speakText(text)==0)return;} } catch(Exception e) when(e is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException){}
  if(JawsSay(text,c.InterruptSpeech))return;
  if(!c.SapiFallback)return;
  try { if(voice==null){var type=Type.GetTypeFromProgID("SAPI.SpVoice");if(type==null)return;voice=Activator.CreateInstance(type);} if(voice!=null)voice.Speak(text,c.InterruptSpeech?3:1); } catch { }
 }
}
