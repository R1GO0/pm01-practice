@echo off
setlocal
cd /d "%~dp0"
dotnet run --project dotnet\Desktop\Desktop.csproj
if errorlevel 1 pause
