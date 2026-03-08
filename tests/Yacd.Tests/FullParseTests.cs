using Xunit;

namespace Yacd.Tests;

public class FullParseTests
{
    private readonly UserAgentParser _parser = UserAgentParser.Instance;

    [Fact]
    public void ChromeOnWindows()
    {
        var ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Chrome"));
        Assert.Equal(OsFamily.Windows, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
        Assert.Equal("Browser", result.ClientType.ToString());
        Assert.False(result.IsMobile);
        Assert.False(result.IsWebView);
    }

    [Fact]
    public void SafariOnIPhone()
    {
        var ua = "Mozilla/5.0 (iPhone; CPU iPhone OS 17_1_2 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Safari"));
        Assert.Equal(OsFamily.iOS, result.OsFamily);
        Assert.Equal(17, result.OsMajor);
        Assert.Equal(1, result.OsMinor);
        Assert.Equal(2, result.OsPatch);
        Assert.True(result.IsMobile);
    }

    [Fact]
    public void EdgeOnWindows()
    {
        var ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Edge"));
        Assert.Equal(OsFamily.Windows, result.OsFamily);
    }

    [Fact]
    public void FirefoxOnLinux()
    {
        var ua = "Mozilla/5.0 (X11; Linux x86_64; rv:109.0) Gecko/20100101 Firefox/121.0";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Firefox"));
        Assert.Equal(OsFamily.Linux, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void ChromeOnAndroid()
    {
        var ua = "Mozilla/5.0 (Linux; Android 13; SM-S918B) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Chrome"));
        Assert.Equal(OsFamily.Android, result.OsFamily);
        Assert.Equal(13, result.OsMajor);
        Assert.True(result.IsMobile);
    }

    [Fact]
    public void SafariOnMac()
    {
        var ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Safari/605.1.15";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Safari"));
        Assert.Equal(OsFamily.MacOS, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void SafariOnIPad()
    {
        var ua = "Mozilla/5.0 (iPad; CPU OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Safari"));
        Assert.Equal(OsFamily.iPadOS, result.OsFamily);
        Assert.Equal(17, result.OsMajor);
        Assert.Equal(1, result.OsMinor);
        Assert.Equal(DeviceType.Tablet, result.DeviceType);
    }

    [Fact]
    public void SafariOnMacStyleIPad_UsesVersionTokenForIPadOsVersion()
    {
        var ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/26.2 Safari/605.1.15";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Safari"));
        Assert.Equal(OsFamily.iPadOS, result.OsFamily);
        Assert.Equal(26, result.OsMajor);
        Assert.Equal(2, result.OsMinor);
        Assert.Equal(0, result.OsPatch);
        Assert.Equal(DeviceType.Tablet, result.DeviceType);
    }

    [Fact]
    public void SafariOnMacStyleUA_WithVersionBelowThreshold_StaysMacDesktop()
    {
        var ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/19.6 Safari/605.1.15";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Safari"));
        Assert.Equal(OsFamily.MacOS, result.OsFamily);
        Assert.Equal(10, result.OsMajor);
        Assert.Equal(15, result.OsMinor);
        Assert.Equal(7, result.OsPatch);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void SafariOnIPadUsingIPhoneToken_UsesVersionTokenForIPadOsVersion()
    {
        var ua = "Mozilla/5.0 (iPhone; CPU iPhone OS 18_7 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/26.2 Mobile/15E148 Safari/604.1";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Safari"));
        Assert.Equal(OsFamily.iPadOS, result.OsFamily);
        Assert.Equal(26, result.OsMajor);
        Assert.Equal(2, result.OsMinor);
        Assert.Equal(0, result.OsPatch);
        Assert.Equal(DeviceType.Tablet, result.DeviceType);
    }

    [Fact]
    public void EmptyUserAgent()
    {
        var result = _parser.Parse("");

        Assert.Equal("Browser", result.ClientType.ToString());
        Assert.True(result.BrowserName.IsEmpty);
        Assert.Equal(OsFamily.Unknown, result.OsFamily);
    }

    [Fact]
    public void OperaBrowser()
    {
        var ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 OPR/106.0.0.0";
        var result = _parser.Parse(ua);

        Assert.True(result.BrowserName.SequenceEqual("Opera"));
        Assert.Equal(OsFamily.Windows, result.OsFamily);
    }
}
