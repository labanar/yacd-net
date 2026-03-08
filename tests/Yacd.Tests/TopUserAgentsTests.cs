using System.Net.Http;
using System.Text.Json;
using Xunit;
using Xunit.Abstractions;

namespace Yacd.Tests;

public class TopUserAgentsTests
{
    private readonly UserAgentParser _parser = UserAgentParser.Instance;
    private readonly ITestOutputHelper _output;

    private static readonly Lazy<string[]> s_userAgents = new(() =>
    {
        using var client = new HttpClient();
        var json = client.GetStringAsync(
            "https://raw.githubusercontent.com/microlinkhq/top-user-agents/master/src/index.json")
            .GetAwaiter().GetResult();
        return JsonSerializer.Deserialize<string[]>(json)!;
    });

    public TopUserAgentsTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void AllUserAgentsParseWithoutException()
    {
        foreach (var ua in s_userAgents.Value)
        {
            var exception = Record.Exception(() => _parser.Parse(ua));
            Assert.Null(exception);
        }

        _output.WriteLine($"Parsed {s_userAgents.Value.Length} user agents without exceptions");
    }

    [Fact]
    public void AllUserAgentsDetectBrowser()
    {
        int detected = 0, total = 0;
        foreach (var ua in s_userAgents.Value)
        {
            total++;
            var result = _parser.Parse(ua);
            if (!result.BrowserName.IsEmpty)
                detected++;
            else
                _output.WriteLine($"NO BROWSER: {ua[..Math.Min(120, ua.Length)]}");
        }

        double pct = 100.0 * detected / total;
        _output.WriteLine($"Browser detected: {detected}/{total} ({pct:F1}%)");
        Assert.True(pct >= 80.0, $"Browser detection too low: {pct:F1}%");
    }

    [Fact]
    public void AllUserAgentsDetectOs()
    {
        int detected = 0, total = 0;
        foreach (var ua in s_userAgents.Value)
        {
            total++;
            var result = _parser.Parse(ua);
            if (result.OsFamily != OsFamily.Unknown)
                detected++;
            else
                _output.WriteLine($"NO OS: {ua[..Math.Min(120, ua.Length)]}");
        }

        double pct = 100.0 * detected / total;
        _output.WriteLine($"OS detected: {detected}/{total} ({pct:F1}%)");
        Assert.True(pct >= 80.0, $"OS detection too low: {pct:F1}%");
    }

    [Fact]
    public void ChromeUserAgentsDetectedAsChrome()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            // Plain Chrome UAs: contain "Chrome/" but not Edge, OPR, Electron, Samsung, etc.
            if (!ua.Contains("Chrome/") ||
                ua.Contains("Edg/") || ua.Contains("EdgA/") || ua.Contains("EdgiOS/") ||
                ua.Contains("OPR/") || ua.Contains("Electron/") ||
                ua.Contains("SamsungBrowser/") || ua.Contains("YaBrowser/") ||
                ua.Contains("CriOS/") || ua.Contains("musical_ly") ||
                ua.Contains("tikplays") || ua.Contains("stucco") ||
                ua.Contains("obsidian") || ua.Contains("Antigravity") ||
                ua.Contains("Claude/") || ua.Contains("TikTokLIVE") ||
                ua.Contains("Figma/"))
                continue;

            var result = _parser.Parse(ua);
            if (result.BrowserName.SequenceEqual("Chrome"))
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Chrome: got={new string(result.BrowserName)} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Chrome detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Chrome detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void FirefoxUserAgentsDetectedAsFirefox()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("Firefox/") || ua.Contains("Seamonkey"))
                continue;

            var result = _parser.Parse(ua);
            if (result.BrowserName.SequenceEqual("Firefox"))
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Firefox: got={new string(result.BrowserName)} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Firefox detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Firefox detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void SafariUserAgentsDetectedAsSafari()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            // Real Safari: has "Version/" + "Safari/" but NOT Chrome/Firefox/etc.
            if (!ua.Contains("Version/") || !ua.Contains("Safari/") ||
                ua.Contains("Chrome/") || ua.Contains("Firefox/") ||
                ua.Contains("Edg/") || ua.Contains("EdgA/") || ua.Contains("EdgiOS/") ||
                ua.Contains("musical_ly") || ua.Contains("CriOS/"))
                continue;

            var result = _parser.Parse(ua);
            if (result.BrowserName.SequenceEqual("Safari"))
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Safari: got={new string(result.BrowserName)} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Safari detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Safari detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void EdgeUserAgentsDetectedAsEdge()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("Edg/") && !ua.Contains("EdgA/") && !ua.Contains("EdgiOS/"))
                continue;

            var result = _parser.Parse(ua);
            if (result.BrowserName.SequenceEqual("Edge"))
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Edge: got={new string(result.BrowserName)} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Edge detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Edge detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void OperaUserAgentsDetectedAsOpera()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("OPR/"))
                continue;

            var result = _parser.Parse(ua);
            if (result.BrowserName.SequenceEqual("Opera"))
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Opera: got={new string(result.BrowserName)} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Opera detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Opera detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void WindowsUserAgentsDetectWindowsOs()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("Windows NT"))
                continue;

            var result = _parser.Parse(ua);
            if (result.OsFamily == OsFamily.Windows)
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Windows: got={result.OsFamily} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Windows OS detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Windows OS detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void MacUserAgentsDetectMacOs()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("Macintosh") && !ua.Contains("Mac OS X"))
                continue;
            // Skip iPhone/iPad UAs that mention Mac OS X
            if (ua.Contains("iPhone") || ua.Contains("iPad"))
                continue;
            // Safari Version/20+ on Macintosh 10_15_7 is used by iPad desktop-mode UAs.
            if (IsLikelyMacStyleIpadUa(ua))
                continue;

            var result = _parser.Parse(ua);
            if (result.OsFamily == OsFamily.MacOS)
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED MacOS: got={result.OsFamily} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"MacOS detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"MacOS detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void AndroidUserAgentsDetectAndroidOs()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("Android"))
                continue;

            var result = _parser.Parse(ua);
            if (result.OsFamily == OsFamily.Android)
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED Android: got={result.OsFamily} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Android OS detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Android OS detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void IPhoneUserAgentsDetectIOs()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("iPhone"))
                continue;

            var result = _parser.Parse(ua);
            if (result.OsFamily == OsFamily.iOS)
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED iOS: got={result.OsFamily} UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"iOS detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"iOS detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void ExplicitIpadUaDetectsIpadOs()
    {
        var ua = "Mozilla/5.0 (iPad; CPU OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.iPadOS, result.OsFamily);
        Assert.Equal(DeviceType.Tablet, result.DeviceType);
    }

    [Fact]
    public void IPhoneUaRemainsIosNotIpadOs()
    {
        var ua = "Mozilla/5.0 (iPhone; CPU iPhone OS 17_1_2 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.iOS, result.OsFamily);
        Assert.NotEqual(OsFamily.iPadOS, result.OsFamily);
    }

    [Fact]
    public void IPhoneUaWithVersion26RemainsIosNotIpadOs()
    {
        var ua = "Mozilla/5.0 (iPhone; CPU iPhone OS 18_7 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/26.2 Mobile/15E148 Safari/604.1";
        var result = _parser.Parse(ua);

        Assert.Equal(OsFamily.iOS, result.OsFamily);
        Assert.NotEqual(OsFamily.iPadOS, result.OsFamily);
    }

    [Fact]
    public void MobileUserAgentsDetectedAsMobile()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            // UAs with "Mobile" token should be detected as mobile
            if (!ua.Contains(" Mobile") && !ua.Contains(" Mobile/"))
                continue;
            // Skip desktop-class UAs that happen to contain Mobile in an app name
            if (ua.Contains("Macintosh") || ua.Contains("Windows NT"))
                continue;

            var result = _parser.Parse(ua);
            if (result.IsMobile)
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED mobile=true: UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Mobile detection: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Mobile detection failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void DesktopUserAgentsNotMobile()
    {
        int passed = 0, failed = 0;
        foreach (var ua in s_userAgents.Value)
        {
            if (!ua.Contains("Windows NT") && !ua.Contains("Macintosh") &&
                !ua.Contains("X11;") && !ua.Contains("CrOS"))
                continue;
            // Skip if it also looks mobile
            if (ua.Contains("Mobile") || ua.Contains("Android") || ua.Contains("iPhone"))
                continue;

            var result = _parser.Parse(ua);
            if (!result.IsMobile)
                passed++;
            else
            {
                failed++;
                if (failed <= 5)
                    _output.WriteLine($"EXPECTED mobile=false: UA={ua[..Math.Min(120, ua.Length)]}");
            }
        }

        _output.WriteLine($"Desktop not-mobile: {passed}/{passed + failed} passed");
        Assert.True(failed == 0, $"Desktop not-mobile failed for {failed}/{passed + failed} UAs");
    }

    [Fact]
    public void Summary()
    {
        int browserDetected = 0, osDetected = 0, mobileCorrect = 0;
        int total = s_userAgents.Value.Length;

        foreach (var ua in s_userAgents.Value)
        {
            var result = _parser.Parse(ua);

            if (!result.BrowserName.IsEmpty) browserDetected++;
            if (result.OsFamily != OsFamily.Unknown) osDetected++;

            bool hasMobileToken = ua.Contains(" Mobile") && !ua.Contains("Macintosh") && !ua.Contains("Windows NT");
            bool isDesktop = (ua.Contains("Windows NT") || ua.Contains("Macintosh") || ua.Contains("X11;")) &&
                             !ua.Contains("Mobile") && !ua.Contains("Android");

            if ((hasMobileToken && result.IsMobile) || (isDesktop && !result.IsMobile) ||
                (!hasMobileToken && !isDesktop))
                mobileCorrect++;
        }

        _output.WriteLine($"=== Top User Agents Summary ({total} UAs) ===");
        _output.WriteLine($"  Browser:  {browserDetected}/{total} ({100.0 * browserDetected / total:F1}%)");
        _output.WriteLine($"  OS:       {osDetected}/{total} ({100.0 * osDetected / total:F1}%)");
        _output.WriteLine($"  Mobile:   {mobileCorrect}/{total} ({100.0 * mobileCorrect / total:F1}%)");
    }

    private static bool IsLikelyMacStyleIpadUa(string ua)
    {
        if (!ua.Contains("Macintosh") || !ua.Contains("Version/"))
            return false;
        return TryGetSafariVersionMajor(ua, out int major) && major >= 20;
    }

    private static bool TryGetSafariVersionMajor(string ua, out int major)
    {
        major = 0;
        const string marker = "Version/";
        int idx = ua.IndexOf(marker, StringComparison.Ordinal);
        if (idx < 0) return false;
        idx += marker.Length;

        int end = idx;
        while (end < ua.Length && char.IsDigit(ua[end]))
            end++;

        return end > idx && int.TryParse(ua.AsSpan(idx, end - idx), out major);
    }
}
