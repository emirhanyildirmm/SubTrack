using System.Globalization;

namespace SubTrack.Helpers;

public static class TextHelper
{
    private static readonly CultureInfo Turkish = new("tr-TR");

    /// <summary>
    /// Aramada büyük/küçük harf farkını kaldırır.
    /// Türkçede I harfi ı olur; "NETFLIX" ile "Netflix" eşleşsin diye ı da i sayılır.
    /// </summary>
    public static string Normalize(string text) =>
        text.Trim().ToLower(Turkish).Replace('ı', 'i');
}
