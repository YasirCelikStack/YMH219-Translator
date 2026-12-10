namespace Translator.Services
{
    /// <summary>Çeviri neden başarısız oldu? Arayüz her türe farklı mesaj/ikon gösterir.</summary>
    public enum HataTuru
    {
        BosMetin,       // kullanıcı bir şey yazmadı
        AyniDil,        // kaynak ve hedef aynı
        Baglanti,       // internet yok / sunucuya ulaşılamadı
        ZamanAsimi,     // servis zamanında cevap vermedi
        Kota,           // günlük ücretsiz limit doldu
        GecersizIstek,  // servis isteği reddetti (ör. geçersiz dil kodu)
        Servis,         // servis hata döndürdü (5xx vb.)
        GecersizCevap   // cevap beklenen JSON biçiminde değil
    }

    /// <summary>
    /// Çeviri servisinin fırlattığı tek hata türü. Mesaj doğrudan kullanıcıya gösterilecek
    /// kadar anlaşılır yazılır; teknik ayrıntı InnerException'da kalır.
    /// </summary>
    public class CeviriException : Exception
    {
        public HataTuru Tur { get; }

        public CeviriException(HataTuru tur, string mesaj, Exception? ic = null)
            : base(mesaj, ic)
        {
            Tur = tur;
        }

        /// <summary>Kullanıcı tekrar denediğinde düzelebilecek bir hata mı?</summary>
        public bool TekrarDenenebilir => Tur is HataTuru.Baglanti or HataTuru.ZamanAsimi or HataTuru.Servis;
    }
}
