@echo off
cd /d "%~dp0"

set "APP_EXE=PharmacyApp.Presentation\bin\Debug\net10.0-windows\PharmacyApp.Presentation.exe"

if not exist "%APP_EXE%" (
    echo Building Pharmacy Management System...
    dotnet build "PharmacyApp.Presentation\PharmacyApp.Presentation.csproj" /p:UseSharedCompilation=false
    if errorlevel 1 (
        echo.
        echo Build failed. Press any key to close.
        pause >nul
        exit /b 1
    )
)

start "" "%APP_EXE%"
exit /b 0
