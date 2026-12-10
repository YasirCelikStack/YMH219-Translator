using Translator.Models;
using Translator.Services;

namespace Translator
{
    /// <summary>
    /// Ana pencere. Sadece arayüzle ilgilenir; çeviri <see cref="ICeviriServisi"/>,
    /// geçmiş <see cref="CeviriGecmisi"/>, ses <see cref="SesliOkuyucu"/> sınıflarındadır.
    /// </summary>
    public partial class Form1 : Form
    {
        private static readonly Color RenkHata = Color.FromArgb(220, 38, 38);
        private static readonly Color RenkNormal = Color.DimGray;

        // Form somut sınıfı değil arayüzü kullanır; başka API'ye geçmek kolaydır
        private readonly ICeviriServisi _servis;
        private readonly MyMemoryCeviriServisi _myMemory;
        private readonly CeviriGecmisi _gecmis = new();
        private SesliOkuyucu? _okuyucu;          // ilk kullanımda oluşturulur
        private Ayarlar _ayarlar = new();

        private CancellationTokenSource? _iptal; // sürmekte olan isteği iptal etmek için
        private CeviriSonucu? _sonSonuc;
        private bool _mesgul;

        public Form1()
        {
            InitializeComponent();
            _myMemory = new MyMemoryCeviriServisi();
            _servis = _myMemory;
        }

        // ───────────────────────────── Açılış / kapanış ─────────────────────────────

        private void Form1_Load(object? sender, EventArgs e)
        {
            _ayarlar = AyarDeposu.Yukle(UygulamaKlasoru.AyarDosyasi);
            _myMemory.Eposta = _ayarlar.Eposta;

            // Hazır dil menüleri
            cmbKaynak.Items.AddRange(DilListesi.KaynakDiller.Cast<object>().ToArray());
            cmbHedef.Items.AddRange(DilListesi.Diller.Cast<object>().ToArray());
            cmbKaynak.SelectedItem = DilListesi.KoddanBul(_ayarlar.SonKaynakDil) ?? DilListesi.Otomatik;
            cmbHedef.SelectedItem = DilListesi.KoddanBul(_ayarlar.SonHedefDil) ?? DilListesi.KoddanBul("en");

            // Geçmiş: liste değişince ekranı yenile
            _gecmis.Degisti += (_, _) => GecmisiListele();
            chkGecmisKaydet.Checked = _ayarlar.GecmisiKaydet;
            if (_ayarlar.GecmisiKaydet && !_gecmis.Yukle(UygulamaKlasoru.GecmisDosyasi))
                Durum("Geçmiş dosyası bozuktu; yedeği alındı ve boş geçmişle başlandı.", hata: true);
            else
                GecmisiListele();

            KarakterSayaciniGuncelle();
            Durum($"Hazır · Servis: {_servis.Ad}" +
                  (string.IsNullOrWhiteSpace(_ayarlar.Eposta) ? "" : " · e-posta ile (günde 50.000 karakter)"));
            txtKaynak.Select();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _iptal?.Cancel();
            if (cmbKaynak.SelectedItem is Dil k) _ayarlar.SonKaynakDil = k.Kod;
            if (cmbHedef.SelectedItem is Dil h) _ayarlar.SonHedefDil = h.Kod;
            try
            {
                AyarDeposu.Kaydet(_ayarlar, UygulamaKlasoru.AyarDosyasi);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Kapanırken ayar yazılamazsa uygulamayı engelleme
            }
        }

        // ───────────────────────────── Çeviri ─────────────────────────────

        private async void btnCevir_Click(object? sender, EventArgs e) => await CevirAsync();

        private void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
        {
            // Ctrl+Enter ile çevir (Enter tek başına yeni satır açar)
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnCevir.PerformClick();
            }
        }

        /// <summary>
        /// Çeviriyi başlatır. await sayesinde istek beklenirken form donmaz:
        /// kullanıcı yazmaya, pencereyi taşımaya, İptal'e basmaya devam edebilir.
        /// </summary>
        private async Task CevirAsync(bool tekrarDenemesi = false)
        {
            if (_mesgul) return;
            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

            string metin = txtKaynak.Text;
            MesgulAyarla(true);
            var iptal = new CancellationTokenSource();
            _iptal = iptal;
            Durum(tekrarDenemesi ? "Tekrar deneniyor..." : "Çevriliyor...");
            lblBilgi.Text = "";

            try
            {
                CeviriSonucu sonuc = await _servis.CevirAsync(metin, kaynak.Kod, hedef.Kod, iptal.Token);
                SonucuGoster(sonuc);
                _gecmis.Ekle(sonuc);
                GecmisiKaydet();

                if (_ayarlar.OtomatikSesliOku)
                    SesliOku();
            }
            catch (CeviriException ex)
            {
                MesgulAyarla(false);
                await HatayiGosterAsync(ex);
            }
            catch (OperationCanceledException)
            {
                Durum("Çeviri iptal edildi.");
            }
            finally
            {
                if (_iptal == iptal) _iptal = null;
                iptal.Dispose();
                if (_iptal == null) MesgulAyarla(false);
            }
        }

        private void btnIptal_Click(object? sender, EventArgs e) => _iptal?.Cancel();

        private void SonucuGoster(CeviriSonucu sonuc)
        {
            _sonSonuc = sonuc;
            txtCeviri.Text = sonuc.CeviriMetni;
            txtCeviri.SelectionStart = 0;

            var parcalar = new List<string> { sonuc.DilYonu };
            if (sonuc.AlgilananDil != null)
                parcalar.Add("algılandı");
            if (sonuc.EslesmeOrani > 0)
                parcalar.Add($"eşleşme %{sonuc.EslesmeOrani * 100:0}");
            lblBilgi.ForeColor = RenkNormal;
            lblBilgi.Text = string.Join(" · ", parcalar);

            Durum($"Çevrildi: {sonuc.DilYonu} · {sonuc.Sure.TotalMilliseconds:0} ms" +
                  (sonuc.ParcaSayisi > 1 ? $" · {sonuc.ParcaSayisi} parçada" : ""));
        }

        /// <summary>
        /// Hata türüne göre davranır: girdi hataları sadece durum çubuğunda,
        /// ağ hataları "Tekrar dene" seçeneğiyle, diğerleri uyarı penceresiyle gösterilir.
        /// </summary>
        private async Task HatayiGosterAsync(CeviriException ex)
        {
            Durum(ex.Message.Split('\n')[0], hata: true);

            switch (ex.Tur)
            {
                case HataTuru.BosMetin:
                    txtKaynak.Select();
                    return;
                case HataTuru.AyniDil:
                    cmbHedef.Select();
                    return;
            }

            lblBilgi.ForeColor = RenkHata;
            lblBilgi.Text = ex.Tur switch
            {
                HataTuru.Baglanti => "⚠ Bağlantı yok",
                HataTuru.ZamanAsimi => "⚠ Zaman aşımı",
                HataTuru.Kota => "⚠ Günlük limit doldu",
                _ => "⚠ Çeviri yapılamadı"
            };

            if (ex.TekrarDenenebilir)
            {
                var cevap = MessageBox.Show(this, ex.Message + "\n\nTekrar denensin mi?", BaslikBul(ex.Tur),
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                if (cevap == DialogResult.Retry)
                    await CevirAsync(tekrarDenemesi: true);
            }
            else
            {
                MessageBox.Show(this, ex.Message, BaslikBul(ex.Tur), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string BaslikBul(HataTuru tur) => tur switch
        {
            HataTuru.Baglanti => "İnternet bağlantısı yok",
            HataTuru.ZamanAsimi => "Zaman aşımı",
            HataTuru.Kota => "Günlük limit doldu",
            HataTuru.GecersizIstek => "Geçersiz istek",
            HataTuru.GecersizCevap => "Beklenmeyen cevap",
            _ => "Servis hatası"
        };

        // ───────────────────────────── Dil seçimi ve metin kutuları ─────────────────────────────

        private void cmbDil_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Hedefte "otomatik" yok; kaynak otomatikse değiştir düğmesi algılanan dili kullanır
            if (cmbKaynak.SelectedItem is Dil k && cmbHedef.SelectedItem is Dil h && k.Kod == h.Kod)
                Durum("Kaynak ve hedef dil aynı.", hata: true);
        }

        /// <summary>Kaynak ve hedef dili (ve metinleri) yer değiştirir.</summary>
        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

            Dil? yeniHedef = kaynak;
            if (kaynak.OtomatikMi)
            {
                // "Otomatik algıla" hedef olamaz: son çeviride algılanan dil varsa onu kullan
                yeniHedef = DilListesi.KoddanBul(_sonSonuc?.AlgilananDil);
                if (yeniHedef == null)
                {
                    Durum("Kaynak 'Otomatik algıla' iken değiştirmek için önce bir çeviri yapın ya da kaynak dili seçin.", hata: true);
                    return;
                }
            }

            cmbKaynak.SelectedItem = hedef;
            cmbHedef.SelectedItem = yeniHedef;

            if (txtCeviri.TextLength > 0)
            {
                txtKaynak.Text = txtCeviri.Text;
                txtCeviri.Clear();
                lblBilgi.Text = "";
            }
        }

        private void txtKaynak_TextChanged(object? sender, EventArgs e) => KarakterSayaciniGuncelle();

        private void KarakterSayaciniGuncelle()
        {
            int karakter = txtKaynak.TextLength;
            int limit = string.IsNullOrWhiteSpace(_ayarlar.Eposta)
                ? MyMemoryCeviriServisi.AnonimGunlukLimit
                : MyMemoryCeviriServisi.EpostaliGunlukLimit;

            string metin = $"{karakter:N0} karakter";
            int bayt = MetinBolucu.Bayt(txtKaynak.Text);
            if (bayt > MyMemoryCeviriServisi.ParcaBaytSiniri)
                metin += $" · {MetinBolucu.Bol(txtKaynak.Text, MyMemoryCeviriServisi.ParcaBaytSiniri).Count} parçada çevrilecek";
            metin += $" · günlük limit {limit:N0}";

            lblKarakter.Text = metin;
            lblKarakter.ForeColor = karakter > limit ? RenkHata : RenkNormal;
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtCeviri.Clear();
            lblBilgi.Text = "";
            _okuyucu?.Durdur();
            txtKaynak.Select();
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (txtCeviri.TextLength == 0)
            {
                Durum("Kopyalanacak çeviri yok.");
                return;
            }
            try
            {
                Clipboard.SetText(txtCeviri.Text);
                Durum("Çeviri panoya kopyalandı.");
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                Durum("Pano şu an başka bir uygulama tarafından kullanılıyor; tekrar deneyin.", hata: true);
            }
        }

        // ───────────────────────────── Sesli okuma ─────────────────────────────

        private void btnSesli_Click(object? sender, EventArgs e)
        {
            if (_okuyucu?.OkuyorMu == true)
            {
                _okuyucu.Durdur();
                return;
            }
            SesliOku();
        }

        private void SesliOku()
        {
            if (txtCeviri.TextLength == 0 || cmbHedef.SelectedItem is not Dil hedef)
            {
                Durum("Okunacak çeviri yok.");
                return;
            }

            try
            {
                var okuyucu = OkuyucuGetir();
                string dil = _sonSonuc?.HedefDil ?? hedef.Kod;
                bool uygunSes = okuyucu.Oku(txtCeviri.Text, dil);
                btnSesli.Text = "■ Durdur";
                Durum(uygunSes
                    ? $"{DilListesi.AdiniBul(dil)} okunuyor..."
                    : $"Bilgisayarda {DilListesi.AdiniBul(dil)} ses paketi yok; varsayılan sesle okunuyor " +
                      "(Windows Ayarları → Zaman ve dil → Konuşma'dan ses eklenebilir).");
            }
            catch (Exception ex) when (ex is PlatformNotSupportedException or InvalidOperationException
                                          or System.ComponentModel.Win32Exception)
            {
                Durum("Sesli okuma kullanılamıyor: " + ex.Message, hata: true);
            }
        }

        /// <summary>Ses motorunu ilk ihtiyaçta oluşturur (açılışı yavaşlatmasın diye).</summary>
        private SesliOkuyucu OkuyucuGetir()
        {
            if (_okuyucu != null) return _okuyucu;

            _okuyucu = new SesliOkuyucu();
            _okuyucu.Bitti += (_, _) =>
            {
                // Olay ses motorunun iş parçacığından gelir; arayüzü kendi iş parçacığında güncelle
                if (!IsDisposed && IsHandleCreated)
                    BeginInvoke((MethodInvoker)(() => btnSesli.Text = "🔊 Sesli Oku"));
            };
            return _okuyucu;
        }

        // ───────────────────────────── Geçmiş ─────────────────────────────

        private void GecmisiListele()
        {
            listGecmis.BeginUpdate();
            listGecmis.Items.Clear();
            foreach (var k in _gecmis.Ara(txtAra.Text))
            {
                string kisaDiller = $"{KisaKod(k.EtkinKaynakDil)}→{KisaKod(k.HedefDil)}";
                var satir = new ListViewItem(k.Tarih.Date == DateTime.Today
                    ? k.Tarih.ToString("HH:mm")
                    : k.Tarih.ToString("dd.MM"))
                {
                    Tag = k,
                    ToolTipText = $"{k.DilYonu}\n{Kisalt(k.KaynakMetin, 200)}\n→ {Kisalt(k.CeviriMetni, 200)}"
                };
                satir.SubItems.Add(kisaDiller);
                satir.SubItems.Add(Kisalt(k.KaynakMetin.ReplaceLineEndings(" "), 60));
                listGecmis.Items.Add(satir);
            }
            listGecmis.EndUpdate();
            lblGecmis.Text = $"Çeviri Geçmişi ({_gecmis.Sayi})";
        }

        private static string KisaKod(string kod) => kod.Split('-')[0].ToUpperInvariant();

        private static string Kisalt(string s, int max) => s.Length <= max ? s : s[..max] + "…";

        private void txtAra_TextChanged(object? sender, EventArgs e) => GecmisiListele();

        /// <summary>Geçmişteki bir kayda çift tıklayınca metinleri ve dilleri geri yükler.</summary>
        private void listGecmis_DoubleClick(object? sender, EventArgs e)
        {
            if (listGecmis.SelectedItems.Count == 0 || listGecmis.SelectedItems[0].Tag is not CeviriSonucu k) return;

            cmbKaynak.SelectedItem = DilListesi.KoddanBul(k.KaynakDil) ?? DilListesi.Otomatik;
            cmbHedef.SelectedItem = DilListesi.KoddanBul(k.HedefDil);
            txtKaynak.Text = k.KaynakMetin;
            SonucuGoster(k);
            Durum($"Geçmişten yüklendi ({k.Tarih:dd.MM.yyyy HH:mm}).");
        }

        private void listGecmis_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete) btnGecmisSil.PerformClick();
            if (e.KeyCode == Keys.Enter) listGecmis_DoubleClick(sender, e);
        }

        private void btnGecmisSil_Click(object? sender, EventArgs e)
        {
            if (listGecmis.SelectedItems.Count == 0 || listGecmis.SelectedItems[0].Tag is not CeviriSonucu k)
            {
                Durum("Silmek için geçmişten bir kayıt seçin.");
                return;
            }
            _gecmis.Sil(k);
            GecmisiKaydet();
        }

        private void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Sayi == 0) return;
            if (MessageBox.Show(this, $"{_gecmis.Sayi} kaydın tamamı silinsin mi?", "Geçmişi temizle",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            _gecmis.Temizle();
            GecmisiKaydet();
        }

        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Sayi == 0)
            {
                Durum("Kaydedilecek geçmiş yok.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Çeviri geçmişini kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt|CSV - Excel (*.csv)|*.csv",
                FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _gecmis.DisaAktar(dialog.FileName);
                Durum("Geçmiş kaydedildi: " + dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chkGecmisKaydet_CheckedChanged(object? sender, EventArgs e)
        {
            _ayarlar.GecmisiKaydet = chkGecmisKaydet.Checked;
            GecmisiKaydet();
        }

        /// <summary>Ayar açıksa geçmişi %AppData%\YMH219-Translator\gecmis.json'a yazar.</summary>
        private void GecmisiKaydet()
        {
            if (!_ayarlar.GecmisiKaydet) return;
            try
            {
                _gecmis.Kaydet(UygulamaKlasoru.GecmisDosyasi);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Durum("Geçmiş dosyaya yazılamadı: " + ex.Message, hata: true);
            }
        }

        // ───────────────────────────── Ayarlar ─────────────────────────────

        private void btnAyarlar_Click(object? sender, EventArgs e)
        {
            using var form = new AyarlarForm(_ayarlar, OkuyucuGetir);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            _myMemory.Eposta = _ayarlar.Eposta;
            try
            {
                AyarDeposu.Kaydet(_ayarlar, UygulamaKlasoru.AyarDosyasi);
                Durum("Ayarlar kaydedildi.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Durum("Ayarlar kaydedilemedi: " + ex.Message, hata: true);
            }
            KarakterSayaciniGuncelle();
        }

        // ───────────────────────────── Yardımcılar ─────────────────────────────

        /// <summary>İstek sürerken Çevir'i kapatır, İptal'i ve ilerleme çubuğunu gösterir.</summary>
        private void MesgulAyarla(bool mesgul)
        {
            _mesgul = mesgul;
            btnCevir.Enabled = !mesgul;
            btnDegistir.Enabled = !mesgul;
            btnIptal.Visible = mesgul;
            progress.Visible = mesgul;
        }

        private void Durum(string mesaj, bool hata = false)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? RenkHata : SystemColors.ControlText;
        }
    }
}
