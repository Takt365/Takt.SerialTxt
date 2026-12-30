@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

set "PUBLISH_ROOT=%~dp0artifacts\publish"
set "SETUP_DIR=%~dp0artifacts\setup"
set "ISS=%~dp0setup\Takt.SerialTxt.iss"
set "ISCC_PATH_FILE=%~dp0artifacts\tools\iscc.path"
set "PROPS_OUT=%~dp0artifacts\tools\directory-build.props.env"

echo [Takt] === package Setup.exe (Inno Setup 7) ===
echo [Takt] order: publish first, then package net win-x86_64 and net win-arm64

echo.
echo [Takt] --- read Directory.Build.props ---
if not exist "%~dp0artifacts\tools" mkdir "%~dp0artifacts\tools"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build\Read-DirectoryBuildProps.ps1" > "%PROPS_OUT%"
if errorlevel 1 exit /b 1
for /f "usebackq tokens=1,* delims==" %%A in ("%PROPS_OUT%") do (
  if /i "%%A"=="PRODUCT" set "PRODUCT_NAME=%%B"
  if /i "%%A"=="VERSION" set "VERSION=%%B"
  if /i "%%A"=="TFMS" set "TFMS=%%B"
  if /i "%%A"=="RIDS" set "RIDS=%%B"
)
if not defined PRODUCT_NAME (
  echo [Takt] missing PRODUCT from Directory.Build.props
  exit /b 1
)
if not defined VERSION (
  echo [Takt] missing VERSION from Directory.Build.props
  exit /b 1
)
if not defined TFMS (
  echo [Takt] missing TFMS from Directory.Build.props
  exit /b 1
)
if not defined RIDS (
  echo [Takt] missing RIDS from Directory.Build.props
  exit /b 1
)
for /f "tokens=1 delims=;" %%T in ("%TFMS%") do set "PACKAGE_TFM=%%T"
if not defined PACKAGE_TFM (
  echo [Takt] missing package TFM from Directory.Build.props
  exit /b 1
)
echo ;%RIDS%; | findstr /C:";win-x86;" >nul
if errorlevel 1 (
  echo [Takt] TaktPublishRids must include win-x86
  exit /b 1
)
echo ;%RIDS%; | findstr /C:";win-x64;" >nul
if errorlevel 1 (
  echo [Takt] TaktPublishRids must include win-x64
  exit /b 1
)
echo ;%RIDS%; | findstr /C:";win-arm64;" >nul
if errorlevel 1 (
  echo [Takt] TaktPublishRids must include win-arm64
  exit /b 1
)
echo [Takt] Product=%PRODUCT_NAME%
echo [Takt] Version=%VERSION%
echo [Takt] PackageTfm=%PACKAGE_TFM%
echo [Takt] RIDS=%RIDS%

echo.
echo [Takt] --- step 1/2: publish ---
call "%~dp0publish.bat"
if errorlevel 1 exit /b 1

for %%R in (win-x86 win-x64 win-arm64) do (
  if not exist "%PUBLISH_ROOT%\%PACKAGE_TFM%\%%R\Takt.Serial.exe" (
    echo [Takt] publish output incomplete: %PACKAGE_TFM% %%R, abort package
    exit /b 1
  )
  if not exist "%PUBLISH_ROOT%\%PACKAGE_TFM%\%%R\Takt.Serial.pri" (
    echo [Takt] publish output missing Takt.Serial.pri: %PACKAGE_TFM% %%R, abort package
    exit /b 1
  )
  if not exist "%PUBLISH_ROOT%\%PACKAGE_TFM%\%%R\Views\TaktLoginWindow.xbf" (
    echo [Takt] publish output missing Views\TaktLoginWindow.xbf: %PACKAGE_TFM% %%R, abort package
    exit /b 1
  )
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

echo.
echo [Takt] --- clear setup dir ---
if exist "%SETUP_DIR%" rmdir /s /q "%SETUP_DIR%"
if exist "%SETUP_DIR%" (
  echo [Takt] failed to clear setup dir: %SETUP_DIR%
  exit /b 1
)
mkdir "%SETUP_DIR%"
echo [Takt] package %PACKAGE_TFM% win-x86_64 ...
"%ISCC%" "/DMyAppVersion=%VERSION%" "/DMyAppName=%PRODUCT_NAME%" "/DMyPublishTfm=%PACKAGE_TFM%" "/DMyPublishRid=win-x86_64" "/DMySetupTag=-win-x86_64" "%ISS%"
if errorlevel 1 (
  echo [Takt] Inno Setup compile failed: win-x86_64
  exit /b 1
)
echo [Takt] package %PACKAGE_TFM% win-arm64 ...
"%ISCC%" "/DMyAppVersion=%VERSION%" "/DMyAppName=%PRODUCT_NAME%" "/DMyPublishTfm=%PACKAGE_TFM%" "/DMyPublishRid=win-arm64" "/DMySetupTag=-win-arm64" "%ISS%"
if errorlevel 1 (
  echo [Takt] Inno Setup compile failed: win-arm64
  exit /b 1
)

echo.
echo [Takt] setup created:
dir /b "%SETUP_DIR%\Takt.SerialTxt-*-win-*.exe"
echo [Takt] dir: %SETUP_DIR%
exit /b 0
