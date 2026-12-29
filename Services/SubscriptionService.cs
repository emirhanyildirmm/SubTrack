using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SubTrack.Helpers;
using SubTrack.Models;

namespace SubTrack.Services;

/// <summary>Ana abonelik listesini tutar; ekleme, güncelleme, silme ve arama burada yapılır.</summary>
public class SubscriptionService
{
    private readonly JsonStorageService _storage;
    private List<Subscription> _subscriptions = [];
    private bool _isLoaded;

    public SubscriptionService(JsonStorageService storage)
    {
        _storage = storage;
    }

    /// <summary>Liste her değiştiğinde çalışır; ekranlar kendini bu olayla yeniler.</summary>
    public event Action? Changed;

    public IReadOnlyList<Subscription> All => _subscriptions;

    /// <summary>Kayıtları dosyadan yükler. Sorun varsa kullanıcıya gösterilecek mesajı döndürür.</summary>
    public string? Load()
    {
        string? warning = null;
        try
        {
            _subscriptions = _storage.Load();
            _isLoaded = true;
        }
        catch (JsonException)
        {
            return RecoverFromBrokenFile();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            warning = $"Kayıt dosyası okunamadı: {ex.Message}";
        }

        Changed?.Invoke();
        return warning;
    }

    public void Add(Subscription subscription)
    {
        List<Subscription> newList = [.. _subscriptions, subscription];
        SaveAndReplace(newList);
    }

    public void Update(Subscription updated)
    {
        List<Subscription> newList = [.. _subscriptions];

        // Kaydın yeri Id ile bulunur; ekrandaki sıra numarası kullanılmaz.
        int index = newList.FindIndex(s => s.Id == updated.Id);
        if (index == -1)
            throw new InvalidOperationException("Güncellenecek abonelik bulunamadı.");

        newList[index] = updated;
        SaveAndReplace(newList);
    }

    public void Delete(Guid id)
    {
        List<Subscription> newList = _subscriptions.Where(s => s.Id != id).ToList();
        SaveAndReplace(newList);
    }

    public List<Subscription> Search(string name, string category, string status)
    {
        string searched = TextHelper.Normalize(name);

        return _subscriptions
            .Where(s => TextHelper.Normalize(s.Name).Contains(searched))
            .Where(s => category == Options.All || s.Category == category)
            .Where(s => status == Options.All || s.Status == status)
            .ToList();
    }

    // Önce dosyaya yazılır, başarılı olursa ekrandaki liste değişir.
    // Böylece ekranda görünen her kayıt dosyada da vardır.
    private void SaveAndReplace(List<Subscription> newList)
    {
        // Eski dosya okunamadıysa üzerine yazıp kayıtları kaybetme.
        if (!_isLoaded)
            throw new IOException("Eski kayıtlar okunamadığı için dosyaya yazılmadı. Uygulamayı yeniden başlatın.");

        _storage.Save(newList);
        _subscriptions = newList;
        Changed?.Invoke();
    }

    private string RecoverFromBrokenFile()
    {
        try
        {
            string backupPath = _storage.BackUpBrokenFile();
            _isLoaded = true;
            return $"Kayıt dosyası bozuktu, boş listeyle başlandı. Yedeği: {Path.GetFileName(backupPath)}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"Kayıt dosyası bozuk ve yedeklenemedi: {ex.Message}";
        }
    }
}
