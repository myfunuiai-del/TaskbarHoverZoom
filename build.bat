@echo off
echo Building TaskbarHoverZoom.exe...
if not exist dist mkdir dist
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe ^
  /win32icon:assets\icon.ico ^
  /out:dist\TaskbarHoverZoom.exe ^
  /r:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\UIAutomationClient.dll" ^
  /r:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\UIAutomationTypes.dll" ^
  /r:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\WindowsBase.dll" ^
  src\TaskbarHoverZoom.cs

if %errorlevel% equ 0 (
  echo Build successful: dist\TaskbarHoverZoom.exe
) else (
  echo Build failed!
)
pause
