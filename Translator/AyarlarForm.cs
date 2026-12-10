using Translator.Services;

namespace Translator
{
    /// <summary>
    /// Ayarlar penceresi: isteğe bağlı e-posta (günlük limiti artırır), otomatik sesli okuma,
    /// bilgisayarda kurulu sesler. Kontroller kodla oluşturulur (küçük bir pencere).
    /// </summary>
    public class AyarlarForm : Form
    {
        private readonly Ayarlar _ayarlar;
        private readonly TextBox txtEposta = new() { Width = 360 };
        private readonly CheckBox chkSesli = new() { AutoSize = true, Text = "Çeviri bitince sonucu otomatik sesli oku" };
        private readonly ListBox listSesler = new() { Width = 420, Height = 110 };
        private readonly Label lblHata = new() { AutoSize = true, ForeColor = Color.FromArgb(220, 38, 38) };

        /// <param name="ayarlar">Kaydet'e basılırsa bu nesne güncellenir.</param>
        /// <param name="okuyucuGetir">Kurulu sesleri listelemek için (ses motoru yoksa hata verebilir).</param>
        public AyarlarForm(Ayarlar ayarlar, Func<SesliOkuyucu> okuyucuGetir)
        {
            _ayarlar = ayarlar;

            Text = "Ayarlar";
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(16);

            var kaydet = new Button { Text = "Kaydet", Width = 100, Height = 32, DialogResult = DialogResult.None };
            var iptal = new Button { Text = "İptal", Width = 100, Height = 32, DialogResult = DialogResult.Cancel };
            kaydet.Click += Kaydet_Click;
            AcceptButton = kaydet;
            CancelButton = iptal;

            var duzen = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Dock = DockStyle.Fill
            };
            duzen.Controls.Add(Baslik("E-posta (isteğe bağlı)"));
            duzen.Controls.Add(new Label
            {
                AutoSize = true,
                MaximumSize = new Size(440, 0),
                ForeColor = Color.DimGray,
                Text = "MyMemory, e-posta verilirse günlük ücretsiz limiti 5.000 karakterden 50.000 karaktere " +
                       "çıkarır. Adres sadece bu bilgisayarda (%AppData%\\YMH219-Translator\\ayarlar.json) " +
                       "saklanır; kaynak koda ve GitHub'a gitmez."
            });
            duzen.Controls.Add(txtEposta);
            duzen.Controls.Add(lblHata);
            duzen.Controls.Add(Baslik("Sesli okuma"));
            duzen.Controls.Add(chkSesli);
            duzen.Controls.Add(new Label { AutoSize = true, ForeColor = Color.DimGray, Text = "Bilgisayarda kurulu sesler:" });
            duzen.Controls.Add(listSesler);

            var dugmeler = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
            dugmeler.Controls.Add(kaydet);
            dugmeler.Controls.Add(iptal);
            duzen.Controls.Add(dugmeler);
            Controls.Add(duzen);

            txtEposta.Text = ayarlar.Eposta ?? "";
            chkSesli.Checked = ayarlar.OtomatikSesliOku;
            SesleriListele(okuyucuGetir);
        }

        private static Label Baslik(string metin) => new()
        {
            AutoSize = true,
            Text = metin,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            Margin = new Padding(0, 10, 0, 4)
        };

        private void SesleriListele(Func<SesliOkuyucu> okuyucuGetir)
        {
            try
            {
                var sesler = okuyucuGetir().KuruluSesler().ToList();
                if (sesler.Count == 0)
                    listSesler.Items.Add("(kurulu ses bulunamadı)");
                foreach (var ses in sesler)
                    listSesler.Items.Add(ses);
            }
            catch (Exception ex) when (ex is PlatformNotSupportedException or InvalidOperationException
                                          or System.ComponentModel.Win32Exception)
            {
                listSesler.Items.Add("Ses motoruna ulaşılamadı: " + ex.Message);
            }
        }

        private void Kaydet_Click(object? sender, EventArgs e)
        {
            string eposta = txtEposta.Text.Trim();
            if (!AyarDeposu.EpostaGecerliMi(eposta))
            {
                lblHata.Text = "Geçerli bir e-posta yazın (ör. ad@ornek.com) ya da boş bırakın.";
                txtEposta.Select();
                return;
            }

            _ayarlar.Eposta = eposta.Length == 0 ? null : eposta;
            _ayarlar.OtomatikSesliOku = chkSesli.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
