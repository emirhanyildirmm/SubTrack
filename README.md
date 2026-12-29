# SubTrack

BPR213 Görsel Programlama I dönem sonu projesi. C# ve Avalonia ile hazırlanmış abonelik takip uygulaması.

## Projenin konusu ve özeti

Netflix, Spotify, internet ya da yazılım lisansı gibi ücretli abonelikler farklı günlerde ve farklı tutarlarla ödenir. SubTrack bu kayıtları tek yerde toplar, aylık ve yıllık gideri hesaplar, yaklaşan ödemeleri gösterir.

**Kimin için:** Birden fazla aboneliği olan ve ne kadar ödediğini görmek isteyen herkes.

**Temel özellikler**

- Abonelik ekleme, listeleme, ayrıntı görme, güncelleme ve silme
- Ada göre arama, kategori ve durum filtresi, filtreleri temizleme
- Hatalı girişleri reddeden ve nedenini yazan form
- Silme öncesi onay, her işlemden sonra bildirim
- Para birimine göre ayrı aylık ve yıllık toplamlar
- 30 gün içindeki ödemelerin listesi
- Kayıtların JSON dosyasında saklanması

**Kullanım örneği**

1. Sol menüden **Aboneliklerim** sayfasını aç ve **Yeni abonelik** butonuna bas.
2. Ad: `Netflix`, ücret: `149,90`, kategori: `Eğlence` gir ve **Kaydet** butonuna bas.
3. Kayıt listede görünür. Üzerine tıklayınca ayrıntıları sağda açılır.
4. **Genel Bakış** sayfasında aylık gider 149,90 TRY, yıllık gider 1.798,80 TRY olur.

## Teknik bilgiler

| Bileşen | Sürüm |
|---|---|
| Hedef sürüm | .NET 10 (`net10.0`) |
| Gereken SDK | .NET SDK 10.0 veya üstü |
| Avalonia | 11.3.20 |

**NuGet paketleri:** `Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent` (hazır kontrol teması), `Avalonia.Fonts.Inter` (yazı tipi). JSON için .NET ile gelen `System.Text.Json` kullanılır, ek paket gerekmez.

**Önemli dosyalar**

| Dosya | Görevi |
|---|---|
| `Models/Subscription.cs` | Tek bir abonelik kaydı, aylık ve yıllık tutar hesabı |
| `Models/Options.cs` | Kategori, para birimi, periyot ve durum seçenekleri |
| `Services/SubscriptionService.cs` | Ana liste; ekleme, güncelleme, silme ve arama |
| `Services/JsonStorageService.cs` | JSON dosyasını okuma ve yazma |
| `Helpers/ValidationHelper.cs` | Form alanlarının doğrulanması |
| `Helpers/TextHelper.cs` | Türkçe harflere uygun arama |
| `ViewModels/MainWindowViewModel.cs` | Sayfa geçişi ve açılışta yükleme |
| `ViewModels/SubscriptionListViewModel.cs` | Liste sayfasının butonları, seçimi ve filtreleri |
| `ViewModels/SubscriptionFormViewModel.cs` | Ekleme ve düzenleme formu |
| `ViewModels/DashboardViewModel.cs` | Genel Bakış ve Yaklaşan Ödemeler hesapları |
| `Views/` | Ekranların XAML dosyaları |
| `Assets/` | Renkler, stiller ve ikonlar |

**Kayıt dosyası:** Kayıtlar kullanıcıya ait uygulama verisi klasöründe tutulur.

- Windows: `%AppData%\SubTrack\subscriptions.json`
- macOS: `~/Library/Application Support/SubTrack/subscriptions.json`

Dosyanın tam yolu uygulamanın **Ayarlar** sayfasında da görünür.

**İlk açılış:** `MainWindowViewModel` açılırken `SubscriptionService.Load()` çağrılır. Dosya yoksa boş listeyle başlanır, dosya ilk kayıtta oluşturulur. Dosya varsa kayıtlar okunur. Dosyanın içeriği bozuksa silinmez, `.bozuk-tarih` uzantısıyla kenara ayrılır ve kullanıcı uyarılır.

## Çalıştırma adımları

1. [.NET SDK 10.0 veya üstünü](https://dotnet.microsoft.com/download) kur. Kurulumu `dotnet --version` komutuyla kontrol edebilirsin.
2. Projeyi GitHub'dan indir (**Code > Download ZIP**) ve klasöre çıkar ya da `git clone` ile al.
3. İçinde `SubTrack.csproj` bulunan klasörde terminal aç.
4. Şu komutu çalıştır:

```bash
dotnet run
```

İlk çalıştırmada NuGet paketleri indirildiği için internet gerekir. Sonrasında uygulama çevrimdışı çalışır.

Visual Studio veya Rider kullanıyorsan `SubTrack.csproj` dosyasını açıp **Çalıştır** butonuna bas. Visual Studio sürümünün .NET 10'u desteklemesi gerekir.

## Sunum sonrası değişiklikler

Sunumdan sonra uygulamanın kodunda değişiklik yapılmadı. Yalnızca bu başlık README dosyasına eklendi.
