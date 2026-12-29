using System;
using System.Globalization;
using System.Linq;

namespace SubTrack.Helpers;

/// <summary>Form alanlarını denetler. Her metot hata mesajı, sorun yoksa null döndürür.</summary>
public static class ValidationHelper
{
    private const decimal MaxPrice = 1_000_000;

    public static string? ValidateName(string name) =>
        string.IsNullOrWhiteSpace(name) ? "Abonelik adı zorunludur." : null;

    public static string? ValidatePrice(string text, out decimal price)
    {
        price = 0;

        if (string.IsNullOrWhiteSpace(text))
            return "Ücret zorunludur.";

        // 149,90 ve 149.90 yazımlarının ikisi de kabul edilir.
        string normalized = text.Trim().Replace(',', '.');
        NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

        if (!decimal.TryParse(normalized, style, CultureInfo.InvariantCulture, out price))
            return "Lütfen geçerli bir ücret girin. Örnek: 149,90";

        if (price < 0)
            return "Ücret negatif olamaz.";

        // "1.250" yanlışlıkla 1,25 olarak kaydedilmesin.
        if (price.Scale > 2)
            return "Virgülden sonra en fazla iki basamak yazın, binlik ayırıcı kullanmayın.";

        if (price > MaxPrice)
            return "Ücret 1.000.000 değerinden büyük olamaz.";

        return null;
    }

    public static string? ValidateOption(string? value, string[] allowedValues, string errorMessage) =>
        value is not null && allowedValues.Contains(value) ? null : errorMessage;

    public static string? ValidateDates(DateTime? startDate, DateTime? nextPaymentDate)
    {
        if (startDate is null)
            return "Lütfen geçerli bir başlangıç tarihi seçin.";

        if (nextPaymentDate is null)
            return "Lütfen geçerli bir ödeme tarihi seçin.";

        if (nextPaymentDate < startDate)
            return "Sonraki ödeme tarihi, başlangıç tarihinden önce olamaz.";

        return null;
    }
}
