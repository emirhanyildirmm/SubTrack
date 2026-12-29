using System;
using System.Globalization;
using Avalonia;

namespace SubTrack;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Tarih ve para biçimleri her bilgisayarda Türkçe görünsün.
        var turkish = new CultureInfo("tr-TR");
        CultureInfo.CurrentCulture = turkish;
        CultureInfo.DefaultThreadCurrentCulture = turkish;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
