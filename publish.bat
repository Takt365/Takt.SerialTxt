@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

set "CONFIG=Release"
set "PUBLISH_ROOT=%~dp0artifacts\publish"
set "PROJECT=%~dp0src\Takt.Wpf\Takt.Wpf.csproj"

echo [Takt] === publish (%CONFIG% / win-x86+win-x64+win-arm64) ===

echo.
echo [Takt] --- .NET SDK ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-DotNetSdk.ps1"
if errorlevel 1 exit /b 1
set "PATH=%ProgramFiles%\dotnet;%PATH%"

echo.
echo [Takt] --- MSVC tools ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-MsvcTools.ps1"
if errorlevel 1 exit /b 1

echo.
echo [Takt] --- publish all RIDs ---
if exist "%PUBLISH_ROOT%" rmdir /s /q "%PUBLISH_ROOT%"
mkdir "%PUBLISH_ROOT%" 2>nul

for %%R in (win-x86 win-x64 win-arm64) do (
  echo [Takt] publish %%R ...
  set "OUT=%PUBLISH_ROOT%\%%R"
  mkdir "!OUT!" 2>nul
  dotnet publish "%PROJECT%" ^
    -c %CONFIG% ^
    -r %%R ^
    --self-contained true ^
    -p:PublishTrimmed=false ^
    -p:WindowsAppSDKSelfContained=true ^
    -p:WindowsPackageType=None ^
    -o "!OUT!"
  if errorlevel 1 (
    echo [Takt] publish failed: %%R
    exit /b 1
  )
  if not exist "!OUT!\Takt.Wpf.exe" (
    echo [Takt] missing: !OUT!\Takt.Wpf.exe
    exit /b 1
  )
)

echo.
echo [Takt] publish done: %PUBLISH_ROOT%
dir /b "%PUBLISH_ROOT%"
exit /b 0
