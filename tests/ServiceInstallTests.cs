using Xunit;

namespace TIMonitor.Tests;

/// <summary>
/// Der Auftrag beim Rechnerstart – alles, was sich ohne TaskScheduler-Zugriff belegen laesst.
/// </summary>
public sealed class ServiceInstallTests
{
    [Fact]
    public void Plan_starts_the_app_in_service_mode_for_the_given_user()
    {
        var plan = ServiceInstallService.BuildPlan(@"C:\Users\Praxis\AppData\Local\Programs\TIMonitor\TIMonitor.exe", @"WIN-PRAXIS\praxis");
        Assert.Equal("--service", plan.Arguments);
        Assert.Equal(@"WIN-PRAXIS\praxis", plan.User);
    }

    [Fact]
    public void Task_runs_without_elevation_and_without_time_limit()
    {
        // Normale Rechte: die EXE liegt in einem vom Benutzer beschreibbaren Ordner.
        Assert.Equal(0, ServiceInstallService.TaskPlan.RunLevelLimited);
        // Kein 72-Stunden-Limit wie bei schtasks.
        Assert.Equal("PT0S", ServiceInstallService.TaskPlan.NoTimeLimit);
        Assert.Equal(8, ServiceInstallService.TaskPlan.TriggerBoot);
    }

    [Theory]
    [InlineData(@"WIN-PRAXIS\praxis", "kennwort")]
    [InlineData(@"DOMAIN\Ein Benutzer", "ab\"cd")]
    [InlineData(@"DOMAIN\user", "my pass\\")]
    [InlineData(@"DOMAIN\Jürgen", "Grüße 123 €")]
    [InlineData(@"DOMAIN\user", "")]
    public void Pipe_payload_keeps_any_password_intact(string user, string password)
    {
        // Anfuehrungszeichen, Leerzeichen, Backslash am Ende, Umlaute: alles kommt genau so an.
        var (u, p) = RegistrationPayload.Decode(RegistrationPayload.Encode(user, password));
        Assert.Equal(user, u);
        Assert.Equal(password, p);
    }

    [Fact]
    public void Broken_pipe_payload_is_rejected()
    {
        var data = RegistrationPayload.Encode("u", "p");
        Assert.Throws<InvalidDataException>(() => RegistrationPayload.Decode(data[..^1]));
    }

    [Fact]
    public void Register_argument_is_distinct_from_service_mode() =>
        Assert.NotEqual(ServiceInstallService.ServiceArgument, ServiceInstallService.RegisterArgument);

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
    private static LogonWatch.Session S(int id, bool active, string? user, string? domain = "PRAXIS") => new(id, active, user, domain);
    private static bool Decide(params LogonWatch.Session[] sessions) => LogonWatch.Decide(sessions, 0, "praxis", "PRAXIS");

    [Fact]
    public void Logon_screen_after_boot_is_not_a_user()
    {
        // Rechnerstart: Dienst in Sitzung 0, Anmeldebildschirm in Sitzung 1 – ohne Benutzer.
        Assert.False(Decide(S(0, false, "praxis"), S(1, true, "", null)));
        Assert.False(Decide(S(0, false, "praxis"), S(1, true, null, null)));
    }

    [Fact]
    public void Same_account_logging_on_means_step_down()
    {
        // Anmeldung desselben Kontos an der Konsole oder per Remotedesktop – dort startet die App.
        Assert.True(Decide(S(0, false, "praxis"), S(1, true, "praxis")));
        Assert.True(Decide(S(0, false, "praxis"), S(2, true, "PRAXIS", "praxis")));
    }

    [Fact]
    public void Other_accounts_do_not_stop_monitoring()
    {
        // Fernwartung unter eigenem Konto: dort laeuft kein TI-Monitor – weiter ueberwachen.
        Assert.False(Decide(S(0, false, "praxis"), S(2, true, "fernwartung")));
        // Gleicher Name, andere Domaene: ein anderes Konto.
        Assert.False(Decide(S(0, false, "praxis"), S(2, true, "praxis", "ANDERE")));
    }

    [Fact]
    public void Own_session_and_disconnected_sessions_are_no_handover()
    {
        Assert.False(Decide(S(0, true, "praxis")));
        // Getrennte Remotesitzung (nicht aktiv) – niemand schaut zu.
        Assert.False(Decide(S(0, false, "praxis"), S(3, false, "praxis")));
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
