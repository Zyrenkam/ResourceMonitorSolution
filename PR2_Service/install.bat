@echo off
echo Установка службы PR2_Service...

:: Путь к утилите installutil (стандартный для .NET Framework 4.x)
set INSTALLUTIL=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\installutil.exe

:: Путь к нашему скомпилированному exe-файлу
set EXE_PATH=%~dp0PR2_Service\bin\Debug\PR2_Service.exe

if not exist "%EXE_PATH%" (
    echo ОШИБКА: Файл PR2_Service.exe не найден. Сначала соберите проект
    pause
    exit /b 1
)

%INSTALLUTIL% "%EXE_PATH%"
echo.
echo Установка завершена.
pause