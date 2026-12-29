namespace SubTrack.ViewModels;

/// <summary>Pencerenin altındaki bildirim çubuğu.</summary>
public class StatusViewModel : ViewModelBase
{
    private string _message = "";
    private bool _isError;

    public StatusViewModel()
    {
        CloseCommand = new RelayCommand(Clear);
    }

    public RelayCommand CloseCommand { get; }

    public string Message
    {
        get => _message;
        private set
        {
            if (SetProperty(ref _message, value))
                OnPropertyChanged(nameof(IsVisible));
        }
    }

    public bool IsError
    {
        get => _isError;
        private set => SetProperty(ref _isError, value);
    }

    public bool IsVisible => Message.Length > 0;

    public void ShowSuccess(string message)
    {
        IsError = false;
        Message = message;
    }

    public void ShowError(string message)
    {
        IsError = true;
        Message = message;
    }

    public void Clear() => Message = "";
}
