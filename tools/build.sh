#!/usr/bin/env bash
#
# Generic mod build (bash). Produces Release/$MOD_NAME/, the folder to copy into GameData, and
# Release/$MOD_NAME.zip, the same folder zipped, the asset of a GitHub release.
#
# Invoked from a mod root by the mod's thin build.sh wrapper, which exports:
#   MOD_CSPROJ  the project to build (e.g. VesselBookmarkMod.csproj). The mod name
#               (DLL / folder / zip base name) is derived from its <AssemblyName>,
#               so the mod name has a single source of truth: the csproj.
#
# Convention: the packaged payload is the files under GameData/$MOD_NAME/ that git tracks,
# plus the shared TMP sprite textures and the built DLL. PluginData/ ships settings.cfg,
# the settings the player edits by hand and the mod never writes; what the mod writes in
# game (state.cfg, the windows' positions) is never tracked, so never shipped.
set -euo pipefail

die() {
    echo "ERROR: $*" >&2
    exit 1
}

require_command() {
    command -v "$1" >/dev/null 2>&1 || die "command not found: $1"
}

detect_ksp_data_dir() {
    if [[ -z "${KSPDIR:-}" ]]; then
        die "the KSPDIR environment variable is not defined (KSP installation directory)"
    fi
    if [[ -f "$KSPDIR/KSP_x64_Data/Managed/Assembly-CSharp.dll" ]]; then
        echo "Windows layout detected (KSP_x64_Data)"
        KSP_DATA_DIR="$KSPDIR/KSP_x64_Data"
    elif [[ -f "$KSPDIR/KSP_Data/Managed/Assembly-CSharp.dll" ]]; then
        echo "Linux layout detected (KSP_Data)"
        KSP_DATA_DIR="$KSPDIR/KSP_Data"
    else
        die "Assembly-CSharp.dll not found in $KSPDIR/KSP_x64_Data/Managed/ or $KSPDIR/KSP_Data/Managed/"
    fi
    echo "Using KSPDIR: $KSPDIR"
    echo "Using KSP_DATA_DIR: $KSP_DATA_DIR"
}

[[ -n "${MOD_CSPROJ:-}" ]] || die "MOD_CSPROJ is not set (the wrapper must export it)"
[[ -f "$MOD_CSPROJ" ]] || die "MOD_CSPROJ not found: $MOD_CSPROJ"

require_command dotnet
require_command zip
detect_ksp_data_dir

# Derive the mod name from the project's <AssemblyName> (single source of truth):
# -getProperty evaluates the property without compiling, so it is available up front
# to name the stage folder, the DLL, the zip and the localization prefix below.
MOD_NAME="$(dotnet msbuild "$MOD_CSPROJ" -getProperty:AssemblyName -nologo | tr -d '\r')"
[[ -n "$MOD_NAME" ]] || die "Failed to read AssemblyName from $MOD_CSPROJ"

echo "========="
echo "Building $MOD_NAME"
echo "========="

MSBUILD_PROPS=(-p:KSPDIR="$KSPDIR" -p:KSP_DATA_DIR="$KSP_DATA_DIR")
STAGE="Release/$MOD_NAME"

echo "Removing Release folder"
rm -rf Release

echo "Creating stage folder"
mkdir -p "$STAGE"

echo "Restoring NuGet packages"
dotnet restore "$MOD_CSPROJ" "${MSBUILD_PROPS[@]}"

echo "Building the mod DLL (.NET Framework 4.7.2)"
dotnet build "$MOD_CSPROJ" "${MSBUILD_PROPS[@]}" --no-restore

# Payload = the files of GameData/$MOD_NAME git tracks (a new file ships once added,
# before its commit): PluginData/ ships settings.cfg, never what the mod writes in game.
# Outside a git clone (sources from an archive), the whole tree.
echo "Copying mod payload from GameData/$MOD_NAME"
if git rev-parse --is-inside-work-tree >/dev/null 2>&1; then
    git -c core.quotepath=off ls-files -z -- "GameData/$MOD_NAME/" | while IFS= read -r -d '' f; do
        rel="${f#GameData/$MOD_NAME/}"
        mkdir -p "$STAGE/$(dirname "$rel")"
        cp -a "$f" "$STAGE/$rel"
    done
else
    echo "Not a git clone: copying the whole of GameData/$MOD_NAME"
    cp -a "GameData/$MOD_NAME/." "$STAGE/"
fi

# Shared TMP sprite textures (e.g. refresh_icon), rendered inline via <sprite> in
# labels and read at runtime from GameData/.../Textures.
echo "Copying shared textures (TMP sprites)"
mkdir -p "$STAGE/Textures"
cp -a KSP-Shared/GameData/Textures/. "$STAGE/Textures/"

echo "Copying the mod DLL"
cp -v "Output/bin/$MOD_NAME.dll" "$STAGE/"

# Compile the flat "key = value" sources (mod + shared common keys) into the KSP
# Localization/<lang>.cfg files, prefixed with #LOC_<MOD_NAME>_.
echo "Generating localization cfg files"
bash KSP-Shared/tools/gen-localization.sh "$MOD_NAME" "KSP-Shared/Localization" "$STAGE/Localization"

echo "Creating the archive"
(
    cd "$STAGE"
    zip -qr "../$MOD_NAME.zip" .
)

# The stage folder stays next to the zip: the tools that install a build copy it as it is.

echo
echo "Build complete: Release/$MOD_NAME.zip"
echo "Run at: $(date)"
