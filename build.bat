@echo off
setlocal EnableExtensions
cd /d "%~dp0"

set "CONFIG=Debug"
if /I "%~1"=="Release" set "CONFIG=Release"

echo [Takt] === ensure tools, then build (%CONFIG%) ===
echo [Takt] checks: .NET 10 SDK, MSVC Build Tools

echo.
echo [Takt] --- 1/2 .NET SDK ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-DotNetSdk.ps1"
if errorlevel 1 exit /b 1
set "PATH=%ProgramFiles%\dotnet;%PATH%"

echo.
echo [Takt] --- 2/2 MSVC Build Tools ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-MsvcTools.ps1"
if errorlevel 1 exit /b 1

echo.
echo [Takt] --- build ---
dotnet restore "Takt.SerialTxt.slnx"
if errorlevel 1 exit /b 1
dotnet build "Takt.SerialTxt.slnx" -c %CONFIG% --no-restore
if errorlevel 1 (
  echo [Takt] build failed.
  exit /b 1
)

echo [Takt] build ok.
exit /b 0
