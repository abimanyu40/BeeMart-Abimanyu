# BeeMart POS 1-Click Runner for PowerShell
Write-Host "======================================================================" -ForegroundColor Cyan
Write-Host "            BEEMART POINT OF SALE (POS) - 1-CLICK LAUNCHER" -ForegroundColor Cyan
Write-Host "======================================================================" -ForegroundColor Cyan
Write-Host ""

$root = $PSScriptRoot
if (-not $root) { $root = Get-Location }

Write-Host "1. Starting Backend REST API on http://localhost:5000 ..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --launch-profile http" -WorkingDirectory "$root\Backend" -WindowStyle Minimized

Write-Host "2. Starting Frontend WebClient on http://localhost:5001 ..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --launch-profile http" -WorkingDirectory "$root\Frontend" -WindowStyle Minimized

Write-Host ""
Write-Host "Waiting 5 seconds for services to become ready..." -ForegroundColor Gray
Start-Sleep -Seconds 5

Write-Host "3. Launching BeeMart POS in your default browser..." -ForegroundColor Green
Start-Process "http://localhost:5001"

Write-Host ""
Write-Host "======================================================================" -ForegroundColor Green
Write-Host " [STATUS] BeeMart POS is running!" -ForegroundColor Green
Write-Host ""
Write-Host " * Frontend POS WebApp  : http://localhost:5001" -ForegroundColor White
Write-Host " * Backend RESTful API  : http://localhost:5000" -ForegroundColor White
Write-Host " * Swagger Documentation: http://localhost:5000/swagger" -ForegroundColor White
Write-Host ""
Write-Host " ------------------------------------------------------------------" -ForegroundColor Gray
Write-Host " Default Login Accounts:" -ForegroundColor Gray
Write-Host "   - Kasir : steven   (Password: password123)" -ForegroundColor Cyan
Write-Host "   - Admin : admin    (Password: password123)" -ForegroundColor Cyan
Write-Host " ------------------------------------------------------------------" -ForegroundColor Gray
Write-Host "======================================================================" -ForegroundColor Green
