using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using SubTrack.Services;

namespace SubTrack.ViewModels;

/// <summary>Ayarlar sayfası: veri dosyasının konumu ve sürüm bilgileri.</summary>
public class SettingsViewModel : ViewModelBase
{
    private readonly StatusViewModel _status;

    public SettingsViewModel(JsonStorageService storage, StatusViewModel status)
    {
        _status = status;
        DataFilePath = storage.FilePath;
        OpenFolderCommand = new RelayCommand(OpenFolder);
    }

    public RelayCommand OpenFolderCommand { get; }
    public string DataFilePath { get; }
    public string DotNetVersion => RuntimeInformation.FrameworkDescription;
    public string AvaloniaVersion => $"Avalonia {typeof(Avalonia.Application).Assembly.GetName().Version?.ToString(3)}";

    private void OpenFolder()
    {
        try
        {
            string folder = Path.GetDirectoryName(DataFilePath)!;
            Directory.CreateDirectory(folder);
            Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            _status.ShowError($"Klasör açılamadı: {ex.Message}");
        }
    }
}
