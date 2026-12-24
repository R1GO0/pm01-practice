@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Notifications.csproj
if errorlevel 1 pause
