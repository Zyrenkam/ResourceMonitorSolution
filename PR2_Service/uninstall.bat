@echo off
echo Удаление службы PR2_Service...

set INSTALLUTIL=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\installutil.exe
set EXE_PATH=%~dp0PR2_Service\bin\Debug\PR2_Service.exe

:: Сначала останавливаем, если запущена (на всякий случай)
sc stop PR2_Service >nul 2>&1

%INSTALLUTIL% /u "%EXE_PATH%"
echo.
echo Удаление завершено.
pause