@echo off
title BeeMart POS Runner
cls
echo ======================================================================
echo             BEEMART POINT OF SALE (POS) - 1-CLICK LAUNCHER
echo ======================================================================
echo.
echo  1. Starting Backend REST API (http://localhost:5000)...
start "BeeMart - Backend API (:5000)" /min cmd /c "cd /d "%~dp0Backend" && dotnet run --launch-profile http"

echo  2. Starting Frontend WebClient (http://localhost:5001)...
start "BeeMart - Frontend WebClient (:5001)" /min cmd /c "cd /d "%~dp0Frontend" && dotnet run --launch-profile http"

echo.
echo  Waiting a few seconds for services to initialize...
timeout /t 5 /nobreak >nul

echo  3. Launching BeeMart POS in your default browser...
start http://localhost:5001

echo.
echo ======================================================================
echo  [STATUS] BeeMart POS is running!
echo.
echo  * Frontend POS Application : http://localhost:5001
echo  * Backend RESTful API      : http://localhost:5000
echo  * Interactive Swagger Docs : http://localhost:5000/swagger
echo.
echo  ------------------------------------------------------------------
echo  Akun Login Default:
echo    - Kasir : steven   (Password: password123)
echo    - Admin : admin    (Password: password123)
echo  ------------------------------------------------------------------
echo.
echo  Tekan tombol apa saja untuk menutup jendela peluncur ini.
echo  (Backend dan Frontend akan tetap berjalan di background).
echo ======================================================================
echo.
pause
