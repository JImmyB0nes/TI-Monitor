using Xunit;

namespace TIMonitor.Tests;

public sealed class ConnectorTrayStateTests
{
    private static ConnectorSettings Configured() => new()
    {
        Enabled = true,
        Host = "10.0.0.1",
        MandantId = "M",
        ClientSystemId = "C",
        WorkplaceId = "W"
    };

    [Fact]
    public void Unconfigured_connector_is_not_set_up()
    {
        Assert.Equal(ConnectorTrayState.State.NotSetUp,
            ConnectorTrayState.Classify(new ConnectorSettings(), hasSnapshot: false, hasError: false, errorIsConfiguration: false));
    }

    [Fact]
    public void Disabled_or_incomplete_connector_counts_as_not_set_up()
    {
        var disabled = Configured();
        disabled.Enabled = false;
        Assert.False(ConnectorTrayState.IsSetUp(disabled));

        var incomplete = Configured();
        incomplete.WorkplaceId = "";
        Assert.False(ConnectorTrayState.IsSetUp(incomplete));
    }

    [Theory]
    [InlineData(true, false, false, ConnectorTrayState.State.Ok)]
    [InlineData(false, false, false, ConnectorTrayState.State.Querying)]
    [InlineData(false, true, false, ConnectorTrayState.State.Unreachable)]
    [InlineData(true, true, true, ConnectorTrayState.State.Rejected)]
    public void Configured_connector_is_classified_by_result(bool snapshot, bool error, bool configError, ConnectorTrayState.State expected)
    {
        Assert.Equal(expected, ConnectorTrayState.Classify(Configured(), snapshot, error, configError));
    }

    [Fact]
    public void Monitoring_off_is_reported_separately()
    {
        var settings = Configured();
        settings.MonitoringEnabled = false;
        Assert.Equal(ConnectorTrayState.State.MonitoringOff, ConnectorTrayState.Classify(settings, false, false, false));
    }

    [Fact]
    public void Reachable_is_neutral_without_a_result()
    {
        Assert.Null(ConnectorTrayState.Reachable(ConnectorTrayState.State.Querying));
        Assert.True(ConnectorTrayState.Reachable(ConnectorTrayState.State.Rejected));
        Assert.False(ConnectorTrayState.Reachable(ConnectorTrayState.State.Unreachable));
    }
}
