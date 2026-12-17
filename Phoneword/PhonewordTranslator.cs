using System.Text;

namespace Phoneword;

public static class PhonewordTranslator
{
    private static readonly string[] KeypadLetters =
    [
        "ABC", "DEF", "GHI", "JKL", "MNO", "PQRS", "TUV", "WXYZ"
    ];

    public static string? ToNumber(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var number = new StringBuilder(raw.Length);
        foreach (char character in raw.ToUpperInvariant())
        {
            if (" -0123456789".Contains(character))
            {
                number.Append(character);
                continue;
            }

            int keyIndex = Array.FindIndex(KeypadLetters, letters => letters.Contains(character));
            if (keyIndex < 0)
                return null;

            number.Append((char)('2' + keyIndex));
        }

        return number.ToString();
    }
}
