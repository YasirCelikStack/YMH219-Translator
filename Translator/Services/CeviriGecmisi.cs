using System.Globalization;
using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Yapılan çevirilerin listesi (en yenisi başta). JSON dosyasına kaydedilir,
    /// uygulama açılınca geri yüklenir; TXT/CSV olarak dışa aktarılabilir.
    /// </summary>
    public sealed class CeviriGecmisi
    {
        /// <summary>Geçmişte en fazla bu kadar kayıt tutulur (en eskiler silinir).</summary>
        public const int EnFazlaKayit = 200;

        private static readonly JsonSerializerOptions JsonAyar = new() { WriteIndented = true };

        private readonly List<CeviriSonucu> _kayitlar = new();

        /// <summary>Liste değiştiğinde (ekleme, silme, temizleme, yükleme) tetiklenir.</summary>
        public event EventHandler? Degisti;

        public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;
        public int Sayi => _kayitlar.Count;

        public void Ekle(CeviriSonucu sonuc)
        {
            // Aynı metin aynı dillere az önce çevrildiyse tekrar eklemek yerine öne al
            _kayitlar.RemoveAll(k => k.KaynakMetin == sonuc.KaynakMetin &&
                                     k.KaynakDil == sonuc.KaynakDil && k.HedefDil == sonuc.HedefDil);
            _kayitlar.Insert(0, sonuc);
            if (_kayitlar.Count > EnFazlaKayit)
                _kayitlar.RemoveRange(EnFazlaKayit, _kayitlar.Count - EnFazlaKayit);
            Degisti?.Invoke(this, EventArgs.Empty);
        }

        public void Sil(CeviriSonucu sonuc)
        {
            if (_kayitlar.Remove(sonuc))
                Degisti?.Invoke(this, EventArgs.Empty);
        }

        public void Temizle()
        {
            _kayitlar.Clear();
            Degisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Basit arama: kaynak ya da çeviri metninde geçenler.</summary>
        public IEnumerable<CeviriSonucu> Ara(string ifade) =>
            string.IsNullOrWhiteSpace(ifade)
                ? _kayitlar
                : _kayitlar.Where(k =>
                    k.KaynakMetin.Contains(ifade, StringComparison.CurrentCultureIgnoreCase) ||
                    k.CeviriMetni.Contains(ifade, StringComparison.CurrentCultureIgnoreCase));

        // ───── Dosya işlemleri ─────

        public void Kaydet(string yol)
        {
            // Önce geçici dosyaya yaz, sonra değiştir: yazma yarıda kalırsa eski dosya bozulmaz
            string gecici = yol + ".tmp";
            File.WriteAllText(gecici, JsonSerializer.Serialize(_kayitlar, JsonAyar), Encoding.UTF8);
            File.Move(gecici, yol, overwrite: true);
        }

        /// <summary>
        /// Dosyadan yükler. Dosya yoksa boş başlar. Bozuksa yedeğini alıp boş başlar
        /// ve false döner (uygulama yine de açılır).
        /// </summary>
        public bool Yukle(string yol)
        {
            _kayitlar.Clear();
            if (!File.Exists(yol))
            {
                Degisti?.Invoke(this, EventArgs.Empty);
                return true;
            }

            try
            {
                var liste = JsonSerializer.Deserialize<List<CeviriSonucu>>(File.ReadAllText(yol, Encoding.UTF8));
                if (liste != null)
                    _kayitlar.AddRange(liste.Where(k => k != null).Take(EnFazlaKayit));
                return true;
            }
            catch (JsonException)
            {
                File.Copy(yol, yol + ".bozuk", overwrite: true);
                return false;
            }
            finally
            {
                Degisti?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Uzantıya göre TXT (okunur) ya da CSV (Excel, ";" + UTF-8 BOM) yazar.</summary>
        public void DisaAktar(string yol)
        {
            bool csv = Path.GetExtension(yol).Equals(".csv", StringComparison.OrdinalIgnoreCase);
            var sb = new StringBuilder();

            if (csv)
            {
                sb.AppendLine("Tarih;Kaynak dil;Hedef dil;Kaynak metin;Çeviri;Eşleşme (%)");
                foreach (var k in _kayitlar)
                {
                    sb.AppendLine(string.Join(";",
                        k.Tarih.ToString("dd.MM.yyyy HH:mm:ss"),
                        Kacir(DilListesi.AdiniBul(k.EtkinKaynakDil)),
                        Kacir(DilListesi.AdiniBul(k.HedefDil)),
                        Kacir(k.KaynakMetin),
                        Kacir(k.CeviriMetni),
                        (k.EslesmeOrani * 100).ToString("0", CultureInfo.GetCultureInfo("tr-TR"))));
                }
            }
            else
            {
                sb.AppendLine($"Çeviri geçmişi — {DateTime.Now:dd.MM.yyyy HH:mm} — {_kayitlar.Count} kayıt");
                sb.AppendLine(new string('=', 60));
                foreach (var k in _kayitlar)
                {
                    sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm}]  {k.DilYonu}");
                    sb.AppendLine(k.KaynakMetin);
                    sb.AppendLine("→ " + k.CeviriMetni);
                    sb.AppendLine(new string('-', 60));
                }
            }

            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string Kacir(string alan)
        {
            if (alan.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0) return alan;
            return "\"" + alan.Replace("\"", "\"\"") + "\"";
        }
    }
}
