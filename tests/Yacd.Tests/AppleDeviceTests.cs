using Xunit;

namespace Yacd.Tests;

public class AppleDeviceTests
{
    private readonly UserAgentParser _parser = UserAgentParser.Instance;

    [Theory]
    [InlineData("iPhone18,4", "iPhone Air")]
    [InlineData("iPhone18,5", "iPhone 17e")]
    [InlineData("iPhone19,2", "iPhone 18 Pro")]
    [InlineData("iPhone19,3", "iPhone 18 Pro Max")]
    [InlineData("iPhone19,7", "iPhone 18 Pro Max")]
    [InlineData("iPhone19,4", "iPhone Duo")]
    public void NewIPhones_FromFacebookUa(string identifier, string expectedName)
    {
        var ua = $"Mozilla/5.0 (iPhone; CPU iPhone OS 26_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/23B85 [FBAN/FBIOS;FBAV/530.0.0.40.80;FBBV/800000000;FBDV/{identifier};FBMD/iPhone;FBSN/iOS;FBSV/26.1;FBSS/3;FBID/phone;FBLC/en_US;FBOP/5]";
        var result = _parser.Parse(ua);

        Assert.Equal("Apple", result.DeviceBrand.ToString());
        Assert.Equal(expectedName, result.DeviceName.ToString());
        Assert.Equal(identifier, result.DeviceModel.ToString());
        Assert.Equal(DeviceType.Smartphone, result.DeviceType);
    }

    [Theory]
    [InlineData("iPhone18,4", "iPhone Air")]
    [InlineData("iPhone19,4", "iPhone Duo")]
    public void NewIPhones_FromInstagramUa(string identifier, string expectedName)
    {
        var ua = $"Mozilla/5.0 (iPhone; CPU iPhone OS 26_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/15E148 Instagram 400.0.0.30.100 ({identifier}; iOS 26_1; en_US; en-US; scale=3.00; 1260x2736; 700000000)";
        var result = _parser.Parse(ua);

        Assert.Equal("Apple", result.DeviceBrand.ToString());
        Assert.Equal(expectedName, result.DeviceName.ToString());
        Assert.Equal(DeviceType.Smartphone, result.DeviceType);
    }

    [Fact]
    public void IPhoneAir_FromClientHintsModel()
    {
        var ua = "Mozilla/5.0 (iPhone; CPU iPhone OS 26_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) CriOS/142.0.0.0 Mobile/15E148 Safari/604.1";
        var hints = new ClientHints { Model = "\"iPhone18,4\"" };
        var result = _parser.Parse(ua, hints);

        Assert.Equal("Apple", result.DeviceBrand.ToString());
        Assert.Equal("iPhone Air", result.DeviceName.ToString());
        Assert.Equal(DeviceType.Smartphone, result.DeviceType);
    }

    [Theory]
    [InlineData("iPad16,8", "iPad Air 11-inch 8th Gen (WiFi)")]
    [InlineData("iPad16,11", "iPad Air 13-inch 8th Gen (WiFi+Cellular)")]
    [InlineData("iPad17,1", "iPad Pro 11-inch (M5) (WiFi)")]
    [InlineData("iPad17,4", "iPad Pro 13-inch (M5) (WiFi+Cellular)")]
    [InlineData("iPad19,2", "iPad mini (A20 Pro) (WiFi+Cellular)")]
    public void NewIPads_AreTablets(string identifier, string expectedName)
    {
        var ua = $"Mozilla/5.0 (iPad; CPU OS 26_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/15E148 Instagram 400.0.0.30.100 ({identifier}; iPadOS 26_1; en_US; en-US; scale=2.00; 1668x2420; 700000000)";
        var result = _parser.Parse(ua);

        Assert.Equal("Apple", result.DeviceBrand.ToString());
        Assert.Equal(expectedName, result.DeviceName.ToString());
        Assert.Equal(DeviceType.Tablet, result.DeviceType);
    }
}
