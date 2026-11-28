@echo off
setlocal
cd /d "%~dp0"

set "PROJECT=AutoCenterPlan\AutoCenterPlan.csproj"
set "OUTPUT=AutoCenterPlan\bin\Release\AutoCenterPlan.dll"
set "DEST=Assemblies\AutoCenterPlan.dll"

where msbuild >nul 2>nul
if %errorlevel%==0 (
    msbuild "%PROJECT%" /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU
) else (
    where dotnet >nul 2>nul
    if errorlevel 1 (
        echo ERROR: MSBuild or .NET SDK was not found in PATH.
        pause
        exit /b 1
    )
    dotnet msbuild "%PROJECT%" /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU
)

if errorlevel 1 (
    echo ERROR: Build failed.
    pause
    exit /b 1
)

if not exist "AutoCenterPlan\bin\Release\AutoCenterPlan.dll" (
    echo ERROR: Build output DLL was not created.
    pause
    exit /b 1
)

if not exist "Assemblies" mkdir "Assemblies"
copy /y "%OUTPUT%" "%DEST%" >nul
if errorlevel 1 (
    echo ERROR: Could not copy the DLL to Assemblies.
    pause
    exit /b 1
)

echo Build succeeded: %DEST%
pause
