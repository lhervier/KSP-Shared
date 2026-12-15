<#
.SYNOPSIS
    Zip the content of a folder (no root folder in the archive), with the entry paths the zip format requires.

.DESCRIPTION
    The zip format separates the folders of an entry path with '/'. Compress-Archive of Windows PowerShell 5.1 writes
    '\' instead: Windows unpacks it, but unzip on Linux or macOS (CKAN included) makes file names holding a backslash
    out of it. This writes every entry itself, with '/'. Folders get no entry of their own (an empty folder is not
    zipped), as with Compress-Archive. An existing archive is replaced.

    build.bat calls it to make Release\<mod>.zip, the asset of a GitHub release, from the stage folder.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$SourceDir,
    [Parameter(Mandatory = $true)][string]$ZipPath
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$source = (Resolve-Path -LiteralPath $SourceDir).Path.TrimEnd('\') + '\'
$zip = [System.IO.Path]::GetFullPath((Join-Path (Get-Location) $ZipPath))
if (Test-Path -LiteralPath $zip) {
    Remove-Item -LiteralPath $zip
}

$files = @(Get-ChildItem -LiteralPath $source -Recurse -File | Sort-Object FullName)
$archive = [System.IO.Compression.ZipFile]::Open($zip, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in $files) {
        $entry = $file.FullName.Substring($source.Length) -replace '\\', '/'
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
            $archive, $file.FullName, $entry, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
    }
}
finally {
    $archive.Dispose()
}
Write-Host "zip-folder: $($files.Count) file(s) of $SourceDir zipped"
