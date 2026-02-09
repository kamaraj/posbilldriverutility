@echo off
echo Installing Git via Winget...
winget install --id Git.Git -e --source winget
echo Git installation complete.
echo Please restart your terminal/PowerShell session for the changes to take effect.
pause
