@echo off
echo ========================================
echo BlogSite Projesi Baslatiliyor...
echo ========================================
echo.

REM Process'leri durdur
echo Calisan process'ler durduruluyor...
taskkill /F /IM BlogSite.exe 2>nul
taskkill /F /IM dotnet.exe /FI "WINDOWTITLE eq *BlogSite*" 2>nul
timeout /t 2 /nobreak >nul

REM Projeyi temizle
echo Proje temizleniyor...
dotnet clean >nul 2>&1

REM Projeyi derle
echo Proje derleniyor...
dotnet build
if %errorlevel% neq 0 (
    echo HATA: Derleme basarisiz!
    pause
    exit /b 1
)

REM Projeyi calistir
echo.
echo ========================================
echo Proje baslatiliyor...
echo Tarayicida su adresi acin: http://localhost:5231
echo Durdurmak icin: Ctrl + C
echo ========================================
echo.
dotnet run

pause



