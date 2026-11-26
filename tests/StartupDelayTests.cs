using Xunit;

namespace TIMonitor.Tests;

public sealed class StartupDelayTests
{
    [Fact]
    public void Only_autostart_waits()
    {
        Assert.Equal(TimeSpan.FromSeconds(45), StartupDelay.For(startedByAutostart: true, 45));
        Assert.Equal(TimeSpan.Zero, StartupDelay.For(startedByAutostart: false, 45));
    }

    [Fact]
    public void Delay_is_clamped()
    {
        Assert.Equal(TimeSpan.Zero, StartupDelay.For(true, -5));
        Assert.Equal(TimeSpan.FromSeconds(StartupDelay.MaxSeconds), StartupDelay.For(true, 99999));
    }

    [Fact]
    public void Starts_after_the_delay_once_the_network_is_there()
    {
        var delay = TimeSpan.FromSeconds(45);
        Assert.False(StartupDelay.ReadyToStart(TimeSpan.FromSeconds(30), delay, networkAvailable: true));
        Assert.True(StartupDelay.ReadyToStart(TimeSpan.FromSeconds(45), delay, networkAvailable: true));
        Assert.False(StartupDelay.ReadyToStart(TimeSpan.FromSeconds(90), delay, networkAvailable: false));
    }

    [Fact]
    public void Never_waits_forever_for_the_network()
    {
        var delay = TimeSpan.FromSeconds(45);
        Assert.True(StartupDelay.ReadyToStart(delay + StartupDelay.MaxNetworkWait, delay, networkAvailable: false));
    }

    [Fact]
    public void Default_is_45_seconds() =>
        Assert.Equal(45, System.Text.Json.JsonSerializer.Deserialize<AppSettings>("{}")!.AutostartDelaySeconds);
}
