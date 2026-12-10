namespace Translator.Models
{
    /// <summary>
    /// Bir dil: API'ye giden kod (ör. "tr", "zh-CN") ve arayüzde görünen Türkçe ad.
    /// record → iki dil, kodları ve adları aynıysa eşit sayılır.
    /// </summary>
    public sealed record Dil(string Kod, string Ad)
    {
        /// <summary>ComboBox'ta görünen metin.</summary>
        public override string ToString() => Ad;

        /// <summary>Kaynak dilde "Otomatik algıla" seçeneği mi?</summary>
        public bool OtomatikMi => Kod == DilListesi.OtomatikKod;
    }

    /// <summary>Uygulamanın sunduğu hazır dil menüsü.</summary>
    public static class DilListesi
    {
        /// <summary>MyMemory'nin kaynak dili kendisi bulması için kullanılan özel kod.</summary>
        public const string OtomatikKod = "autodetect";

        public static readonly Dil Otomatik = new(OtomatikKod, "Otomatik algıla");

        /// <summary>Hedef olarak seçilebilen diller (alfabetik).</summary>
        public static readonly IReadOnlyList<Dil> Diller = new List<Dil>
        {
            new("de", "Almanca"),
            new("ar", "Arapça"),
            new("az", "Azerbaycan Türkçesi"),
            new("zh-CN", "Çince (Basitleştirilmiş)"),
            new("nl", "Felemenkçe"),
            new("fr", "Fransızca"),
            new("ko", "Korece"),
            new("en", "İngilizce"),
            new("es", "İspanyolca"),
            new("it", "İtalyanca"),
            new("ja", "Japonca"),
            new("fa", "Farsça"),
            new("pt", "Portekizce"),
            new("ru", "Rusça"),
            new("tr", "Türkçe"),
            new("uk", "Ukraynaca"),
            new("el", "Yunanca"),
        }.OrderBy(d => d.Ad, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), false)).ToList();

        /// <summary>Kaynak için: başta "Otomatik algıla", sonra tüm diller.</summary>
        public static IReadOnlyList<Dil> KaynakDiller { get; } =
            new[] { Otomatik }.Concat(Diller).ToList();

        /// <summary>
        /// Koddan dili bulur. "en-GB" gibi bölgeli kodlarda önce tam eşleşmeye,
        /// sonra ana dile ("en") bakar. Bulamazsa null döner.
        /// </summary>
        public static Dil? KoddanBul(string? kod)
        {
            if (string.IsNullOrWhiteSpace(kod)) return null;
            if (kod.Equals(OtomatikKod, StringComparison.OrdinalIgnoreCase)) return Otomatik;

            var tam = Diller.FirstOrDefault(d => d.Kod.Equals(kod, StringComparison.OrdinalIgnoreCase));
            if (tam != null) return tam;

            string ana = kod.Split('-', '_')[0];
            return Diller.FirstOrDefault(d => d.Kod.Split('-')[0].Equals(ana, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Kodun Türkçe adı; listede yoksa kodun kendisi.</summary>
        public static string AdiniBul(string? kod) => KoddanBul(kod)?.Ad ?? kod ?? "?";
    }
}
