namespace Yacd.Tokenization;

public readonly ref struct UserAgentSegment
{
    public readonly ReadOnlySpan<char> Product;
    public readonly ReadOnlySpan<char> Version;
    public readonly ReadOnlySpan<char> RawComments;

    public UserAgentSegment(ReadOnlySpan<char> product, ReadOnlySpan<char> version, ReadOnlySpan<char> rawComments = default)
    {
        Product = product;
        Version = version;
        RawComments = rawComments;
    }
}
