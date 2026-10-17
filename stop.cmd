@echo off
title Stop BeeMart Services
echo Stopping BeeMart background instances...
powershell -NoProfile -Command "Get-Process | Where-Object { $_.MainWindowTitle -like '*BeeMart*' -or ($_.ProcessName -match '^(Backend|Frontend)$') } | Stop-Process -Force" 2>nul
echo Done! All BeeMart services have stopped.
pause
