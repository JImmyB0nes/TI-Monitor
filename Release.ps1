#Requires -Version 7
param(
    # Version ohne oder mit "v", z. B. 1.0.0 oder v1.1.0-beta.1
    [Parameter(Mandatory = $true)]
    [string]$Version,
    # Kurzer Text für die Release-Seite (optional).
    [string]$Notes = ""
)

# Baut TI-Monitor, erstellt den Installer und veröffentlicht beides als Release auf Forgejo.
# Die App sucht Updates genau dort (git.jimmybones.de/jimmybones/TI-Monitor, "latest").
#
# Voraussetzung: Umgebungsvariable FORGEJO_TOKEN mit einem Zugriffstoken (Bereich
# "write:repository"), angelegt unter Forgejo → Einstellungen → Anwendungen.

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$server = "https://git.jimmybones.de"
$repo = "jimmybones/TI-Monitor"

if (-not $env:FORGEJO_TOKEN) {
    throw "FORGEJO_TOKEN ist nicht gesetzt."
}

$Version = $Version.TrimStart('v')
$tag = "v$Version"
$prerelease = $Version.Contains('-')

if (git status --porcelain) {
    throw "Es gibt nicht eingecheckte Änderungen. Bitte zuerst committen."
}

& "$PSScriptRoot\Build.ps1" -Version $Version -Installer

$headers = @{ Authorization = "token $env:FORGEJO_TOKEN" }
$api = "$server/api/v1/repos/$repo"

git tag -a $tag -m "TI-Monitor $tag"
git push origin $tag
if ($LASTEXITCODE -ne 0) { throw "Tag konnte nicht gepusht werden." }

$body = @"
## TI-Monitor $tag

**Download:** ``TIMonitor-$Version-Setup.exe`` – Windows-Installer (Windows 10/11, x64).
``checksums.txt`` enthält die SHA-256-Prüfsumme; die App prüft sie beim Update automatisch.

$Notes

Kein offizielles gematik-Produkt.
"@

$release = Invoke-RestMethod -Method Post -Uri "$api/releases" -Headers $headers -ContentType 'application/json; charset=utf-8' -Body (
    @{
        tag_name   = $tag
        name       = "TI-Monitor $tag"
        body       = $body
        draft      = $false
        prerelease = $prerelease
    } | ConvertTo-Json)

foreach ($file in @("installer-out\TIMonitor-$Version-Setup.exe", "installer-out\checksums.txt")) {
    $name = Split-Path $file -Leaf
    Write-Host "Lade $name hoch …"
    $form = @{ attachment = Get-Item $file }
    Invoke-RestMethod -Method Post -Uri "$api/releases/$($release.id)/assets?name=$([uri]::EscapeDataString($name))" `
        -Headers $headers -Form $form | Out-Null
}

Write-Host "Fertig: $server/$repo/releases/tag/$tag" -ForegroundColor Green
