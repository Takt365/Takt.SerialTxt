@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

set "PUBLISH_ROOT=%~dp0artifacts\publish"
set "SETUP_DIR=%~dp0artifacts\setup"
set "ISS=%~dp0setup\Takt.SerialTxt.iss"
set "ISCC_PATH_FILE=%~dp0artifacts\tools\iscc.path"
set "PROPS_OUT=%~dp0artifacts\tools\directory-build.props.env"

echo [Takt] === package Setup.exe (Inno Setup 7) ===
echo [Takt] order: publish first, then package

echo.
echo [Takt] --- read Directory.Build.props ---
if not exist "%~dp0artifacts\tools" mkdir "%~dp0artifacts\tools"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Read-DirectoryBuildProps.ps1" > "%PROPS_OUT%"
if errorlevel 1 exit /b 1
for /f "usebackq tokens=1,* delims==" %%A in ("%PROPS_OUT%") do (
  if /i "%%A"=="PRODUCT" set "PRODUCT_NAME=%%B"
  if /i "%%A"=="VERSION" set "VERSION=%%B"
)
if not defined PRODUCT_NAME (
  echo [Takt] missing PRODUCT from Directory.Build.props
  exit /b 1
)
if not defined VERSION (
  echo [Takt] missing VERSION from Directory.Build.props
  exit /b 1
)
echo [Takt] Product=%PRODUCT_NAME%
echo [Takt] Version=%VERSION%

echo.
echo [Takt] --- step 1/2: publish ---
call "%~dp0publish.bat"
if errorlevel 1 exit /b 1

if not exist "%PUBLISH_ROOT%\win-x64\Takt.Wpf.exe" (
  echo [Takt] publish output incomplete, abort package
  exit /b 1
)

echo.
echo [Takt] --- step 2/2: Inno Setup 7 ---
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Ensure-InnoSetup.ps1"
if errorlevel 1 exit /b 1
if not exist "%ISCC_PATH_FILE%" (
  echo [Takt] missing iscc.path
  exit /b 1
)
set /p ISCC=<"%ISCC_PATH_FILE%"
if not exist "%ISCC%" (
  echo [Takt] invalid ISCC: %ISCC%
  exit /b 1
)

if not exist "%SETUP_DIR%" mkdir "%SETUP_DIR%"
"%ISCC%" "/DMyAppVersion=%VERSION%" "/DMyAppName=%PRODUCT_NAME%" "%ISS%"
if errorlevel 1 (
  echo [Takt] Inno Setup compile failed
  exit /b 1
)

echo.
echo [Takt] setup created:
dir /b "%SETUP_DIR%\Takt.SerialTxt-Setup-*.exe"
echo [Takt] dir: %SETUP_DIR%
exit /b 0
