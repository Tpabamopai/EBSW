@echo off
chcp 65001 >nul
setlocal enabledelayedexpansion
rem EBSW build script
rem Uses the C# compiler shipped with Windows (.NET Framework 4.x).
rem No NuGet, no MSBuild, no Visual Studio required.

set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo [x] csc.exe not found. Install .NET Framework 4.x first.
  exit /b 1
)
if not exist "src\EBSW.cs" (
  echo [x] run this script from the repository root.
  exit /b 1
)

rem --- locate the two UI Automation assemblies (.NET Framework puts them in the GAC) ---
set UIA1=
set UIA2=
for /d %%d in ("%WINDIR%\Microsoft.NET\assembly\GAC_MSIL\UIAutomationClient\v4*") do set "UIA1=%%~fd\UIAutomationClient.dll"
for /d %%d in ("%WINDIR%\Microsoft.NET\assembly\GAC_MSIL\UIAutomationTypes\v4*") do set "UIA2=%%~fd\UIAutomationTypes.dll"
if "%UIA1%"=="" (
  echo [x] UIAutomationClient.dll not found in the GAC.
  exit /b 1
)

echo [*] compiling EBSW.exe ...
"%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 ^
  /win32icon:src\icon.ico ^
  /out:EBSW.exe ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /r:System.Web.Extensions.dll ^
  /r:"%UIA1%" /r:"%UIA2%" ^
  src\EBSW.cs src\UiKit.cs

if errorlevel 1 (
  echo [x] build failed.
  exit /b 1
)

echo [+] done: EBSW.exe
endlocal