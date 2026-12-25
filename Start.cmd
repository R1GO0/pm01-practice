@echo off
cd /d "%~dp0"
dotnet run --project CSharp\Desktop
if errorlevel 1 pause
