@echo off
REM
REM Generic mod build (cmd). Produces Release\%MOD_NAME%\, the folder to copy into GameData, and
REM Release\%MOD_NAME%.zip, the same folder zipped, the asset of a GitHub release.
REM
REM Invoked from a mod root by the mod's thin build.bat wrapper, which sets:
REM   MOD_CSPROJ  the project to build (e.g. VesselBookmarkMod.csproj). The mod name
REM               (DLL / folder / zip base name) is derived from its <AssemblyName>,
REM               so the mod name has a single source of truth: the csproj.
REM
REM Convention: the packaged payload is the files under GameData\%MOD_NAME%\ that git
REM tracks, plus the shared TMP sprite textures and the built DLL. PluginData\ ships
REM settings.cfg, the settings the player edits by hand and the mod never writes; what
REM the mod writes in game (state.cfg, the windows' positions) is never tracked, so
REM never shipped, whatever a test left there.
setlocal enabledelayedexpansion

if not defined MOD_CSPROJ (
    echo ERROR: MOD_CSPROJ is not set ^(the wrapper must set it^)
    exit /b 1
)
if not exist "%MOD_CSPROJ%" (
    echo ERROR: MOD_CSPROJ not found: %MOD_CSPROJ%
    exit /b 1
)

echo.
echo -------------------------------------------
echo Detecting KSP structure
echo -------------------------------------------

if not defined KSPDIR (
    echo ERROR: The KSPDIR environment variable is not defined
    exit /b 1
)

REM Use !KSPDIR! inside ( ) blocks: the parentheses of "(x86)" otherwise break batch parsing.
if exist "!KSPDIR!\KSP_x64_Data\Managed\Assembly-CSharp.dll" (
    echo Windows layout detected ^(KSP_x64_Data^)
    set "KSP_DATA_DIR=!KSPDIR!\KSP_x64_Data"
) else if exist "!KSPDIR!\KSP_Data\Managed\Assembly-CSharp.dll" (
    echo Linux layout detected ^(KSP_Data^)
    set "KSP_DATA_DIR=!KSPDIR!\KSP_Data"
) else (
    echo ERROR: Assembly-CSharp.dll not found under !KSPDIR!\KSP_x64_Data\Managed\ or !KSPDIR!\KSP_Data\Managed\
    exit /b 1
)

echo Using KSPDIR: !KSPDIR!
echo Using KSP_DATA_DIR: !KSP_DATA_DIR!

REM Derive the mod name from the project's <AssemblyName> (single source of truth):
REM -getProperty evaluates the property without compiling, so it is available up front
REM to name the stage folder, the DLL, the zip and the localization prefix below.
set "MOD_NAME="
for /f "usebackq delims=" %%i in (`dotnet msbuild "!MOD_CSPROJ!" -getProperty:AssemblyName -nologo`) do set "MOD_NAME=%%i"
if not defined MOD_NAME (
    echo ERROR: Failed to read AssemblyName from !MOD_CSPROJ!
    exit /b 1
)
echo Using MOD_NAME: !MOD_NAME!

set "STAGE=Release\%MOD_NAME%"

echo.
echo ===============================
echo Building %MOD_NAME%
echo ===============================

echo Removing Release folder
if exist Release rmdir /s /q Release

echo Creating stage folder
mkdir "%STAGE%"
if errorlevel 1 (
    echo ERROR: Failed to create the stage folder
    exit /b 1
)

echo Building Mod DLL
dotnet build "%MOD_CSPROJ%" -p:KSPDIR="!KSPDIR!" -p:KSP_DATA_DIR="!KSP_DATA_DIR!"
if errorlevel 1 (
    echo ERROR: Failed to build the Mod DLL
    exit /b 1
)

REM Payload = the files of GameData\%MOD_NAME% git tracks (a new file ships once added,
REM before its commit). Outside a git clone (sources from an archive), the whole tree.
echo Copying mod payload from GameData\%MOD_NAME%
git rev-parse --is-inside-work-tree >nul 2>&1
if errorlevel 1 (
    echo Not a git clone: copying the whole of GameData\%MOD_NAME%
    xcopy /E /I /Y "GameData\%MOD_NAME%\*" "%STAGE%\" >nul
) else (
    powershell -NoProfile -Command "$p = 'GameData/%MOD_NAME%/'; $files = git -c core.quotepath=off ls-files -- $p; if ($LASTEXITCODE) { exit 1 }; foreach ($f in $files) { $d = Join-Path '%STAGE%' $f.Substring($p.Length); New-Item -ItemType Directory -Force -Path (Split-Path $d) | Out-Null; Copy-Item -LiteralPath $f -Destination $d }"
)
if errorlevel 1 (
    echo ERROR: Failed to copy the mod payload
    exit /b 1
)

REM Shared TMP sprite textures (e.g. refresh_icon), read at runtime from GameData\...\Textures.
echo Copying shared textures (TMP sprites)
if not exist "%STAGE%\Textures" mkdir "%STAGE%\Textures"
xcopy /E /I /Y "KSP-Shared\GameData\Textures\*" "%STAGE%\Textures\" >nul
if errorlevel 1 (
    echo ERROR: Failed to copy the shared textures
    exit /b 1
)

echo Copying Mod dll file
copy /y "Output\bin\%MOD_NAME%.dll" "%STAGE%"
if errorlevel 1 (
    echo ERROR: Failed to copy the Mod DLL
    exit /b 1
)

REM Compile the flat "key = value" sources (mod + shared common keys) into the KSP
REM Localization\<lang>.cfg files, prefixed with #LOC_%MOD_NAME%_. Uses powershell
REM (already required below) because cmd echo mangles < > ( ) present in the values.
echo Generating localization cfg files
powershell -NoProfile -ExecutionPolicy Bypass -File "KSP-Shared\tools\gen-localization.ps1" -ModName "%MOD_NAME%" -SharedDir "KSP-Shared\Localization" -StageDir "%STAGE%\Localization"
if errorlevel 1 (
    echo ERROR: Failed to generate the localization cfg files
    exit /b 1
)

echo Zipping Mod
powershell -NoProfile -Command "Compress-Archive -Path '%STAGE%\*' -DestinationPath 'Release\%MOD_NAME%.zip' -Force"
if errorlevel 1 (
    echo ERROR: Failed to zip the Mod
    exit /b 1
)

REM The stage folder stays next to the zip: the tools that install a build copy it as it is.

echo.
echo Build Complete
echo.
echo Run at: %date% %time%
