using System;

namespace SubTrack.Models;

/// <summary>Tek bir abonelik kaydı. JSON dosyasına yazılan sınıf budur.</summary>
public class Subscription
{
    // Her kaydın benzersiz kimliği. Güncelleme ve silme ada göre değil, buna göre yapılır.
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public string Currency { get; set; } = "TRY";
    public string Period { get; set; } = "Aylık";
    public DateOnly StartDate { get; set; }
    public DateOnly NextPaymentDate { get; set; }
    public string Status { get; set; } = "Aktif";
    public string Note { get; set; } = "";

    // Aşağıdakiler hesaplanan, salt okunur özelliklerdir. JSON dosyasına yazılmaz.
    public bool IsActive => Status == "Aktif";

    public decimal YearlyCost => Period switch
    {
        "Haftalık" => Price * 52,
        "3 Aylık" => Price * 4,
        "6 Aylık" => Price * 2,
        "Yıllık" => Price,
        _ => Price * 12 // Aylık
    };

    public decimal MonthlyCost => YearlyCost / 12;

    public int DaysLeft => NextPaymentDate.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;

    public string DaysLeftText => DaysLeft switch
    {
        < 0 => "Tarihi geçti",
        0 => "Bugün",
        1 => "Yarın",
        7 => "1 hafta kaldı",
        _ => $"{DaysLeft} gün kaldı"
    };

    public bool IsOverdue => IsActive && DaysLeft < 0;

    public string Initial => Name.Length > 0 ? Name[..1].ToUpper() : "?";
    public string PriceText => $"{Price:N2} {Currency}";
    public string MonthlyCostText => $"{MonthlyCost:N2} {Currency}";
    public string NoteText => Note.Length > 0 ? Note : "Not eklenmemiş";
}
