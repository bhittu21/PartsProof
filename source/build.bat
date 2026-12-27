@echo off
setlocal
rem Builds the program with the compiler already in Windows.
cd /d "%~dp0"
%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe /nologo /optimize /target:winexe /out:PartsProof.exe /win32manifest:app.manifest /win32icon:app.ico /r:System.Management.dll Core.cs Ui.cs
if not defined CI pause
