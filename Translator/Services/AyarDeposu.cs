using System.Text.Json;

namespace Translator.Services
{
    /// <summary>Kullanıcıya özel ayarlar. Kaynak kodda değil, %AppData% içindeki ayarlar.json'da durur.</summary>
    public sealed class Ayarlar
    {
        /// <summary>MyMemory "de" parametresi: verilirse günlük limit 50.000 karakter olur.</summary>
        public string? Eposta { get; set; }

        public string SonKaynakDil { get; set; } = "autodetect";
        public string SonHedefDil { get; set; } = "en";

        /// <summary>Geçmiş kapatılınca dosyaya yazılmaz.</summary>
        public bool GecmisiKaydet { get; set; } = true;

        /// <summary>Çeviri bitince sonucu otomatik sesli oku.</summary>
        public bool OtomatikSesliOku { get; set; }
    }

    /// <summary>Ayarları JSON dosyasından okur/yazar.</summary>
    public static class AyarDeposu
    {
        private static readonly JsonSerializerOptions JsonAyar = new() { WriteIndented = true };

        /// <summary>Dosya yoksa ya da bozuksa varsayılan ayarlarla devam eder.</summary>
        public static Ayarlar Yukle(string yol)
        {
            try
            {
                if (File.Exists(yol))
                    return JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol)) ?? new Ayarlar();
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                // Bozuk ayar dosyası uygulamayı açılmaz hâle getirmesin
            }
            return new Ayarlar();
        }

        public static void Kaydet(Ayarlar ayarlar, string yol) =>
            File.WriteAllText(yol, JsonSerializer.Serialize(ayarlar, JsonAyar));

        /// <summary>Çok basit e-posta biçim kontrolü (boş bırakmak serbest).</summary>
        public static bool EpostaGecerliMi(string? eposta)
        {
            if (string.IsNullOrWhiteSpace(eposta)) return true;
            string e = eposta.Trim();
            int at = e.IndexOf('@');
            return at > 0 && at == e.LastIndexOf('@') && e.IndexOf('.', at) > at + 1 &&
                   !e.EndsWith('.') && !e.Contains(' ');
        }
    }
}
