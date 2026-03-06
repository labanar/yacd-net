namespace Yacd;

public sealed class UserAgentResult
{
    public required string BrowserName { get; init; }
    public required string BrowserVersion { get; init; }
    public required string OsFamily { get; init; }
    public required int OsMajor { get; init; }
    public required int OsMinor { get; init; }
    public required int OsPatch { get; init; }
    public required string DeviceBrand { get; init; }
    public required string DeviceName { get; init; }
    public required string DeviceModel { get; init; }
    public required string DeviceType { get; init; }
    public required string ClientType { get; init; }
    public required bool IsMobile { get; init; }
    public required bool IsWebView { get; init; }

    public static UserAgentResult Create(in UserAgentInfo info) => new()
    {
        BrowserName = info.BrowserName.ToString(),
        BrowserVersion = info.BrowserVersion.ToString(),
        OsFamily = info.OsFamily.ToString(),
        OsMajor = info.OsMajor,
        OsMinor = info.OsMinor,
        OsPatch = info.OsPatch,
        DeviceBrand = info.DeviceBrand.ToString(),
        DeviceName = info.DeviceName.ToString(),
        DeviceModel = info.DeviceModel.ToString(),
        DeviceType = info.DeviceType.ToString(),
        ClientType = info.ClientType.ToString(),
        IsMobile = info.IsMobile,
        IsWebView = info.IsWebView,
    };
}
