@echo off
setlocal

set "MOD_DIR=%~dp0"
set "PROJECT=%~dp0AutoCenterPlan\AutoCenterPlan.csproj"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: .NET SDK was not found. Install the .NET 10 SDK and try again.
    exit /b 1
)

dotnet build "%PROJECT%" --configuration Release
set "BUILD_EXIT_CODE=%ERRORLEVEL%"

if not "%BUILD_EXIT_CODE%"=="0" (
    echo.
    echo Build failed.
) else (
    echo.
    echo Build succeeded. DLL: "%MOD_DIR%Assemblies\AutoCenterPlan.dll"
)

exit /b %BUILD_EXIT_CODE%
