@echo off
setlocal

set "DXC=C:\Tools\dxc\bin\x64\dxc.exe"
set "SHADER=%~dp0Multiply.compute.hlsl"
set "OUTPUT=%~dp0Multiply.compute.spv"

echo Compiling:
echo %SHADER%
echo.

"%DXC%" -spirv -T cs_6_0 -E main "%SHADER%" -Fo "%OUTPUT%"

if errorlevel 1 (
    echo.
    echo Shader compilation FAILED.
    pause
    exit /b 1
)

echo.
echo Shader compilation SUCCESS.
echo Output: %OUTPUT%
pause