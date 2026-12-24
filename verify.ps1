$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
function Invoke-RideTest([string]$program,[string]$parameters,[int]$expected=0){
 $r=Start-Process -FilePath ".\$program.exe" -ArgumentList $parameters -WindowStyle Hidden -PassThru -Wait
 if($r.ExitCode -ne $expected){throw "$program exit $($r.ExitCode)"}
}
$test=Join-Path $PSScriptRoot 'test-install-07'
if(Test-Path "$test\ue4ss"){throw 'Use empty staging directory'}
Invoke-RideTest Install test
Invoke-RideTest Play test
if((Get-FileHash main.lua).Hash -ne (Get-FileHash "$test\ue4ss\Mods\RideMenu\Scripts\main.lua").Hash){throw 'copy'}
$panel=Join-Path $test 'ue4ss\Mods\RideMenu\RidePanel2.exe'
if((Get-FileHash RidePanel2.exe).Hash -ne (Get-FileHash $panel).Hash){throw 'missing panel'}
Remove-Item -LiteralPath $panel
Invoke-RideTest Install test
if(!(Test-Path $panel)){throw 'upgrade'}
Invoke-RideTest Uninstall test
if((Test-Path "$test\dwmapi.dll") -or (Test-Path "$test\ue4ss")){throw 'loader remained'}
Invoke-RideTest Install test
[void][IO.Directory]::CreateDirectory("$test\ue4ss\Mods\OtherMod")
Set-Content "$test\ue4ss\Mods\OtherMod\sentinel.txt" 'preserve'
Invoke-RideTest Uninstall test
if(!(Test-Path "$test\dwmapi.dll") -or !(Test-Path "$test\ue4ss\Mods\OtherMod\sentinel.txt") -or (Test-Path "$test\ue4ss\Mods\RideMenu")){throw 'foreign mod'}
Invoke-RideTest Install test 1
Rename-Item -LiteralPath $test -NewName ("tested-07-"+[guid]::NewGuid())
Invoke-RideTest RidePanel2 test
Get-Content ui-check.txt
'Installer, replay, uninstall and shared loader tests passed'
