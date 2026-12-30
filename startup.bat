@echo off
setlocal EnableExtensions
cd /d "%~dp0"
dotnet watch --project src/Takt.Serial run
exit /b %ERRORLEVEL%
