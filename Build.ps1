$ErrorActionPreference='Stop'
$env:NODE_USE_SYSTEM_CA='1'
$editor='C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe'
$log=Join-Path $PSScriptRoot 'QA\Build.log'
$p=Start-Process -FilePath $editor -ArgumentList ('-batchmode -quit -projectPath "'+$PSScriptRoot+'" -buildTarget Win64 -executeMethod ExportGame.Windows -logFile "'+$log+'"') -WindowStyle Hidden -PassThru -Wait
Select-String -Path $log -Pattern 'error CS|Shader error|WHITEOUT_BUILD|Exception:|Aborting|Scripts have compiler errors' | Select-Object -Last 20 | ForEach-Object Line
if($p.ExitCode -ne 0 -or !(Select-String -Path $log -Pattern 'WHITEOUT_BUILD Succeeded 0 errors' -Quiet)){throw "Build failed. See $log"}
