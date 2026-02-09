@echo off
echo checking for git...
where git >nul 2>nul
if %errorlevel% neq 0 (
    echo Git is not installed or not in your PATH.
    echo Please install Git for Windows from https://git-scm.com/download/win
    echo After installing, restart your terminal and run this script again.
    pause
    exit /b
)

echo Initializing Git repository...
git init

echo Adding files...
git add .

echo Committing changes...
git commit -m "Initial commit of TVS RP 3230 Printer Test project with Tamil support"

echo Renaming branch to main...
git branch -M main

echo Adding remote repository...
git remote add origin https://github.com/kamaraj/postamil.git

echo Pushing code to GitHub...
echo Note: You may be prompted for your GitHub credentials.
git push -u origin main

echo Done!
pause
