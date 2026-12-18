using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

static class Updates{
 static bool busy;
 static string gh=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"GitHub CLI","gh.exe");
 static string Call(string args,string dir){
 var info=new ProcessStartInfo(gh,args+" --repo github.com/Rimantico/box24"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,WorkingDirectory=dir};
 info.EnvironmentVariables["GH_PROMPT_DISABLED"]="1";
 info.EnvironmentVariables["GH_NO_UPDATE_NOTIFIER"]="1";
 using(var p=Process.Start(info)){
 var text=p.StandardOutput.ReadToEndAsync();
 if(!p.WaitForExit(60000)){p.Kill();throw new TimeoutException();}
 if(p.ExitCode!=0)throw new IOException();
 return text.Result.Trim();
 }}
 internal static bool Verify(string dir){
 using(var hash=SHA256.Create())
 using(var file=File.OpenRead(Path.Combine(dir,"Box24-Setup.exe"))){
 var hex=BitConverter.ToString(hash.ComputeHash(file)).Replace("-","");
 foreach(string line in File.ReadAllLines(Path.Combine(dir,"SHA256SUMS.txt")))
 if(String.Equals(line.Trim(),hex+"  Box24-Setup.exe",StringComparison.OrdinalIgnoreCase))return true;
 return false;
 }}
 internal static async void Check(bool manual){
 if(busy)return;
 busy=true;
 try{
 if(!File.Exists(gh))throw new IOException();
 var tag=await Task.Run(()=>Call("release view --json tagName --jq .tagName",App.root));
 Version v;
 if(!tag.StartsWith("v")||!Version.TryParse(tag.Substring(1),out v)||v.ToString()!=tag.Substring(1))throw new IOException();
 if(v<=new Version("1.1.0.0")){if(manual)MessageBox.Show("No hay una versión más reciente.");return;}
 if(MessageBox.Show("Hay una versión "+tag+". ¿Descargar y verificar el instalador desde Rimantico/box24? Se cerrará BOX 24.","Actualización",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 var dir=Directory.CreateDirectory(Path.Combine(App.root,"Updates",Guid.NewGuid().ToString())).FullName;
 await Task.Run(()=>Call("release download "+tag+" --pattern Box24-Setup.exe --pattern SHA256SUMS.txt",dir));
 if(!Verify(dir)){MessageBox.Show("El SHA-256 no coincide. Se ha cancelado la instalación.");return;}
 Process.Start(Path.Combine(dir,"Box24-Setup.exe"));Application.Exit();
 }catch(Exception){
 if(manual&&MessageBox.Show("No se pudo consultar o descargar la versión privada. Comprueba GitHub CLI y tu sesión. ¿Abrir las versiones en el navegador?","BOX 24",MessageBoxButtons.YesNo)==DialogResult.Yes)
 try{Process.Start("https://github.com/Rimantico/box24/releases");}catch{}
 }finally{busy=false;}
 }
}
