@echo off
setlocal EnableExtensions
cd /d "%~dp0"
dotnet watch --project src/Takt.Wpf run
exit /b %ERRORLEVEL%
