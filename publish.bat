@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

set "CONFIG=Release"
set "PUBLISH_ROOT=%~dp0artifacts\publish"
set "PROJECT=%~dp0src\Takt.Serial\Takt.Serial.csproj"
set "PROPS_OUT=%~dp0artifacts\tools\directory-build.props.env"

echo [Takt] === publish (%CONFIG% / net8+net9+net10 / win-x86+win-x64+win-arm64) ===

echo.
echo [Takt] --- .NET SDK ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-DotNetSdk.ps1"
if errorlevel 1 exit /b 1
set "PATH=%ProgramFiles%\dotnet;%PATH%"

echo.
echo [Takt] --- MSVC tools ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-MsvcTools.ps1" -RequireArm64
if errorlevel 1 exit /b 1

echo.
echo [Takt] --- read Directory.Build.props ---
if not exist "%~dp0artifacts\tools" mkdir "%~dp0artifacts\tools"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Read-DirectoryBuildProps.ps1" > "%PROPS_OUT%"
if errorlevel 1 exit /b 1
for /f "usebackq tokens=1,* delims==" %%A in ("%PROPS_OUT%") do (
  if /i "%%A"=="TFMS" set "TFMS=%%B"
  if /i "%%A"=="RIDS" set "RIDS=%%B"
)
if not defined TFMS (
  echo [Takt] missing TFMS from Directory.Build.props
  exit /b 1
)
if not defined RIDS (
  echo [Takt] missing RIDS from Directory.Build.props
  exit /b 1
)
echo [Takt] TFMS=%TFMS%
echo [Takt] RIDS=%RIDS%

echo.
echo [Takt] --- publish all TFMs and RIDs ---
if exist "%PUBLISH_ROOT%" rmdir /s /q "%PUBLISH_ROOT%"
if exist "%PUBLISH_ROOT%" (
  echo [Takt] failed to clear publish dir: %PUBLISH_ROOT%
  exit /b 1
)
mkdir "%PUBLISH_ROOT%"

for %%T in (%TFMS:;= %) do (
  for %%R in (%RIDS:;= %) do (
    echo [Takt] publish %%T %%R ...
    set "OUT=%PUBLISH_ROOT%\%%T\%%R"
    mkdir "!OUT!" 2>nul
    dotnet publish "%PROJECT%" ^
      -c %CONFIG% ^
      -f %%T ^
      -r %%R ^
      --self-contained true ^
      -p:PublishTrimmed=false ^
      -p:WindowsAppSDKSelfContained=true ^
      -p:WindowsPackageType=None ^
      -o "!OUT!"
    if errorlevel 1 (
      echo [Takt] publish failed: %%T %%R
      exit /b 1
    )
    if not exist "!OUT!\Takt.Serial.exe" (
      echo [Takt] missing: !OUT!\Takt.Serial.exe
      exit /b 1
    )
    if not exist "!OUT!\Docs" (
      echo [Takt] missing Docs: !OUT!
      exit /b 1
    )
    if not exist "!OUT!\Assets" (
      echo [Takt] missing Assets: !OUT!
      exit /b 1
    )
    if not exist "!OUT!\Takt.Serial.pri" (
      echo [Takt] missing Takt.Serial.pri: !OUT!
      exit /b 1
    )
    if not exist "!OUT!\TaktApp.xbf" (
      echo [Takt] missing TaktApp.xbf: !OUT!
      exit /b 1
    )
    if not exist "!OUT!\Views\TaktLoginWindow.xbf" (
      echo [Takt] missing Views\TaktLoginWindow.xbf: !OUT!
      exit /b 1
    )
    if not exist "!OUT!\Logs" mkdir "!OUT!\Logs"
  )

)

echo.
echo [Takt] publish done: %PUBLISH_ROOT%
dir /b "%PUBLISH_ROOT%"
exit /b 0
