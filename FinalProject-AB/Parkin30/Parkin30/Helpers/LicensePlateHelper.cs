namespace Parkin30.Helpers;

// מביא כל לוחית רישוי לצורה אחידה, כדי ש-1234567 ו-12-345-67 ייחשבו לאותו רכב
public static class LicensePlateHelper
{
    // מחזירה true אם הלוחית תקינה (7 או 8 ספרות), ואת הלוחית עם מקפים ב-normalized
    public static bool TryNormalize(string? input, out string normalized)
    {
        normalized = string.Empty;

        string digits = (input ?? string.Empty).Replace("-", "").Replace(" ", "");
        if (!digits.All(char.IsAsciiDigit))
            return false;

        if (digits.Length == 7)
            normalized = $"{digits[..2]}-{digits[2..5]}-{digits[5..]}";
        else if (digits.Length == 8)
            normalized = $"{digits[..3]}-{digits[3..5]}-{digits[5..]}";
        else
            return false;

        return true;
    }
}
