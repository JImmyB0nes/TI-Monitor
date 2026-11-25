using Xunit;
using static TIMonitor.HomeAssistantPushPolicy;

namespace TIMonitor.Tests;

/// <summary>Sendeintervall fuer Home Assistant (REST und MQTT).</summary>
public sealed class HomeAssistantPushPolicyTests
{
    private static readonly DateTime Now = new(2026, 11, 25, 10, 0, 0);

    [Fact]
    public void Without_interval_every_poll_sends_and_the_timer_does_not()
    {
        Assert.True(ShouldSend(0, true, Trigger.Poll, Now.AddSeconds(-5), "a", "a", Now));
        Assert.False(ShouldSend(0, true, Trigger.Timer, Now.AddHours(-1), "a", "a", Now));
    }

    [Fact]
    public void With_interval_the_first_send_happens_immediately()
    {
        Assert.True(ShouldSend(10, false, Trigger.Poll, null, null, "a", Now));
        Assert.True(ShouldSend(10, false, Trigger.Timer, null, null, "a", Now));
    }

    [Fact]
    public void With_interval_unchanged_polls_wait_until_it_is_due()
    {
        Assert.False(ShouldSend(10, true, Trigger.Poll, Now.AddMinutes(-3), "a", "a", Now));
        Assert.False(ShouldSend(10, true, Trigger.Timer, Now.AddMinutes(-9), "a", "a", Now));
        Assert.True(ShouldSend(10, true, Trigger.Timer, Now.AddMinutes(-10), "a", "a", Now));
    }

    [Fact]
    public void Changes_are_sent_right_away_only_when_wanted()
    {
        Assert.True(ShouldSend(30, true, Trigger.Poll, Now.AddMinutes(-1), "a", "b", Now));
        Assert.False(ShouldSend(30, false, Trigger.Poll, Now.AddMinutes(-1), "a", "b", Now));
    }

    [Fact]
    public void Timestamps_do_not_count_as_a_change()
    {
        HomeAssistantEntity E(string key, string state) =>
            new($"sensor.timonitor_x_{key}", state, new Dictionary<string, object?>()) { Key = key };
        var before = Signature([E("status", "ok"), E("app_lebenszeichen", "10:00"), E("letzter_abruf", "10:00")]);
        var after = Signature([E("status", "ok"), E("app_lebenszeichen", "10:05"), E("letzter_abruf", "10:05")]);
        var changed = Signature([E("status", "warnung"), E("app_lebenszeichen", "10:05"), E("letzter_abruf", "10:05")]);
        Assert.Equal(before, after);
        Assert.NotEqual(before, changed);
    }

    [Theory]
    [InlineData(0, 5, 900)]     // mit jedem Abruf: 3 × Abrufintervall, mind. 15 min
    [InlineData(0, 10, 1800)]
    [InlineData(30, 5, 5400)]   // eigener Takt bestimmt das Veralten
    [InlineData(1, 5, 900)]
    public void Mqtt_expiry_follows_the_send_interval(int pushMinutes, int pollMinutes, int expected)
    {
        var settings = new ConnectorSettings { HomeAssistantPushMinutes = pushMinutes, PollMinutes = pollMinutes };
        Assert.Equal(expected, ExpireAfterSeconds(settings));
    }

    [Fact]
    public void Defaults_keep_the_previous_behaviour()
    {
        var settings = new ConnectorSettings();
        Assert.Equal(0, settings.HomeAssistantPushMinutes);
        Assert.True(settings.HomeAssistantPushOnChange);
        var json = System.Text.Json.JsonSerializer.Deserialize<ConnectorSettings>("{}")!;
        Assert.Equal(0, json.HomeAssistantPushMinutes);
    }
}
