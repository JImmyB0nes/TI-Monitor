param(
    # Versionsnummer, z. B. 1.0.0 oder 1.1.0-beta.1. Leer: Version aus TIMonitor.csproj.
    [string]$Version = "",
    # Zusätzlich den Inno-Setup-Installer und checksums.txt erzeugen.
    [switch]$Installer,
    # Tests auslassen (nur fuer Express-Prueflaeufe; Release.ps1 prueft immer mit).
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

Write-Host "=== TI-Monitor Build ===" -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw "dotnet wurde nicht gefunden. Bitte das .NET 10 SDK installieren."
}

# Vor jedem Bau erst die Testsuite. Der Release-Prozess war schon durch, als die Tests
# kaputt gingen – genau das soll dieser Schritt verhindern. Er faehrt vor dem Publish,
# weil er die Applikations-Assembly nur braucht, wie sie auch im Produkt landet.
if (-not $SkipTests) {
    Write-Host "--- Tests ---" -ForegroundColor Cyan
    dotnet test tests\TIMonitor.Tests.csproj -v q --nologo
    if ($LASTEXITCODE -ne 0) { throw "Tests fehlgeschlagen. Bitte zuerst beheben, ehe gebaut wird." }
}

$versionArgs = @()
$numeric = $null
if ($Version) {
    $Version = $Version.TrimStart('v')
    if ($Version -notmatch '^(\d+\.\d+\.\d+)(-[0-9A-Za-z.]+)?$') {
        throw "Version muss dem Format MAJOR.MINOR.PATCH oder MAJOR.MINOR.PATCH-suffix entsprechen."
    }
    $numeric = $Matches[1]
    $versionArgs = @(
        "-p:Version=$Version",
        "-p:FileVersion=$numeric.0",
        "-p:AssemblyVersion=$numeric.0",
        "-p:InformationalVersion=$Version"
    )
}

if (Test-Path .\publish) { Remove-Item .\publish -Recurse -Force }

dotnet publish TIMonitor.csproj -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=false `
    @versionArgs `
    -o .\publish
if ($LASTEXITCODE -ne 0) { throw "Build fehlgeschlagen." }

Write-Host "App: $(Join-Path $PWD 'publish\TIMonitor.exe')" -ForegroundColor Green

# Pruefen, dass im Publish-Ordner nur die App selbst liegt. Testausgaben unter tests\bin und
# tests\obj wurden vom SDK-Standard-Inhaltsschema sonst als Content-Inhalte der App gelesen
# und wanderten so in die Single-File-EXE und in den Installer.
$erwartet = 'TIMonitor.exe', 'TIMonitor.pdb', 'TIMonitor.ico'
$publishRoot = (Resolve-Path .\publish).Path
$zuviel = @(Get-ChildItem .\publish -Recurse | Where-Object { $_.PSIsContainer -or $_.Name -notin $erwartet })
if ($zuviel) {
    $liste = ($zuviel | ForEach-Object { $_.FullName.Substring($publishRoot.Length + 1) }) -join ', '
    throw "Publish-Ordner enthaelt unerwartete Eintraege (erwartet nur: $($erwartet -join ', ')): $liste"
}

if (-not $Installer) { return }

if (-not $Version) {
    $Version = ([xml](Get-Content .\TIMonitor.csproj)).Project.PropertyGroup.Version | Select-Object -First 1
    $numeric = ($Version -split '-')[0]
}

$iscc = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    throw "Inno Setup 6 wurde nicht gefunden (winget install JRSoftware.InnoSetup)."
}

if (Test-Path .\installer-out) { Remove-Item .\installer-out -Recurse -Force }
& $iscc "/DMyAppVersion=$Version" "/DMyAppNumericVersion=$numeric" installer\TIMonitor.iss
if ($LASTEXITCODE -ne 0) { throw "Installer konnte nicht erstellt werden." }

$setup = Join-Path $PWD "installer-out\TIMonitor-$Version-Setup.exe"

# Optional signieren: Zertifikat (.pfx) und Passwort über Umgebungsvariablen.
if ($env:TIMONITOR_SIGN_PFX -and (Test-Path $env:TIMONITOR_SIGN_PFX)) {
    $signTool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\signtool.exe" -ErrorAction SilentlyContinue |
        Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
    if (-not $signTool) { throw "signtool.exe wurde nicht gefunden." }
    & $signTool sign /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 /f $env:TIMONITOR_SIGN_PFX /p $env:TIMONITOR_SIGN_PASSWORD $setup
    if ($LASTEXITCODE -ne 0) { throw "Signieren fehlgeschlagen." }
}

$hash = (Get-FileHash $setup -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  $(Split-Path $setup -Leaf)" | Set-Content -Encoding ascii .\installer-out\checksums.txt

Write-Host "Installer: $setup" -ForegroundColor Green
Write-Host "Prüfsumme: $(Join-Path $PWD 'installer-out\checksums.txt')" -ForegroundColor Green
