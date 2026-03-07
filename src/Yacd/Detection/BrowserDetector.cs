using Yacd;
using Yacd.Tokenization;

namespace Yacd.Detection;

internal ref struct BrowserDetector
{
    // Store name+version spans for each browser
    private ReadOnlySpan<char> _edgeName, _edgeVersion;
    private ReadOnlySpan<char> _safariName, _safariVersion;
    private ReadOnlySpan<char> _seamonkeyName, _seamonkeyVersion;
    private ReadOnlySpan<char> _operaName, _operaVersion;
    private ReadOnlySpan<char> _firefoxName, _firefoxVersion;
    private ReadOnlySpan<char> _chromeName, _chromeVersion;
    private ReadOnlySpan<char> _chromiumName, _chromiumVersion;

    // Edge can override OS family
    public OsFamily EdgeOsOverride;

    public void ProcessSegment(in UserAgentSegment segment)
    {
        var product = segment.Product;
        var version = segment.Version;

        // Edge variants
        if (_edgeName.Length == 0)
        {
            if (product.Equals("Edge", StringComparison.OrdinalIgnoreCase) ||
                product.Equals("Edg", StringComparison.OrdinalIgnoreCase))
            {
                _edgeName = product;
                _edgeVersion = version;
                return;
            }
            if (product.Equals("EdgiOs", StringComparison.OrdinalIgnoreCase))
            {
                _edgeName = product;
                _edgeVersion = version;
                EdgeOsOverride = OsFamily.iOS;
                return;
            }
            if (product.Equals("EdgA", StringComparison.OrdinalIgnoreCase))
            {
                _edgeName = product;
                _edgeVersion = version;
                EdgeOsOverride = OsFamily.Android;
                return;
            }
        }

        // Firefox variants
        if (_firefoxName.Length == 0 &&
            (product.Equals("Firefox", StringComparison.OrdinalIgnoreCase) ||
             product.Equals("FxiOS", StringComparison.OrdinalIgnoreCase)))
        {
            _firefoxName = product;
            _firefoxVersion = version;
            return;
        }

        // Chrome (exact match)
        if (_chromeName.Length == 0 && product.Equals("Chrome", StringComparison.OrdinalIgnoreCase))
        {
            _chromeName = product;
            _chromeVersion = version;
            return;
        }

        // Chromium (contains)
        if (_chromiumName.Length == 0 && product.Contains("Chromium", StringComparison.OrdinalIgnoreCase))
        {
            _chromiumName = product;
            _chromiumVersion = version;
            return;
        }

        // Safari (contains)
        if (_safariName.Length == 0 && product.Contains("Safari", StringComparison.OrdinalIgnoreCase))
        {
            _safariName = product;
            _safariVersion = version;
            return;
        }

        // Opera (contains OPR or Opera)
        if (_operaName.Length == 0 &&
            (product.Contains("OPR", StringComparison.OrdinalIgnoreCase) ||
             product.Contains("Opera", StringComparison.OrdinalIgnoreCase)))
        {
            _operaName = product;
            _operaVersion = version;
            return;
        }

        // SeaMonkey (contains)
        if (_seamonkeyName.Length == 0 && product.Contains("Seamonkey", StringComparison.OrdinalIgnoreCase))
        {
            _seamonkeyName = product;
            _seamonkeyVersion = version;
        }
    }

    public readonly void Resolve(out ReadOnlySpan<char> name, out ReadOnlySpan<char> version)
    {
        bool isEdge = _edgeName.Length > 0;
        bool isSafari = _safariName.Length > 0 && _chromeName.Length == 0 && _chromiumName.Length == 0 && _firefoxName.Length == 0;
        bool isSeamonkey = _seamonkeyName.Length > 0;
        bool isOpera = _operaName.Length > 0;
        bool isFirefox = _firefoxName.Length > 0 && _seamonkeyName.Length == 0;
        bool isChrome = _chromeName.Length > 0 && _chromiumName.Length == 0;
        bool isChromium = _chromiumName.Length > 0;

        if (isEdge) { name = "Edge"; version = _edgeVersion; }
        else if (isSafari) { name = "Safari"; version = _safariVersion; }
        else if (isSeamonkey) { name = "Seamonkey"; version = _seamonkeyVersion; }
        else if (isOpera) { name = "Opera"; version = _operaVersion; }
        else if (isFirefox) { name = "Firefox"; version = _firefoxVersion; }
        else if (isChrome) { name = "Chrome"; version = _chromeVersion; }
        else if (isChromium) { name = "Chromium"; version = _chromiumVersion; }
        else { name = default; version = default; }
    }
}
