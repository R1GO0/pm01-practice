@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Geometry.csproj
if errorlevel 1 pause
