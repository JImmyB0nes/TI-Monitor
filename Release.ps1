#Requires -Version 7
param(
    # Version ohne oder mit "v", z. B. 1.0.0 oder v1.1.0-beta.1
    [Parameter(Mandatory = $true)]
    [string]$Version,
    # Kurzer Text für die Release-Seite (optional).
    [string]$Notes = ""
)

# Baut TI-Monitor, erstellt den Installer und veröffentlicht beides als Release auf GitHub.
# Die App sucht Updates genau dort (api.github.com/repos/JImmyB0nes/TI-Monitor, "latest").
# Forgejo ist nur noch Pull-Mirror und spiegelt keine Releases.
#
# Voraussetzung: Umgebungsvariable GITHUB_TOKEN mit einem Zugriffstoken (Bereich
# "repo"), angelegt unter GitHub → Einstellungen → Entwickler → Tokens.

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$api = "https://api.github.com/repos/JImmyB0nes/TI-Monitor"

if (-not $env:GITHUB_TOKEN) {
    throw "GITHUB_TOKEN ist nicht gesetzt."
}

$Version = $Version.TrimStart('v')
$tag = "v$Version"
$prerelease = $Version.Contains('-')

if (git status --porcelain) {
    throw "Es gibt nicht eingecheckte Änderungen. Bitte zuerst committen."
}

& "$PSScriptRoot\Build.ps1" -Version $Version -Installer

git tag -a $tag -m "TI-Monitor $tag"
git push github $tag
if ($LASTEXITCODE -ne 0) { throw "Tag konnte nicht gepusht werden." }

$body = @"
## TI-Monitor $tag

**Download:** ``TIMonitor-$Version-Setup.exe`` – Windows-Installer (Windows 10/11, x64).
``checksums.txt`` enthält die SHA-256-Prüfsumme; die App prüft sie beim Update automatisch.

$Notes
"@

$headers = @{ Authorization = "token $env:GITHUB_TOKEN"; Accept = 'application/vnd.github+json' }
$release = Invoke-RestMethod -Method Post -Uri "$api/releases" -Headers $headers -ContentType 'application/json; charset=utf-8' -Body (
    @{
        tag_name         = $tag
        name             = "TI-Monitor $tag"
        body             = $body
        draft            = $false
        prerelease       = $prerelease
        target_commitish = "main"
    } | ConvertTo-Json)

# GitHub erwartet den Asset-Upload gegen die upload_url der Release-Antwort.
$uploadBase = $release.upload_url -replace '\{.*$', ''
foreach ($file in @("installer-out\TIMonitor-$Version-Setup.exe", "installer-out\checksums.txt")) {
    $name = Split-Path $file -Leaf
    Write-Host "Lade $name hoch …"
    $bytes = [System.IO.File]::ReadAllBytes((Resolve-Path $file))
    $uploadHeaders = @{ Authorization = "token $env:GITHUB_TOKEN"; Accept = 'application/vnd.github+json' }
    Invoke-RestMethod -Method Post -Uri "$uploadBase$name" -Headers $uploadHeaders `
        -ContentType 'application/octet-stream' -Body $bytes | Out-Null
}

Write-Host "Fertig: https://github.com/JImmyB0nes/TI-Monitor/releases/tag/$tag" -ForegroundColor Green
