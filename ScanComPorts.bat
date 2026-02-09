@echo off
echo ==========================================
echo   Scanning Available COM Ports
echo ==========================================
echo.

REM Use PowerShell to list all COM ports
powershell -NoProfile -Command "^
Get-WmiObject Win32_SerialPort | Select-Object Name, Description | Format-Table -AutoSize; ^
echo ''; ^
echo 'Alternative check - Serial devices:'; ^
Get-PnpDevice -PresentOnly | Where-Object {$_.InstanceId -match 'SERIAL'} | Select-Object Name, InstanceId, Status | Format-Table -AutoSize
"

echo.
echo ==========================================
echo Alternative: Check via Registry
echo ==========================================
echo.

REM Check registry for serial ports
reg query "HKLM\HARDWARE\DEVICEMAP\SERIALCOMM" /s

echo.
pause
