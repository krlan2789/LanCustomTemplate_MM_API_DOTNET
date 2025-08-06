using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Core.Utilities;

public static class SlugHelper
{
    public static string ToSlug(string phrase)
    {
        string str = RemoveAccents(phrase).ToLower();
        str = Regex.Replace(str, @"[^a-z0-9\s-]", ""); // Remove invalid characters
        str = Regex.Replace(str, @"\s+", " ").Trim(); // Convert multiple spaces into one space
        return Regex.Replace(str, @"\s", "-"); // Replace space with dash
    }
    
    public static string Create(string phrase, int maxLength = 64)
    {
        string str = RemoveAccents(phrase).ToLower();
        str = Regex.Replace(str, @"[^a-z0-9\s-]", ""); // Remove invalid characters
        str = Regex.Replace(str, @"\s+", " ").Trim(); // Convert multiple spaces into one space
        str = str[..(str.Length <= maxLength ? str.Length : maxLength)].Trim(); // Cut to maxLength chars
        str = Regex.Replace(str, @"\s", "-"); // Hyphens
        return $"{str}-{RandomString((maxLength < str.Length ? maxLength - str.Length : 0) + 4)}";
    }

    private static string RandomString(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string([.. Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)])]);
    }

    private static string RemoveAccents(string text)
    {
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
}