@echo off
rem Builds D2R-Ultrawide.exe with the C# compiler that comes with Windows. No downloads needed.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe /out:D2R-Ultrawide.exe /win32icon:icon.ico /win32manifest:app.manifest /r:System.Windows.Forms.dll /r:System.Drawing.dll *.cs
if errorlevel 1 pause
