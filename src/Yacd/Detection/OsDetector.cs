using Yacd;
using Yacd.Helpers;
using Yacd.Tokenization;

namespace Yacd.Detection;

internal ref struct OsDetector
{
    private ReadOnlySpan<char> _windowsId;
    private ReadOnlySpan<char> _macId;
    private ReadOnlySpan<char> _iosId;
    private ReadOnlySpan<char> _androidId;
    private ReadOnlySpan<char> _linuxId;
    private ReadOnlySpan<char> _tizenId;
    private ReadOnlySpan<char> _webosId;
    private ReadOnlySpan<char> _chromeosId;
    private int _major, _minor, _patch;
    private bool _versionParsed;
    private bool _safariVersionParsed;
    private int _safariMajor, _safariMinor, _safariPatch;
    private bool _forceIpad;

    public DeviceType DeviceType; // set by OS detection (Desktop for Windows/Mac/Linux)
    public ReadOnlySpan<char> IosId => _forceIpad ? "iPad" : _iosId;  // "iPhone" or "iPad" for device hints
    public ReadOnlySpan<char> MacId => _macId;  // "Macintosh" for brand hints

    // Returns true if the token was consumed as an OS/platform identifier (callers should skip device lookup)
    public bool ProcessToken(ReadOnlySpan<char> token)
    {
        // Platform identifiers that are not devices
        if (token.Equals("X11", StringComparison.Ordinal) ||
            token.Equals("compatible", StringComparison.OrdinalIgnoreCase) ||
            token.StartsWith("KHTML", StringComparison.OrdinalIgnoreCase))
            return true;

        // Tizen (check before Linux — Tizen UAs often contain "Linux" too)
        if (_tizenId.Length == 0 && token.StartsWith("Tizen", StringComparison.OrdinalIgnoreCase))
        {
            _tizenId = token;
            DeviceType = DeviceType.TV;
            // Parse version from "Tizen 7.0"
            if (!_versionParsed && token.Length > 5)
            {
                var versionPart = token[5..].TrimStart();
                if (versionPart.Length > 0 && VersionParser.IsVersionString(versionPart, '.'))
                {
                    VersionParser.Parse(versionPart, '.', out _major, out _minor, out _patch);
                    _versionParsed = true;
                }
            }
            return true;
        }

        // webOS / Web0S (check before Linux — webOS UAs contain "Linux/SmartTV")
        if (_webosId.Length == 0 &&
            (token.StartsWith("Web0S", StringComparison.OrdinalIgnoreCase) ||
             token.StartsWith("webOS", StringComparison.OrdinalIgnoreCase)))
        {
            _webosId = token;
            DeviceType = DeviceType.TV;
            return true;
        }

        // ChromeOS: "CrOS x86_64 14541.0.0"
        if (_chromeosId.Length == 0 && token.StartsWith("CrOS", StringComparison.OrdinalIgnoreCase))
        {
            _chromeosId = token;
            DeviceType = DeviceType.Desktop;
            return true;
        }

        // PlayStation and Nintendo: not consumed here — DeviceDetector handles them
        if (token.StartsWith("PlayStation", StringComparison.OrdinalIgnoreCase) ||
            token.StartsWith("Nintendo", StringComparison.OrdinalIgnoreCase))
            return false;

        // Windows
        if (token.StartsWith("Windows", StringComparison.OrdinalIgnoreCase))
        {
            if (_windowsId.Length == 0)
            {
                _windowsId = token;
                DeviceType = DeviceType.Desktop;
            }
            // Parse "Windows NT 10.0" even if Windows was already identified (handles "Windows; U; Windows NT 10.0")
            if (!_versionParsed)
            {
                var ntIdx = token.IndexOf("NT ", StringComparison.OrdinalIgnoreCase);
                if (ntIdx >= 0)
                {
                    var versionPart = token[(ntIdx + 3)..];
                    if (versionPart.Length > 0 && VersionParser.IsVersionString(versionPart, '.'))
                    {
                        VersionParser.Parse(versionPart, '.', out _major, out _minor, out _patch);
                        // Map NT kernel versions to marketing versions
                        (_major, _minor) = (_major, _minor) switch
                        {
                            (5, 0) => (2000, 0),
                            (5, 1) => (0, 0),     // XP
                            (5, 2) => (0, 0),     // XP x64 / Server 2003
                            (6, 0) => (0, 0),     // Vista
                            (6, 1) => (7, 0),
                            (6, 2) => (8, 0),
                            (6, 3) => (8, 1),
                            _ => (_major, _minor),
                        };
                        _patch = 0;
                        _versionParsed = true;
                    }
                }
            }
            return true;
        }
        if (_windowsId.Length == 0 && token.Equals("Win64", StringComparison.OrdinalIgnoreCase))
        {
            _windowsId = token;
            DeviceType = DeviceType.Desktop;
            return true;
        }

        // Linux (only if not yet Windows)
        if (_windowsId.Length == 0 && _linuxId.Length == 0 && token.StartsWith("Linux", StringComparison.OrdinalIgnoreCase))
        {
            _linuxId = token;
            // Only set Desktop if a more specific type (TV, etc.) hasn't been set by Tizen/webOS
            if (DeviceType == DeviceType.Unknown)
                DeviceType = DeviceType.Desktop;
            return true;
        }

        // Macintosh
        if (_macId.Length == 0 && token.Equals("Macintosh", StringComparison.OrdinalIgnoreCase))
        {
            _macId = token;
            DeviceType = DeviceType.Desktop;
            return true;
        }

        // iPhone
        if (_iosId.Length == 0 && token.Equals("iPhone", StringComparison.OrdinalIgnoreCase))
        {
            _iosId = token;
            return true;
        }

        // iPad
        if (_iosId.Length == 0 && token.Equals("iPad", StringComparison.OrdinalIgnoreCase))
        {
            _iosId = token;
            return true;
        }

        // Android (StartsWith to capture "Android 13" etc.)
        if (_androidId.Length == 0 && token.StartsWith("Android", StringComparison.OrdinalIgnoreCase))
        {
            _androidId = token;
            // Android overrides Linux Desktop — Android devices are not desktops
            if (_linuxId.Length > 0)
                DeviceType = DeviceType.Unknown;
            // Parse version from remainder: "Android 13.0.1" -> "13.0.1"
            var versionPart = token.Length > 7 ? token[7..].TrimStart() : default;
            if (versionPart.Length > 0 && VersionParser.IsVersionString(versionPart, '.'))
            {
                VersionParser.Parse(versionPart, '.', out _major, out _minor, out _patch);
                _versionParsed = true;
            }
            return true;
        }

        // iOS/Mac version: numeric string with '_' delimiters (e.g., "17_1_2")
        if (!_versionParsed && (_iosId.Length > 0 || _macId.Length > 0) && VersionParser.IsVersionString(token, '_'))
        {
            VersionParser.Parse(token, '_', out _major, out _minor, out _patch);
            _versionParsed = true;
            return false;
        }

        // Also handle sub-tokens: "like Mac OS X" prefix contains version after it
        // The token might contain space-separated parts like "CPU iPhone OS 17_1_2 like Mac OS X"
        // Those are handled via the comment token splitting - each semicolon-delimited token may contain spaces
        // We need to scan space-delimited sub-tokens for version strings
        if (!_versionParsed && (_iosId.Length > 0 || _macId.Length > 0))
        {
            // Scan for version-like sub-tokens separated by space or /
            var remaining = token;
            while (remaining.Length > 0)
            {
                int delimIdx = remaining.IndexOf(' ');
                if (delimIdx < 0) delimIdx = remaining.IndexOf('/');
                int endIdx = delimIdx < 0 ? remaining.Length : delimIdx;

                var part = remaining[..endIdx];
                if (part.Length > 0 && VersionParser.IsVersionString(part, '_'))
                {
                    VersionParser.Parse(part, '_', out _major, out _minor, out _patch);
                    _versionParsed = true;
                    return false;
                }

                remaining = remaining[endIdx..];
                if (remaining.Length > 0)
                    remaining = remaining[1..]; // skip delimiter
            }
        }

        return false;
    }

    public void ProcessSegment(in UserAgentSegment segment)
    {
        // Safari's Version/x.y carries iPadOS for modern iPad UAs.
        if (segment.Product.Equals("Version", StringComparison.OrdinalIgnoreCase))
        {
            var version = segment.Version;
            if (version.Length > 0 && VersionParser.IsVersionString(version, '.'))
            {
                VersionParser.Parse(version, '.', out _safariMajor, out _safariMinor, out _safariPatch);
                _safariVersionParsed = true;
            }
        }

        if (_forceIpad || !_safariVersionParsed || _safariMajor < 20)
            return;

        bool isExplicitIpad = _iosId.Equals("iPad", StringComparison.OrdinalIgnoreCase);
        bool isMacStyleIpad = _macId.Length > 0;
        bool isIphoneStyleIpad = _iosId.Equals("iPhone", StringComparison.OrdinalIgnoreCase)
                              && _versionParsed
                              && _major < _safariMajor;

        if (isExplicitIpad || isMacStyleIpad || isIphoneStyleIpad)
        {
            _forceIpad = true;
            DeviceType = DeviceType.Tablet;
        }
    }

    public readonly void Resolve(out OsFamily family, out int major, out int minor, out int patch)
    {
        bool isWindows = _windowsId.Length > 0;
        bool isTizen = _tizenId.Length > 0;
        bool isWebos = _webosId.Length > 0;
        bool isChromeOs = _chromeosId.Length > 0;
        bool isMac = _macId.Length > 0 && _windowsId.Length == 0;
        bool isIpad = _forceIpad || _iosId.Equals("iPad", StringComparison.OrdinalIgnoreCase);
        bool isIos = _iosId.Length > 0 && !isIpad;
        bool isAndroid = _androidId.Length > 0;
        bool isLinux = _linuxId.Length > 0 && _macId.Length == 0 && _windowsId.Length == 0;

        family = isTizen ? OsFamily.Tizen :
                 isWebos ? OsFamily.WebOS :
                 isWindows ? OsFamily.Windows :
                 isChromeOs ? OsFamily.ChromeOS :
                 isIpad ? OsFamily.iPadOS :
                 isMac ? OsFamily.MacOS :
                 isIos ? OsFamily.iOS :
                 isAndroid ? OsFamily.Android :
                 isLinux ? OsFamily.Linux :
                 OsFamily.Unknown;

        if (isIpad && _safariVersionParsed)
        {
            major = _safariMajor;
            minor = _safariMinor;
            patch = _safariPatch;
            return;
        }

        major = _major;
        minor = _minor;
        patch = _patch;
    }
}
