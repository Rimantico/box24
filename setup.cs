using System;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Diagnostics;
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyTitle("Instalar BOX 24")]
class Setup{
 [STAThread]static int Main(string[] args){
 bool test=args.Length==1&&args[0]=="test";
 try{
 string dir=test?Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"InstallTest"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","Box24");
 if(!test&&MessageBox.Show("¿Instalar BOX 24 v1.1.0 en "+dir+" y crear un acceso en Inicio? Se conservarán tus reglajes.","BOX 24",MessageBoxButtons.YesNo)!=DialogResult.Yes)return 0;
 Directory.CreateDirectory(dir);
 string dest=Path.Combine(dir,"Box24.exe"),tmp=dest+".new";
 using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("Box24.exe"))
 using(var output=File.Create(tmp))input.CopyTo(output);
 if(File.Exists(dest))File.Replace(tmp,dest,dest+".previous");else File.Move(tmp,dest);
 string link=Path.Combine(test?dir:Environment.GetFolderPath(Environment.SpecialFolder.Programs),"BOX 24.lnk");
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic shortcut=shell.CreateShortcut(link);shortcut.TargetPath=dest;shortcut.WorkingDirectory=dir;shortcut.IconLocation=dest+",0";shortcut.Save();
 if(!test)Process.Start(dest);
 return 0;
 }catch(Exception e){if(!test)MessageBox.Show("Cierra BOX 24 y vuelve a intentarlo. "+e.Message);else File.WriteAllText("install-error.txt",e.ToString());return 1;}
 }
}
