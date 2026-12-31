@echo off
title IranFreeNet - Emergency Proxy Reset
echo Resetting Windows System Proxy...
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Internet Settings" /v ProxyEnable /t REG_DWORD /d 0 /f >nul
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Internet Settings" /v ProxyServer /f >nul 2>&1
if exist "%LOCALAPPDATA%\IranFreeNet\proxy_backup.json" del /f /q "%LOCALAPPDATA%\IranFreeNet\proxy_backup.json"
echo Done! Windows proxy has been disabled.
pause
