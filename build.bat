@echo off
setlocal
pushd "%~dp0" || exit /b 1
call "%~dp0download-dependencies.bat" %*
if errorlevel 1 goto :finish
powershell.exe -NoLogo -NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -File "%~dp0scripts\Build.ps1" %*
:finish
set "code=%errorlevel%"
popd
exit /b %code%
