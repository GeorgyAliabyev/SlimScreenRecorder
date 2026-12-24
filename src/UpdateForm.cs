using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.IO.Pipes;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.IO.Compression;
class UpdateForm:Form {
 const string ReleasesApi="https://api.github.com/repos/GeorgyAliabyev/SlimScreenRecorder/releases/latest";
 const string ReleasesPage="https://github.com/GeorgyAliabyev/SlimScreenRecorder/releases";
 static readonly HttpClient http=CreateHttp(TimeSpan.FromSeconds(20));
 static readonly HttpClient downloadHttp=CreateHttp(Timeout.InfiniteTimeSpan);
 static HttpClient CreateHttp(TimeSpan timeout){var h=new HttpClient{Timeout=timeout};h.DefaultRequestHeaders.UserAgent.ParseAdd("SlimScreenRecorder");return h;}
 readonly Config c; readonly Label status=new(){AutoSize=true,MaximumSize=new Size(520,0)}; readonly TextBox details=new(){Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Width=520,Height=220}; readonly ProgressBar progress=new(){Width=520,Height=20,Minimum=0,Maximum=100,Visible=false}; readonly Button check=new(),action=new(),open=new(); string pageUrl=ReleasesPage,assetUrl="",assetName=""; bool busy,allowClose;
 string L(string en,string ru,string kk,string uk)=>new[]{en,ru,kk,uk}[Math.Clamp(c.Language,0,3)];
 bool IsInstalled=>File.Exists(Path.Combine(AppContext.BaseDirectory,"unins000.exe"));
 public UpdateForm(Config cfg){c=cfg;Text=L("Slim Update Center","Центр обновлений Slim","Slim жаңарту орталығы","Центр оновлень Slim");Width=600;Height=520;StartPosition=FormStartPosition.CenterParent;var p=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(14)};Controls.Add(p);
  p.Controls.Add(new Label{Text=L("Installed version: ","Установленная версия: ","Орнатылған нұсқа: ","Встановлена версія: ")+Application.ProductVersion,AutoSize=true});
  check.Text=L("Check for updates","Проверить обновления","Жаңартуларды тексеру","Перевірити оновлення");check.AutoSize=true;check.AccessibleName=check.Text;check.Click+=async (_,_)=>await Check();p.Controls.Add(check);
  status.AccessibleName=L("Update status","Состояние обновления","Жаңарту күйі","Стан оновлення");p.Controls.Add(status);
  progress.AccessibleName=L("Download progress","Ход загрузки","Жүктеу барысы","Хід завантаження");p.Controls.Add(progress);
  details.AccessibleName=L("Release information","Сведения о релизе","Шығарылым туралы ақпарат","Відомості про реліз");p.Controls.Add(details);
  action.Text=L("Download and update","Скачать и обновить","Жүктеп алып жаңарту","Завантажити й оновити");action.AutoSize=true;action.Enabled=false;action.AccessibleName=action.Text;action.Click+=async (_,_)=>await DownloadAndInstall();p.Controls.Add(action);
  open.Text=L("Open release page","Открыть страницу релиза","Шығарылым бетін ашу","Відкрити сторінку релізу");open.AutoSize=true;open.AccessibleName=open.Text;open.Click+=(_,_)=>{if(pageUrl.Length==0)return;try{Process.Start(new ProcessStartInfo(pageUrl){UseShellExecute=true});}catch(Exception e){MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Error);}};p.Controls.Add(open);
  var close=new Button{Text=L("Close","Закрыть","Жабу","Закрити"),AutoSize=true};close.Click+=(_,_)=>Close();p.Controls.Add(close);CancelButton=close;AcceptButton=check;
  FormClosing+=(_,e)=>{if(busy&&!allowClose)e.Cancel=true;};
 }
 void SetStatus(string s){status.Text=s;SpeechFeedback.Say(s,c);}
 async Task Check(){if(busy||!check.Enabled)return;check.Enabled=false;action.Enabled=false;assetUrl="";assetName="";details.Text="";progress.Visible=false;SetStatus(L("Checking for updates…","Проверка обновлений…","Жаңартулар тексерілуде…","Перевірка оновлень…"));
  try{using var doc=JsonDocument.Parse(await http.GetStringAsync(ReleasesApi));var root=doc.RootElement;string latest=root.TryGetProperty("tag_name",out var tag)?tag.GetString()??"":"";string html=root.TryGetProperty("html_url",out var h)?h.GetString()??"":ReleasesPage;pageUrl=html;string body=root.TryGetProperty("body",out var b)?b.GetString()??"":"";string name=root.TryGetProperty("name",out var n)?n.GetString()??"":"";string setup="",portable="",portableUrl="";
   if(root.TryGetProperty("assets",out var assets)&&assets.ValueKind==JsonValueKind.Array){foreach(var a in assets.EnumerateArray()){string an=a.TryGetProperty("name",out var anp)?anp.GetString()??"":"";string au=a.TryGetProperty("browser_download_url",out var aup)?aup.GetString()??"":"";if(an.EndsWith("-setup.exe",StringComparison.OrdinalIgnoreCase)){if(setup.Length==0)setup=au;if(assetName.Length==0)assetName=an;}if(an.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)&&an.Contains("portable",StringComparison.OrdinalIgnoreCase)){portableUrl=au;if(portable.Length==0)portable=an;}}}
   if(c.Language!=0&&latest.Length>0){string code=c.Language==1?"ru":c.Language==2?"kk":"uk";try{var md=await http.GetStringAsync("https://raw.githubusercontent.com/GeorgyAliabyev/SlimScreenRecorder/"+Uri.EscapeDataString(latest.Trim())+"/CHANGELOG."+code+".md");var sec=ExtractSection(md,latest);if(sec.Length>0)body=sec;}catch{}}
   string cur=Application.ProductVersion??"";
   if(latest.Length>0&&CompareVersions(latest,cur)>0){bool installed=IsInstalled;if(installed&&setup.Length>0){assetUrl=setup;assetName=Path.GetFileName(new Uri(setup).AbsolutePath);}else if(!installed&&portableUrl.Length>0){assetUrl=portableUrl;assetName=portable;}else if(setup.Length>0){assetUrl=setup;assetName=Path.GetFileName(new Uri(setup).AbsolutePath);}else if(portableUrl.Length>0){assetUrl=portableUrl;assetName=portable;}
    if(assetUrl.Length>0){action.Text=installed?L("Download and install","Скачать и установить","Жүктеп алып орнату","Завантажити й установити"):L("Download and update","Скачать и обновить","Жүктеп алып жаңарту","Завантажити й оновити");action.AccessibleName=action.Text;action.Enabled=true;}
    SetStatus(L("New version available: ","Доступна новая версия: ","Жаңа нұсқа қолжетімді: ","Доступна нова версія: ")+latest);details.Text=((name.Length>0?name+"\r\n":"")+latest+"\r\n\r\n"+body).Trim();}
   else{SetStatus(L("You have the latest version.","Установлена последняя версия.","Ең соңғы нұсқа орнатылған.","Встановлено останню версію."));details.Text=L("No update needed.","Обновление не требуется.","Жаңарту қажет емес.","Оновлення не потрібне.");}
  }catch(Exception e){SetStatus(L("Could not check for updates: ","Не удалось проверить обновления: ","Жаңартуларды тексеру мүмкін болмады: ","Не вдалося перевірити оновлення: ")+e.Message);}
  finally{check.Enabled=true;}
 }
 static string FormatSize(long bytes)=>bytes>=1073741824?((double)bytes/1073741824).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+" GB":((double)bytes/1048576).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+" MB";
 async Task DownloadAndInstall(){if(busy||assetUrl.Length==0)return;busy=true;check.Enabled=false;action.Enabled=false;open.Enabled=false;progress.Value=0;progress.Visible=true;
  string dir=Path.Combine(Path.GetTempPath(),"SlimScreenRecorder","updates");string fileName=string.IsNullOrWhiteSpace(assetName)?Path.GetFileName(new Uri(assetUrl).AbsolutePath):assetName;string target=Path.Combine(dir,fileName);
  try{Directory.CreateDirectory(dir);if(File.Exists(target))File.Delete(target);
   SetStatus(L("Downloading update…","Загрузка обновления…","Жаңарту жүктелуде…","Завантаження оновлення…"));
   using var resp=await downloadHttp.GetAsync(assetUrl,HttpCompletionOption.ResponseHeadersRead);resp.EnsureSuccessStatusCode();long total=resp.Content.Headers.ContentLength??0;
   await using(var src=await resp.Content.ReadAsStreamAsync())await using(var dst=new FileStream(target,FileMode.Create,FileAccess.Write,FileShare.None,81920,true)){byte[] buf=new byte[81920];long got=0;int spoken=0;var sw=Stopwatch.StartNew();int n;while((n=await src.ReadAsync(buf))>0){await dst.WriteAsync(buf.AsMemory(0,n));got+=n;if(total>0){int pct=(int)Math.Min(100,got*100/total);progress.Value=pct;var msg=L("Downloading update: ","Загрузка обновления: ","Жаңарту жүктелуде: ","Завантаження оновлення: ")+pct+"% ("+FormatSize(got)+" / "+FormatSize(total)+")";status.Text=msg;if(pct>=25*Math.Min(4,spoken+1)&&spoken<3){spoken++;SpeechFeedback.Say(msg,c);}}else if(sw.ElapsedMilliseconds>500){sw.Restart();status.Text=L("Downloading update: ","Загрузка обновления: ","Жаңарту жүктелуде: ","Завантаження оновлення: ")+FormatSize(got);}}}
   progress.Value=100;
   if(IsInstalled)await InstallSetup(target);else await InstallPortable(target);
  }catch(Exception e){progress.Visible=false;SetStatus(L("Update failed: ","Не удалось обновить: ","Жаңарту сәтсіз аяқталды: ","Не вдалося оновити: ")+e.Message);busy=false;check.Enabled=true;action.Enabled=assetUrl.Length>0;open.Enabled=true;}
 }
 async Task InstallSetup(string target){SetStatus(L("Update downloaded.","Обновление загружено.","Жаңарту жүктелді.","Оновлення завантажено."));var answer=MessageBox.Show(this,L("The update has been downloaded. Install it now? The program will close, the new version will be installed and started.","Обновление загружено. Установить сейчас? Программа закроется, новая версия установится и запустится.","Жаңарту жүктелді. Қазір орнату керек пе? Бағдарлама жабылады, жаңа нұсқа орнатылып, іске қосылады.","Оновлення завантажено. Встановити зараз? Програма закриється, нова версія встановиться й запуститься."),Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question);if(answer!=DialogResult.Yes){SetStatus(L("Update downloaded; installation postponed.","Обновление загружено; установка отложена.","Жаңарту жүктелді; орнату кейінге қалдырылды.","Оновлення завантажено; встановлення відкладено."));progress.Visible=false;busy=false;check.Enabled=true;action.Enabled=true;open.Enabled=true;return;}
  Process.Start(new ProcessStartInfo(target){UseShellExecute=true,Arguments="/SILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS"});CloseOwner();
 }
 async Task InstallPortable(string target){SetStatus(L("Unpacking update…","Распаковка обновления…","Жаңарту ашылуда…","Розпакування оновлення…"));string dir=Path.GetDirectoryName(target)!;string extract=Path.Combine(dir,"extract_"+Guid.NewGuid().ToString("N"));string srcRoot=await Task.Run(()=>{ZipFile.ExtractToDirectory(target,extract,true);var exe=Directory.EnumerateFiles(extract,"SlimScreenRecorder.exe",SearchOption.AllDirectories).FirstOrDefault();if(exe==null)throw new Exception(L("SlimScreenRecorder.exe was not found inside the update archive.","В архиве обновления не найден SlimScreenRecorder.exe.","Жаңарту мұрағатында SlimScreenRecorder.exe табылмады.","В архіві оновлення не знайдено SlimScreenRecorder.exe."));return Path.GetDirectoryName(exe)!;});
  string dst=AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);
  SetStatus(L("Update unpacked.","Обновление распаковано.","Жаңарту ашылды.","Оновлення розпаковано."));var answer=MessageBox.Show(this,L("The update has been downloaded. Update now? The program will close, files will be replaced and the new version will start.","Обновление загружено. Обновить сейчас? Программа закроется, файлы будут заменены и запустится новая версия.","Жаңарту жүктелді. Қазір жаңарту керек пе? Бағдарлама жабылады, файлдар ауыстырылып, жаңа нұсқа іске қосылады.","Оновлення завантажено. Оновити зараз? Програма закриється, файли буде замінено й запуститься нова версія."),Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question);if(answer!=DialogResult.Yes){try{Directory.Delete(extract,true);}catch{}progress.Visible=false;busy=false;check.Enabled=true;action.Enabled=true;open.Enabled=true;return;}
  string script=Path.Combine(dir,"update_"+Guid.NewGuid().ToString("N")+".ps1");string log=Path.Combine(dir,"update.log");
  string ps="$ErrorActionPreference = 'Stop'\r\ntry { Wait-Process -Id "+Environment.ProcessId+" -Timeout 60 -ErrorAction SilentlyContinue } catch {}\r\nStart-Sleep -Milliseconds 800\r\n$src = "+Pq(srcRoot)+"\r\n$dst = "+Pq(dst)+"\r\ntry {\r\n  Copy-Item -Path (Join-Path $src '*') -Destination $dst -Recurse -Force\r\n  Remove-Item -Path "+Pq(extract)+" -Recurse -Force -ErrorAction SilentlyContinue\r\n} catch {\r\n  Add-Content -Path "+Pq(log)+" -Value ($(Get-Date -Format o) + ' ' + $_.Exception.Message)\r\n}\r\nStart-Process -FilePath (Join-Path $dst 'SlimScreenRecorder.exe')\r\n";
  File.WriteAllText(script,ps,new UTF8Encoding(true));
  var psi=new ProcessStartInfo("powershell.exe"){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};foreach(var a in new[]{"-NoProfile","-ExecutionPolicy","Bypass","-WindowStyle","Hidden","-File",script})psi.ArgumentList.Add(a);Process.Start(psi);
  CloseOwner();
 }
 static string Pq(string s)=>"'"+s.Replace("'","''")+"'";
 void CloseOwner(){allowClose=true;var owner=Owner;Close();if(owner!=null&&!owner.IsDisposed)owner.BeginInvoke(new Action(()=>{if(!owner.IsDisposed)owner.Close();}));}
 static string ExtractSection(string md,string version){var want=version.Trim().TrimStart('v','V');var lines=md.Replace("\r\n","\n").Split('\n');int start=-1;for(int i=0;i<lines.Length;i++){var t=lines[i].Trim();if(t.StartsWith("## ")){var h=t[3..].Trim().TrimStart('v','V');if(string.Equals(h,want,StringComparison.OrdinalIgnoreCase)){start=i+1;break;}}}if(start<0)return "";int end=lines.Length;for(int i=start;i<lines.Length;i++)if(lines[i].TrimStart().StartsWith("## ")){end=i;break;}return string.Join("\n",lines[start..end]).Trim();}
 static int CompareVersions(string a,string b){static string Clean(string s){s=s.Trim().TrimStart('v','V');int i=s.IndexOfAny(new[]{'-','+',' '});if(i>=0)s=s[..i];var p=s.Split('.');if(p.Length>4)Array.Resize(ref p,4);while(p.Length<4)p=p.Append("0").ToArray();return string.Join(".",p);}string ca=Clean(a),cb=Clean(b);return Version.TryParse(ca,out var va)&&Version.TryParse(cb,out var vb)?va.CompareTo(vb):string.CompareOrdinal(ca,cb);}
}
