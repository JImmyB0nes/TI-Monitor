using System.IO;

namespace TIMonitor;

public static class UpdateInstallerLauncher
{
    public static string BuildScript(
        int processId,
        string installerPath,
        string applicationPath,
        string logPath,
        string? backupDirectory = null,
        string? failedUpdateVersion = null)
    {
        if (processId <= 0)
            throw new ArgumentOutOfRangeException(nameof(processId));

        var installer = RequireSafePath(installerPath, nameof(installerPath));
        var application = RequireSafePath(applicationPath, nameof(applicationPath));
        var log = RequireSafePath(logPath, nameof(logPath));
        var appDir = RequireSafePath(
            Path.GetDirectoryName(applicationPath) ?? throw new ArgumentException("Ungültiger Anwendungspfad.", nameof(applicationPath)),
            nameof(applicationPath));
        var backup = string.IsNullOrWhiteSpace(backupDirectory) ? null : RequireSafePath(backupDirectory, nameof(backupDirectory));
        var failureArguments = BuildFailureArguments(failedUpdateVersion);

        var backupBlock = backup is null ? "" : $@"if not exist ""{backup}"" mkdir ""{backup}""
robocopy ""{appDir}"" ""{backup}"" /MIR /NFL /NDL /NJH /NJS /NP >nul
set ""backupExitCode=%ERRORLEVEL%""
if %backupExitCode% GEQ 8 (
  start """" ""{application}"" {failureArguments}
  del ""%~f0""
  exit /b 1
)
";
        var rollbackBlock = backup is null ? "" : $@"robocopy ""{backup}"" ""{appDir}"" /MIR /NFL /NDL /NJH /NJS /NP >nul
rmdir /s /q ""{backup}"" 2>nul
";
        var cleanupBlock = backup is null ? "" : $@"rmdir /s /q ""{backup}"" 2>nul
";

        var script = $@"@echo off
chcp 65001 >nul
:waitforapp
tasklist /FI ""PID eq {processId}"" /NH | findstr /C:"" {processId} "" >nul
if not errorlevel 1 (
  timeout /t 1 /nobreak >nul
  goto waitforapp
)
{backupBlock}start """" /wait ""{installer}"" /SP- /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /LOG=""{log}""
set ""updateExitCode=%ERRORLEVEL%""
if not ""%updateExitCode%""==""0"" (
  {rollbackBlock}start """" ""{application}"" {failureArguments}
) else (
  {cleanupBlock}
)
del ""%~f0""
exit /b %updateExitCode%
";
        // cmd liest .cmd-Dateien in der OEM-Codepage: chcp 65001 oben schaltet auf UTF-8, damit
        // Umlaute im Profilpfad ("Jürgen") ankommen. CRLF, weil goto/Sprungmarken mit reinem LF
        // an Puffergrenzen danebengreifen koennen.
        return script.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", "\r\n", StringComparison.Ordinal);
    }

    private static string BuildFailureArguments(string? failedUpdateVersion)
    {
        if (string.IsNullOrWhiteSpace(failedUpdateVersion))
            return "--update-failed";

        if (!Version.TryParse(failedUpdateVersion, out _))
            throw new ArgumentException("Die fehlgeschlagene Update-Version ist ungültig.", nameof(failedUpdateVersion));

        return $"--update-failed --failed-update-version \"{failedUpdateVersion.Trim()}\"";
    }

    private static string RequireSafePath(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            value.IndexOfAny(new[] { '"', '\r', '\n' }) >= 0)
            throw new ArgumentException("Der Pfad enthält ungültige Zeichen.", parameterName);
        // In einer .cmd-Datei erweitert cmd %…% auch innerhalb von Anfuehrungszeichen. Ein
        // Profilname wie "50%Rabatt" zerschoesse sonst Sicherung und Installerpfad – %% ist
        // im Skript ein woertliches Prozentzeichen.
        return value.Replace("%", "%%", StringComparison.Ordinal);
    }
}
