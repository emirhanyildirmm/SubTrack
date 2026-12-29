using System;
using SubTrack.Helpers;
using SubTrack.Models;

namespace SubTrack.ViewModels;

/// <summary>Ekleme ve düzenleme formu. Alanları tutar ve doğrular, kaydı kendisi yapmaz.</summary>
public class SubscriptionFormViewModel : ViewModelBase
{
    // Düzenlenen kaydın kimliği. Yeni kayıtta null olur.
    private readonly Guid? _editingId;

    private string? _nameError;
    private string? _priceError;
    private string? _optionError;
    private string? _dateError;

    /// <summary>Yeni kayıt için boş form.</summary>
    public SubscriptionFormViewModel()
    {
        StartDate = DateTime.Today;
        NextPaymentDate = DateTime.Today.AddMonths(1);
    }

    /// <summary>Mevcut kaydın bilgileriyle doldurulmuş düzenleme formu.</summary>
    public SubscriptionFormViewModel(Subscription subscription)
    {
        _editingId = subscription.Id;
        Name = subscription.Name;
        Category = subscription.Category;
        PriceText = subscription.Price.ToString("0.00");
        Currency = subscription.Currency;
        Period = subscription.Period;
        StartDate = subscription.StartDate.ToDateTime(TimeOnly.MinValue);
        NextPaymentDate = subscription.NextPaymentDate.ToDateTime(TimeOnly.MinValue);
        Status = subscription.Status;
        Note = subscription.Note;
    }

    public bool IsEditing => _editingId is not null;
    public string Title => IsEditing ? "Aboneliği düzenle" : "Yeni abonelik";

    // Form alanları (XAML'de TextBox, ComboBox ve tarih seçicilere bağlı)
    public string Name { get; set; } = "";
    public string? Category { get; set; }
    public string PriceText { get; set; } = "";
    public string? Currency { get; set; } = "TRY";
    public string? Period { get; set; } = "Aylık";
    public DateTime? StartDate { get; set; }
    public DateTime? NextPaymentDate { get; set; }
    public string? Status { get; set; } = "Aktif";
    public string Note { get; set; } = "";

    // Alanların altında kırmızı görünen hata mesajları
    public string? NameError { get => _nameError; private set => SetProperty(ref _nameError, value); }
    public string? PriceError { get => _priceError; private set => SetProperty(ref _priceError, value); }
    public string? OptionError { get => _optionError; private set => SetProperty(ref _optionError, value); }
    public string? DateError { get => _dateError; private set => SetProperty(ref _dateError, value); }

    /// <summary>Alanları doğrular. Hata varsa null, yoksa kaydedilecek aboneliği döndürür.</summary>
    public Subscription? TryCreateSubscription()
    {
        NameError = ValidationHelper.ValidateName(Name);
        PriceError = ValidationHelper.ValidatePrice(PriceText, out decimal price);
        OptionError = ValidateOptions();
        DateError = ValidationHelper.ValidateDates(StartDate, NextPaymentDate);

        bool hasError = NameError is not null || PriceError is not null
                     || OptionError is not null || DateError is not null;
        if (hasError)
            return null;

        return new Subscription
        {
            Id = _editingId ?? Guid.NewGuid(), // düzenlemede eski kimlik korunur
            Name = Name.Trim(),
            Category = Category!,
            Price = price,
            Currency = Currency!,
            Period = Period!,
            StartDate = DateOnly.FromDateTime(StartDate!.Value),
            NextPaymentDate = DateOnly.FromDateTime(NextPaymentDate!.Value),
            Status = Status!,
            Note = Note.Trim()
        };
    }

    // ?? işareti: ilk hata bulunana kadar sıradaki alanı denetler.
    private string? ValidateOptions() =>
        ValidationHelper.ValidateOption(Category, Options.Categories, "Lütfen bir kategori seçin.")
        ?? ValidationHelper.ValidateOption(Currency, Options.Currencies, "Lütfen bir para birimi seçin.")
        ?? ValidationHelper.ValidateOption(Period, Options.Periods, "Lütfen bir ödeme periyodu seçin.")
        ?? ValidationHelper.ValidateOption(Status, Options.Statuses, "Lütfen bir durum seçin.");
}
