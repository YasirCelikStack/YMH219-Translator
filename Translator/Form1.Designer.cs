namespace Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _myMemory.Dispose();
                _okuyucu?.Dispose();
                _iptal?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            headerPanel = new Panel();
            btnAyarlar = new Button();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            split = new SplitContainer();
            ceviriAlani = new TableLayoutPanel();
            dilCubugu = new FlowLayoutPanel();
            lblKaynakDil = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedefDil = new Label();
            cmbHedef = new ComboBox();
            btnCevir = new Button();
            btnIptal = new Button();
            txtKaynak = new TextBox();
            txtCeviri = new TextBox();
            kaynakAlt = new FlowLayoutPanel();
            btnTemizle = new Button();
            lblKarakter = new Label();
            ceviriAlt = new FlowLayoutPanel();
            btnKopyala = new Button();
            btnSesli = new Button();
            lblBilgi = new Label();
            gecmisPanel = new Panel();
            listGecmis = new ListView();
            colTarih = new ColumnHeader();
            colDiller = new ColumnHeader();
            colMetin = new ColumnHeader();
            gecmisAlt = new FlowLayoutPanel();
            btnGecmisSil = new Button();
            btnGecmisTemizle = new Button();
            btnDisaAktar = new Button();
            chkGecmisKaydet = new CheckBox();
            txtAra = new TextBox();
            lblGecmis = new Label();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            progress = new ToolStripProgressBar();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ceviriAlani.SuspendLayout();
            dilCubugu.SuspendLayout();
            kaynakAlt.SuspendLayout();
            ceviriAlt.SuspendLayout();
            gecmisPanel.SuspendLayout();
            gecmisAlt.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.BackColor = Color.FromArgb(30, 41, 59);
            headerPanel.Controls.Add(btnAyarlar);
            headerPanel.Controls.Add(lblAltBaslik);
            headerPanel.Controls.Add(lblBaslik);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1180, 72);
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(18, 8);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Çok Dilli Sözlük ve Çeviri";
            //
            // lblAltBaslik
            //
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltBaslik.Location = new Point(21, 44);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Text = "MyMemory API · HttpClient + async/await · Nesne Tabanlı Programlama (YMH 219)";
            //
            // btnAyarlar
            //
            btnAyarlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAyarlar.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btnAyarlar.FlatStyle = FlatStyle.Flat;
            btnAyarlar.ForeColor = Color.White;
            btnAyarlar.Location = new Point(1040, 20);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(120, 34);
            btnAyarlar.Text = "⚙ Ayarlar";
            btnAyarlar.Click += btnAyarlar_Click;
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.FixedPanel = FixedPanel.Panel2;
            split.Name = "split";
            split.Panel1.Controls.Add(ceviriAlani);
            split.Panel1.Padding = new Padding(12);
            split.Panel2.Controls.Add(gecmisPanel);
            split.Panel2.Padding = new Padding(0, 12, 12, 12);
            split.Size = new Size(1180, 626);
            split.SplitterDistance = 800;
            //
            // ceviriAlani
            //
            ceviriAlani.ColumnCount = 2;
            ceviriAlani.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ceviriAlani.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ceviriAlani.Controls.Add(dilCubugu, 0, 0);
            ceviriAlani.SetColumnSpan(dilCubugu, 2);
            ceviriAlani.Controls.Add(txtKaynak, 0, 1);
            ceviriAlani.Controls.Add(txtCeviri, 1, 1);
            ceviriAlani.Controls.Add(kaynakAlt, 0, 2);
            ceviriAlani.Controls.Add(ceviriAlt, 1, 2);
            ceviriAlani.Dock = DockStyle.Fill;
            ceviriAlani.Name = "ceviriAlani";
            ceviriAlani.RowCount = 3;
            ceviriAlani.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            ceviriAlani.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ceviriAlani.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            //
            // dilCubugu
            //
            dilCubugu.Controls.Add(lblKaynakDil);
            dilCubugu.Controls.Add(cmbKaynak);
            dilCubugu.Controls.Add(btnDegistir);
            dilCubugu.Controls.Add(lblHedefDil);
            dilCubugu.Controls.Add(cmbHedef);
            dilCubugu.Controls.Add(btnCevir);
            dilCubugu.Controls.Add(btnIptal);
            dilCubugu.Dock = DockStyle.Fill;
            dilCubugu.Name = "dilCubugu";
            dilCubugu.WrapContents = false;
            //
            // lblKaynakDil
            //
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Margin = new Padding(3, 12, 3, 0);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Text = "Kaynak:";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.Margin = new Padding(3, 8, 3, 0);
            cmbKaynak.MaxDropDownItems = 20;
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(190, 25);
            cmbKaynak.SelectedIndexChanged += cmbDil_SelectedIndexChanged;
            //
            // btnDegistir
            //
            btnDegistir.FlatStyle = FlatStyle.Flat;
            btnDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDegistir.Margin = new Padding(6, 6, 6, 0);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(44, 32);
            btnDegistir.Text = "⇄";
            btnDegistir.Click += btnDegistir_Click;
            //
            // lblHedefDil
            //
            lblHedefDil.AutoSize = true;
            lblHedefDil.Margin = new Padding(3, 12, 3, 0);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Text = "Hedef:";
            //
            // cmbHedef
            //
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.Margin = new Padding(3, 8, 3, 0);
            cmbHedef.MaxDropDownItems = 20;
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(190, 25);
            cmbHedef.SelectedIndexChanged += cmbDil_SelectedIndexChanged;
            //
            // btnCevir
            //
            btnCevir.BackColor = Color.FromArgb(37, 99, 235);
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Margin = new Padding(18, 4, 3, 0);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(150, 38);
            btnCevir.Text = "Çevir  (Ctrl+Enter)";
            btnCevir.UseVisualStyleBackColor = false;
            btnCevir.Click += btnCevir_Click;
            //
            // btnIptal
            //
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Margin = new Padding(6, 4, 3, 0);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(80, 38);
            btnIptal.Text = "İptal";
            btnIptal.Visible = false;
            btnIptal.Click += btnIptal_Click;
            //
            // txtKaynak
            //
            txtKaynak.AcceptsReturn = true;
            txtKaynak.Dock = DockStyle.Fill;
            txtKaynak.Font = new Font("Segoe UI", 12F);
            txtKaynak.Margin = new Padding(3, 3, 6, 3);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni yazın...";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            //
            // txtCeviri
            //
            txtCeviri.BackColor = Color.FromArgb(248, 250, 252);
            txtCeviri.Dock = DockStyle.Fill;
            txtCeviri.Font = new Font("Segoe UI", 12F);
            txtCeviri.Margin = new Padding(6, 3, 3, 3);
            txtCeviri.Multiline = true;
            txtCeviri.Name = "txtCeviri";
            txtCeviri.PlaceholderText = "Çeviri burada görünecek";
            txtCeviri.ReadOnly = true;
            txtCeviri.ScrollBars = ScrollBars.Vertical;
            //
            // kaynakAlt
            //
            kaynakAlt.Controls.Add(btnTemizle);
            kaynakAlt.Controls.Add(lblKarakter);
            kaynakAlt.Dock = DockStyle.Fill;
            kaynakAlt.Name = "kaynakAlt";
            kaynakAlt.WrapContents = false;
            //
            // btnTemizle
            //
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(90, 32);
            btnTemizle.Text = "Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // lblKarakter
            //
            lblKarakter.AutoSize = true;
            lblKarakter.ForeColor = Color.DimGray;
            lblKarakter.Margin = new Padding(8, 10, 3, 0);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Text = "0 karakter";
            //
            // ceviriAlt
            //
            ceviriAlt.Controls.Add(btnKopyala);
            ceviriAlt.Controls.Add(btnSesli);
            ceviriAlt.Controls.Add(lblBilgi);
            ceviriAlt.Dock = DockStyle.Fill;
            ceviriAlt.Name = "ceviriAlt";
            ceviriAlt.WrapContents = false;
            //
            // btnKopyala
            //
            btnKopyala.FlatStyle = FlatStyle.Flat;
            btnKopyala.Margin = new Padding(6, 3, 3, 3);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(90, 32);
            btnKopyala.Text = "Kopyala";
            btnKopyala.Click += btnKopyala_Click;
            //
            // btnSesli
            //
            btnSesli.FlatStyle = FlatStyle.Flat;
            btnSesli.Name = "btnSesli";
            btnSesli.Size = new Size(110, 32);
            btnSesli.Text = "🔊 Sesli Oku";
            btnSesli.Click += btnSesli_Click;
            //
            // lblBilgi
            //
            lblBilgi.AutoSize = true;
            lblBilgi.ForeColor = Color.DimGray;
            lblBilgi.Margin = new Padding(8, 10, 3, 0);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Text = "";
            //
            // gecmisPanel
            //
            gecmisPanel.BorderStyle = BorderStyle.FixedSingle;
            gecmisPanel.Controls.Add(listGecmis);
            gecmisPanel.Controls.Add(gecmisAlt);
            gecmisPanel.Controls.Add(txtAra);
            gecmisPanel.Controls.Add(lblGecmis);
            gecmisPanel.Dock = DockStyle.Fill;
            gecmisPanel.Name = "gecmisPanel";
            gecmisPanel.Padding = new Padding(8);
            //
            // lblGecmis
            //
            lblGecmis.Dock = DockStyle.Top;
            lblGecmis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGecmis.Name = "lblGecmis";
            lblGecmis.Size = new Size(340, 30);
            lblGecmis.Text = "Çeviri Geçmişi";
            //
            // txtAra
            //
            txtAra.Dock = DockStyle.Top;
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Geçmişte ara...";
            txtAra.TextChanged += txtAra_TextChanged;
            //
            // listGecmis
            //
            listGecmis.Columns.AddRange(new ColumnHeader[] { colTarih, colDiller, colMetin });
            listGecmis.Dock = DockStyle.Fill;
            listGecmis.FullRowSelect = true;
            listGecmis.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listGecmis.MultiSelect = false;
            listGecmis.Name = "listGecmis";
            listGecmis.ShowItemToolTips = true;
            listGecmis.UseCompatibleStateImageBehavior = false;
            listGecmis.View = View.Details;
            listGecmis.DoubleClick += listGecmis_DoubleClick;
            listGecmis.KeyDown += listGecmis_KeyDown;
            //
            // columns
            //
            colTarih.Text = "Saat";
            colTarih.Width = 70;
            colDiller.Text = "Diller";
            colDiller.Width = 70;
            colMetin.Text = "Metin";
            colMetin.Width = 190;
            //
            // gecmisAlt
            //
            gecmisAlt.Controls.Add(btnGecmisSil);
            gecmisAlt.Controls.Add(btnGecmisTemizle);
            gecmisAlt.Controls.Add(btnDisaAktar);
            gecmisAlt.Controls.Add(chkGecmisKaydet);
            gecmisAlt.Dock = DockStyle.Bottom;
            gecmisAlt.Name = "gecmisAlt";
            gecmisAlt.Padding = new Padding(0, 6, 0, 0);
            gecmisAlt.Size = new Size(340, 80);
            //
            // btnGecmisSil
            //
            btnGecmisSil.FlatStyle = FlatStyle.Flat;
            btnGecmisSil.Name = "btnGecmisSil";
            btnGecmisSil.Size = new Size(60, 30);
            btnGecmisSil.Text = "Sil";
            btnGecmisSil.Click += btnGecmisSil_Click;
            //
            // btnGecmisTemizle
            //
            btnGecmisTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(110, 30);
            btnGecmisTemizle.Text = "Tümünü Sil";
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            //
            // btnDisaAktar
            //
            btnDisaAktar.FlatStyle = FlatStyle.Flat;
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(130, 30);
            btnDisaAktar.Text = "Dosyaya Kaydet...";
            btnDisaAktar.Click += btnDisaAktar_Click;
            //
            // chkGecmisKaydet
            //
            chkGecmisKaydet.AutoSize = true;
            chkGecmisKaydet.Checked = true;
            chkGecmisKaydet.Margin = new Padding(3, 8, 3, 0);
            chkGecmisKaydet.Name = "chkGecmisKaydet";
            chkGecmisKaydet.Text = "Geçmişi otomatik kaydet";
            chkGecmisKaydet.CheckedChanged += chkGecmisKaydet_CheckedChanged;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, progress });
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1180, 24);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // progress
            //
            progress.MarqueeAnimationSpeed = 30;
            progress.Name = "progress";
            progress.Size = new Size(140, 16);
            progress.Style = ProgressBarStyle.Marquee;
            progress.Visible = false;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1180, 722);
            Controls.Add(split);
            Controls.Add(headerPanel);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1050, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Sözlük ve Çeviri — YMH219";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ceviriAlani.ResumeLayout(false);
            ceviriAlani.PerformLayout();
            dilCubugu.ResumeLayout(false);
            dilCubugu.PerformLayout();
            kaynakAlt.ResumeLayout(false);
            kaynakAlt.PerformLayout();
            ceviriAlt.ResumeLayout(false);
            ceviriAlt.PerformLayout();
            gecmisPanel.ResumeLayout(false);
            gecmisPanel.PerformLayout();
            gecmisAlt.ResumeLayout(false);
            gecmisAlt.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel headerPanel;
        private Button btnAyarlar;
        private Label lblAltBaslik;
        private Label lblBaslik;
        private SplitContainer split;
        private TableLayoutPanel ceviriAlani;
        private FlowLayoutPanel dilCubugu;
        private Label lblKaynakDil;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedef;
        private Button btnCevir;
        private Button btnIptal;
        private TextBox txtKaynak;
        private TextBox txtCeviri;
        private FlowLayoutPanel kaynakAlt;
        private Button btnTemizle;
        private Label lblKarakter;
        private FlowLayoutPanel ceviriAlt;
        private Button btnKopyala;
        private Button btnSesli;
        private Label lblBilgi;
        private Panel gecmisPanel;
        private ListView listGecmis;
        private ColumnHeader colTarih;
        private ColumnHeader colDiller;
        private ColumnHeader colMetin;
        private FlowLayoutPanel gecmisAlt;
        private Button btnGecmisSil;
        private Button btnGecmisTemizle;
        private Button btnDisaAktar;
        private CheckBox chkGecmisKaydet;
        private TextBox txtAra;
        private Label lblGecmis;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar progress;
    }
}
