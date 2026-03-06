using CommunityToolkit.HighPerformance;

namespace Yacd.Helpers;

internal static class VersionParser
{
    public static void Parse(ReadOnlySpan<char> raw, char delimiter, out int major, out int minor, out int patch)
    {
        int i = 0;
        major = minor = patch = 0;
        foreach (var part in raw.Tokenize(delimiter))
        {
            switch (i++)
            {
                case 0: int.TryParse(part, out major); break;
                case 1: int.TryParse(part, out minor); break;
                case 2: int.TryParse(part, out patch); break;
            }
            if (i > 2) break;
        }
    }

    public static bool IsVersionString(ReadOnlySpan<char> token, char delimiter)
    {
        if (token.Length == 0) return false;
        for (int i = 0; i < token.Length; i++)
            if (!char.IsDigit(token[i]) && token[i] != delimiter)
                return false;
        return true;
    }
}
