using System;
using System.Collections.Generic;
using System.Linq;
using SubTrack.Models;
using SubTrack.Services;

namespace SubTrack.ViewModels;

public record CurrencyTotal(string Currency, decimal Monthly, decimal Yearly);
public record GroupCount(string Name, int Count, double Percent);

/// <summary>Genel Bakış ve Yaklaşan Ödemeler sayfalarının değerlerini kayıtlardan hesaplar.</summary>
public class DashboardViewModel : ViewModelBase
{
    private const int UpcomingDayLimit = 30;

    private readonly SubscriptionService _service;

    public DashboardViewModel(SubscriptionService service, Action addFirst)
    {
        _service = service;
        _service.Changed += Refresh;
        AddFirstCommand = new RelayCommand(addFirst);
    }

    public RelayCommand AddFirstCommand { get; }

    public int ActiveCount { get; private set; }
    public List<CurrencyTotal> Totals { get; private set; } = [];
    public List<Subscription> Upcoming { get; private set; } = [];
    public List<Subscription> NextPayments { get; private set; } = [];
    public List<Subscription> Recent { get; private set; } = [];
    public List<GroupCount> Categories { get; private set; } = [];
    public List<GroupCount> Periods { get; private set; } = [];

    public int UpcomingCount => Upcoming.Count;
    public bool HasUpcoming => Upcoming.Count > 0;
    public bool HasActive => ActiveCount > 0;
    public bool IsEmpty => _service.All.Count == 0;

    private void Refresh()
    {
        // Giderlere ve yaklaşan ödemelere yalnızca aktif abonelikler girer.
        List<Subscription> active = _service.All.Where(s => s.IsActive).ToList();

        ActiveCount = active.Count;

        // Kur bilgisi olmadığı için her para birimi ayrı toplanır.
        Totals = active
            .GroupBy(s => s.Currency)
            .Select(g => new CurrencyTotal(g.Key, g.Sum(s => s.MonthlyCost), g.Sum(s => s.YearlyCost)))
            .OrderByDescending(t => t.Currency == "TRY")
            .ThenBy(t => t.Currency)
            .ToList();

        Upcoming = active
            .Where(s => s.DaysLeft >= 0 && s.DaysLeft <= UpcomingDayLimit)
            .OrderBy(s => s.NextPaymentDate)
            .ToList();

        NextPayments = Upcoming.Take(5).ToList();
        Recent = _service.All.Reverse().Take(5).ToList(); // son eklenen, listenin sonundadır
        Categories = CountBy(active, s => s.Category);
        Periods = CountBy(active, s => s.Period);

        // Boş isim, "bütün özellikler değişti" demektir.
        OnPropertyChanged("");
    }

    private static List<GroupCount> CountBy(List<Subscription> items, Func<Subscription, string> selector) =>
        items.GroupBy(selector)
            .Select(g => new GroupCount(g.Key, g.Count(), 100.0 * g.Count() / items.Count))
            .OrderByDescending(g => g.Count)
            .ToList();
}
