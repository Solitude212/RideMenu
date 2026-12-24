$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$csc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /out:Play.exe /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll Launcher.cs
if($LASTEXITCODE){throw 'Launcher build failed'}
Copy-Item Play.exe Install.exe -Force
Copy-Item Play.exe Uninstall.exe -Force
& $csc /nologo /target:winexe /out:RidePanel2.exe Panel.cs
if($LASTEXITCODE){throw 'Panel build failed'}
