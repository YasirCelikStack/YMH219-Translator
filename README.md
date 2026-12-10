# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının yazdığı metni, bir çeviri web servisine (API) bağlanarak başka bir dile çeviren
Windows Forms uygulaması. İstekler `HttpClient` ile **asenkron** (`async/await`) gönderilir,
böylece çeviri beklenirken arayüz donmaz; servisten dönen JSON `System.Text.Json` ile çözümlenir.

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

## Ekran Görüntüleri

| Çeviri | Hata mesajı (internet yok) |
|---|---|
| ![Çeviri ekranı](screenshots/ceviri.png) | ![Çevrimdışı hata](screenshots/cevrimdisi.png) |

## Kullanılan API: MyMemory

| Bilgi | Değer |
|---|---|
| Servis | [MyMemory](https://mymemory.translated.net/doc/spec.php) — ücretsiz, **API anahtarı gerektirmez** |
| İstek | `GET https://api.mymemory.translated.net/get?q=Merhaba&langpair=tr|en` |
| Cevap | `{"responseData":{"translatedText":"Hello","match":1},"responseStatus":200,...}` |
| Sınır | Bir istekte en fazla 500 bayt metin · günde 5.000 karakter (e-posta verilirse 50.000) |

Neden MyMemory: anahtarsız olduğu için repoya gizli bilgi konması gerekmez ve proje
klonlandığı gibi çalışır. Kaynak dilde **"Otomatik algıla"** desteklenir (`langpair=autodetect|tr`).

**Gizli bilgi kuralı:** Günlük limiti artırmak için girilebilen e-posta adresi kaynak koda yazılmaz;
`%AppData%\YMH219-Translator\ayarlar.json` dosyasında (proje klasörünün dışında) saklanır.
`.gitignore` ayrıca `ayarlar.json`, `appsettings.local.json`, `*.secret.json` adlarını da dışarıda bırakır.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Görevi |
|---|---|
| C# / .NET 10, Windows Forms | Uygulama ve arayüz |
| `System.Net.Http.HttpClient` (.NET'e dahil) | Web API isteği |
| `System.Text.Json` (.NET'e dahil) | JSON cevabını çözümleme, geçmiş/ayar dosyaları |
| `System.Speech` 10.0.0 (NuGet) | Çevrilen metni sesli okuma |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/YasirCelikStack/YMH219-Translator.git
   ```
2. `YMH219-Translator.slnx` dosyasını **Visual Studio** ile açın (NuGet paketi ilk derlemede iner).
3. **F5** ile çalıştırın. İnternet bağlantısı gerekir.
4. Kaynak ve hedef dili seçin, metni yazın, **Çevir**'e (ya da **Ctrl+Enter**) basın.

## Uygulamanın Temel Özellikleri

**Çeviri**
- Hazır dil menüsü (17 dil) ve kaynakta **Otomatik algıla**; algılanan dil sonuçta gösterilir
- **⇄** ile kaynak/hedef dili ve metinleri yer değiştirme
- Asenkron istek: çeviri sürerken arayüz donmaz, ilerleme çubuğu ve **İptal** düğmesi görünür
- 500 bayttan uzun metinler cümle sınırlarından bölünüp sırayla çevrilir, sonra birleştirilir
- Karakter sayacı (günlük limitle birlikte), panoya kopyalama, servisin eşleşme oranı

**İsteğe bağlı geliştirmeler (hepsi yapıldı)**
- **Çeviri geçmişi:** son 200 çeviri listelenir, aranır; çift tıklayınca geri yüklenir, tek tek ya da toplu silinir
- **Geçmişi dosyaya kaydetme:** otomatik olarak `gecmis.json`'a yazılır (uygulama açılınca geri gelir);
  **Dosyaya Kaydet...** ile TXT veya CSV (Excel) olarak dışa aktarılır
- **Hazır dil listesi** (menüden seçim)
- **Sesli okutma:** hedef dile uygun Windows sesi varsa onunla, yoksa varsayılan sesle okunur

**Hata yönetimi** (uygulama hiçbir durumda kapanmaz)

| Durum | Kullanıcının gördüğü |
|---|---|
| İnternet yok / sunucuya ulaşılamıyor | "İnternet bağlantısı yok..." + **Tekrar dene** seçeneği |
| Servis 15 saniyede cevap vermedi | "Zaman aşımı" + **Tekrar dene** |
| Günlük ücretsiz limit doldu | Limiti ve e-posta ile artırma yolunu anlatan mesaj |
| Geçersiz dil çifti (servis `"403"` döndürür) | "Seçilen dil çifti desteklenmiyor" |
| Servis hatası (HTTP 5xx) / JSON olmayan cevap | Anlaşılır uyarı |
| Boş metin, kaynak = hedef | Durum çubuğunda uyarı, ilgili kutuya odaklanma |
| Bozuk geçmiş/ayar dosyası | Yedeği alınır, uygulama boş geçmişle açılır |

## Proje Yapısı ve Nesne Tabanlı Tasarım

```
Translator/
├── Models/
│   ├── Dil.cs                    Dil (record) + DilListesi (hazır menü, koddan ada çeviri)
│   └── CeviriSonucu.cs           Bir çevirinin sonucu (record); geçmişte de bu tutulur
├── Services/
│   ├── ICeviriServisi.cs         Çeviri sözleşmesi: Task<CeviriSonucu> CevirAsync(...)
│   ├── MyMemoryCeviriServisi.cs  HttpClient isteği, JSON çözümleme, hata türleri
│   ├── CeviriException.cs        Tek hata sınıfı + HataTuru (enum)
│   ├── MetinBolucu.cs            Metni 500 bayt sınırına göre bölme
│   ├── CeviriGecmisi.cs          Geçmiş listesi, olay (Degisti), JSON/TXT/CSV
│   ├── AyarDeposu.cs             Ayarlar sınıfı + JSON okuma/yazma
│   ├── SesliOkuyucu.cs           System.Speech sarmalayıcısı (IDisposable)
│   └── UygulamaKlasoru.cs        %AppData%\YMH219-Translator yolları
├── Form1.cs                      Ana pencere (sadece arayüz mantığı)
└── AyarlarForm.cs                Ayarlar penceresi
```

- **Kapsülleme:** Çeviri işinin tamamı `MyMemoryCeviriServisi` içindedir; form HTTP, URL ya da JSON bilmez.
- **Arayüz (interface):** Form, servisi `ICeviriServisi` olarak kullanır. Başka bir API'ye geçmek için
  yeni bir sınıf yazmak yeterlidir, form değişmez.
- **async/await:** `CevirAsync` `Task` döndürür; form `await` ile bekler. İstek sürerken arayüz iş parçacığı
  serbest kalır. `CancellationToken` ile istek iptal edilebilir.
- **Tek HttpClient:** Her istekte yeni `HttpClient` oluşturmak yerine servis tek bir örnek kullanır (15 sn zaman aşımı).
- **Esnek JSON okuma:** MyMemory, `responseStatus` alanını başarılıda sayı (`200`), hatada metin (`"403"`)
  olarak gönderebiliyor; `matches` alanı hatada dizi yerine boş metin olabiliyor. Bu yüzden cevap sabit bir
  sınıfa çevrilmek yerine `JsonDocument` ile alan alan, tipine bakılarak okunur.
- **Özel hata sınıfı:** Tüm servis hataları `CeviriException` (+ `HataTuru`) olarak fırlatılır;
  form hata türüne göre farklı davranır (ör. sadece ağ hatalarında "Tekrar dene").
- **Olay (event):** `CeviriGecmisi.Degisti` olayı tetiklenince geçmiş listesi yenilenir.
- **record:** `Dil` ve `CeviriSonucu` değişmez veri tipleridir.

## Bilinen Sınırlamalar / Geliştirme Notları

- İnternet bağlantısı gerekir; çevrimdışı çeviri yoktur.
- MyMemory ücretsiz sürümde günde 5.000 karakter (e-posta ile 50.000) çeviri yapılabilir.
- MyMemory bir "çeviri belleği"dir; uzun ve teknik metinlerde çeviri kalitesi Google/DeepL kadar iyi olmayabilir.
- Uzun metinler parça parça çevrildiği için cümleler arası bağlam kaybolabilir.
- Sesli okuma, Windows'ta o dil için ses paketi kuruluysa doğru telaffuz eder
  (Ayarlar → Zaman ve dil → Konuşma'dan eklenebilir); yoksa varsayılan sesle okur.
- Geliştirme fikirleri: yazarken otomatik çeviri, sözlük modu (tek kelimede eş anlamlılar), ikinci bir API
  (ör. DeepL) için yeni bir `ICeviriServisi` sınıfı.

## Öğrenci

- **Ad Soyad:** Muhammet Yasir Çelik
- **Öğrenci No:** 250542010
- **Ders:** Nesne Tabanlı Programlama (YMH 219) — Fırat Üniversitesi, Yazılım Mühendisliği
