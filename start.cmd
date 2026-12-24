@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Logarithm.csproj
if errorlevel 1 pause
