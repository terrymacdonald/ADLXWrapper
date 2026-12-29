# Enhanced ADLX Preparation Script
# Downloads the AMD ADLX SDK for the ClangSharp-based wrapper
# Copyright (c) 2021 - 2025 Advanced Micro Devices, Inc. All rights reserved.

# Get the directory where this script is located (works from any location)
$scriptRoot = $PSScriptRoot
if (-not $scriptRoot) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

# Change to script directory to ensure relative paths work correctly
Set-Location $scriptRoot
Write-Host "Working directory: $scriptRoot" -ForegroundColor Cyan
Write-Host ""

# Define ADLX-related variables (all relative to script location)
$releaseApiUrl = "https://api.github.com/repos/GPUOpen-LibrariesAndSDKs/ADLX/releases/latest"
$destinationFolder = Join-Path $scriptRoot "ADLX"

# Function to validate ADLX SDK completeness
function Test-ADLXSDKCompleteness {
    param([string]$adlxPath)
    
    $requiredPaths = @(
        "$adlxPath\SDK\Include\ADLX.h",
        "$adlxPath\SDK\Include\ADLXVersion.h",
        "$adlxPath\SDK\Include\ISystem.h",
        "$adlxPath\SDK\Include\ISystem1.h",
        "$adlxPath\SDK\Include\ISystem2.h",
        "$adlxPath\SDK\ADLXHelper\Windows\Cpp\ADLXHelper.h",
        "$adlxPath\SDK\ADLXHelper\Windows\Cpp\ADLXHelper.cpp",
        "$adlxPath\SDK\Platform\Windows\WinAPIs.cpp"
    )
    
    $missingFiles = @()
    foreach ($path in $requiredPaths) {
        if (-not (Test-Path -Path $path)) {
            $missingFiles += $path
        }
    }
    
    if ($missingFiles.Count -gt 0) {
        Write-Host "ERROR: ADLX SDK is incomplete. Missing files:" -ForegroundColor Red
        foreach ($file in $missingFiles) {
            Write-Host "  - $file" -ForegroundColor Red
        }
        return $false
    }
    
    Write-Host "ADLX SDK validation passed - all required files present." -ForegroundColor Green
    return $true
}

function ConvertFrom-ADLXVersionHeader {
    param(
        [string]$HeaderContent,
        [string]$Source
    )

    $versionParts = @()
    foreach ($name in @("ADLX_VER_MAJOR", "ADLX_VER_MINOR", "ADLX_VER_RELEASE", "ADLX_VER_BUILD_NUM")) {
        $match = [regex]::Match($HeaderContent, "(?m)^\s*#define\s+$name\s+(\d+)\b")
        if (-not $match.Success) {
            throw "Could not read $name from ADLX version header: $Source"
        }
        $versionParts += [int]$match.Groups[1].Value
    }

    return [Version]::new($versionParts[0], $versionParts[1], $versionParts[2], $versionParts[3])
}

function Get-ADLXSDKVersion {
    param([string]$adlxPath)

    $versionHeaderPath = Join-Path $adlxPath "SDK\Include\ADLXVersion.h"
    if (-not (Test-Path -LiteralPath $versionHeaderPath)) {
        return $null
    }

    $headerContent = Get-Content -LiteralPath $versionHeaderPath -Raw
    return ConvertFrom-ADLXVersionHeader -HeaderContent $headerContent -Source $versionHeaderPath
}

# ============================================================================
# Main Script Execution
# ============================================================================

Write-Host "=== ADLXWrapper Preparation Script ===" -ForegroundColor Cyan
Write-Host "This script will download the AMD ADLX SDK" -ForegroundColor Cyan
Write-Host ""

# ============================================================================
# Check .NET 10.0 SDK (informational only)
# ============================================================================
Write-Host "Checking for .NET 10.0 SDK..." -ForegroundColor Yellow

$dotnetInstalled = $false
$net10Installed = $false

try {
    $dotnetPath = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($dotnetPath) {
        $dotnetInstalled = $true
        $sdks = & dotnet --list-sdks 2>&1
        $net10Sdk = $sdks | Where-Object { $_ -match "10\.0\." }
        
        if ($net10Sdk) {
            $net10Installed = $true
            Write-Host ".NET 10.0 SDK found:" -ForegroundColor Green
            $net10Sdk | ForEach-Object { Write-Host "  $_" -ForegroundColor Green }
        } else {
            Write-Host ".NET CLI found, but .NET 10.0 SDK not installed" -ForegroundColor Yellow
            Write-Host "Available SDKs:" -ForegroundColor Gray
            $sdks | ForEach-Object { Write-Host "  $_" -ForegroundColor Gray }
        }
    } else {
        Write-Host ".NET CLI not found in PATH" -ForegroundColor Yellow
    }
} catch {
    Write-Host "Could not check .NET installation: $_" -ForegroundColor Yellow
}

if (-not $net10Installed) {
    Write-Host ""
    Write-Host "??  WARNING: .NET 10.0 SDK not detected" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "To build this project, you need:" -ForegroundColor Yellow
    Write-Host "  - .NET 10.0 SDK" -ForegroundColor Cyan
    Write-Host "  - Download from: https://dotnet.microsoft.com/download/dotnet/10.0" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Or install via Visual Studio:" -ForegroundColor Yellow
    Write-Host "  - Open Visual Studio Installer" -ForegroundColor Cyan
    Write-Host "  - Modify your installation" -ForegroundColor Cyan
    Write-Host "  - Under 'Individual components', select '.NET 10.0 Runtime'" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Continuing with ADLX SDK download..." -ForegroundColor Gray
    Write-Host ""
}

Write-Host ""

# Query the latest published release and its version header.
Write-Host "Checking the latest published ADLX SDK release..." -ForegroundColor Yellow
try {
    $latestRelease = Invoke-RestMethod -Uri $releaseApiUrl -Headers @{
        Accept = "application/vnd.github+json"
        "User-Agent" = "ADLXWrapper-prepare-script"
    } -TimeoutSec 30 -ErrorAction Stop

    if ([string]::IsNullOrWhiteSpace($latestRelease.tag_name) -or
        [string]::IsNullOrWhiteSpace($latestRelease.zipball_url)) {
        throw "GitHub did not return a release tag and source archive URL."
    }

    $versionHeaderUrl = "https://raw.githubusercontent.com/GPUOpen-LibrariesAndSDKs/ADLX/$($latestRelease.tag_name)/SDK/Include/ADLXVersion.h"
    $latestVersionHeader = Invoke-RestMethod -Uri $versionHeaderUrl -Headers @{
        "User-Agent" = "ADLXWrapper-prepare-script"
    } -TimeoutSec 30 -ErrorAction Stop
    $latestSdkVersion = ConvertFrom-ADLXVersionHeader -HeaderContent $latestVersionHeader -Source $versionHeaderUrl
    Write-Host "Latest published ADLX SDK: $($latestRelease.tag_name) (header version $latestSdkVersion)" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Failed to determine the latest ADLX SDK release: $_" -ForegroundColor Red
    exit 1
}
Write-Host ""

# ============================================================================
# ClangSharpPInvokeGenerator Nuget Install
# ============================================================================
Write-Host "=== Installing ClangSharpPInvokeGenerator Nuget Package ===" -ForegroundColor Cyan

if ($net10Installed) {
    Write-Host "Running dotnet tool installer" -ForegroundColor Green
    dotnet tool update --global ClangSharpPInvokeGenerator --version 23.1.5
} else {
    Write-Host "Skipping ClangSharpPInvokeGenerator installation (requires .NET 10.0 SDK)" -ForegroundColor Yellow
}
Write-Host ""

# ============================================================================
# Docfx Nuget Install
# ============================================================================
Write-Host "=== Installing Docfx Nuget Package ===" -ForegroundColor Cyan

if ($net10Installed) {
    Write-Host "Running dotnet tool installer" -ForegroundColor Green
    dotnet tool install -g docfx
} else {
    Write-Host "Skipping Docfx installation (requires .NET 10.0 SDK)" -ForegroundColor Yellow
}
Write-Host ""


# ============================================================================
# ADLX SDK Download
# ============================================================================
Write-Host "=== Checking ADLX SDK ===" -ForegroundColor Cyan

$installedVersion = $null
$existingSdkIsComplete = $false
if (Test-Path -LiteralPath $destinationFolder) {
    Write-Host "Existing ADLX SDK found at: $destinationFolder" -ForegroundColor Cyan
    $existingSdkIsComplete = Test-ADLXSDKCompleteness -adlxPath $destinationFolder
    if ($existingSdkIsComplete) {
        $installedVersion = Get-ADLXSDKVersion -adlxPath $destinationFolder
        if ($installedVersion -eq $latestSdkVersion) {
            Write-Host "ADLX SDK is already current (version $installedVersion)." -ForegroundColor Green
        } elseif ($null -ne $installedVersion -and $installedVersion -gt $latestSdkVersion) {
            Write-Host "Existing ADLX SDK version $installedVersion is newer than the latest published release $latestSdkVersion; leaving it unchanged." -ForegroundColor Yellow
        } else {
            Write-Host "Existing ADLX SDK version $installedVersion; updating to $latestSdkVersion." -ForegroundColor Yellow
        }
    } else {
        Write-Host "Existing ADLX SDK is incomplete; it will be replaced after the downloaded SDK is validated." -ForegroundColor Yellow
    }
}

$needsDownload = -not $existingSdkIsComplete -or
    $null -eq $installedVersion -or
    $installedVersion -lt $latestSdkVersion

if ($needsDownload) {
    $temporaryRoot = Join-Path $scriptRoot (".ADLX-update-" + [Guid]::NewGuid().ToString("N"))
    $extractFolder = Join-Path $temporaryRoot "extract"
    $zipFilePath = Join-Path $temporaryRoot "sdk.zip"
    $backupFolder = Join-Path $scriptRoot (".ADLX-backup-" + [Guid]::NewGuid().ToString("N"))
    $backupCreated = $false

    try {
        New-Item -ItemType Directory -Path $extractFolder -Force -ErrorAction Stop | Out-Null
        Write-Host "Downloading ADLX SDK release $($latestRelease.tag_name)..." -ForegroundColor Yellow
        Invoke-WebRequest -Uri $latestRelease.zipball_url -Headers @{
            Accept = "application/vnd.github+json"
            "User-Agent" = "ADLXWrapper-prepare-script"
        } -OutFile $zipFilePath -TimeoutSec 120 -ErrorAction Stop

        if (-not (Test-Path -LiteralPath $zipFilePath) -or (Get-Item -LiteralPath $zipFilePath).Length -lt 1MB) {
            throw "Downloaded ADLX release archive is missing or unexpectedly small."
        }

        Write-Host "Extracting and validating the downloaded SDK..." -ForegroundColor Yellow
        Expand-Archive -LiteralPath $zipFilePath -DestinationPath $extractFolder -Force -ErrorAction Stop
        $candidateSdk = Get-ChildItem -LiteralPath $extractFolder -Directory |
            Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName "SDK\Include\ADLXVersion.h") } |
            Select-Object -First 1
        if ($null -eq $candidateSdk) {
            throw "The downloaded archive does not contain an ADLX SDK root folder."
        }

        if (-not (Test-ADLXSDKCompleteness -adlxPath $candidateSdk.FullName)) {
            throw "The downloaded ADLX SDK is incomplete; the current SDK was not changed."
        }

        $downloadedVersion = Get-ADLXSDKVersion -adlxPath $candidateSdk.FullName
        if ($downloadedVersion -ne $latestSdkVersion) {
            throw "Downloaded SDK version $downloadedVersion does not match the latest release header version $latestSdkVersion."
        }

        if ($existingSdkIsComplete -and $null -ne $installedVersion -and $installedVersion -ge $downloadedVersion) {
            Write-Host "Existing ADLX SDK version $installedVersion is already current or newer; leaving it unchanged." -ForegroundColor Green
        } else {
            if (Test-Path -LiteralPath $destinationFolder) {
                Move-Item -LiteralPath $destinationFolder -Destination $backupFolder -ErrorAction Stop
                $backupCreated = $true
            }

            try {
                Move-Item -LiteralPath $candidateSdk.FullName -Destination $destinationFolder -ErrorAction Stop
                if (-not (Test-ADLXSDKCompleteness -adlxPath $destinationFolder)) {
                    throw "The installed ADLX SDK failed validation after replacement."
                }
                $installedVersion = Get-ADLXSDKVersion -adlxPath $destinationFolder
                if ($installedVersion -ne $downloadedVersion) {
                    throw "The installed ADLX SDK version does not match the validated download."
                }
                $bindingStamp = Join-Path $scriptRoot "ADLXWrapper\obj\ClangSharp.stamp"
                if (Test-Path -LiteralPath $bindingStamp) {
                    Remove-Item -LiteralPath $bindingStamp -Force -ErrorAction Stop
                }
            } catch {
                $promotionError = $_
                try {
                    if (Test-Path -LiteralPath $destinationFolder) {
                        Move-Item -LiteralPath $destinationFolder -Destination (Join-Path $temporaryRoot "failed-install") -ErrorAction Stop
                    }
                    if ($backupCreated) {
                        Move-Item -LiteralPath $backupFolder -Destination $destinationFolder -ErrorAction Stop
                        $backupCreated = $false
                        throw "Failed to install ADLX SDK $downloadedVersion. The previous SDK was restored. $promotionError"
                    }
                } catch {
                    if ($backupCreated) {
                        throw "Failed to install ADLX SDK $downloadedVersion and restore the previous SDK. Backup retained at ${backupFolder}. Installation error: $promotionError. Restore error: $_"
                    }
                    throw
                }
                throw "Failed to install ADLX SDK $downloadedVersion. $promotionError"
            }

            if ($backupCreated) {
                Write-Host "Previous SDK retained at: $backupFolder" -ForegroundColor Yellow
            }
            Write-Host "ADLX SDK $installedVersion installed at $destinationFolder." -ForegroundColor Green
        }
    } catch {
        Write-Host "ERROR: Failed to update the ADLX SDK: $_" -ForegroundColor Red
        exit 1
    } finally {
        if (Test-Path -LiteralPath $temporaryRoot) {
            try {
                Remove-Item -LiteralPath $temporaryRoot -Recurse -Force -ErrorAction Stop
            } catch {
                Write-Host "WARNING: Could not remove temporary SDK download folder: $temporaryRoot ($_) " -ForegroundColor Yellow
            }
        }
    }
}

Write-Host ""
Write-Host "=== ADLX SDK Setup Complete ===" -ForegroundColor Green
Write-Host ""
Write-Host "Summary:" -ForegroundColor Cyan
Write-Host "  - ADLX SDK location: $destinationFolder" -ForegroundColor Cyan
Write-Host "  - ADLX SDK version: $installedVersion" -ForegroundColor Cyan
Write-Host ""


if ($net10Installed) {
    Write-Host "Next steps:" -ForegroundColor Green
    Write-Host "  - Build the wrapper: .\build_adlx.ps1" -ForegroundColor Gray
    Write-Host "  - Or open ADLXWrapper.sln in Visual Studio" -ForegroundColor Gray
    Write-Host "  - Or use: dotnet build" -ForegroundColor Gray
} else {
    Write-Host "Before building:" -ForegroundColor Yellow
    Write-Host "  1. Install .NET 10.0 SDK from: https://dotnet.microsoft.com/download/dotnet/10.0" -ForegroundColor Cyan
    Write-Host "     Or via Visual Studio Installer (see warning above)" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Then build:" -ForegroundColor Green
    Write-Host "  - .\build_adlx.ps1" -ForegroundColor Gray
    Write-Host "  - Or open ADLXWrapper.sln in Visual Studio" -ForegroundColor Gray
}
Write-Host ""
