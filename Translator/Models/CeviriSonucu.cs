using System.Text.Json.Serialization;

namespace Translator.Models
{
    /// <summary>
    /// Bir çevirinin sonucu. Geçmişte de bu kayıt tutulur ve JSON'a yazılır.
    /// </summary>
    public sealed record CeviriSonucu
    {
        public string KaynakMetin { get; init; } = "";
        public string CeviriMetni { get; init; } = "";

        /// <summary>Kullanıcının seçtiği kaynak dil kodu ("autodetect" olabilir).</summary>
        public string KaynakDil { get; init; } = "";

        public string HedefDil { get; init; } = "";

        /// <summary>Kaynak "Otomatik algıla" ise servisin bulduğu dil (ör. "en"), değilse null.</summary>
        public string? AlgilananDil { get; init; }

        /// <summary>Servisin çeviriye güveni, 0-1 arası (MyMemory "match" alanı).</summary>
        public double EslesmeOrani { get; init; }

        /// <summary>Metin kaç parçada çevrildi (500 bayt sınırı yüzünden).</summary>
        public int ParcaSayisi { get; init; } = 1;

        public DateTime Tarih { get; init; } = DateTime.Now;
        public TimeSpan Sure { get; init; }

        /// <summary>Gerçek kaynak dil: algılanan varsa o, yoksa seçilen.</summary>
        [JsonIgnore]
        public string EtkinKaynakDil => AlgilananDil ?? KaynakDil;

        /// <summary>Ör. "İngilizce → Türkçe"</summary>
        [JsonIgnore]
        public string DilYonu =>
            $"{DilListesi.AdiniBul(EtkinKaynakDil)} → {DilListesi.AdiniBul(HedefDil)}";
    }
}
