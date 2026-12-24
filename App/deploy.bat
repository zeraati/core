@echo off

call :run "mv app_offline.htm_ app_offline.htm"
if errorlevel 1 goto error

timeout /t 5 /nobreak >nul

call :run "put -filemask=""|deploy.bat"" ""%~dp0*"" ./"
if errorlevel 1 goto error

call :run "mv app_offline.htm app_offline.htm_"
if errorlevel 1 goto error

echo Deployment completed successfully.
pause
exit /b 0

:run
"C:\Program Files (x86)\WinSCP\WinSCP.com" /command ^
    "option batch abort" ^
    "option confirm off" ^
    "open ti9ir@ti9.ir" ^
    "cd /core.ti9.ir" ^
    "%~1" ^
    "exit"
exit /b %errorlevel%

:error
echo Deployment failed.
pause
exit /b 1