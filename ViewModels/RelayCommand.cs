using System;
using System.Windows.Input;

namespace SubTrack.ViewModels;

/// <summary>XAML'deki bir butonu C# metoduna bağlar.</summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    // false dönerse buton kendiliğinden pasif olur.
    public bool CanExecute(object? parameter) => _canExecute is null || _canExecute();

    public void Execute(object? parameter) => _execute();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
