using Yacd.Tokenization;

namespace Yacd.Detection;

internal ref struct ClientTypeDetector
{
    private ReadOnlySpan<char> _clientType;
    private ReadOnlySpan<char> _mobileId;
    private ReadOnlySpan<char> _webViewId;

    // Called per segment - product-level detection
    public void ProcessSegment(in UserAgentSegment segment)
    {
        var product = segment.Product;

        if (_clientType.Length == 0)
        {
            if (product.StartsWith("musical_ly"))
                _clientType = "TikTok";
            else if (product.StartsWith("Instagram"))
                _clientType = "Instagram";
        }

        // Webview detection from product
        if (_webViewId.Length == 0 && product.Contains("Webview", StringComparison.OrdinalIgnoreCase))
            _webViewId = product;

        // Mobile detection from product
        if (_mobileId.Length == 0 && product.Contains("Mobi", StringComparison.OrdinalIgnoreCase))
            _mobileId = product;
    }

    // Called per comment token
    public void ProcessToken(ReadOnlySpan<char> token)
    {
        // Webview: "wv" or contains "Webview"
        if (_webViewId.Length == 0)
        {
            if (token.Equals("wv", StringComparison.OrdinalIgnoreCase))
            {
                _webViewId = token;
            }
            else if (token.Contains("Webview", StringComparison.OrdinalIgnoreCase))
            {
                _webViewId = token;
            }
        }

        // Facebook: FB_IAB, FBAN, FBDV
        if (_clientType.Length == 0)
        {
            if (token.StartsWith("FB_IAB", StringComparison.OrdinalIgnoreCase) ||
                token.StartsWith("FBAN", StringComparison.OrdinalIgnoreCase) ||
                token.StartsWith("FBDV", StringComparison.OrdinalIgnoreCase))
            {
                _clientType = "Facebook";
            }
        }

        // Mobile: Mobi
        if (_mobileId.Length == 0 && token.Contains("Mobi", StringComparison.OrdinalIgnoreCase))
            _mobileId = token;

        // Tablet detection via token
        // (Tablet sets mobile too, matching Detecto behavior)
        if (token.Contains("Tablet", StringComparison.OrdinalIgnoreCase))
            _mobileId = token;
    }

    public readonly void Resolve(out ReadOnlySpan<char> clientType, out bool isMobile, out bool isWebView)
    {
        isWebView = _webViewId.Length > 0;
        isMobile = _mobileId.Length > 0;

        if (_clientType.Length > 0)
            clientType = _clientType;
        else if (isWebView)
            clientType = "Webview";
        else
            clientType = "Browser";
    }
}
