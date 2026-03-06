namespace Yacd;

public readonly ref struct UserAgentInfo
{
    public ReadOnlySpan<char> BrowserName { get; init; }
    public ReadOnlySpan<char> BrowserVersion { get; init; }
    public ReadOnlySpan<char> OsFamily { get; init; }
    public int OsMajor { get; init; }
    public int OsMinor { get; init; }
    public int OsPatch { get; init; }
    public ReadOnlySpan<char> DeviceBrand { get; init; }
    public ReadOnlySpan<char> DeviceName { get; init; }
    public ReadOnlySpan<char> DeviceModel { get; init; }
    public ReadOnlySpan<char> DeviceType { get; init; }
    public ReadOnlySpan<char> ClientType { get; init; }
    public bool IsMobile { get; init; }
    public bool IsWebView { get; init; }
}
