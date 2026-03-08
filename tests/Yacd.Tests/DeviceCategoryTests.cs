using Xunit;

namespace Yacd.Tests;

public class DeviceCategoryTests
{
    private readonly UserAgentParser _parser = UserAgentParser.Instance;

    // --- Consoles ---

    [Fact]
    public void PlayStation5()
    {
        var ua = "Mozilla/5.0 (PlayStation; PlayStation 5/10.00) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Safari/605.1.15";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.Console, result.DeviceType);
        Assert.Equal("Sony", result.DeviceBrand.ToString());
        Assert.True(result.DeviceName.StartsWith("PlayStation 5"));
    }

    [Fact]
    public void PlayStation4()
    {
        var ua = "Mozilla/5.0 (PlayStation; PlayStation 4/13.02) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Safari/605.1.15 libhttp/13.02 (PlayStation 4)";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.Console, result.DeviceType);
        Assert.Equal("Sony", result.DeviceBrand.ToString());
        Assert.True(result.DeviceName.StartsWith("PlayStation 4"));
    }

    [Fact]
    public void XboxOne()
    {
        var ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; Xbox; Xbox One) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/114.0.0.0 Safari/537.36 Edge/44.18363.8131";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.Console, result.DeviceType);
        Assert.Equal("Microsoft", result.DeviceBrand.ToString());
        Assert.Equal(OsFamily.Windows, result.OsFamily);
    }

    [Fact]
    public void XboxSeriesX()
    {
        var ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; Xbox; Xbox Series X) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/98.0.2564.82 Safari/537.36 Edge/20.02";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.Console, result.DeviceType);
        Assert.Equal("Microsoft", result.DeviceBrand.ToString());
        Assert.True(result.DeviceName.SequenceEqual("Xbox Series X"));
    }

    [Fact]
    public void NintendoSwitch()
    {
        var ua = "Mozilla/5.0 (Nintendo Switch; WifiWebAuthApplet) AppleWebKit/606.4 (KHTML, like Gecko) NF/6.0.1.18.3 NintendoBrowser/5.1.0.21481";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.Console, result.DeviceType);
        Assert.Equal("Nintendo", result.DeviceBrand.ToString());
    }

    // --- Smart TVs ---

    [Fact]
    public void SamsungTizenTV()
    {
        var ua = "Mozilla/5.0 (SMART-TV; Linux; Tizen 9.0) AppleWebKit/537.36 (KHTML, like Gecko) SamsungBrowser/8.0 Chrome/120.0.6099.5 TV Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal(OsFamily.Tizen, result.OsFamily);
        Assert.Equal(9, result.OsMajor);
    }

    [Fact]
    public void LgWebOsTV()
    {
        var ua = "Mozilla/5.0 (Web0S; Linux/SmartTV) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.6099.270 Safari/537.36 WebAppManager";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal(OsFamily.WebOS, result.OsFamily);
    }

    [Fact]
    public void SonyBraviaTV()
    {
        var ua = "Mozilla/5.0 (Linux; Android 10; BRAVIA 4K UR3) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/84.0.4147.125 Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal("Sony", result.DeviceBrand.ToString());
        Assert.Equal(OsFamily.Android, result.OsFamily);
    }

    [Fact]
    public void NvidiaShieldTV()
    {
        var ua = "Mozilla/5.0 (Linux; Android 9; SHIELD Android TV Build/PPR1.180610.011) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/66.0.3359.158 Mobile Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal("Nvidia", result.DeviceBrand.ToString());
    }

    [Fact]
    public void FireTVStick()
    {
        var ua = "Mozilla/5.0 (Linux; Android 5.1.1; AFTS) AppleWebKit/537.36 (KHTML, like Gecko) Silk/108.16.2 like Chrome/108.0.5359.220 Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal("Amazon", result.DeviceBrand.ToString());
    }

    [Fact]
    public void AppleTV()
    {
        var ua = "AppleCoreMedia/1.0.0.22J357 (Apple TV; U; CPU OS 18_0 like Mac OS X; en_gb)";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal("Apple", result.DeviceBrand.ToString());
        Assert.Equal("Apple TV", result.DeviceName.ToString());
    }

    [Fact]
    public void Chromecast()
    {
        var ua = "Mozilla/5.0 (X11; Linux aarch64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.225 Safari/537.36 CrKey/1.56.500000";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal("Google", result.DeviceBrand.ToString());
        Assert.Equal("Chromecast", result.DeviceName.ToString());
    }

    [Fact]
    public void Roku()
    {
        var ua = "Roku/DVP-12.0 (12.0.0.4335-CG)";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.TV, result.DeviceType);
        Assert.Equal("Roku", result.DeviceBrand.ToString());
    }

    [Fact]
    public void ChromeOS()
    {
        var ua = "Mozilla/5.0 (X11; CrOS x86_64 14541.0.0) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/144.0.0.0 Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.ChromeOS, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void RealMacSafariRemainsDesktopMacOs()
    {
        var ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 14_4_1) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.0 Safari/605.1.15";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.MacOS, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void RealMacChromeRemainsDesktopMacOs()
    {
        var ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 14_4_1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/133.0.0.0 Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.MacOS, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    [Fact]
    public void RealMacFirefoxRemainsDesktopMacOs()
    {
        var ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 14.4; rv:132.0) Gecko/20100101 Firefox/132.0";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.MacOS, result.OsFamily);
        Assert.Equal(DeviceType.Desktop, result.DeviceType);
    }

    // --- Cars ---

    [Fact]
    public void TeslaBrowser()
    {
        var ua = "Mozilla/5.0 (X11; GNU/Linux) AppleWebKit/537.36 (KHTML, like Gecko) Chromium/88.0.4324.150 Chrome/88.0.4324.150 Safari/537.36 Tesla/2022.8.2-383989fadeea";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.Car, result.DeviceType);
        Assert.Equal("Tesla", result.DeviceBrand.ToString());
    }

    // --- Smart Appliances ---

    [Fact]
    public void SamsungFamilyHubFridge()
    {
        var ua = "Mozilla/5.0 (Linux; Tizen 6.0; SAMSUNG Family Hub 6.0) AppleWebKit/537.36 (KHTML, like Gecko) SamsungBrowser/1.0 Chrome/76.0.3809.146 Mobile Safari/537.36";
        var result = _parser.Parse(ua);

        Assert.Equal(DeviceType.SmartAppliance, result.DeviceType);
        Assert.Equal("Samsung", result.DeviceBrand.ToString());
        Assert.Equal(OsFamily.Tizen, result.OsFamily);
    }
}
