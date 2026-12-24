@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Strings.csproj
if errorlevel 1 pause
