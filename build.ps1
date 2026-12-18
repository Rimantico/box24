param([string]$Package)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$version='1.0.2903.40'
New-Item -ItemType Directory -Force build | Out-Null
if(!$Package){
 $Package='build/sdk.zip'
 [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
 Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -UseBasicParsing -OutFile $Package
}
if((Get-FileHash $Package -Algorithm SHA256).Hash -ne 'EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74'){throw 'SHA256 incorrecto para WebView2'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$sdk="build/sdk-$([Guid]::NewGuid())"
[IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path $Package).Path,(Join-Path $PSScriptRoot $sdk))
$lib="$sdk/lib/net462/Microsoft.Web.WebView2"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /out:build/Box24.exe /r:$lib.Core.dll /r:$lib.WinForms.dll "/res:$lib.Core.dll,Microsoft.Web.WebView2.Core.dll" "/res:$lib.WinForms.dll,Microsoft.Web.WebView2.WinForms.dll" "/res:$sdk/runtimes/win-x64/native/WebView2Loader.dll,WebView2Loader.dll" "/res:$sdk/LICENSE.txt,LICENSE.txt" "/res:$sdk/NOTICE.txt,NOTICE.txt" "/res:app.html" /win32icon:box24.ico app.cs updates.cs
if($LASTEXITCODE){throw 'Error de compilacion'}



& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /win32icon:box24.ico /out:build/Box24-Setup.exe "/res:build/Box24.exe,Box24.exe" setup.cs
if($LASTEXITCODE){throw 'Error de instalador'}
Get-ChildItem build/Box24.exe,build/Box24-Setup.exe | ForEach-Object { (Get-FileHash $_.FullName).Hash+'  '+$_.Name } | Set-Content build/SHA256SUMS.txt -Encoding ascii
