@echo off
title Generate PowerPoint Presentation (.pptx)
echo ========================================================
echo   Generating PowerPoint Presentation (.pptx)...
echo   Using Microsoft PowerPoint COM Automation
echo ========================================================
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build_pptx.ps1"
echo.
if exist "%~dp0PharmacyManagementSystem_Presentation.pptx" (
    echo [SUCCESS] PowerPoint presentation generated successfully:
    echo "%~dp0PharmacyManagementSystem_Presentation.pptx"
    echo.
    echo Opening presentation in PowerPoint...
    start "" "%~dp0PharmacyManagementSystem_Presentation.pptx"
) else (
    echo [ERROR] Could not generate PowerPoint file. Please ensure Microsoft PowerPoint is installed.
)
echo.
pause
