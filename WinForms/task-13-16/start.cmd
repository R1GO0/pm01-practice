@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Cylinder.csproj
if errorlevel 1 pause
