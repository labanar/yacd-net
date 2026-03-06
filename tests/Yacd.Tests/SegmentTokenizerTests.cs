using Yacd.Tokenization;
using Xunit;

namespace Yacd.Tests;

public class SegmentTokenizerTests
{
    [Fact]
    public void StandardChromeUserAgent()
    {
        var ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        var segments = new List<(string Product, string Version, string Comments)>();

        foreach (var seg in new SegmentTokenizer(ua))
        {
            segments.Add((seg.Product.ToString(), seg.Version.ToString(), seg.RawComments.ToString()));
        }

        Assert.True(segments.Count >= 4);
        Assert.Equal("Mozilla", segments[0].Product);
        Assert.Equal("5.0", segments[0].Version);
        Assert.Contains("Windows NT 10.0", segments[0].Comments);
    }

    [Fact]
    public void EmptyInput()
    {
        int count = 0;
        foreach (var _ in new SegmentTokenizer(""))
            count++;
        Assert.Equal(0, count);
    }

    [Fact]
    public void ProductOnly()
    {
        var segments = new List<string>();
        foreach (var seg in new SegmentTokenizer("SomeProduct"))
            segments.Add(seg.Product.ToString());

        Assert.Single(segments);
        Assert.Equal("SomeProduct", segments[0]);
    }

    [Fact]
    public void RespectsSixteenSegmentCap()
    {
        // Create a UA with many segments
        var ua = string.Join(" ", Enumerable.Range(0, 20).Select(i => $"Product{i}/1.0"));
        int count = 0;
        foreach (var _ in new SegmentTokenizer(ua))
            count++;
        Assert.Equal(16, count);
    }
}
