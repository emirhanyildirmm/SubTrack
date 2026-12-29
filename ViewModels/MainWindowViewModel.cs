using SubTrack.Services;

namespace SubTrack.ViewModels;

/// <summary>Ana pencere: sayfaları oluşturur ve sol menüdeki geçişi yönetir.</summary>
public class MainWindowViewModel : ViewModelBase
{
    private int _selectedPage;

    public MainWindowViewModel()
    {
        var storage = new JsonStorageService();
        var service = new SubscriptionService(storage);

        Status = new StatusViewModel();
        Subscriptions = new SubscriptionListViewModel(service, Status);
        Dashboard = new DashboardViewModel(service, AddFirstSubscription);
        Settings = new SettingsViewModel(storage, Status);

        // Uygulama açılırken kayıtlar dosyadan burada okunur.
        string? warning = service.Load();
        if (warning is not null)
            Status.ShowError(warning);
    }

    public StatusViewModel Status { get; }
    public DashboardViewModel Dashboard { get; }
    public SubscriptionListViewModel Subscriptions { get; }
    public SettingsViewModel Settings { get; }

    /// <summary>Sol menüde seçili satır: 0 Genel Bakış, 1 Aboneliklerim, 2 Yaklaşan, 3 Ayarlar.</summary>
    public int SelectedPage
    {
        get => _selectedPage;
        set
        {
            if (!SetProperty(ref _selectedPage, value))
                return;

            Status.Clear();
            OnPropertyChanged(nameof(IsDashboardPage));
            OnPropertyChanged(nameof(IsSubscriptionsPage));
            OnPropertyChanged(nameof(IsUpcomingPage));
            OnPropertyChanged(nameof(IsSettingsPage));
        }
    }

    public bool IsDashboardPage => SelectedPage == 0;
    public bool IsSubscriptionsPage => SelectedPage == 1;
    public bool IsUpcomingPage => SelectedPage == 2;
    public bool IsSettingsPage => SelectedPage == 3;

    private void AddFirstSubscription()
    {
        SelectedPage = 1;
        Subscriptions.OpenAddForm();
    }
}
