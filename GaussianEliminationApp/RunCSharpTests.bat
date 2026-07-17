@echo off
title C# Benchmark Tests

cd /d "%~dp0"

echo ======================================
echo Building C# project...
echo ======================================

dotnet build -c Release

for /L %%i in (1,1,31) do (

    echo.
    echo ======================================
    echo Running test %%i
    echo ======================================

    echo %%i | dotnet run -c Release

)

echo.
echo ======================================
echo ALL TESTS FINISHED
echo ======================================

pause