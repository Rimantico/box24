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
