Write-Host "`n=== BlogSite Başlatılıyor ===" -ForegroundColor Cyan

$runningProcesses = Get-Process | Where-Object {
    $_.ProcessName -like "*BlogSite*" -or 
    ($_.ProcessName -eq "dotnet" -and $_.Path -like "*BlogSite*")
}

if ($runningProcesses) {
    Write-Host "`nÇalışan process'ler bulundu, durduruluyor..." -ForegroundColor Yellow
    $runningProcesses | ForEach-Object {
        Write-Host "  - PID $($_.Id) durduruluyor..." -ForegroundColor Gray
        Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
    }
    Start-Sleep -Seconds 2
    Write-Host "Process'ler durduruldu!`n" -ForegroundColor Green
} else {
    Write-Host "Çalışan process yok, devam ediliyor...`n" -ForegroundColor Green
}

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

Write-Host "Proje başlatılıyor..." -ForegroundColor Cyan
Write-Host "Tarayıcıda şu adresi açın: http://localhost:5231`n" -ForegroundColor Yellow
Write-Host "Durdurmak için: Ctrl + C`n" -ForegroundColor Gray

dotnet run --urls "http://localhost:5231"

