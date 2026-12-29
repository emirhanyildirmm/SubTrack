namespace SubTrack.Models;

/// <summary>Açılır listelerde gösterilen ve doğrulamada kabul edilen değerler.</summary>
public static class Options
{
    public const string All = "Tümü";

    public static string[] Categories { get; } = ["Eğlence", "Müzik", "Yazılım", "Oyun", "Eğitim", "Diğer"];
    public static string[] Currencies { get; } = ["TRY", "USD", "EUR"];
    public static string[] Periods { get; } = ["Haftalık", "Aylık", "3 Aylık", "6 Aylık", "Yıllık"];
    public static string[] Statuses { get; } = ["Aktif", "Duraklatıldı", "İptal Edildi"];

    // Filtre listelerinin başında ayrıca "Tümü" seçeneği bulunur.
    public static string[] CategoryFilters { get; } = [All, .. Categories];
    public static string[] StatusFilters { get; } = [All, .. Statuses];
}
