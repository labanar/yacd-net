using Xunit;

namespace Yacd.Tests;

public class ClientHintsTests
{
    private readonly UserAgentParser _parser = UserAgentParser.Instance;

    // Reduced/frozen Chrome on Android UA — version frozen to 10, model frozen to "K"
    private const string ReducedAndroidUa = "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Mobile Safari/537.36";

    // Reduced/frozen Chrome on Windows UA
    private const string ReducedWindowsUa = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";

    // Reduced/frozen Chrome on macOS UA
    private const string ReducedMacUa = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";

    [Fact]
    public void ChromeOnAndroid_WithClientHints_OverridesReducedUa()
    {
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\"",
            Mobile = "?1",
            Platform = "\"Android\"",
            PlatformVersion = "\"14.0.0\"",
            Model = "\"SM-S918B\"",
        };

        var result = _parser.Parse(ReducedAndroidUa, hints);

        Assert.Equal("Chrome", result.BrowserName.ToString());
        Assert.Equal(OsFamily.Android, result.OsFamily);
        Assert.Equal(14, result.OsMajor);
        Assert.Equal(0, result.OsMinor);
        Assert.True(result.IsMobile);
        // SM-S918B is Samsung Galaxy S24 Ultra in the device lookup
        Assert.Equal("SM-S918B", result.DeviceModel.ToString());
        Assert.Equal("Samsung", result.DeviceBrand.ToString());
    }

    [Fact]
    public void EdgeOnWindows_WithClientHints_DetectsEdge()
    {
        var hints = new ClientHints
        {
            Ua = "\" Not;A Brand\";v=\"99\", \"Chromium\";v=\"131\", \"Microsoft Edge\";v=\"131\"",
            Mobile = "?0",
            Platform = "\"Windows\"",
            PlatformVersion = "\"15.0.0\"",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        Assert.Equal("Edge", result.BrowserName.ToString());
        Assert.Equal(OsFamily.Windows, result.OsFamily);
        // CH platform version 15 → Windows 11
        Assert.Equal(11, result.OsMajor);
        Assert.False(result.IsMobile);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void Windows10_WithClientHints_MapsCorrectly()
    {
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\"",
            Mobile = "?0",
            Platform = "\"Windows\"",
            PlatformVersion = "\"10.0.0\"",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        Assert.Equal(OsFamily.Windows, result.OsFamily);
        // CH platform version 1-12 → Windows 10
        Assert.Equal(10, result.OsMajor);
    }

    [Fact]
    public void FullVersionList_TakesPrecedenceOverUa()
    {
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\"",
            FullVersionList = "\"Not A(Brand\";v=\"99.0.0.0\", \"Google Chrome\";v=\"131.0.6778.86\", \"Chromium\";v=\"131.0.6778.86\"",
            Mobile = "?0",
            Platform = "\"Windows\"",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        Assert.Equal("Chrome", result.BrowserName.ToString());
        // Full version from FullVersionList, not the major-only from Sec-CH-UA
        Assert.Equal("131.0.6778.86", result.BrowserVersion.ToString());
    }

    [Fact]
    public void MacOS_WithClientHints_OverridesFrozenVersion()
    {
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\"",
            Mobile = "?0",
            Platform = "\"macOS\"",
            PlatformVersion = "\"14.2.1\"",
        };

        var result = _parser.Parse(ReducedMacUa, hints);

        Assert.Equal(OsFamily.MacOS, result.OsFamily);
        // Real macOS version from CH, not the frozen 10.15.7
        Assert.Equal(14, result.OsMajor);
        Assert.Equal(2, result.OsMinor);
        Assert.Equal(1, result.OsPatch);
    }

    [Fact]
    public void NoClientHints_FallsBackToUaParsing()
    {
        // Without CH, the frozen Android UA gives version 10 and model "K" (not in lookup)
        var result = _parser.Parse(ReducedAndroidUa);

        Assert.Equal("Chrome", result.BrowserName.ToString());
        Assert.Equal(OsFamily.Android, result.OsFamily);
        Assert.Equal(10, result.OsMajor);
        Assert.True(result.IsMobile);
    }

    [Fact]
    public void EmptyClientHints_DoesNotOverride()
    {
        var hints = new ClientHints();
        var result = _parser.Parse(ReducedWindowsUa, hints);

        // Same as without hints
        Assert.Equal("Chrome", result.BrowserName.ToString());
        Assert.Equal(OsFamily.Windows, result.OsFamily);
        Assert.Equal(10, result.OsMajor);
    }

    [Fact]
    public void OperaBrowser_WithClientHints()
    {
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Opera\";v=\"105\", \"Chromium\";v=\"131\"",
            Mobile = "?0",
            Platform = "\"Windows\"",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        Assert.Equal("Opera", result.BrowserName.ToString());
    }

    [Fact]
    public void MobileFlag_OverridesUaParsing()
    {
        // UA says desktop (no "Mobi" token), but CH says mobile
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Google Chrome\";v=\"131\"",
            Mobile = "?1",
            Platform = "\"Android\"",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        Assert.True(result.IsMobile);
        Assert.Equal(OsFamily.Android, result.OsFamily);
    }

    [Fact]
    public void UnquotedPlatform_StillWorks()
    {
        // Some implementations may strip quotes before passing to us
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Google Chrome\";v=\"131\"",
            Mobile = "?0",
            Platform = "Linux",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        Assert.Equal(OsFamily.Linux, result.OsFamily);
    }

    [Fact]
    public void GREASEBrandsAreIgnored()
    {
        // Only GREASE brands — no known browser detected, falls back to UA parsing
        var hints = new ClientHints
        {
            Ua = "\"Not A(Brand\";v=\"99\", \"Not)A;Brand\";v=\"42\"",
            Mobile = "?0",
            Platform = "\"Windows\"",
        };

        var result = _parser.Parse(ReducedWindowsUa, hints);

        // Browser comes from UA fallback since no known brand in CH
        Assert.Equal("Chrome", result.BrowserName.ToString());
    }

    [Fact]
    public void IpadModelWithIosPlatform_MapsToIpadOs()
    {
        var hints = new ClientHints
        {
            Platform = "\"iOS\"",
            PlatformVersion = "\"18.7.0\"",
            Model = "\"iPad16,4\"",
            Mobile = "?0",
        };

        var result = _parser.Parse(ReducedMacUa, hints);

        Assert.Equal(OsFamily.iPadOS, result.OsFamily);
        Assert.Equal(18, result.OsMajor);
        Assert.Equal(7, result.OsMinor);
        Assert.Equal(DeviceType.Tablet, result.DeviceType);
    }

    [Fact]
    public void IosPlatformWithoutIpadSignals_RemainsIos()
    {
        var hints = new ClientHints
        {
            Platform = "\"iOS\"",
            PlatformVersion = "\"18.7.0\"",
            Model = "\"iPhone16,2\"",
            Mobile = "?1",
        };

        var result = _parser.Parse(ReducedMacUa, hints);

        Assert.Equal(OsFamily.iOS, result.OsFamily);
        Assert.NotEqual(OsFamily.iPadOS, result.OsFamily);
    }
}
