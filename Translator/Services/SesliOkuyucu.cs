using System.Globalization;
using System.Speech.Synthesis;

namespace Translator.Services
{
    /// <summary>
    /// Metni Windows'un konuşma motoruyla sesli okur (System.Speech).
    /// Hedef dile uygun bir ses kuruluysa onu seçer; yoksa varsayılan sesle okur.
    /// </summary>
    public sealed class SesliOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer _sentezleyici = new();

        public bool OkuyorMu { get; private set; }

        /// <summary>Okuma bitince ya da durdurulunca tetiklenir.</summary>
        public event EventHandler? Bitti;

        public SesliOkuyucu()
        {
            _sentezleyici.SetOutputToDefaultAudioDevice();
            _sentezleyici.SpeakCompleted += (_, _) =>
            {
                // Durdurup hemen yeni okuma başlatınca eski okumanın "bitti" olayı da gelir;
                // bu yüzden gerçek duruma bakılır
                OkuyorMu = _sentezleyici.State == SynthesizerState.Speaking;
                if (OkuyorMu) return;
                Bitti?.Invoke(this, EventArgs.Empty);
            };
        }

        /// <summary>
        /// Okumaya başlar (beklemeden döner). Dile uygun ses bulunduysa true,
        /// varsayılan sesle okuyorsa false döner.
        /// </summary>
        public bool Oku(string metin, string dilKodu)
        {
            if (string.IsNullOrWhiteSpace(metin)) return true;
            Durdur();

            bool uygunSes = SesSec(dilKodu);
            OkuyorMu = true;
            _sentezleyici.SpeakAsync(metin);
            return uygunSes;
        }

        public void Durdur()
        {
            if (OkuyorMu)
                _sentezleyici.SpeakAsyncCancelAll();
        }

        /// <summary>Bilgisayarda kurulu seslerin listesi (ör. "Microsoft Zira Desktop (en-US)").</summary>
        public IEnumerable<string> KuruluSesler() =>
            _sentezleyici.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => $"{v.VoiceInfo.Name} ({v.VoiceInfo.Culture.Name})");

        private bool SesSec(string dilKodu)
        {
            string ana = dilKodu.Split('-')[0];
            var ses = _sentezleyici.GetInstalledVoices()
                .Where(v => v.Enabled)
                .FirstOrDefault(v => v.VoiceInfo.Culture.TwoLetterISOLanguageName
                                      .Equals(ana, StringComparison.OrdinalIgnoreCase));
            if (ses != null)
            {
                _sentezleyici.SelectVoice(ses.VoiceInfo.Name);
                return true;
            }

            // Uygun ses yok: sistemin varsayılan sesine dön (Windows dil diline göre)
            var varsayilan = _sentezleyici.GetInstalledVoices().FirstOrDefault(v => v.Enabled);
            if (varsayilan != null)
                _sentezleyici.SelectVoice(varsayilan.VoiceInfo.Name);
            return false;
        }

        public void Dispose()
        {
            _sentezleyici.SpeakAsyncCancelAll();
            _sentezleyici.Dispose();
        }
    }
}
