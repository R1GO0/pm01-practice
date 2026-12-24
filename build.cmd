@echo off
setlocal
cd /d "%~dp0"
cl /nologo /std:c++17 /EHsc /utf-8 /W4 main.cpp /Fe:FindFile.exe
exit /b %errorlevel%
