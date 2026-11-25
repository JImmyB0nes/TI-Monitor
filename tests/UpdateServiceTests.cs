using System.Threading;
using Xunit;

namespace TIMonitor.Tests;

public sealed class UpdateServiceTests
{
    [Fact]
    public void HttpClient_timeout_is_classified_as_timeout()
    {
        // HttpClient.Timeout surfaces as TaskCanceledException while the caller token is not cancelled.
        Assert.True(UpdateService.IsTimeout(new TaskCanceledException(), CancellationToken.None));
    }

    [Fact]
    public void Caller_cancellation_is_not_a_timeout()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.False(UpdateService.IsTimeout(new OperationCanceledException(cts.Token), cts.Token));
    }

    [Fact]
    public void Other_exceptions_are_not_timeouts() =>
        Assert.False(UpdateService.IsTimeout(new HttpRequestException("x"), CancellationToken.None));

    [Fact]
    public void Timeout_messages_are_localized_to_english()
    {
        var en = new System.Globalization.CultureInfo("en-US");
        Assert.StartsWith("The update check timed out",
            LocalizationService.TranslateMessage(UpdateService.CheckTimeoutMessage, en));
        Assert.StartsWith("Downloading the update timed out",
            LocalizationService.TranslateMessage(UpdateService.DownloadTimeoutMessage, en));
    }

    [Theory]
    [InlineData("https://git.jimmybones.de/jimmybones/TI-Monitor/releases/download/v1.0.0/TIMonitor-1.0.0-Setup.exe", true)]
    [InlineData("http://git.jimmybones.de/jimmybones/TI-Monitor/releases/download/v1.0.0/TIMonitor-1.0.0-Setup.exe", false)]
    [InlineData("https://github.com/x/y/releases/download/v1.0.0/TIMonitor-1.0.0-Setup.exe", false)]
    [InlineData("https://git.jimmybones.de.evil.example/TIMonitor-1.0.0-Setup.exe", false)]
    [InlineData("https://git.jimmybones.de/jimmybones/TI-Monitor/releases/tag/v1.0.0", false)]
    public void Setup_downloads_are_only_accepted_from_the_forgejo_server(string url, bool expected) =>
        Assert.Equal(expected, UpdateService.IsSetupDownloadUrl(url));
}
