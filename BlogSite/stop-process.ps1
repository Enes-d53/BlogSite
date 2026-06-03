
Write-Host "BlogSite process'leri durduruluyor..." -ForegroundColor Yellow


$processes = Get-Process | Where-Object {
    $_.ProcessName -like "*BlogSite*" -or 
    $_.MainWindowTitle -like "*BlogSite*" -or
    ($_.ProcessName -eq "dotnet" -and $_.Path -like "*BlogSite*")
}

if ($processes) {
    Write-Host "Bulunan process'ler:" -ForegroundColor Cyan
    $processes | ForEach-Object {
        Write-Host "  - PID: $($_.Id) | Name: $($_.ProcessName)" -ForegroundColor White
        Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
    }
    Write-Host "Process'ler durduruldu!" -ForegroundColor Green
} else {
    Write-Host "Çalışan BlogSite process'i bulunamadı." -ForegroundColor Green
}


Start-Sleep -Seconds 2


$remaining = Get-Process | Where-Object {
    $_.ProcessName -like "*BlogSite*"
}

if ($remaining) {
    Write-Host "Hala çalışan process'ler var, tekrar durduruluyor..." -ForegroundColor Yellow
    $remaining | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 1
}

Write-Host "`nArtık projeyi çalıştırabilirsiniz: dotnet run" -ForegroundColor Green



