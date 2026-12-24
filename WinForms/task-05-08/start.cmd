@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Average.csproj
if errorlevel 1 pause
