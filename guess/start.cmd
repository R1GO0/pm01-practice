@echo off
setlocal
cd /d "%~dp0"
dotnet run --project Guess.csproj
if errorlevel 1 pause

