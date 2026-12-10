using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory çeviri API'si (https://mymemory.translated.net) ile çeviri yapar.
    /// Ücretsizdir ve API anahtarı gerektirmez.
    ///
    /// İstek:  GET https://api.mymemory.translated.net/get?q=Merhaba&amp;langpair=tr|en
    /// Cevap:  { "responseData": { "translatedText": "Hello", "match": 1 },
    ///           "responseStatus": 200, "responseDetails": "", "quotaFinished": false, ... }
    /// </summary>
    public sealed class MyMemoryCeviriServisi : ICeviriServisi, IDisposable
    {
        /// <summary>Servisin bir istekte kabul ettiği en fazla bayt (500); biraz pay bırakıyoruz.</summary>
        public const int ParcaBaytSiniri = 480;

        /// <summary>Anonim kullanımda günlük karakter limiti (e-posta verilirse 50.000).</summary>
        public const int AnonimGunlukLimit = 5000;
        public const int EpostaliGunlukLimit = 50000;

        private const string TabanAdres = "https://api.mymemory.translated.net/get";

        private readonly HttpClient _http;

        public string Ad => "MyMemory (ücretsiz, anahtarsız)";

        /// <summary>
        /// İsteğe bağlı iletişim e-postası ("de" parametresi). Verilirse günlük limit
        /// 5.000'den 50.000 karaktere çıkar. Kaynak koda yazılmaz, yerel ayardan gelir.
        /// </summary>
        public string? Eposta { get; set; }

        /// <summary>
        /// Uygulama tek bir servis nesnesi (dolayısıyla tek HttpClient) kullanır.
        /// <paramref name="isleyici"/> sadece testlerde sahte sunucu vermek içindir.
        /// </summary>
        public MyMemoryCeviriServisi(HttpMessageHandler? isleyici = null, TimeSpan? zamanAsimi = null)
        {
            _http = isleyici == null ? new HttpClient() : new HttpClient(isleyici, disposeHandler: false);
            _http.Timeout = zamanAsimi ?? TimeSpan.FromSeconds(15);
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        }

        public async Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil,
                                                   CancellationToken iptal = default)
        {
            // 1) Girdi kontrolleri: ağa hiç çıkmadan yakalanabilecek hatalar
            if (string.IsNullOrWhiteSpace(metin))
                throw new CeviriException(HataTuru.BosMetin, "Çevrilecek bir metin yazın.");
            if (string.IsNullOrWhiteSpace(hedefDil) || hedefDil == DilListesi.OtomatikKod)
                throw new CeviriException(HataTuru.GecersizIstek, "Bir hedef dil seçin.");
            if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
                throw new CeviriException(HataTuru.AyniDil, "Kaynak ve hedef dil aynı. Farklı bir hedef dil seçin.");

            if (!NetworkInterface.GetIsNetworkAvailable())
                throw new CeviriException(HataTuru.Baglanti,
                    "İnternet bağlantısı yok. Bağlantınızı kontrol edip tekrar deneyin.");

            // 2) Uzun metni 500 bayt sınırına göre parçala ve sırayla çevir
            var sure = Stopwatch.StartNew();
            List<string> parcalar = MetinBolucu.Bol(metin, ParcaBaytSiniri);

            var ceviri = new StringBuilder();
            double toplamEslesme = 0;
            string? algilanan = null;

            foreach (string parca in parcalar)
            {
                var sonuc = await ParcaCevirAsync(parca.Trim(), kaynakDil, hedefDil, iptal);
                ceviri.Append(sonuc.Ceviri);
                ceviri.Append(SondakiBosluk(parca));     // satır sonlarını/boşlukları koru
                toplamEslesme += sonuc.Eslesme;
                algilanan ??= sonuc.AlgilananDil;
            }
            sure.Stop();

            return new CeviriSonucu
            {
                KaynakMetin = metin,
                CeviriMetni = ceviri.ToString().TrimEnd(),
                KaynakDil = kaynakDil,
                HedefDil = hedefDil,
                AlgilananDil = kaynakDil == DilListesi.OtomatikKod ? algilanan : null,
                EslesmeOrani = parcalar.Count > 0 ? toplamEslesme / parcalar.Count : 0,
                ParcaSayisi = parcalar.Count,
                Tarih = DateTime.Now,
                Sure = sure.Elapsed
            };
        }

        /// <summary>Tek bir parçayı (≤500 bayt) çevirir.</summary>
        private async Task<ParcaSonucu> ParcaCevirAsync(string parca, string kaynak, string hedef,
                                                         CancellationToken iptal)
        {
            string adres = $"{TabanAdres}?q={Uri.EscapeDataString(parca)}" +
                           $"&langpair={Uri.EscapeDataString(kaynak + "|" + hedef)}";
            if (!string.IsNullOrWhiteSpace(Eposta))
                adres += "&de=" + Uri.EscapeDataString(Eposta.Trim());

            HttpResponseMessage cevap;
            try
            {
                // await: istek beklenirken arayüz iş parçacığı serbest kalır, form donmaz
                cevap = await _http.GetAsync(adres, iptal);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                // Kullanıcı iptal etmediyse TaskCanceledException = HttpClient zaman aşımı
                throw new CeviriException(HataTuru.ZamanAsimi,
                    $"Servis {(int)_http.Timeout.TotalSeconds} saniye içinde cevap vermedi. " +
                    "İnternet bağlantınız yavaş olabilir; tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriException(HataTuru.Baglanti,
                    "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            using (cevap)
            {
                if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                    throw KotaHatasi(null);
                if ((int)cevap.StatusCode >= 500)
                    throw new CeviriException(HataTuru.Servis,
                        $"Çeviri servisi şu an hizmet veremiyor (HTTP {(int)cevap.StatusCode}). Biraz sonra tekrar deneyin.");

                string govde = await cevap.Content.ReadAsStringAsync(iptal);
                return Cozumle(govde, (int)cevap.StatusCode);
            }
        }

        /// <summary>
        /// MyMemory'nin JSON cevabını okur. Dikkat: "responseStatus" başarılıda sayı (200),
        /// hatada metin ("403") gelebiliyor; "matches" hatada dizi yerine boş metin olabiliyor.
        /// Bu yüzden sabit bir sınıfa çevirmek yerine JsonDocument ile alan alan okunur.
        /// Testler doğrudan çağırabilsin diye internal.
        /// </summary>
        internal static ParcaSonucu Cozumle(string json, int httpKodu)
        {
            JsonDocument belge;
            try
            {
                belge = JsonDocument.Parse(json);
            }
            catch (JsonException ex)
            {
                throw new CeviriException(HataTuru.GecersizCevap,
                    "Servisten beklenmeyen bir cevap geldi (JSON okunamadı).", ex);
            }

            using (belge)
            {
                JsonElement kok = belge.RootElement;
                if (kok.ValueKind != JsonValueKind.Object)
                    throw new CeviriException(HataTuru.GecersizCevap, "Servisten beklenmeyen bir cevap geldi.");

                int durum = SayiOku(kok, "responseStatus") ?? httpKodu;
                string detay = MetinOku(kok, "responseDetails") ?? "";
                bool kotaBitti = kok.TryGetProperty("quotaFinished", out var q) && q.ValueKind == JsonValueKind.True;

                string? ceviri = null;
                double eslesme = 0;
                string? algilanan = null;
                if (kok.TryGetProperty("responseData", out var veri) && veri.ValueKind == JsonValueKind.Object)
                {
                    ceviri = MetinOku(veri, "translatedText");
                    eslesme = OndalikOku(veri, "match") ?? 0;
                    algilanan = MetinOku(veri, "detectedLanguage");
                }

                bool uyari = (ceviri ?? "").StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase) ||
                             detay.Contains("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase);
                if (kotaBitti || durum == 429 || uyari)
                    throw KotaHatasi(detay);

                if (durum is 400 or 403)
                {
                    bool dilHatasi = detay.Contains("LANGUAGE", StringComparison.OrdinalIgnoreCase) ||
                                     detay.Contains("LANGPAIR", StringComparison.OrdinalIgnoreCase);
                    throw new CeviriException(HataTuru.GecersizIstek, dilHatasi
                        ? "Seçilen dil çifti servis tarafından desteklenmiyor."
                        : "Servis isteği kabul etmedi: " + Kisalt(detay));
                }

                if (durum != 200)
                    throw new CeviriException(HataTuru.Servis,
                        $"Çeviri servisi hata döndürdü (kod {durum}). {Kisalt(detay)}".Trim());

                if (ceviri == null)
                    throw new CeviriException(HataTuru.GecersizCevap, "Servisin cevabında çeviri bulunamadı.");

                // Servis bazen HTML kodlu karakter döndürür (ör. &#39; → ')
                return new ParcaSonucu(WebUtility.HtmlDecode(ceviri), eslesme, algilanan);
            }
        }

        private static CeviriException KotaHatasi(string? detay) =>
            new(HataTuru.Kota,
                "Bugünkü ücretsiz çeviri limiti doldu (günde 5.000 karakter).\n" +
                "Ayarlar'dan e-posta adresinizi girerseniz limit 50.000 karaktere çıkar; " +
                "ya da yarın tekrar deneyin." +
                (string.IsNullOrWhiteSpace(detay) ? "" : "\n\nServis mesajı: " + Kisalt(detay)));

        // ───── Esnek JSON okuma yardımcıları ─────

        /// <summary>Alan sayı da olsa ("200") metin de olsa ("\"403\"") tam sayı olarak okur.</summary>
        private static int? SayiOku(JsonElement nesne, string ad)
        {
            if (!nesne.TryGetProperty(ad, out var e)) return null;
            if (e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out int n)) return n;
            if (e.ValueKind == JsonValueKind.String && int.TryParse(e.GetString(), out int m)) return m;
            return null;
        }

        private static double? OndalikOku(JsonElement nesne, string ad)
        {
            if (!nesne.TryGetProperty(ad, out var e)) return null;
            if (e.ValueKind == JsonValueKind.Number) return e.GetDouble();
            if (e.ValueKind == JsonValueKind.String &&
                double.TryParse(e.GetString(), System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture, out double d))
                return d;
            return null;
        }

        private static string? MetinOku(JsonElement nesne, string ad) =>
            nesne.TryGetProperty(ad, out var e) && e.ValueKind == JsonValueKind.String ? e.GetString() : null;

        private static string Kisalt(string s) => s.Length <= 200 ? s : s[..200] + "…";

        private static string SondakiBosluk(string s)
        {
            int i = s.Length;
            while (i > 0 && char.IsWhiteSpace(s[i - 1])) i--;
            return s[i..];
        }

        public void Dispose() => _http.Dispose();
    }

    /// <summary>Tek parçanın çevirisi (servis içinde kullanılır).</summary>
    internal readonly record struct ParcaSonucu(string Ceviri, double Eslesme, string? AlgilananDil);
}
