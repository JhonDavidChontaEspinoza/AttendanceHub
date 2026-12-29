@echo off
setlocal

rem Get the current date in YYYYMMDD format using PowerShell
for /f "delims=" %%a in ('powershell -Command "Get-Date -Format 'yyyyMMdd'"') do (
    set "current_date=%%a"
)

set "output_file=project_structure_%current_date%.txt"

echo Generating project tree and saving to %output_file%...

rem Run the PowerShell script and redirect output to the file
powershell -ExecutionPolicy Bypass -File "%~dp0generate-tree.ps1" > "%output_file%"

echo Done. The project tree has been saved to %output_file%.
pause