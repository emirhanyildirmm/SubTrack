using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using SubTrack.Models;

namespace SubTrack.Services;

/// <summary>Abonelik listesini JSON dosyasına yazar ve dosyadan okur.</summary>
public class JsonStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,       // hesaplanan özellikleri dosyaya yazma
        RespectNullableAnnotations = true,     // "Name": null gibi kayıtları bozuk say
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) // Türkçe harfler okunur kalsın
    };

    public string FilePath { get; }

    public JsonStorageService(string? filePath = null)
    {
        // Windows'ta: C:\Users\<kullanıcı>\AppData\Roaming\SubTrack\subscriptions.json
        FilePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SubTrack",
            "subscriptions.json");
    }

    public List<Subscription> Load()
    {
        // İlk açılış: dosya henüz yok, boş listeyle başla.
        if (!File.Exists(FilePath))
            return [];

        string json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Subscription>>(json, JsonOptions) ?? [];
    }

    public void Save(List<Subscription> subscriptions)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

        // Önce geçici dosyaya yaz, sonra asıl dosyanın yerine koy.
        // Yazma yarıda kesilirse eski kayıtlar bozulmaz.
        string tempPath = FilePath + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(subscriptions, JsonOptions));
        File.Move(tempPath, FilePath, overwrite: true);
    }

    /// <summary>Bozuk dosyayı silmeden kenara ayırır ve yeni yolunu döndürür.</summary>
    public string BackUpBrokenFile()
    {
        string backupPath = $"{FilePath}.bozuk-{DateTime.Now:yyyyMMdd-HHmmss}";
        File.Move(FilePath, backupPath, overwrite: true);
        return backupPath;
    }
}
