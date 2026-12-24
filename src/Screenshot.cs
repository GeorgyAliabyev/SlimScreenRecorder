using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
static class Screenshot {
 public static string Save(Rectangle area,string dir){
  if(area.Width<=0||area.Height<=0)throw new ArgumentException("Empty capture area");
  Directory.CreateDirectory(dir);
  var stamp=DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss",CultureInfo.InvariantCulture);
  var path=Path.Combine(dir,"shot_"+stamp+".png");
  for(int i=1;File.Exists(path);i++)path=Path.Combine(dir,string.Format("shot_{0}_{1:D2}.png",stamp,i));
  using var bmp=new Bitmap(area.Width,area.Height,PixelFormat.Format32bppArgb);
  using(var g=Graphics.FromImage(bmp))g.CopyFromScreen(area.Location,Point.Empty,area.Size,CopyPixelOperation.SourceCopy);
  bmp.Save(path,ImageFormat.Png);
  return path;
 }
}
