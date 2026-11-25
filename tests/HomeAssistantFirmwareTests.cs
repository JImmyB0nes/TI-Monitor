using Xunit;

namespace TIMonitor.Tests;

/// <summary>Firmware des Konnektors als Home-Assistant-Sensor.</summary>
public sealed class HomeAssistantFirmwareTests
{
    private static readonly DateTime Now = new(2026, 11, 25, 10, 0, 0);

    private static readonly ConnectorSnapshot Known = new()
    {
        RetrievedAt = Now,
        Directory = new ConnectorServiceDirectory
        {
            ProductVendorName = "RISE", ProductName = "RISE Konnektor", FirmwareVersion = "5.1.2", HardwareVersion = "2.0.0"
        }
    };

    private static HomeAssistantEntity Firmware(HomeAssistantInput input) =>
        HomeAssistantStates.Build(input).Single(e => e.Key == "firmware");

    [Fact]
    public void Firmware_is_reported_with_product_attributes()
    {
        var firmware = Firmware(new HomeAssistantInput("Praxis Dr. Müller", true, Known, [], null, null, true, null, Now));
        Assert.Equal("sensor.timonitor_praxis_dr_mueller_firmware", firmware.EntityId);
        Assert.Equal("5.1.2", firmware.State);
        Assert.Equal("RISE", firmware.Attributes["hersteller"]);
        Assert.Equal("2.0.0", firmware.Attributes["hardware"]);
    }

    [Fact]
    public void Firmware_survives_a_short_outage()
    {
        var offline = new HomeAssistantInput("Praxis", false, null, [], null, null, null, "Zeitüberschreitung", Now)
        {
            LastKnownSnapshot = Known
        };
        Assert.Equal("5.1.2", Firmware(offline).State);
    }

    [Fact]
    public void Firmware_is_unknown_before_the_first_read()
    {
        var never = new HomeAssistantInput("Praxis", false, null, [], null, null, null, "Zeitüberschreitung", Now);
        Assert.Equal("unknown", Firmware(never).State);
    }
}
