using Yacd;
using Yacd.Lookups;
using Yacd.Tokenization;

namespace Yacd.Detection;

internal ref struct DeviceDetector
{
    private ReadOnlySpan<char> _brand;
    private ReadOnlySpan<char> _model;
    private ReadOnlySpan<char> _name;
    private DeviceType _type;

    // Called for each semicolon-delimited comment token
    public void ProcessToken(ReadOnlySpan<char> token)
    {
        // --- Special device type detection (always runs, can override) ---

        // Consoles
        if (token.StartsWith("PlayStation", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Sony";
            _type = DeviceType.Console;
            // Extract model: "PlayStation 5/10.00" → "PlayStation 5", "PlayStation 4" → "PlayStation 4"
            var slash = token.IndexOf('/');
            _name = slash >= 0 ? token[..slash] : token;
            return;
        }
        if (token.StartsWith("Xbox", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Microsoft";
            _type = DeviceType.Console;
            _name = token; // "Xbox One", "Xbox Series X", etc.
            return;
        }
        if (token.StartsWith("Nintendo", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Nintendo";
            _type = DeviceType.Console;
            // "Nintendo Switch" → keep full token, trim sub-parts like "; WifiWebAuthApplet"
            _name = token;
            return;
        }

        // Smart TVs (from comment tokens)
        if (token.Equals("SMART-TV", StringComparison.OrdinalIgnoreCase) ||
            token.Equals("SmartTV", StringComparison.OrdinalIgnoreCase))
        {
            if (_type == DeviceType.Unknown) _type = DeviceType.TV;
            return;
        }
        if (token.Contains("BRAVIA", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Sony";
            _name = token;
            _type = DeviceType.TV;
            return;
        }
        if (token.Contains("SHIELD Android TV", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Nvidia";
            _name = "Shield Android TV";
            _type = DeviceType.TV;
            return;
        }
        // Fire TV devices: model codes starting with AFT (AFTS, AFTT, AFTMM, AFTB, etc.)
        if (token.StartsWith("AFT", StringComparison.OrdinalIgnoreCase) && token.Length >= 4 &&
            char.IsAsciiLetterUpper(token[3]))
        {
            _brand = "Amazon";
            _name = "Fire TV";
            _model = token;
            _type = DeviceType.TV;
            return;
        }

        // Smart appliances (Samsung Family Hub fridge)
        if (token.Contains("Family Hub", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Samsung";
            _name = "Family Hub";
            _type = DeviceType.SmartAppliance;
            return;
        }

        // --- Standard model lookup ---
        if (_model.Length > 0) return; // already resolved

        // Facebook/Messenger in-app UAs carry the device in a bracketed comment:
        // "[FBAN/FBIOS;...;FBDV/iPhone18,4;...]" → look up "iPhone18,4"
        if (token.StartsWith("FBDV/", StringComparison.Ordinal))
            token = token[5..];

        // Try Android lookup first (more entries, more likely)
        if (AndroidDeviceLookup.TryGetDevice(token, out var androidEntry))
        {
            _brand = androidEntry.Brand;
            _name = androidEntry.Name;
            _model = token;
            _type = _name.Contains("Tab", StringComparison.OrdinalIgnoreCase) ? DeviceType.Tablet : DeviceType.Smartphone;
            return;
        }

        // Then Apple lookup
        if (AppleDeviceLookup.TryGetDevice(token, out var appleEntry))
        {
            _brand = "Apple";
            _name = appleEntry.Name;
            _model = token;
            _type = _name.Contains("pad", StringComparison.OrdinalIgnoreCase) ? DeviceType.Tablet : DeviceType.Smartphone;
        }
    }

    // Called per segment to extract device info from product tokens
    public void ProcessSegment(in UserAgentSegment segment)
    {
        var product = segment.Product;

        // Tesla: "Tesla/2022.8.2-..."
        if (product.StartsWith("Tesla", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Tesla";
            _name = "Tesla";
            _type = DeviceType.Car;
            return;
        }

        // Apple TV: "AppleCoreMedia/..." or "AppleTV..."
        if (product.StartsWith("AppleTV", StringComparison.OrdinalIgnoreCase) ||
            (product.StartsWith("AppleCoreMedia", StringComparison.OrdinalIgnoreCase) &&
             segment.RawComments.Contains("Apple TV", StringComparison.OrdinalIgnoreCase)))
        {
            _brand = "Apple";
            _name = "Apple TV";
            _type = DeviceType.TV;
            return;
        }

        // Chromecast: "CrKey/..."
        if (product.StartsWith("CrKey", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Google";
            _name = "Chromecast";
            _type = DeviceType.TV;
            return;
        }

        // Roku: "Roku/DVP-..." or product contains Roku
        if (product.StartsWith("Roku", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Roku";
            _name = "Roku";
            _type = DeviceType.TV;
            return;
        }

        // Vizio SmartCast: product contains "VIZIO SmartCast"
        if (product.Contains("VIZIO", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Vizio";
            _name = "SmartCast";
            _type = DeviceType.TV;
            return;
        }

        // Samsung TV browser product: "SamsungBrowser" with "TV" in product chain
        if (product.Equals("TV", StringComparison.OrdinalIgnoreCase))
        {
            if (_type == DeviceType.Unknown) _type = DeviceType.TV;
            return;
        }

        // Nintendo browser: "NintendoBrowser/..."
        if (product.StartsWith("NintendoBrowser", StringComparison.OrdinalIgnoreCase))
        {
            if (_brand.Length == 0) _brand = "Nintendo";
            if (_type == DeviceType.Unknown) _type = DeviceType.Console;
            return;
        }

        // Silk browser on Fire TV (if not already detected via AFT* token)
        if (product.StartsWith("Silk", StringComparison.OrdinalIgnoreCase))
        {
            if (_type == DeviceType.Unknown || _type == DeviceType.TV)
            {
                if (_brand.Length == 0) _brand = "Amazon";
                if (_type == DeviceType.Unknown) _type = DeviceType.TV;
            }
            return;
        }

        if (_model.Length > 0) return;

        // Check for FBDV in product (e.g., "FBDV/iPhone12,3")
        if (product.StartsWith("FBDV", StringComparison.OrdinalIgnoreCase))
        {
            var buff = segment.Version;
            if (buff.Length == 0) return;

            // Try to read up to ';'
            var semiIdx = buff.IndexOf(';');
            var deviceModel = semiIdx >= 0 ? buff[..semiIdx] : buff;

            if (deviceModel.Length == 0) return;

            if (AppleDeviceLookup.TryGetDevice(deviceModel, out var appleEntry))
            {
                _name = appleEntry.Name;
                _model = deviceModel;
                _brand = "Apple";
                _type = _name.Contains("pad", StringComparison.OrdinalIgnoreCase) ? DeviceType.Tablet : DeviceType.Smartphone;
            }
        }
    }

    // Set device type from OS detection if not yet set
    public void SetTypeFromOs(DeviceType osDeviceType)
    {
        if (_type == DeviceType.Unknown && osDeviceType != DeviceType.Unknown)
            _type = osDeviceType;
    }

    // Set device info from OS detection (iPhone/iPad brand+name)
    public void SetFromOsHint(ReadOnlySpan<char> iosIdentifier)
    {
        if (_brand.Length > 0) return;

        if (iosIdentifier.Equals("iPhone", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Apple";
            if (_name.Length == 0) _name = "iPhone";
            if (_type == DeviceType.Unknown) _type = DeviceType.Smartphone;
        }
        else if (iosIdentifier.Equals("iPad", StringComparison.OrdinalIgnoreCase))
        {
            _brand = "Apple";
            if (_name.Length == 0) _name = "iPad";
            if (_type == DeviceType.Unknown) _type = DeviceType.Tablet;
        }
    }

    public void SetDefaultAndroidType(bool isMobile)
    {
        if (_type == DeviceType.Unknown)
            _type = isMobile ? DeviceType.Smartphone : DeviceType.Tablet;
    }

    public void SetMacBrand()
    {
        if (_brand.Length == 0)
            _brand = "Apple";
    }

    public readonly void Resolve(out ReadOnlySpan<char> brand, out ReadOnlySpan<char> model, out ReadOnlySpan<char> name, out DeviceType type)
    {
        brand = _brand;
        model = _model;
        name = _name;
        type = _type;
    }
}
