@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Triangle.csproj
if errorlevel 1 pause
