@echo off
setlocal
cd /d "%~dp0"

set "PROJECT=AutoCenterPlan\AutoCenterPlan.csproj"
set "OUTPUT=AutoCenterPlan\bin\Release\AutoCenterPlan.dll"
set "DEST=Assemblies\AutoCenterPlan.dll"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: .NET SDK was not found in PATH.
    echo Install the .NET 10 SDK or a newer SDK with the .NET 10 targeting pack.
    pause
    exit /b 1
)

if not exist "Assembly-CSharp.dll" (
    echo ERROR: Assembly-CSharp.dll was not found at the RimWorld game root.
    echo Place this mod under RimWorld\Mods and run build.bat from the mod folder.
    pause
    exit /b 1
)

if not exist "..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll" (
    echo ERROR: Harmony 3.0 for RimWorld 1.7 was not found in the expected Steam Workshop folder.
    echo Update HarmonyPath in AutoCenterPlan.csproj if your Workshop library is elsewhere.
    pause
    exit /b 1
)

dotnet build "%PROJECT%" --configuration Release --no-restore
if errorlevel 1 (
    echo ERROR: Build failed. Check the .NET 10 targeting pack and game reference DLLs.
    pause
    exit /b 1
)

if not exist "%OUTPUT%" (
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
