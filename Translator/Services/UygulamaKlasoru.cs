namespace Translator.Services
{
    /// <summary>
    /// Ayar ve geçmiş dosyalarının yeri: %AppData%\YMH219-Translator
    /// Proje klasörünün dışında olduğu için kişisel bilgiler (e-posta) repoya karışmaz.
    /// </summary>
    public static class UygulamaKlasoru
    {
        public static string Yol
        {
            get
            {
                string yol = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "YMH219-Translator");
                Directory.CreateDirectory(yol);
                return yol;
            }
        }

        public static string AyarDosyasi => Path.Combine(Yol, "ayarlar.json");
        public static string GecmisDosyasi => Path.Combine(Yol, "gecmis.json");
    }
}
