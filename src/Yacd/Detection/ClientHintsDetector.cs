using Yacd;
using Yacd.Helpers;
using Yacd.Lookups;

namespace Yacd.Detection;

/// <summary>
/// Parses Sec-CH-UA-* headers into browser, OS, device, and mobile info.
/// All parsing is zero-allocation — spans point into the original header strings.
/// </summary>
internal ref struct ClientHintsDetector
{
    private ReadOnlySpan<char> _browserName;
    private ReadOnlySpan<char> _browserVersion;
    private ReadOnlySpan<char> _platform;
    private int _platformMajor, _platformMinor, _platformPatch;
    private bool _platformVersionParsed;
    private ReadOnlySpan<char> _model;
    private ReadOnlySpan<char> _deviceBrand;
    private ReadOnlySpan<char> _deviceName;
    private DeviceType _deviceType;
    private bool _isMobile;
    private bool _mobileSet;

    public void Process(scoped in ClientHints hints)
    {
        // Mobile: "?1" means mobile, "?0" means not
        if (hints.Mobile.Length >= 2 && hints.Mobile[0] == '?')
        {
            _isMobile = hints.Mobile[1] == '1';
            _mobileSet = true;
        }

        // Platform: strip quotes → OS family
        _platform = StripQuotes(hints.Platform);

        // Platform version: strip quotes → parse major.minor.patch
        var platformVersion = StripQuotes(hints.PlatformVersion);
        if (platformVersion.Length > 0 && VersionParser.IsVersionString(platformVersion, '.'))
        {
            VersionParser.Parse(platformVersion, '.', out _platformMajor, out _platformMinor, out _platformPatch);
            _platformVersionParsed = true;

            // Windows CH version → marketing version mapping
            // CH reports Windows.Foundation.UniversalApiContract level, not OS version
            if (_platform.Equals("Windows", StringComparison.OrdinalIgnoreCase))
            {
                if (_platformMajor >= 13)
                {
                    // Windows 11
                    _platformMajor = 11;
                    _platformMinor = 0;
                    _platformPatch = 0;
                }
                else if (_platformMajor >= 1)
                {
                    // Windows 10
                    _platformMajor = 10;
                    _platformMinor = 0;
                    _platformPatch = 0;
                }
                // 0.x maps to older Windows (7/8/8.1) — leave as-is
            }
        }

        // Model: strip quotes → device model
        _model = StripQuotes(hints.Model);
        if (_model.Length > 0)
        {
            // Try Android device lookup
            if (AndroidDeviceLookup.TryGetDevice(_model, out var androidEntry))
            {
                _deviceBrand = androidEntry.Brand;
                _deviceName = androidEntry.Name;
                _deviceType = _deviceName.Contains("Tab", StringComparison.OrdinalIgnoreCase) ? DeviceType.Tablet : DeviceType.Smartphone;
            }
            // Try Apple device lookup
            else if (AppleDeviceLookup.TryGetDevice(_model, out var appleEntry))
            {
                _deviceBrand = "Apple";
                _deviceName = appleEntry.Name;
                _deviceType = _deviceName.Contains("pad", StringComparison.OrdinalIgnoreCase) ? DeviceType.Tablet : DeviceType.Smartphone;
            }
        }

        // Browser: parse brand list (prefer full version list, fall back to Sec-CH-UA)
        var brandList = hints.FullVersionList.Length > 0 ? hints.FullVersionList : hints.Ua;
        if (brandList.Length > 0)
            ParseBrandList(brandList);
    }

    /// <summary>
    /// Parses an RFC 8941 brand list like: "Not A(Brand";v="99", "Google Chrome";v="131.0.6778.86"
    /// Extracts the first known browser brand and its version.
    /// </summary>
    private void ParseBrandList(ReadOnlySpan<char> brandList)
    {
        var remaining = brandList;

        while (remaining.Length > 0)
        {
            // Find brand: starts with " and ends with "
            var brandStart = remaining.IndexOf('"');
            if (brandStart < 0) break;
            remaining = remaining[(brandStart + 1)..];

            var brandEnd = remaining.IndexOf('"');
            if (brandEnd < 0) break;
            var brand = remaining[..brandEnd];
            remaining = remaining[(brandEnd + 1)..];

            // Find version: ;v="..."
            var vStart = remaining.IndexOf(";v=\"");
            if (vStart < 0) break;
            remaining = remaining[(vStart + 4)..];

            var vEnd = remaining.IndexOf('"');
            if (vEnd < 0) break;
            var version = remaining[..vEnd];
            remaining = remaining[(vEnd + 1)..];

            // Match known browsers (skip GREASE brands)
            if (brand.Equals("Google Chrome", StringComparison.OrdinalIgnoreCase) ||
                brand.Equals("Chrome", StringComparison.OrdinalIgnoreCase))
            {
                if (_browserName.Length == 0 ||
                    _browserName.Equals("Chromium", StringComparison.OrdinalIgnoreCase))
                {
                    _browserName = "Chrome";
                    _browserVersion = version;
                }
            }
            else if (brand.Equals("Microsoft Edge", StringComparison.OrdinalIgnoreCase))
            {
                // Edge overrides everything
                _browserName = "Edge";
                _browserVersion = version;
            }
            else if (brand.Equals("Opera", StringComparison.OrdinalIgnoreCase))
            {
                if (_browserName.Length == 0 ||
                    _browserName.Equals("Chromium", StringComparison.OrdinalIgnoreCase) ||
                    _browserName.Equals("Chrome", StringComparison.OrdinalIgnoreCase))
                {
                    _browserName = "Opera";
                    _browserVersion = version;
                }
            }
            else if (brand.Equals("Brave", StringComparison.OrdinalIgnoreCase))
            {
                if (_browserName.Length == 0 ||
                    _browserName.Equals("Chromium", StringComparison.OrdinalIgnoreCase))
                {
                    _browserName = "Brave";
                    _browserVersion = version;
                }
            }
            else if (brand.Equals("Chromium", StringComparison.OrdinalIgnoreCase))
            {
                if (_browserName.Length == 0)
                {
                    _browserName = "Chromium";
                    _browserVersion = version;
                }
            }
        }
    }

    /// <summary>
    /// Applies Client Hints overrides to the UA-parsed result.
    /// CH values take precedence when present since the UA string may be frozen/reduced.
    /// </summary>
    public readonly void Apply(
        ref ReadOnlySpan<char> browserName,
        ref ReadOnlySpan<char> browserVersion,
        ref OsFamily osFamily,
        ref int osMajor,
        ref int osMinor,
        ref int osPatch,
        ref ReadOnlySpan<char> deviceBrand,
        ref ReadOnlySpan<char> deviceModel,
        ref ReadOnlySpan<char> deviceName,
        ref DeviceType deviceType,
        ref bool isMobile)
    {
        // Browser: override if CH detected a browser
        if (_browserName.Length > 0)
        {
            browserName = _browserName;
            browserVersion = _browserVersion;
        }

        // Platform: override OS family and version
        if (_platform.Length > 0)
        {
            if (_platform.Equals("iOS", StringComparison.OrdinalIgnoreCase) &&
                (_model.StartsWith("iPad", StringComparison.OrdinalIgnoreCase) ||
                 deviceModel.StartsWith("iPad", StringComparison.OrdinalIgnoreCase) ||
                 osFamily == OsFamily.iPadOS))
            {
                osFamily = OsFamily.iPadOS;
            }
            else
            {
                osFamily = MapPlatformToOsFamily(_platform);
            }

            if (_platformVersionParsed)
            {
                osMajor = _platformMajor;
                osMinor = _platformMinor;
                osPatch = _platformPatch;
            }
        }

        // Device model from CH
        if (_model.Length > 0)
        {
            deviceModel = _model;
            if (_deviceBrand.Length > 0) deviceBrand = _deviceBrand;
            if (_deviceName.Length > 0) deviceName = _deviceName;
            if (_deviceType != DeviceType.Unknown) deviceType = _deviceType;
        }

        // Mobile
        if (_mobileSet)
            isMobile = _isMobile;

        // Infer device type from platform when not set by model lookup
        if (deviceType == DeviceType.Unknown && _platform.Length > 0)
        {
            if (_platform.Equals("Windows", StringComparison.OrdinalIgnoreCase) ||
                _platform.Equals("macOS", StringComparison.OrdinalIgnoreCase) ||
                _platform.Equals("Linux", StringComparison.OrdinalIgnoreCase) ||
                _platform.Equals("Chrome OS", StringComparison.OrdinalIgnoreCase) ||
                _platform.Equals("Chromium OS", StringComparison.OrdinalIgnoreCase))
            {
                deviceType = DeviceType.Desktop;
            }
            else if (_isMobile)
            {
                deviceType = DeviceType.Smartphone;
            }
        }
    }

    private static OsFamily MapPlatformToOsFamily(ReadOnlySpan<char> platform)
    {
        if (platform.Equals("Windows", StringComparison.OrdinalIgnoreCase)) return OsFamily.Windows;
        if (platform.Equals("macOS", StringComparison.OrdinalIgnoreCase)) return OsFamily.MacOS;
        if (platform.Equals("Android", StringComparison.OrdinalIgnoreCase)) return OsFamily.Android;
        if (platform.Equals("iOS", StringComparison.OrdinalIgnoreCase)) return OsFamily.iOS;
        if (platform.Equals("Linux", StringComparison.OrdinalIgnoreCase)) return OsFamily.Linux;
        if (platform.Equals("Chrome OS", StringComparison.OrdinalIgnoreCase)) return OsFamily.ChromeOS;
        if (platform.Equals("Chromium OS", StringComparison.OrdinalIgnoreCase)) return OsFamily.ChromeOS;
        return OsFamily.Unknown;
    }

    private static ReadOnlySpan<char> StripQuotes(ReadOnlySpan<char> value)
    {
        if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
            return value[1..^1];
        return value;
    }
}
