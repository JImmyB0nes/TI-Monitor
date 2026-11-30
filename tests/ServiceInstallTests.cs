using Xunit;

namespace TIMonitor.Tests;

/// <summary>
/// Der Auftrag beim Rechnerstart – alles, was sich ohne TaskScheduler-Zugriff belegen laesst.
/// </summary>
public sealed class ServiceInstallTests
{
    [Fact]
    public void Create_command_starts_the_app_in_service_mode_on_boot()
    {
        var exePath = @"C:\Program Files\TIMonitor\TIMonitor.exe";
        var command = ServiceInstallService.BuildCreateCommand(exePath, @"WIN-PRAXIS\praxis", "kennwort");

        Assert.Contains("/SC ONSTART", command);
        // Der Taskplaner nimmt ein Befehlsstapel, in dem der Anwedungspfad selbst
        // gequotet ist – deshalb steht dort ein " vor und nach dem Pfad.
        Assert.Contains(exePath, command);
        Assert.Contains(" --service", command);
        Assert.Contains("/RU WIN-PRAXIS\\praxis", command);
        Assert.Contains("/RP kennwort", command);
        Assert.Contains("TI-Monitor", command);
    }

    [Fact]
    public void Create_command_names_the_create_verb_once()
    {
        // "schtasks" weist einen doppelten /Create als ungueltige Syntax zurueck. Der
        // Befehlsteil gehoert zum Befehl, nicht zum Aufruf – faellt sonst erst im Dialog auf.
        var command = ServiceInstallService.BuildCreateCommand(@"C:\app.exe", @"DOMAIN\user", "pw");
        Assert.Equal(1, CountOccurrences(command, "/Create"));
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        for (var at = haystack.IndexOf(needle, StringComparison.Ordinal); at >= 0;
                 at = haystack.IndexOf(needle, at + needle.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    [Fact]
    public void Create_command_quotes_users_with_spaces()
    {
        var command = ServiceInstallService.BuildCreateCommand(@"C:\app.exe", @"DOMAIN\Ein Benutzer", "pw");
        Assert.Contains("/RU \"DOMAIN\\Ein Benutzer\"", command);
    }

    [Fact]
    public void Service_argument_is_the_flag_the_app_understands()
    {
        // App.OnStartup entscheidet ueber exakt dieses Argument. Ein Vertippen faellt erst
        // beim naechsten Rechnerstart auf – also hier festgenagelt.
        Assert.Equal("--service", ServiceInstallService.ServiceArgument);
    }

    [Fact]
    public void CurrentUser_carries_the_domain()
    {
        // Ohne Domainteil waehlt Windows unter Umstaenden das falsche Konto.
        Assert.Contains("\\", ServiceInstallService.CurrentUser);
        Assert.DoesNotContain("\\\\", ServiceInstallService.CurrentUser);
    }
}

/// <summary>Die Schwelle, ab der der Dienst seine Ueberwachung abgibt.</summary>
public sealed class ServiceHostTests
{
    [Fact]
    public void Nobody_at_the_console_means_keep_monitoring()
    {
        // Rechnerstart, niemand angemeldet: Windows meldet "keine Konsole".
        Assert.False(LogonWatch.Decide(LogonWatch.NoConsoleSession, ownSessionId: 0));
    }

    [Fact]
    public void Someone_at_another_console_means_step_down()
    {
        // Dienst in Sitzung 0, Anmeldung in Sitzung 1 – die Ueberwachung gehoert jetzt dorthin.
        Assert.True(LogonWatch.Decide(consoleSessionId: 1, ownSessionId: 0));
    }

    [Fact]
    public void Own_console_is_not_a_handover()
    {
        // Der Dienst selbst, falls Windows ihm je eine Konsole zuhaelt, darf nicht abbrechen.
        Assert.False(LogonWatch.Decide(consoleSessionId: 0, ownSessionId: 0));
    }
}

/// <summary>Die Absprache, damit Dienst und Anzeige dieselbe Ueberwachung nicht zweimal fuehren.</summary>
public sealed class ServiceHandoffTests
{
    [Fact]
    public void Marker_name_sits_where_the_app_keeps_its_mutex()
    {
        var name = ServiceHandoff.MarkerName(@"Global\");
        Assert.Equal(@"Global\TIMonitor_ServiceInstance", name);
    }

    [Fact]
    public void Takeover_waits_longer_than_the_logon_sweep()
    {
        // Der Dienst schaut alle zwei Sekunden nach der Konsole. Die Anzeige muss langes
        // genug bleiben, damit der Abgleich nicht ins Leere laeuft.
        Assert.True(ServiceHandoff.TakeoverPatience > TimeSpan.FromSeconds(2));
    }
}
