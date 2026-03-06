using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using DeviceDetectorNET;
using DeviceDetectorNET.Cache;
using Yacd;

BenchmarkRunner.Run<ParseBenchmark>();

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
[HideColumns(Column.Error, Column.StdDev, Column.Median, Column.RatioSD)]
public class ParseBenchmark
{
    private readonly UserAgentParser _parser = UserAgentParser.Instance;
    private DictionaryCache _ddCache = null!;

    private static readonly string[] UserAgents =
    [
        // Desktop browsers
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.2 Safari/605.1.15",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:121.0) Gecko/20100101 Firefox/121.0",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0",

        // Mobile browsers
        "Mozilla/5.0 (iPhone; CPU iPhone OS 17_1_2 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1",
        "Mozilla/5.0 (Linux; Android 13; SM-S918B) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36",
        "Mozilla/5.0 (Linux; Android 14; Pixel 8 Pro) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36",
        "Mozilla/5.0 (iPad; CPU OS 17_1_2 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1",

        // Bots
        "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)",
        "Mozilla/5.0 (compatible; bingbot/2.0; +http://www.bing.com/bingbot.htm)",
    ];

    [GlobalSetup]
    public void Setup()
    {
        // Warm up DeviceDetector so YAML/regex rules are loaded once (not measured).
        var warmup = new DeviceDetector(UserAgents[0]);
        warmup.Parse();

        // Pre-prime the cache with all benchmark UAs for the cached variant.
        _ddCache = new DictionaryCache();
        foreach (var ua in UserAgents)
        {
            var dd = new DeviceDetector(ua);
            dd.SetCache(_ddCache);
            dd.Parse();
        }
    }

    // --- Single parse ---

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Single")]
    public UserAgentInfo Yacd_Single() => _parser.Parse(UserAgents[0]);

    [Benchmark]
    [BenchmarkCategory("Single")]
    public string? DeviceDetectorNET_Single()
    {
        var dd = new DeviceDetector(UserAgents[0]);
        dd.Parse();
        return dd.GetClient()?.Match?.Name;
    }

    [Benchmark]
    [BenchmarkCategory("Single")]
    public string? DeviceDetectorNET_Cached_Single()
    {
        var dd = new DeviceDetector(UserAgents[0]);
        dd.SetCache(_ddCache);
        dd.Parse();
        return dd.GetClient()?.Match?.Name;
    }

    // --- Multi parse (10 diverse UAs) ---

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Multi")]
    public int Yacd_Multi()
    {
        var count = 0;
        for (var i = 0; i < UserAgents.Length; i++)
        {
            var result = _parser.Parse(UserAgents[i]);
            if (result.BrowserName.Length > 0) count++;
        }
        return count;
    }

    [Benchmark]
    [BenchmarkCategory("Multi")]
    public int DeviceDetectorNET_Multi()
    {
        var count = 0;
        for (var i = 0; i < UserAgents.Length; i++)
        {
            var dd = new DeviceDetector(UserAgents[i]);
            dd.Parse();
            if (dd.GetClient()?.Match?.Name is { Length: > 0 }) count++;
        }
        return count;
    }

    [Benchmark]
    [BenchmarkCategory("Multi")]
    public int DeviceDetectorNET_Cached_Multi()
    {
        var count = 0;
        for (var i = 0; i < UserAgents.Length; i++)
        {
            var dd = new DeviceDetector(UserAgents[i]);
            dd.SetCache(_ddCache);
            dd.Parse();
            if (dd.GetClient()?.Match?.Name is { Length: > 0 }) count++;
        }
        return count;
    }
}
