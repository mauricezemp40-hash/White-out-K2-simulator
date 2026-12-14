@echo off
setlocal
set "editor=C:\Program Files\Epic Games\UE_5.6\Engine\Binaries\Win64\UnrealEditor.exe"
if not exist "%editor%" (
    echo Unreal Engine 5.6.1 fehlt. Im Epic Games Launcher die Installation pruefen.
    pause
    exit /b 1
)
start "" "%editor%" "%~dp0SummitK2.uproject"
