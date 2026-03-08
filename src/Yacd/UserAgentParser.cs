using CommunityToolkit.HighPerformance;
using Yacd.Detection;
using Yacd.Tokenization;

namespace Yacd;

public sealed class UserAgentParser : IUserAgentParser
{
    public static UserAgentParser Instance { get; } = new();

    public UserAgentInfo Parse(ReadOnlySpan<char> userAgent)
    {
        ClientHints hints = default;
        return Parse(userAgent, hints);
    }

    public UserAgentInfo Parse(ReadOnlySpan<char> userAgent, scoped in ClientHints hints)
    {
        var browser = new BrowserDetector();
        var os = new OsDetector();
        var device = new DeviceDetector();
        var client = new ClientTypeDetector();

        foreach (var segment in new SegmentTokenizer(userAgent))
        {
            browser.ProcessSegment(in segment);
            client.ProcessSegment(in segment);

            foreach (var rawToken in segment.RawComments.Tokenize(';'))
            {
                var token = rawToken.Trim();
                if (token.Length == 0) continue;

                // Strip Build/ suffix
                var buildIdx = token.IndexOf(" Build/");
                if (buildIdx >= 0)
                    token = token[..buildIdx];

                var osConsumed = os.ProcessToken(token);
                if (!osConsumed)
                    device.ProcessToken(token);
                client.ProcessToken(token);
            }

            os.ProcessSegment(in segment);
            device.ProcessSegment(in segment);
        }

        browser.Resolve(out var browserName, out var browserVersion);
        os.Resolve(out var osFamily, out var osMajor, out var osMinor, out var osPatch);

        // Apply Edge OS override if OS wasn't detected from tokens
        if (osFamily == OsFamily.Unknown && browser.EdgeOsOverride != OsFamily.Unknown)
            osFamily = browser.EdgeOsOverride;

        // Set device info from OS hints (iPhone/iPad → Apple brand + type, Macintosh → Apple brand)
        if (os.IosId.Length > 0)
            device.SetFromOsHint(os.IosId);
        if (os.MacId.Length > 0)
            device.SetMacBrand();
        device.SetTypeFromOs(os.DeviceType);
        client.Resolve(out var clientType, out var isMobile, out var isWebView);

        // Default device type for Android when model not in lookup
        if (osFamily == OsFamily.Android)
            device.SetDefaultAndroidType(isMobile);

        device.Resolve(out var deviceBrand, out var deviceModel, out var deviceName, out var deviceType);

        // Apply Client Hints overrides (CH is more accurate than frozen/reduced UA strings)
        if (hints.HasAny)
        {
            var ch = new ClientHintsDetector();
            ch.Process(in hints);
            ch.Apply(
                ref browserName, ref browserVersion,
                ref osFamily, ref osMajor, ref osMinor, ref osPatch,
                ref deviceBrand, ref deviceModel, ref deviceName, ref deviceType,
                ref isMobile);
        }

        return new UserAgentInfo
        {
            BrowserName = browserName,
            BrowserVersion = browserVersion,
            OsFamily = osFamily,
            OsMajor = osMajor,
            OsMinor = osMinor,
            OsPatch = osPatch,
            DeviceBrand = deviceBrand,
            DeviceName = deviceName,
            DeviceModel = deviceModel,
            DeviceType = deviceType,
            ClientType = clientType,
            IsMobile = isMobile,
            IsWebView = isWebView,
        };
    }
}
