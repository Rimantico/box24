using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyProduct("BOX 24")]
[assembly: AssemblyTitle("BOX 24 - F1 Manager 2024")]
[ComVisible(true),ClassInterface(ClassInterfaceType.AutoDual)]
public class Storage {
 public void Check(){Application.OpenForms[0].BeginInvoke(new Action(()=>Updates.Check(true)));}
 public string Load(){return File.Exists(App.file)?File.ReadAllText(App.file):"{}";}
 public void Save(string json){
  if(json==Load())return;
  string tmp=App.file+".tmp";
  File.WriteAllText(tmp,json);
  if(File.Exists(App.file))File.Replace(tmp,App.file,App.file+".bak");
  else File.Move(tmp,App.file);
 }
 public void Folder(){System.Diagnostics.Process.Start("explorer.exe","\""+App.root+"\"");}
}
class App {
 public static string root,file;
 static string bin,test;
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern bool SetDllDirectory(string path);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 static void Fail(Exception e){if(test!=null)File.WriteAllText(Path.Combine(root,"error.txt"),e.ToString());else MessageBox.Show(e.Message,"BOX 24");}
 [STAThread] static void Main(string[] args){
 test=args.Length==1 && (args[0]=="test1"||args[0]=="test2"||args[0]=="legacy")?args[0]:null;
 root=test==null?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Box24"):Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"TestData");
 file=Path.Combine(root,"reglajes.json");
 bin=Path.Combine(root,"runtime-2903");
 bool first;
 using(var mutex=new System.Threading.Mutex(true,"Local\\Box24Desktop"+(test==null?"":"Test"),out first)){
 if(!first){if(test==null)MessageBox.Show("BOX 24 ya está abierto.");return;}
 try{
 Directory.CreateDirectory(bin);
 if(File.Exists(file)&&!File.Exists(file+".pre-1.1"))File.Copy(file,file+".pre-1.1");
 foreach(string n in new[]{"Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2Loader.dll","LICENSE.txt","NOTICE.txt"}){
 using(var src=Assembly.GetExecutingAssembly().GetManifestResourceStream(n))
 using(var target=File.Create(Path.Combine(bin,n)))src.CopyTo(target);
 }
 SetDllDirectory(bin);
 AppDomain.CurrentDomain.AssemblyResolve+=(o,a)=>{
 string n=new AssemblyName(a.Name).Name;
 return n=="Microsoft.Web.WebView2.Core"||n=="Microsoft.Web.WebView2.WinForms"?Assembly.LoadFrom(Path.Combine(bin,n+".dll")):null;};
 SetProcessDPIAware();Application.EnableVisualStyles();Run();
 }catch(Exception e){Fail(e);}
 }}
 static void Run(){
 var f=new Form{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath),Text="BOX 24 v1.1.0  ·  F1 Manager 2024",Width=1140,Height=900,StartPosition=FormStartPosition.CenterScreen,BackColor=System.Drawing.Color.FromArgb(11,16,23)};
 if(test!=null){f.Opacity=0;f.ShowInTaskbar=false;}
 var w=new WebView2{Dock=DockStyle.Fill};
 f.Controls.Add(w);
 f.Shown+=async (sender,ev)=>{
 try{
 var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"Perfil"));
 await w.EnsureCoreWebView2Async(env);
 var c=w.CoreWebView2;
 c.Settings.AreDefaultContextMenusEnabled=false;c.Settings.AreBrowserAcceleratorKeysEnabled=false;
 c.AddHostObjectToScript("disk",new Storage());
 c.NavigationStarting+=(o,a)=>{if(a.Uri!="about:blank" && !a.Uri.StartsWith("data:text/html")){a.Cancel=true;if(a.Uri=="https://github.com/alexxmsh/f1msetup")System.Diagnostics.Process.Start(a.Uri);}};
 c.NewWindowRequested+=(o,a)=>a.Handled=true;
 if(test==null)Updates.Check(false);
 if(test!=null)c.NavigationCompleted+=async(o,a)=>{
 try{
 var result=await c.ExecuteScriptAsync(test=="legacy"?
 "(()=>{if(s.rows.length!==1||s.rows[0].pct!=null||s.x.join()!=='17,14,0,16,12')throw Error();const el=document.querySelector('[data-row]');el.value=94;el.dispatchEvent(new Event('change',{bubbles:true}));$('best').click();return s.x.join()})()":test=="test1"?
 "(()=>{$('track').value=8;$('track').onchange();$('two').click();profiles.team='Velocidad GP';profiles.p1='Álex';s.pct=86.5;s.f=['g','d','g','d','g'];$('go').click();return [pilot,$('track').value,s.rows.length,s.x,$('saved').textContent]})()":
 "(()=>{if(profiles.p1!=='Álex'||s.rows[0].pct!==86.5)throw Error();let r=[pilot,$('track').value,s.rows.length,s.x,$('saved').textContent];$('one').click();r.push(s.rows.length);$('two').click();$('best').click();if(s.x.join()!=s.rows[0].x.join())throw Error();$('compareBtn').click();if(!$('compare').innerText.includes('86,5'))throw Error();$('undo').click();r.push(s.rows.length);return r})()");
 if(test=="test1"){
 await System.Threading.Tasks.Task.Delay(450);
 using(var png=File.Create(Path.Combine(root,"preview.png")))await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,png);
 }
 File.WriteAllText(Path.Combine(root,test+".txt"),result);
 }catch(Exception err){Fail(err);}f.Close();};
 using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("app.html")))c.NavigateToString(r.ReadToEnd());
 }catch(Exception e){Fail(e);f.Close();}
 };
 Application.Run(f);
 }
}




