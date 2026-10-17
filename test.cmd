@echo off
title BeeMart POS - Automated Acceptance Tests
cls
echo ======================================================================
echo          BEEMART POS - 12 ACCEPTANCE CRITERIA TEST SUITE
echo ======================================================================
echo.
cd /d "%~dp0Backend"
dotnet run -- --test
echo.
echo ======================================================================
echo  Tekan tombol apa saja untuk menutup jendela.
echo ======================================================================
pause
