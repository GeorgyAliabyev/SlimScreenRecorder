using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.IO.Pipes;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
record Target(IntPtr Handle,string Title){ public override string ToString()=>Title; }
record Device(string Id,string Name){public override string ToString()=>Name;}
record CaptureRegion(int X,int Y,int Width,int Height);
static class VideoSizes {
 public static readonly string[] Values=["native","640x480","854x480","1280x720","1920x1080","2560x1440","3840x2160"];
 public static string Filter(string value){if(value=="native")return "pad=ceil(iw/2)*2:ceil(ih/2)*2,setsar=1";var wh=value.Split('x');if(wh.Length!=2||!int.TryParse(wh[0],out int w)||!int.TryParse(wh[1],out int h)||w<=0||h<=0||w%2!=0||h%2!=0)wh=["1920","1080"];return $"scale={wh[0]}:{wh[1]}:force_original_aspect_ratio=decrease:force_divisible_by=2,pad={wh[0]}:{wh[1]}:(ow-iw)/2:(oh-ih)/2,setsar=1";}
}
