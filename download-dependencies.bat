@echo off
setlocal
pushd "%~dp0" || exit /b 1
powershell.exe -NoLogo -NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -File "%~dp0scripts\Dependencies.ps1" %*
set "code=%errorlevel%"
popd
exit /b %code%
