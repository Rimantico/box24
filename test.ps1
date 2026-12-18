$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$dir="build/test-$([Guid]::NewGuid())"
New-Item -ItemType Directory $dir | Out-Null
Copy-Item build/Box24.exe $dir
foreach($t in 'test1','test2'){
 $p=Start-Process "$dir/Box24.exe" $t -PassThru -WindowStyle Hidden
 if(!$p.WaitForExit(30000)){throw "Timeout $t"}
 $v=Get-Content "$dir/TestData/$t.txt" -Raw -Encoding UTF8 | ConvertFrom-Json
 if($v[0] -ne 1 -or $v[1] -ne '8' -or $v[2] -ne 1 -or $v[3].Count -ne 5 -or $v[4] -notlike '*Guardado*'){throw "Error $t"}
 if($t -eq 'test1'){$original=$v[3] -join ','}
 elseif(($v[3] -join ',') -ne $original -or $v[5] -ne 0 -or $v[6] -ne 0){throw 'Error de persistencia'}
}
Copy-Item "$dir/TestData/preview.png" build/preview.png
Write-Output 'OK'
$legacy=New-Item -ItemType Directory "$dir/legacy/TestData" -Force
Copy-Item build/Box24.exe "$dir/legacy"
'{"track":"8","pilot":1,"8-1":{"x":[17,14,0,16,12],"f":["u","u","u","u","u"],"rows":[{"x":[20,14,1,13,13],"f":["g","d","g","d","g"],"bad":false}]}}' | Set-Content "$legacy/reglajes.json" -Encoding ASCII
$old=(Get-FileHash "$legacy/reglajes.json").Hash
$p=Start-Process "$dir/legacy/Box24.exe" legacy -PassThru -WindowStyle Hidden
if(!$p.WaitForExit(30000) -or (Get-Content "$legacy/legacy.txt" -Raw | ConvertFrom-Json) -ne '20,14,1,13,13' -or (Get-FileHash "$legacy/reglajes.json.pre-1.1").Hash -ne $old){throw 'Error de migracion'}
Copy-Item build/Box24-Setup.exe $dir
$p=Start-Process "$dir/Box24-Setup.exe" test -PassThru -WindowStyle Hidden
if(!$p.WaitForExit(15000) -or $p.ExitCode -ne 0 -or !(Test-Path "$dir/InstallTest/BOX 24.lnk") -or (Get-FileHash "$dir/InstallTest/Box24.exe").Hash -ne (Get-FileHash build/Box24.exe).Hash){throw 'Error de instalador'}
$asm=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path build/Box24.exe)))
$verify=$asm.GetType('Updates').GetMethod('Verify',[Reflection.BindingFlags]'Static,NonPublic')
if(!$verify.Invoke($null,@([string](Resolve-Path build)))){throw 'SHA256 incorrecto'}
'0000  Box24-Setup.exe' | Set-Content "$dir/SHA256SUMS.txt"
if($verify.Invoke($null,@([string](Resolve-Path $dir)))){throw 'Falso positivo SHA256'}
Write-Output 'OK - migracion, instalador y SHA256'
