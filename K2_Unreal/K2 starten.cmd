@echo off
setlocal
cd /d "%~dp0"
if exist "%~dp0..\SUMMIT-K2-UE-0.15\SummitK2.exe" (
    start "" "%~dp0..\SUMMIT-K2-UE-0.15\SummitK2.exe"
    exit /b
)
if exist "%~dp0..\work\K2Build\HostWin64" set "UE_SDKS_ROOT=%~dp0..\work\K2Build"
set "editor=C:\Program Files\Epic Games\UE_5.6\Engine\Binaries\Win64\UnrealEditor.exe"
if not exist "%editor%" (
    echo Unreal Engine 5.6.1 fehlt. Installation im Epic Games Launcher pruefen.
    pause
    exit /b 1
)
start "" "%editor%" "%~dp0SummitK2.uproject" -game
