using System.Windows.Forms;
using System.Xml.Linq;
using static ReaLTaiizor.Drawing.Poison.PoisonPaint;


namespace FershaOtomasyon.Forms
{
    partial class FrmYonetim
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelUst = new Panel();
            btnKapat = new ReaLTaiizor.Controls.HopeButton();
            lblBaslik = new Label();
            panelMenu = new Panel();
            btnStoklar = new ReaLTaiizor.Controls.HopeButton();
            btnKategoriler = new ReaLTaiizor.Controls.HopeButton();
            btnMasalar = new ReaLTaiizor.Controls.HopeButton();
            btnKullanicilar = new ReaLTaiizor.Controls.HopeButton();
            btnCalisanlar = new ReaLTaiizor.Controls.HopeButton();
            dgvListe = new DataGridView();
            panelCalisan = new ReaLTaiizor.Controls.CyberGroupBox();
            btnCalisanKaydet = new ReaLTaiizor.Controls.HopeButton();
            cmbCalisanDurum = new ReaLTaiizor.Controls.HopeComboBox();
            lblCalisanDurum = new Label();
            txtCalisanMaas = new ReaLTaiizor.Controls.HopeTextBox();
            lblCalisanMaas = new Label();
            cmbCalisanGorev = new ReaLTaiizor.Controls.HopeComboBox();
            lblCalisanGorev = new Label();
            txtCalisanTelefon = new ReaLTaiizor.Controls.HopeTextBox();
            lblCalisanTelefon = new Label();
            txtCalisanSoyad = new ReaLTaiizor.Controls.HopeTextBox();
            lblCalisanSoyad = new Label();
            txtCalisanAd = new ReaLTaiizor.Controls.HopeTextBox();
            lblCalisanAd = new Label();
            panelKullanici = new ReaLTaiizor.Controls.CyberGroupBox();
            btnKullaniciKaydet = new ReaLTaiizor.Controls.HopeButton();
            cmbKullaniciCalisan = new ReaLTaiizor.Controls.HopeComboBox();
            lblKullaniciCalisan = new Label();
            cmbKullaniciDurum = new ReaLTaiizor.Controls.HopeComboBox();
            lblKullaniciDurum = new Label();
            cmbKullaniciRol = new ReaLTaiizor.Controls.HopeComboBox();
            lblKullaniciRol = new Label();
            txtKullaniciSifre = new ReaLTaiizor.Controls.HopeTextBox();
            lblKullaniciSifre = new Label();
            txtKullaniciAdi = new ReaLTaiizor.Controls.HopeTextBox();
            lblKullaniciAdi = new Label();
            panelMasa = new ReaLTaiizor.Controls.CyberGroupBox();
            btnMasaKaydet = new ReaLTaiizor.Controls.HopeButton();
            cmbMasaDurum = new ReaLTaiizor.Controls.HopeComboBox();
            lblMasaDurum = new Label();
            txtMasaKapasite = new ReaLTaiizor.Controls.HopeTextBox();
            lblMasaKapasite = new Label();
            txtMasaKod = new ReaLTaiizor.Controls.HopeTextBox();
            lblMasaKod = new Label();
            panelKategori = new ReaLTaiizor.Controls.CyberGroupBox();
            btnKategoriKaydet = new ReaLTaiizor.Controls.HopeButton();
            txtKategoriSira = new ReaLTaiizor.Controls.HopeTextBox();
            lblKategoriSira = new Label();
            txtKategoriAd = new ReaLTaiizor.Controls.HopeTextBox();
            lblKategoriAd = new Label();
            panelStok = new ReaLTaiizor.Controls.CyberGroupBox();
            btnStokKaydet = new ReaLTaiizor.Controls.HopeButton();
            txtStokFiyat = new ReaLTaiizor.Controls.HopeTextBox();
            lblStokFiyat = new Label();
            txtStokMin = new ReaLTaiizor.Controls.HopeTextBox();
            lblStokMin = new Label();
            txtStokMiktar = new ReaLTaiizor.Controls.HopeTextBox();
            lblStokMiktar = new Label();
            cmbStokBirim = new ReaLTaiizor.Controls.HopeComboBox();
            lblStokBirim = new Label();
            txtStokUrun = new ReaLTaiizor.Controls.HopeTextBox();
            lblStokUrun = new Label();
            panelAltButonlar = new Panel();
            btnTemizle = new ReaLTaiizor.Controls.HopeButton();
            btnSil = new ReaLTaiizor.Controls.HopeButton();
            panelUst.SuspendLayout();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListe).BeginInit();
            panelCalisan.SuspendLayout();
            panelKullanici.SuspendLayout();
            panelMasa.SuspendLayout();
            panelKategori.SuspendLayout();
            panelStok.SuspendLayout();
            panelAltButonlar.SuspendLayout();
            SuspendLayout();
            // 
            // panelUst
            // 
            panelUst.BackColor = Color.FromArgb(20, 25, 35);
            panelUst.Controls.Add(btnKapat);
            panelUst.Controls.Add(lblBaslik);
            panelUst.Dock = DockStyle.Top;
            panelUst.Location = new Point(0, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1740, 60);
            panelUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(150, 150, 150);
            lblBaslik.Location = new Point(12, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "⚙️ YÖNETİM PANELİ";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKapat.Location = new Point(1640, 12);
            btnKapat.Name = "btnKapat";
            btnKapat.PrimaryColor = Color.FromArgb(220, 70, 70);
            btnKapat.Size = new Size(90, 35);
            btnKapat.TabIndex = 1;
            btnKapat.Text = "KAPAT";
            btnKapat.TextColor = Color.White;
            btnKapat.Click += btnKapat_Click;
            // 
            // panelMenu
            // 
            panelMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelMenu.BackColor = Color.FromArgb(35, 35, 45);
            panelMenu.Controls.Add(btnStoklar);
            panelMenu.Controls.Add(btnKategoriler);
            panelMenu.Controls.Add(btnMasalar);
            panelMenu.Controls.Add(btnKullanicilar);
            panelMenu.Controls.Add(btnCalisanlar);
            panelMenu.Location = new Point(12, 70);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(1716, 50);
            panelMenu.TabIndex = 1;
            // 
            // btnCalisanlar
            // 
            btnCalisanlar.Cursor = Cursors.Hand;
            btnCalisanlar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCalisanlar.Location = new Point(15, 9);
            btnCalisanlar.Name = "btnCalisanlar";
            btnCalisanlar.PrimaryColor = Color.FromArgb(70, 130, 180);
            btnCalisanlar.Size = new Size(150, 32);
            btnCalisanlar.TabIndex = 0;
            btnCalisanlar.Text = "👥 ÇALIŞANLAR";
            btnCalisanlar.TextColor = Color.White;
            btnCalisanlar.Click += btnCalisanlar_Click;
            // 
            // btnKullanicilar
            // 
            btnKullanicilar.Cursor = Cursors.Hand;
            btnKullanicilar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKullanicilar.Location = new Point(180, 9);
            btnKullanicilar.Name = "btnKullanicilar";
            btnKullanicilar.PrimaryColor = Color.FromArgb(0, 150, 136);
            btnKullanicilar.Size = new Size(160, 32);
            btnKullanicilar.TabIndex = 1;
            btnKullanicilar.Text = "🔐 KULLANICILAR";
            btnKullanicilar.TextColor = Color.White;
            btnKullanicilar.Click += btnKullanicilar_Click;
            // 
            // btnMasalar
            // 
            btnMasalar.Cursor = Cursors.Hand;
            btnMasalar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMasalar.Location = new Point(355, 9);
            btnMasalar.Name = "btnMasalar";
            btnMasalar.PrimaryColor = Color.FromArgb(60, 179, 113);
            btnMasalar.Size = new Size(140, 32);
            btnMasalar.TabIndex = 2;
            btnMasalar.Text = "🪑 MASALAR";
            btnMasalar.TextColor = Color.White;
            btnMasalar.Click += btnMasalar_Click;
            // 
            // btnKategoriler
            // 
            btnKategoriler.Cursor = Cursors.Hand;
            btnKategoriler.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKategoriler.Location = new Point(510, 9);
            btnKategoriler.Name = "btnKategoriler";
            btnKategoriler.PrimaryColor = Color.FromArgb(255, 127, 80);
            btnKategoriler.Size = new Size(150, 32);
            btnKategoriler.TabIndex = 3;
            btnKategoriler.Text = "📂 KATEGORİLER";
            btnKategoriler.TextColor = Color.White;
            btnKategoriler.Click += btnKategoriler_Click;
            // 
            // btnStoklar
            // 
            btnStoklar.Cursor = Cursors.Hand;
            btnStoklar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStoklar.Location = new Point(675, 9);
            btnStoklar.Name = "btnStoklar";
            btnStoklar.PrimaryColor = Color.FromArgb(138, 106, 193);
            btnStoklar.Size = new Size(140, 32);
            btnStoklar.TabIndex = 4;
            btnStoklar.Text = "📦 STOKLAR";
            btnStoklar.TextColor = Color.White;
            btnStoklar.Click += btnStoklar_Click;
            // 
            // dgvListe
            // 
            dgvListe.AllowUserToAddRows = false;
            dgvListe.AllowUserToDeleteRows = false;
            dgvListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListe.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvListe.BorderStyle = BorderStyle.None;
            dgvListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListe.Location = new Point(12, 130);
            dgvListe.MultiSelect = false;
            dgvListe.Name = "dgvListe";
            dgvListe.ReadOnly = true;
            dgvListe.RowTemplate.Height = 35;
            dgvListe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListe.Size = new Size(1080, 790);
            dgvListe.TabIndex = 2;
            dgvListe.CellClick += dgvListe_CellClick;
            // 
            // panelCalisan
            // 
            panelCalisan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelCalisan.BackColor = Color.Transparent;
            panelCalisan.Controls.Add(btnCalisanKaydet);
            panelCalisan.Controls.Add(cmbCalisanDurum);
            panelCalisan.Controls.Add(lblCalisanDurum);
            panelCalisan.Controls.Add(txtCalisanMaas);
            panelCalisan.Controls.Add(lblCalisanMaas);
            panelCalisan.Controls.Add(cmbCalisanGorev);
            panelCalisan.Controls.Add(lblCalisanGorev);
            panelCalisan.Controls.Add(txtCalisanTelefon);
            panelCalisan.Controls.Add(lblCalisanTelefon);
            panelCalisan.Controls.Add(txtCalisanSoyad);
            panelCalisan.Controls.Add(lblCalisanSoyad);
            panelCalisan.Controls.Add(txtCalisanAd);
            panelCalisan.Controls.Add(lblCalisanAd);
            panelCalisan.ForeColor = Color.Gainsboro;
            panelCalisan.Location = new Point(1105, 130);
            panelCalisan.Name = "panelCalisan";
            panelCalisan.Size = new Size(623, 330);
            panelCalisan.TabIndex = 3;
            panelCalisan.TabStop = false;
            panelCalisan.Text = "Çalışan Bilgileri";
            // 
            // lblCalisanAd
            // 
            lblCalisanAd.AutoSize = true;
            lblCalisanAd.ForeColor = Color.Gainsboro;
            lblCalisanAd.Font = new Font("Segoe UI", 11F);
            lblCalisanAd.Location = new Point(15, 28);
            lblCalisanAd.Name = "lblCalisanAd";
            lblCalisanAd.Size = new Size(28, 20);
            lblCalisanAd.TabIndex = 0;
            lblCalisanAd.Text = "Ad:";
            // 
            // txtCalisanAd
            // 
            txtCalisanAd.BackColor = Color.FromArgb(30, 30, 40);
            txtCalisanAd.BaseColor = Color.FromArgb(30, 30, 40);
            txtCalisanAd.BorderColorA = Color.FromArgb(70, 130, 180);
            txtCalisanAd.BorderColorB = Color.FromArgb(50, 100, 150);
            txtCalisanAd.Font = new Font("Segoe UI", 11F);
            txtCalisanAd.ForeColor = Color.White;
            txtCalisanAd.Location = new Point(15, 51);
            txtCalisanAd.Name = "txtCalisanAd";
            txtCalisanAd.PasswordChar = '\0';
            txtCalisanAd.Size = new Size(590, 35);
            txtCalisanAd.TabIndex = 1;
            txtCalisanAd.UseSystemPasswordChar = false;
            // 
            // lblCalisanSoyad
            // 
            lblCalisanSoyad.AutoSize = true;
            lblCalisanSoyad.ForeColor = Color.Gainsboro;
            lblCalisanSoyad.Font = new Font("Segoe UI", 11F);
            lblCalisanSoyad.Location = new Point(15, 96);
            lblCalisanSoyad.Name = "lblCalisanSoyad";
            lblCalisanSoyad.Size = new Size(51, 20);
            lblCalisanSoyad.TabIndex = 2;
            lblCalisanSoyad.Text = "Soyad:";
            // 
            // txtCalisanSoyad
            // 
            txtCalisanSoyad.BackColor = Color.FromArgb(30, 30, 40);
            txtCalisanSoyad.BaseColor = Color.FromArgb(30, 30, 40);
            txtCalisanSoyad.BorderColorA = Color.FromArgb(70, 130, 180);
            txtCalisanSoyad.BorderColorB = Color.FromArgb(50, 100, 150);
            txtCalisanSoyad.Font = new Font("Segoe UI", 11F);
            txtCalisanSoyad.ForeColor = Color.White;
            txtCalisanSoyad.Location = new Point(15, 119);
            txtCalisanSoyad.Name = "txtCalisanSoyad";
            txtCalisanSoyad.PasswordChar = '\0';
            txtCalisanSoyad.Size = new Size(590, 35);
            txtCalisanSoyad.TabIndex = 3;
            txtCalisanSoyad.UseSystemPasswordChar = false;
            // 
            // lblCalisanTelefon
            // 
            lblCalisanTelefon.AutoSize = true;
            lblCalisanTelefon.ForeColor = Color.Gainsboro;
            lblCalisanTelefon.Font = new Font("Segoe UI", 11F);
            lblCalisanTelefon.Location = new Point(15, 164);
            lblCalisanTelefon.Name = "lblCalisanTelefon";
            lblCalisanTelefon.Size = new Size(62, 20);
            lblCalisanTelefon.TabIndex = 4;
            lblCalisanTelefon.Text = "Telefon:";
            // 
            // txtCalisanTelefon
            // 
            txtCalisanTelefon.BackColor = Color.FromArgb(30, 30, 40);
            txtCalisanTelefon.BaseColor = Color.FromArgb(30, 30, 40);
            txtCalisanTelefon.BorderColorA = Color.FromArgb(70, 130, 180);
            txtCalisanTelefon.BorderColorB = Color.FromArgb(50, 100, 150);
            txtCalisanTelefon.Font = new Font("Segoe UI", 11F);
            txtCalisanTelefon.ForeColor = Color.White;
            txtCalisanTelefon.Location = new Point(15, 187);
            txtCalisanTelefon.Name = "txtCalisanTelefon";
            txtCalisanTelefon.PasswordChar = '\0';
            txtCalisanTelefon.Size = new Size(590, 35);
            txtCalisanTelefon.TabIndex = 5;
            txtCalisanTelefon.UseSystemPasswordChar = false;
            // 
            // lblCalisanGorev
            // 
            lblCalisanGorev.AutoSize = true;
            lblCalisanGorev.ForeColor = Color.Gainsboro;
            lblCalisanGorev.Font = new Font("Segoe UI", 11F);
            lblCalisanGorev.Location = new Point(15, 232);
            lblCalisanGorev.Name = "lblCalisanGorev";
            lblCalisanGorev.Size = new Size(52, 20);
            lblCalisanGorev.TabIndex = 6;
            lblCalisanGorev.Text = "Görev:";
            // 
            // cmbCalisanGorev
            // 
            cmbCalisanGorev.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCalisanGorev.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCalisanGorev.FlatStyle = FlatStyle.Flat;
            cmbCalisanGorev.Font = new Font("Segoe UI", 11F);
            cmbCalisanGorev.FormattingEnabled = true;
            cmbCalisanGorev.ItemHeight = 24;
            cmbCalisanGorev.Items.AddRange(new object[] { "GARSON", "ASCI", "KASIYER", "SEF" });
            cmbCalisanGorev.Location = new Point(15, 255);
            cmbCalisanGorev.Name = "cmbCalisanGorev";
            cmbCalisanGorev.Size = new Size(280, 30);
            cmbCalisanGorev.TabIndex = 7;
            // 
            // lblCalisanMaas
            // 
            lblCalisanMaas.AutoSize = true;
            lblCalisanMaas.ForeColor = Color.Gainsboro;
            lblCalisanMaas.Font = new Font("Segoe UI", 11F);
            lblCalisanMaas.Location = new Point(310, 232);
            lblCalisanMaas.Name = "lblCalisanMaas";
            lblCalisanMaas.Size = new Size(47, 20);
            lblCalisanMaas.TabIndex = 8;
            lblCalisanMaas.Text = "Maaş:";
            // 
            // txtCalisanMaas
            // 
            txtCalisanMaas.BackColor = Color.FromArgb(30, 30, 40);
            txtCalisanMaas.BaseColor = Color.FromArgb(30, 30, 40);
            txtCalisanMaas.BorderColorA = Color.FromArgb(70, 130, 180);
            txtCalisanMaas.BorderColorB = Color.FromArgb(50, 100, 150);
            txtCalisanMaas.Font = new Font("Segoe UI", 11F);
            txtCalisanMaas.ForeColor = Color.White;
            txtCalisanMaas.Location = new Point(310, 255);
            txtCalisanMaas.Name = "txtCalisanMaas";
            txtCalisanMaas.PasswordChar = '\0';
            txtCalisanMaas.Size = new Size(295, 35);
            txtCalisanMaas.TabIndex = 9;
            txtCalisanMaas.UseSystemPasswordChar = false;
            // 
            // lblCalisanDurum
            // 
            lblCalisanDurum.AutoSize = true;
            lblCalisanDurum.ForeColor = Color.Gainsboro;
            lblCalisanDurum.Font = new Font("Segoe UI", 11F);
            lblCalisanDurum.Location = new Point(15, 300);
            lblCalisanDurum.Name = "lblCalisanDurum";
            lblCalisanDurum.Size = new Size(56, 20);
            lblCalisanDurum.TabIndex = 10;
            lblCalisanDurum.Text = "Durum:";
            // 
            // cmbCalisanDurum
            // 
            cmbCalisanDurum.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCalisanDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCalisanDurum.FlatStyle = FlatStyle.Flat;
            cmbCalisanDurum.Font = new Font("Segoe UI", 11F);
            cmbCalisanDurum.FormattingEnabled = true;
            cmbCalisanDurum.ItemHeight = 24;
            cmbCalisanDurum.Items.AddRange(new object[] { "AKTIF", "IZINLI", "AYRILDI" });
            cmbCalisanDurum.Location = new Point(15, 323);
            cmbCalisanDurum.Name = "cmbCalisanDurum";
            cmbCalisanDurum.Size = new Size(280, 30);
            cmbCalisanDurum.TabIndex = 11;
            // 
            // btnCalisanKaydet
            // 
            btnCalisanKaydet.Cursor = Cursors.Hand;
            btnCalisanKaydet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCalisanKaydet.Location = new Point(310, 318);
            btnCalisanKaydet.Name = "btnCalisanKaydet";
            btnCalisanKaydet.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnCalisanKaydet.Size = new Size(295, 40);
            btnCalisanKaydet.TabIndex = 12;
            btnCalisanKaydet.Text = "💾 KAYDET";
            btnCalisanKaydet.TextColor = Color.White;
            btnCalisanKaydet.Click += btnCalisanKaydet_Click;
            // 
            // panelKullanici
            // 
            panelKullanici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelKullanici.BackColor = Color.Transparent;
            panelKullanici.Controls.Add(btnKullaniciKaydet);
            panelKullanici.Controls.Add(cmbKullaniciCalisan);
            panelKullanici.Controls.Add(lblKullaniciCalisan);
            panelKullanici.Controls.Add(cmbKullaniciDurum);
            panelKullanici.Controls.Add(lblKullaniciDurum);
            panelKullanici.Controls.Add(cmbKullaniciRol);
            panelKullanici.Controls.Add(lblKullaniciRol);
            panelKullanici.Controls.Add(txtKullaniciSifre);
            panelKullanici.Controls.Add(lblKullaniciSifre);
            panelKullanici.Controls.Add(txtKullaniciAdi);
            panelKullanici.Controls.Add(lblKullaniciAdi);
            panelKullanici.ForeColor = Color.Gainsboro;
            panelKullanici.Location = new Point(1105, 130);
            panelKullanici.Name = "panelKullanici";
            panelKullanici.Size = new Size(623, 330);
            panelKullanici.TabIndex = 4;
            panelKullanici.TabStop = false;
            panelKullanici.Text = "Kullanıcı Bilgileri";
            panelKullanici.Visible = false;
            // 
            // (Kullanici paneli içeriği aynı, sadece genişlikler 590'a çıkarıldı)
            lblKullaniciAdi = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 28), Text = "Kullanıcı Adı:" };
            txtKullaniciAdi = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(15, 51), Size = new Size(590, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(0, 150, 136), BorderColorB = Color.FromArgb(0, 120, 110), ForeColor = Color.White };
            lblKullaniciSifre = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 96), Text = "Şifre:" };
            txtKullaniciSifre = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(15, 119), Size = new Size(590, 35), Font = new Font("Segoe UI", 11F), PasswordChar = '*', BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(0, 150, 136), BorderColorB = Color.FromArgb(0, 120, 110), ForeColor = Color.White };
            lblKullaniciRol = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 164), Text = "Rol:" };
            cmbKullaniciRol = new ReaLTaiizor.Controls.HopeComboBox { Location = new Point(15, 187), Size = new Size(280, 30), Font = new Font("Segoe UI", 11F), Items = { "ADMIN", "MUDUR", "KASIYER", "GARSON", "ASCI" } };
            lblKullaniciDurum = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(310, 164), Text = "Durum:" };
            cmbKullaniciDurum = new ReaLTaiizor.Controls.HopeComboBox { Location = new Point(310, 187), Size = new Size(295, 30), Font = new Font("Segoe UI", 11F), Items = { "AKTIF", "PASIF" } };
            lblKullaniciCalisan = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 232), Text = "Çalışan:" };
            cmbKullaniciCalisan = new ReaLTaiizor.Controls.HopeComboBox { Location = new Point(15, 255), Size = new Size(590, 30), Font = new Font("Segoe UI", 11F) };
            btnKullaniciKaydet = new ReaLTaiizor.Controls.HopeButton { Location = new Point(15, 300), Size = new Size(590, 40), Text = "💾 KAYDET", Font = new Font("Segoe UI", 11F, FontStyle.Bold), PrimaryColor = Color.FromArgb(80, 200, 120), TextColor = Color.White };
            btnKullaniciKaydet.Click += btnKullaniciKaydet_Click;

            panelKullanici.Controls.AddRange(new Control[] { lblKullaniciAdi, txtKullaniciAdi, lblKullaniciSifre, txtKullaniciSifre, lblKullaniciRol, cmbKullaniciRol, lblKullaniciDurum, cmbKullaniciDurum, lblKullaniciCalisan, cmbKullaniciCalisan, btnKullaniciKaydet });
            // 
            // panelMasa
            // 
            panelMasa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelMasa.BackColor = Color.Transparent;
            panelMasa.Controls.Add(btnMasaKaydet);
            panelMasa.Controls.Add(cmbMasaDurum);
            panelMasa.Controls.Add(lblMasaDurum);
            panelMasa.Controls.Add(txtMasaKapasite);
            panelMasa.Controls.Add(lblMasaKapasite);
            panelMasa.Controls.Add(txtMasaKod);
            panelMasa.Controls.Add(lblMasaKod);
            panelMasa.ForeColor = Color.Gainsboro;
            panelMasa.Location = new Point(1105, 130);
            panelMasa.Name = "panelMasa";
            panelMasa.Size = new Size(623, 240);
            panelMasa.TabIndex = 5;
            panelMasa.TabStop = false;
            panelMasa.Text = "Masa Bilgileri";
            panelMasa.Visible = false;
            // 
            // (Masa paneli benzer şekilde genişletildi - 590px)
            lblMasaKod = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 28), Text = "Masa Kodu:" };
            txtMasaKod = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(15, 51), Size = new Size(280, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(60, 179, 113), BorderColorB = Color.FromArgb(50, 150, 100), ForeColor = Color.White };
            lblMasaKapasite = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(310, 28), Text = "Kapasite:" };
            txtMasaKapasite = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(310, 51), Size = new Size(295, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(60, 179, 113), BorderColorB = Color.FromArgb(50, 150, 100), ForeColor = Color.White };
            lblMasaDurum = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 96), Text = "Durum:" };
            cmbMasaDurum = new ReaLTaiizor.Controls.HopeComboBox { Location = new Point(15, 119), Size = new Size(280, 30), Font = new Font("Segoe UI", 11F), Items = { "UYGUN", "DOLU", "REZERVE", "TEMIZLIKTE" } };
            btnMasaKaydet = new ReaLTaiizor.Controls.HopeButton { Location = new Point(15, 164), Size = new Size(590, 40), Text = "💾 KAYDET", Font = new Font("Segoe UI", 11F, FontStyle.Bold), PrimaryColor = Color.FromArgb(80, 200, 120), TextColor = Color.White };
            btnMasaKaydet.Click += btnMasaKaydet_Click;

            panelMasa.Controls.AddRange(new Control[] { lblMasaKod, txtMasaKod, lblMasaKapasite, txtMasaKapasite, lblMasaDurum, cmbMasaDurum, btnMasaKaydet });
            // 
            // panelKategori
            // 
            panelKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelKategori.BackColor = Color.Transparent;
            panelKategori.Controls.Add(btnKategoriKaydet);
            panelKategori.Controls.Add(txtKategoriSira);
            panelKategori.Controls.Add(lblKategoriSira);
            panelKategori.Controls.Add(txtKategoriAd);
            panelKategori.Controls.Add(lblKategoriAd);
            panelKategori.ForeColor = Color.Gainsboro;
            panelKategori.Location = new Point(1105, 130);
            panelKategori.Name = "panelKategori";
            panelKategori.Size = new Size(623, 190);
            panelKategori.TabIndex = 6;
            panelKategori.TabStop = false;
            panelKategori.Text = "Kategori Bilgileri";
            panelKategori.Visible = false;
            // 
            lblKategoriAd = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 28), Text = "Kategori Adı:" };
            txtKategoriAd = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(15, 51), Size = new Size(480, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(255, 127, 80), BorderColorB = Color.FromArgb(220, 100, 60), ForeColor = Color.White };
            lblKategoriSira = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(510, 28), Text = "Sıra:" };
            txtKategoriSira = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(510, 51), Size = new Size(95, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(255, 127, 80), BorderColorB = Color.FromArgb(220, 100, 60), ForeColor = Color.White };
            btnKategoriKaydet = new ReaLTaiizor.Controls.HopeButton { Location = new Point(15, 100), Size = new Size(590, 40), Text = "💾 KAYDET", Font = new Font("Segoe UI", 11F, FontStyle.Bold), PrimaryColor = Color.FromArgb(80, 200, 120), TextColor = Color.White };
            btnKategoriKaydet.Click += btnKategoriKaydet_Click;

            panelKategori.Controls.AddRange(new Control[] { lblKategoriAd, txtKategoriAd, lblKategoriSira, txtKategoriSira, btnKategoriKaydet });
            // 
            // panelStok
            // 
            panelStok.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelStok.BackColor = Color.Transparent;
            panelStok.Controls.Add(btnStokKaydet);
            panelStok.Controls.Add(txtStokFiyat);
            panelStok.Controls.Add(lblStokFiyat);
            panelStok.Controls.Add(txtStokMin);
            panelStok.Controls.Add(lblStokMin);
            panelStok.Controls.Add(txtStokMiktar);
            panelStok.Controls.Add(lblStokMiktar);
            panelStok.Controls.Add(cmbStokBirim);
            panelStok.Controls.Add(lblStokBirim);
            panelStok.Controls.Add(txtStokUrun);
            panelStok.Controls.Add(lblStokUrun);
            panelStok.ForeColor = Color.Gainsboro;
            panelStok.Location = new Point(1105, 130);
            panelStok.Name = "panelStok";
            panelStok.Size = new Size(623, 280);
            panelStok.TabIndex = 7;
            panelStok.TabStop = false;
            panelStok.Text = "Stok Bilgileri";
            panelStok.Visible = false;
            // 
            lblStokUrun = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 28), Text = "Ürün Adı:" };
            txtStokUrun = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(15, 51), Size = new Size(590, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(138, 106, 193), BorderColorB = Color.FromArgb(110, 80, 160), ForeColor = Color.White };
            lblStokBirim = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 96), Text = "Birim:" };
            cmbStokBirim = new ReaLTaiizor.Controls.HopeComboBox { Location = new Point(15, 119), Size = new Size(280, 30), Font = new Font("Segoe UI", 11F), Items = { "ADET", "KG", "LT", "PORSIYON" } };
            lblStokMiktar = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(310, 96), Text = "Miktar:" };
            txtStokMiktar = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(310, 119), Size = new Size(295, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(138, 106, 193), BorderColorB = Color.FromArgb(110, 80, 160), ForeColor = Color.White };
            lblStokMin = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(15, 164), Text = "Min Miktar:" };
            txtStokMin = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(15, 187), Size = new Size(280, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(138, 106, 193), BorderColorB = Color.FromArgb(110, 80, 160), ForeColor = Color.White };
            lblStokFiyat = new Label { AutoSize = true, ForeColor = Color.Gainsboro, Font = new Font("Segoe UI", 11F), Location = new Point(310, 164), Text = "Birim Fiyat:" };
            txtStokFiyat = new ReaLTaiizor.Controls.HopeTextBox { Location = new Point(310, 187), Size = new Size(295, 35), Font = new Font("Segoe UI", 11F), BackColor = Color.FromArgb(30, 30, 40), BaseColor = Color.FromArgb(30, 30, 40), BorderColorA = Color.FromArgb(138, 106, 193), BorderColorB = Color.FromArgb(110, 80, 160), ForeColor = Color.White };
            btnStokKaydet = new ReaLTaiizor.Controls.HopeButton { Location = new Point(15, 232), Size = new Size(590, 40), Text = "💾 KAYDET", Font = new Font("Segoe UI", 11F, FontStyle.Bold), PrimaryColor = Color.FromArgb(80, 200, 120), TextColor = Color.White };
            btnStokKaydet.Click += btnStokKaydet_Click;

            panelStok.Controls.AddRange(new Control[] { lblStokUrun, txtStokUrun, lblStokBirim, cmbStokBirim, lblStokMiktar, txtStokMiktar, lblStokMin, txtStokMin, lblStokFiyat, txtStokFiyat, btnStokKaydet });
            // 
            // panelAltButonlar
            // 
            panelAltButonlar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panelAltButonlar.BackColor = Color.Transparent;
            panelAltButonlar.Controls.Add(btnTemizle);
            panelAltButonlar.Controls.Add(btnSil);
            panelAltButonlar.Location = new Point(1105, 870);
            panelAltButonlar.Name = "panelAltButonlar";
            panelAltButonlar.Size = new Size(623, 50);
            panelAltButonlar.TabIndex = 8;
            // 
            // btnSil
            // 
            btnSil.Cursor = Cursors.Hand;
            btnSil.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSil.Location = new Point(15, 5);
            btnSil.Name = "btnSil";
            btnSil.PrimaryColor = Color.FromArgb(255, 120, 120);
            btnSil.Size = new Size(285, 40);
            btnSil.TabIndex = 0;
            btnSil.Text = "🗑️ SİL";
            btnSil.TextColor = Color.White;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTemizle.Location = new Point(320, 5);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.PrimaryColor = Color.FromArgb(150, 150, 150);
            btnTemizle.Size = new Size(285, 40);
            btnTemizle.TabIndex = 1;
            btnTemizle.Text = "🔄 TEMİZLE";
            btnTemizle.TextColor = Color.White;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // FrmYonetim
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 930);
            Controls.Add(panelAltButonlar);
            Controls.Add(panelStok);
            Controls.Add(panelKategori);
            Controls.Add(panelMasa);
            Controls.Add(panelKullanici);
            Controls.Add(panelCalisan);
            Controls.Add(dgvListe);
            Controls.Add(panelMenu);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmYonetim";
            Text = "Yönetim Paneli";
            Load += FrmYonetim_Load;
            panelUst.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListe).EndInit();
            panelCalisan.ResumeLayout(false);
            panelCalisan.PerformLayout();
            panelKullanici.ResumeLayout(false);
            panelKullanici.PerformLayout();
            panelMasa.ResumeLayout(false);
            panelMasa.PerformLayout();
            panelKategori.ResumeLayout(false);
            panelKategori.PerformLayout();
            panelStok.ResumeLayout(false);
            panelStok.PerformLayout();
            panelAltButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private Panel panelMenu;
        private ReaLTaiizor.Controls.HopeButton btnCalisanlar;
        private ReaLTaiizor.Controls.HopeButton btnKullanicilar;
        private ReaLTaiizor.Controls.HopeButton btnMasalar;
        private ReaLTaiizor.Controls.HopeButton btnKategoriler;
        private ReaLTaiizor.Controls.HopeButton btnStoklar;
        private DataGridView dgvListe;
        private ReaLTaiizor.Controls.CyberGroupBox panelCalisan;
        private Label lblCalisanAd;
        private ReaLTaiizor.Controls.HopeTextBox txtCalisanAd;
        private Label lblCalisanSoyad;
        private ReaLTaiizor.Controls.HopeTextBox txtCalisanSoyad;
        private Label lblCalisanTelefon;
        private ReaLTaiizor.Controls.HopeTextBox txtCalisanTelefon;
        private Label lblCalisanGorev;
        private ReaLTaiizor.Controls.HopeComboBox cmbCalisanGorev;
        private Label lblCalisanMaas;
        private ReaLTaiizor.Controls.HopeTextBox txtCalisanMaas;
        private Label lblCalisanDurum;
        private ReaLTaiizor.Controls.HopeComboBox cmbCalisanDurum;
        private ReaLTaiizor.Controls.HopeButton btnCalisanKaydet;
        private ReaLTaiizor.Controls.CyberGroupBox panelKullanici;
        private Label lblKullaniciAdi;
        private ReaLTaiizor.Controls.HopeTextBox txtKullaniciAdi;
        private Label lblKullaniciSifre;
        private ReaLTaiizor.Controls.HopeTextBox txtKullaniciSifre;
        private Label lblKullaniciRol;
        private ReaLTaiizor.Controls.HopeComboBox cmbKullaniciRol;
        private Label lblKullaniciDurum;
        private ReaLTaiizor.Controls.HopeComboBox cmbKullaniciDurum;
        private Label lblKullaniciCalisan;
        private ReaLTaiizor.Controls.HopeComboBox cmbKullaniciCalisan;
        private ReaLTaiizor.Controls.HopeButton btnKullaniciKaydet;
        private ReaLTaiizor.Controls.CyberGroupBox panelMasa;
        private Label lblMasaKod;
        private ReaLTaiizor.Controls.HopeTextBox txtMasaKod;
        private Label lblMasaKapasite;
        private ReaLTaiizor.Controls.HopeTextBox txtMasaKapasite;
        private Label lblMasaDurum;
        private ReaLTaiizor.Controls.HopeComboBox cmbMasaDurum;
        private ReaLTaiizor.Controls.HopeButton btnMasaKaydet;
        private ReaLTaiizor.Controls.CyberGroupBox panelKategori;
        private Label lblKategoriAd;
        private ReaLTaiizor.Controls.HopeTextBox txtKategoriAd;
        private Label lblKategoriSira;
        private ReaLTaiizor.Controls.HopeTextBox txtKategoriSira;
        private ReaLTaiizor.Controls.HopeButton btnKategoriKaydet;
        private ReaLTaiizor.Controls.CyberGroupBox panelStok;
        private Label lblStokUrun;
        private ReaLTaiizor.Controls.HopeTextBox txtStokUrun;
        private Label lblStokBirim;
        private ReaLTaiizor.Controls.HopeComboBox cmbStokBirim;
        private Label lblStokMiktar;
        private ReaLTaiizor.Controls.HopeTextBox txtStokMiktar;
        private Label lblStokMin;
        private ReaLTaiizor.Controls.HopeTextBox txtStokMin;
        private Label lblStokFiyat;
        private ReaLTaiizor.Controls.HopeTextBox txtStokFiyat;
        private ReaLTaiizor.Controls.HopeButton btnStokKaydet;
        private Panel panelAltButonlar;
        private ReaLTaiizor.Controls.HopeButton btnSil;
        private ReaLTaiizor.Controls.HopeButton btnTemizle;
    }
}