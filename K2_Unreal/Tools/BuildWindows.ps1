# Run with Visual Studio 2022 C++ Build Tools and Windows SDK, or use the local developer AutoSDK.
param([string]$Engine = 'C:\Program Files\Epic Games\UE_5.6\Engine',[string]$Output)
$ErrorActionPreference='Stop'
$project=Split-Path $PSScriptRoot
$workspace=Split-Path $project
$local=Join-Path $workspace 'work\K2Build'
if(Test-Path -LiteralPath "$local\HostWin64"){$env:UE_SDKS_ROOT=$local}
if(!$Output){$Output=Join-Path $project 'Saved\Distribution'}
$dotnet=Join-Path $Engine 'Binaries\ThirdParty\DotNet\8.0.300\win-x64\dotnet.exe'
$env:DOTNET_ROOT=Split-Path $dotnet
$env:PATH="$env:DOTNET_ROOT;$env:PATH"
& $dotnet "$Engine\Binaries\DotNET\AutomationTool\AutomationTool.dll" BuildCookRun "-project=$project\SummitK2.uproject" -utf8output -installed -unattended -nop4 -nocompileuat -nocompile -platform=Win64 -clientconfig=Development -build -cook -map=K2_Transfer -stage -pak -archive "-archivedirectory=$Output" -prereqs -NoSign '-UbtArgs=-NoUBA -MaxParallelActions=6'
if($LASTEXITCODE){ throw "Windows-Build fehlgeschlagen ($LASTEXITCODE)" }
Write-Output "$Output\Windows\SummitK2.exe"
