namespace Yacd;

public interface IUserAgentParser
{
    UserAgentInfo Parse(ReadOnlySpan<char> userAgent);
    UserAgentInfo Parse(ReadOnlySpan<char> userAgent, scoped in ClientHints hints);
}
