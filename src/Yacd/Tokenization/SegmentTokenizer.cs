using System.Buffers;

namespace Yacd.Tokenization;

public ref struct SegmentTokenizer
{
    private static readonly SearchValues<char> s_productDelimiters = SearchValues.Create("/([");

    private ReadOnlySpan<char> _buffer;
    private UserAgentSegment _current;
    private int _count;

    public SegmentTokenizer(ReadOnlySpan<char> userAgent)
    {
        _buffer = userAgent;
        _current = default;
        _count = 0;
    }

    public SegmentTokenizer GetEnumerator() => this;

    public readonly UserAgentSegment Current => _current;

    public bool MoveNext()
    {
        if (_buffer.Length == 0 || _count >= 16)
            return false;

        var mode = 0;
        ReadOnlySpan<char> product = default;

        // Mode 0: scan for product delimiter ('/', '(', '[')
        int delimIdx = _buffer.IndexOfAny(s_productDelimiters);
        if (delimIdx >= 0)
        {
            char delim = _buffer[delimIdx];
            product = _buffer[..delimIdx];
            _buffer = _buffer[delimIdx..];
            mode = delim == '/' ? 1 : 2;
        }

        // If no delimiter found, entire remaining buffer is the product
        if (mode == 0)
        {
            _current = new UserAgentSegment(_buffer, default);
            _buffer = default;
            _count++;
            return true;
        }

        // Mode 1: read version (trim leading '/' and spaces, read until space)
        ReadOnlySpan<char> version = default;
        if (mode == 1)
        {
            _buffer = _buffer.TrimStart('/');
            _buffer = _buffer.TrimStart(' ');

            int spaceIdx = _buffer.IndexOf(' ');
            if (spaceIdx >= 0)
            {
                version = _buffer[..spaceIdx];
                _buffer = _buffer[(spaceIdx + 1)..];
                mode = 2;
            }
            else
            {
                // Rest of buffer is the version, no comments
                version = _buffer;
                _buffer = default;
                _current = new UserAgentSegment(product, version);
                _count++;
                return true;
            }
        }

        // Mode 2: try to extract raw comments
        _buffer = _buffer.TrimStart(' ');
        if (_buffer.Length == 0)
        {
            _current = new UserAgentSegment(product, version);
            _count++;
            return true;
        }

        ReadOnlySpan<char> rawComments = GetInner('(', ')', _buffer);
        if (rawComments.Length == 0)
            rawComments = GetInner('[', ']', _buffer);

        if (rawComments.Length == 0)
        {
            _current = new UserAgentSegment(product, version);
            _count++;
            return true;
        }

        // Advance past the comment block: inner length + 2 for open/close chars
        _buffer = _buffer[(rawComments.Length + 2)..];
        if (_buffer.Length > 0 && _buffer[0] == ' ')
            _buffer = _buffer[1..];

        _current = new UserAgentSegment(product, version, rawComments);
        _count++;
        return true;
    }

    private static ReadOnlySpan<char> GetInner(char openChar, char closeChar, ReadOnlySpan<char> buffer)
    {
        if (buffer.Length == 0 || buffer[0] != openChar)
            return default;

        int depth = 1;
        for (int i = 1; i < buffer.Length; i++)
        {
            if (buffer[i] == openChar)
                depth++;
            else if (buffer[i] == closeChar)
                depth--;

            if (depth == 0)
                return buffer[1..i];
        }

        return default;
    }
}
