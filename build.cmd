@echo off
cd /d "%~dp0"
set "compiler=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%compiler%" /nologo /out:Shop.exe Model.cs Store.cs Program.cs
if errorlevel 1 exit /b 1
"%compiler%" /nologo /out:Tests.exe Model.cs Store.cs Tests.cs
