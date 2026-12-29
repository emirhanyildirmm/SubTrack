using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using SubTrack.Models;
using SubTrack.Services;

namespace SubTrack.ViewModels;

/// <summary>Aboneliklerim sayfası: liste, arama, filtre, seçim, ekleme, güncelleme ve silme.</summary>
public class SubscriptionListViewModel : ViewModelBase
{
    private readonly SubscriptionService _service;
    private readonly StatusViewModel _status;

    private string _searchText = "";
    private string _categoryFilter = Options.All;
    private string _statusFilter = Options.All;
    private Subscription? _selected;
    private Subscription? _pendingDelete;
    private SubscriptionFormViewModel? _form;

    public SubscriptionListViewModel(SubscriptionService service, StatusViewModel status)
    {
        _service = service;
        _status = status;
        _service.Changed += RefreshList;

        AddCommand = new RelayCommand(OpenAddForm);
        EditCommand = new RelayCommand(OpenEditForm, () => Selected is not null);
        SaveCommand = new RelayCommand(Save);
        CancelFormCommand = new RelayCommand(CloseForm);
        DeleteCommand = new RelayCommand(AskDelete, () => Selected is not null);
        ConfirmDeleteCommand = new RelayCommand(ConfirmDelete);
        CancelDeleteCommand = new RelayCommand(() => PendingDelete = null);
        ClearFiltersCommand = new RelayCommand(ClearFilters);
    }

    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelFormCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand ConfirmDeleteCommand { get; }
    public RelayCommand CancelDeleteCommand { get; }
    public RelayCommand ClearFiltersCommand { get; }

    /// <summary>Ekranda görünen (aranmış ve filtrelenmiş) kayıtlar.</summary>
    public ObservableCollection<Subscription> VisibleSubscriptions { get; } = [];

    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value ?? "")) RefreshList(); }
    }

    public string CategoryFilter
    {
        get => _categoryFilter;
        set { if (SetProperty(ref _categoryFilter, value ?? Options.All)) RefreshList(); }
    }

    public string StatusFilter
    {
        get => _statusFilter;
        set { if (SetProperty(ref _statusFilter, value ?? Options.All)) RefreshList(); }
    }

    /// <summary>Listede tıklanan kaydın kendisi. Sıra numarası hiçbir yerde kullanılmaz.</summary>
    public Subscription? Selected
    {
        get => _selected;
        set
        {
            if (!SetProperty(ref _selected, value))
                return;

            OnPropertyChanged(nameof(ShowDetail));
            OnPropertyChanged(nameof(ShowSelectionHint));
            EditCommand.RaiseCanExecuteChanged();
            DeleteCommand.RaiseCanExecuteChanged();
        }
    }

    /// <summary>Açık olan form. Form kapalıysa null.</summary>
    public SubscriptionFormViewModel? Form
    {
        get => _form;
        private set
        {
            if (!SetProperty(ref _form, value))
                return;

            OnPropertyChanged(nameof(IsFormOpen));
            OnPropertyChanged(nameof(IsListEnabled));
            OnPropertyChanged(nameof(ShowDetail));
            OnPropertyChanged(nameof(ShowSelectionHint));
        }
    }

    /// <summary>Silme onayı bekleyen kayıt. Onay penceresi kapalıysa null.</summary>
    public Subscription? PendingDelete
    {
        get => _pendingDelete;
        private set
        {
            if (SetProperty(ref _pendingDelete, value))
                OnPropertyChanged(nameof(IsDeleteDialogOpen));
        }
    }

    public bool IsFormOpen => Form is not null;
    public bool IsListEnabled => Form is null;
    public bool ShowDetail => Form is null && Selected is not null;
    public bool ShowSelectionHint => Form is null && Selected is null;
    public bool IsDeleteDialogOpen => PendingDelete is not null;

    public bool IsEmpty => _service.All.Count == 0;
    public bool HasNoResult => !IsEmpty && VisibleSubscriptions.Count == 0;
    public string CountText => $"{VisibleSubscriptions.Count} / {_service.All.Count} kayıt";

    public void OpenAddForm()
    {
        _status.Clear();
        Form = new SubscriptionFormViewModel();
    }

    private void OpenEditForm()
    {
        if (Selected is null)
            return;

        _status.Clear();
        Form = new SubscriptionFormViewModel(Selected);
    }

    private void CloseForm()
    {
        _status.Clear();
        Form = null;
    }

    private void Save()
    {
        if (Form is null)
            return;

        Subscription? subscription = Form.TryCreateSubscription();
        if (subscription is null)
        {
            _status.ShowError("Formda eksik veya hatalı bilgi var. Kayıt yapılmadı.");
            return;
        }

        bool isEditing = Form.IsEditing;
        bool saved = TrySaveChange(() =>
        {
            if (isEditing)
                _service.Update(subscription);
            else
                _service.Add(subscription);
        });

        if (!saved)
            return;

        Form = null;
        Selected = VisibleSubscriptions.FirstOrDefault(s => s.Id == subscription.Id);
        _status.ShowSuccess(isEditing
            ? $"{subscription.Name} başarıyla güncellendi."
            : $"{subscription.Name} başarıyla eklendi.");
    }

    private void AskDelete()
    {
        _status.Clear();
        PendingDelete = Selected;
    }

    private void ConfirmDelete()
    {
        if (PendingDelete is null)
            return;

        // Onay penceresinde gösterilen kaydın kimliği silinir.
        Subscription target = PendingDelete;
        PendingDelete = null;

        if (TrySaveChange(() => _service.Delete(target.Id)))
            _status.ShowSuccess($"{target.Name} başarıyla silindi.");
    }

    private void ClearFilters()
    {
        SearchText = "";
        CategoryFilter = Options.All;
        StatusFilter = Options.All;
    }

    private void RefreshList()
    {
        // Liste yenilenince seçim kaybolur. Aynı kaydı Id ile yeniden seçiyoruz.
        // Kayıt filtre dışında kaldıysa seçim boş kalır ve silinemez.
        Guid? selectedId = Selected?.Id;

        VisibleSubscriptions.Clear();
        foreach (Subscription item in _service.Search(SearchText, CategoryFilter, StatusFilter))
            VisibleSubscriptions.Add(item);

        Selected = VisibleSubscriptions.FirstOrDefault(s => s.Id == selectedId);

        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(HasNoResult));
        OnPropertyChanged(nameof(CountText));
    }

    // Dosyaya yazma hatasını yakalar ve kullanıcıya gösterir.
    private bool TrySaveChange(Action change)
    {
        try
        {
            change();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _status.ShowError($"Kaydedilemedi: {ex.Message}");
            return false;
        }
    }
}
