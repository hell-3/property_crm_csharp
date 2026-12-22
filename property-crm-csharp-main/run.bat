@echo off
title Property CRM API - starting server
cd /d "%~dp0"

echo ============================================
echo   Property CRM API
echo ============================================
echo.

where dotnet >nul 2>&1
if not errorlevel 1 goto sdk_ok
echo [ERROR] .NET SDK was not found.
echo Install .NET SDK 10 from https://dotnet.microsoft.com/download
echo Then run this file again.
pause
exit /b 1

:sdk_ok
echo Using .NET SDK version:
dotnet --version
echo.

echo Restoring NuGet packages (first run may take a minute)...
dotnet restore
if not errorlevel 1 goto restore_ok
echo [ERROR] Failed to restore packages. Check your Internet connection.
pause
exit /b 1

:restore_ok
echo.
echo Database: SQLite - file property_crm.db will be created automatically.
echo Server is starting on http://localhost:5000
echo.
echo Next steps:
echo   1) Browser will open http://localhost:5000 - refresh it if the page is empty.
echo   2) Postman: import postman\property-crm.postman_collection.json
echo      and postman\property-crm.postman_environment.json
echo   3) OpenAPI schema: http://localhost:5000/openapi/v1.json
echo.
echo To stop the server press Ctrl+C
echo ============================================
echo.

start "" cmd /c "timeout /t 6 /nobreak >nul & start http://localhost:5000/"

dotnet run --no-launch-profile --urls http://localhost:5000

echo.
echo Server stopped.
pause
