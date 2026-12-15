<#
.SYNOPSIS
    Copy the files of a folder that git tracks into a stage folder (Windows path).

.DESCRIPTION
    The payload of a mod is the files of GameData\<mod> that git tracks: a file a test or a game left there (the
    state.cfg a mod writes in PluginData, a log) is never tracked, so never shipped. A file added to git ships before
    its commit. Folders are created as needed; paths keep their case and their non-ASCII characters.

    build.bat calls it from the root of the mod's clone; outside a git clone it copies the whole folder instead.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$SourceDir,
    [Parameter(Mandatory = $true)][string]$StageDir
)
$ErrorActionPreference = 'Stop'

# git lists paths with forward slashes, relative to the root of the clone, with a trailing slash on the folder.
$prefix = ($SourceDir -replace '\\', '/').TrimEnd('/') + '/'
$files = git -c core.quotepath=off ls-files -- $prefix
if ($LASTEXITCODE -ne 0) {
    throw "git ls-files failed for $SourceDir"
}

foreach ($file in $files) {
    $target = Join-Path $StageDir $file.Substring($prefix.Length)
    New-Item -ItemType Directory -Force -Path (Split-Path $target) | Out-Null
    Copy-Item -LiteralPath $file -Destination $target
}
Write-Host "copy-tracked: $($files.Count) file(s) of $SourceDir copied"
