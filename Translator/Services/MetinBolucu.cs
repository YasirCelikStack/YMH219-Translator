using System.Text;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory bir istekte en fazla 500 bayt (UTF-8) kabul eder. Türkçe karakterler
    /// (ç, ğ, ş...) 2 bayt tuttuğu için karakter değil bayt sayılır.
    /// Uzun metin önce cümle sonlarından, olmazsa boşluklardan, en son da
    /// karakter karakter bölünür.
    /// </summary>
    public static class MetinBolucu
    {
        public static List<string> Bol(string metin, int maxBayt)
        {
            if (maxBayt < 8) throw new ArgumentOutOfRangeException(nameof(maxBayt));

            var parcalar = new List<string>();
            var simdiki = new StringBuilder();

            foreach (string cumle in CumlelereAyir(metin))
            {
                if (Bayt(simdiki.ToString() + cumle) <= maxBayt)
                {
                    simdiki.Append(cumle);
                    continue;
                }

                // Mevcut parçayı kapat
                if (simdiki.Length > 0)
                {
                    parcalar.Add(simdiki.ToString());
                    simdiki.Clear();
                }

                if (Bayt(cumle) <= maxBayt)
                {
                    simdiki.Append(cumle);
                }
                else
                {
                    // Tek cümle bile sığmıyor: kelimelerden böl
                    foreach (string p in UzunuBol(cumle, maxBayt))
                        parcalar.Add(p);
                }
            }

            if (simdiki.Length > 0) parcalar.Add(simdiki.ToString());
            return parcalar.Where(p => p.Trim().Length > 0).ToList();
        }

        public static int Bayt(string s) => Encoding.UTF8.GetByteCount(s);

        /// <summary>". ! ? ve satır sonundan" sonra keser; ayırıcıyı ve boşluğu cümlede bırakır.</summary>
        private static IEnumerable<string> CumlelereAyir(string metin)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < metin.Length; i++)
            {
                char c = metin[i];
                sb.Append(c);
                bool son = c is '.' or '!' or '?' or '\n' or '。';
                bool sonrakiBosluk = c == '\n' || i + 1 >= metin.Length || char.IsWhiteSpace(metin[i + 1]);
                if (son && sonrakiBosluk)
                {
                    // Cümleden sonraki boşlukları da bu cümleye ekle
                    while (i + 1 < metin.Length && metin[i + 1] == ' ')
                        sb.Append(metin[++i]);
                    yield return sb.ToString();
                    sb.Clear();
                }
            }
            if (sb.Length > 0) yield return sb.ToString();
        }

        private static IEnumerable<string> UzunuBol(string cumle, int maxBayt)
        {
            var sb = new StringBuilder();
            foreach (string kelime in KelimelereAyir(cumle))
            {
                if (Bayt(sb.ToString() + kelime) <= maxBayt)
                {
                    sb.Append(kelime);
                    continue;
                }
                if (sb.Length > 0)
                {
                    yield return sb.ToString();
                    sb.Clear();
                }
                if (Bayt(kelime) <= maxBayt)
                {
                    sb.Append(kelime);
                }
                else
                {
                    // Boşluksuz çok uzun "kelime" (ör. link): karakter karakter böl
                    foreach (char ch in kelime)
                    {
                        if (Bayt(sb.ToString() + ch) > maxBayt)
                        {
                            yield return sb.ToString();
                            sb.Clear();
                        }
                        sb.Append(ch);
                    }
                }
            }
            if (sb.Length > 0) yield return sb.ToString();
        }

        /// <summary>Kelimeleri, arkalarındaki boşlukla birlikte döndürür.</summary>
        private static IEnumerable<string> KelimelereAyir(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s)
            {
                sb.Append(c);
                if (c == ' ')
                {
                    yield return sb.ToString();
                    sb.Clear();
                }
            }
            if (sb.Length > 0) yield return sb.ToString();
        }
    }
}
