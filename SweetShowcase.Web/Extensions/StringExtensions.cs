using System.Text;
using System.Text.RegularExpressions;

namespace SweetShowcase.Web.Extensions;

public static class StringExtensions
{
    public static string ToSlug(this string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        // Convert Turkish characters to English equivalents
        text = text.ToLowerInvariant();
        text = text.Replace("ı", "i")
                   .Replace("ğ", "g")
                   .Replace("ü", "u")
                   .Replace("ş", "s")
                   .Replace("ö", "o")
                   .Replace("ç", "c");

        // Remove invalid characters
        text = Regex.Replace(text, @"[^a-z0-9\s-]", "");
        
        // Replace spaces with hyphens
        text = Regex.Replace(text, @"\s+", "-").Trim('-');

        return text;
    }
}
