using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    partial class FrmRezervasyonlar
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
            grpListe = new ReaLTaiizor.Controls.CyberGroupBox();
            dgvRezervasyonlar = new DataGridView();
            chkGecmisGoster = new CheckBox();
            grpDetay = new ReaLTaiizor.Controls.CyberGroupBox();
            panelButonlar = new Panel();
            btnIptal = new ReaLTaiizor.Controls.HopeButton();
            btnOnayla = new ReaLTaiizor.Controls.HopeButton();
            btnKaydet = new ReaLTaiizor.Controls.HopeButton();
            btnTemizle = new ReaLTaiizor.Controls.HopeButton();
            btnYenile = new ReaLTaiizor.Controls.HopeButton();
            txtNot = new ReaLTaiizor.Controls.HopeTextBox();
            lblNotlar = new Label();
            cmbMasa = new ReaLTaiizor.Controls.HopeComboBox();
            lblMasa = new Label();
            nudKisiSayisi = new NumericUpDown();
            lblKisiSayisi = new Label();
            dtpBitis = new DateTimePicker();
            lblBitis = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBaslangic = new Label();
            txtMusteriTelefon = new ReaLTaiizor.Controls.HopeTextBox();
            lblTelefon = new Label();
            txtMusteriSoyad = new ReaLTaiizor.Controls.HopeTextBox();
            lblSoyad = new Label();
            txtMusteriAd = new ReaLTaiizor.Controls.HopeTextBox();
            lblMusteriAd = new Label();
            panelUst.SuspendLayout();
            grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).BeginInit();
            grpDetay.SuspendLayout();
            panelButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisiSayisi).BeginInit();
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
            lblBaslik.ForeColor = Color.FromArgb(180, 120, 220);
            lblBaslik.Location = new Point(12, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "📅 REZERVASYONLAR";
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
            // grpListe
            // 
            grpListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpListe.BackColor = Color.Transparent;
            grpListe.Controls.Add(dgvRezervasyonlar);
            grpListe.Controls.Add(chkGecmisGoster);
            grpListe.ForeColor = Color.Gainsboro;
            grpListe.Location = new Point(12, 70);
            grpListe.RoundingInt = 5;
            grpListe.Name = "grpListe";
            grpListe.Size = new Size(1080, 850);
            grpListe.TabIndex = 1;
            grpListe.TabStop = false;
            grpListe.Text = "Rezervasyon Listesi";
            // 
            // chkGecmisGoster
            // 
            chkGecmisGoster.AutoSize = true;
            chkGecmisGoster.Font = new Font("Segoe UI", 10F);
            chkGecmisGoster.ForeColor = Color.Gainsboro;
            chkGecmisGoster.Location = new Point(15, 30);
            chkGecmisGoster.Name = "chkGecmisGoster";
            chkGecmisGoster.Size = new Size(185, 23);
            chkGecmisGoster.TabIndex = 0;
            chkGecmisGoster.Text = "Geçmiş Rezervasyonları Göster";
            chkGecmisGoster.UseVisualStyleBackColor = true;
            chkGecmisGoster.CheckedChanged += chkGecmisGoster_CheckedChanged;
            // 
            // dgvRezervasyonlar
            // 
            dgvRezervasyonlar.AllowUserToAddRows = false;
            dgvRezervasyonlar.AllowUserToDeleteRows = false;
            dgvRezervasyonlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRezervasyonlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRezervasyonlar.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvRezervasyonlar.BorderStyle = BorderStyle.None;
            dgvRezervasyonlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRezervasyonlar.Location = new Point(15, 65);
            dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            dgvRezervasyonlar.ReadOnly = true;
            dgvRezervasyonlar.RowTemplate.Height = 35;
            dgvRezervasyonlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRezervasyonlar.Size = new Size(1050, 770);
            dgvRezervasyonlar.TabIndex = 1;
            dgvRezervasyonlar.CellClick += dgvRezervasyonlar_CellClick;
            // 
            // grpDetay
            // 
            grpDetay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpDetay.BackColor = Color.Transparent;
            grpDetay.Controls.Add(panelButonlar);
            grpDetay.Controls.Add(txtNot);
            grpDetay.Controls.Add(lblNotlar);
            grpDetay.Controls.Add(cmbMasa);
            grpDetay.Controls.Add(lblMasa);
            grpDetay.Controls.Add(nudKisiSayisi);
            grpDetay.Controls.Add(lblKisiSayisi);
            grpDetay.Controls.Add(dtpBitis);
            grpDetay.Controls.Add(lblBitis);
            grpDetay.Controls.Add(dtpBaslangic);
            grpDetay.Controls.Add(lblBaslangic);
            grpDetay.Controls.Add(txtMusteriTelefon);
            grpDetay.Controls.Add(lblTelefon);
            grpDetay.Controls.Add(txtMusteriSoyad);
            grpDetay.Controls.Add(lblSoyad);
            grpDetay.Controls.Add(txtMusteriAd);
            grpDetay.Controls.Add(lblMusteriAd);
            grpDetay.ForeColor = Color.Gainsboro;
            grpDetay.Location = new Point(1105, 70);
            grpDetay.RoundingInt = 5;
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new Size(623, 850);
            grpDetay.TabIndex = 2;
            grpDetay.TabStop = false;
            grpDetay.Text = "Rezervasyon Detayları";
            // 
            // lblMusteriAd
            // 
            lblMusteriAd.AutoSize = true;
            lblMusteriAd.Font = new Font("Segoe UI", 12F);
            lblMusteriAd.ForeColor = Color.Gainsboro;
            lblMusteriAd.Location = new Point(20, 30);
            lblMusteriAd.Name = "lblMusteriAd";
            lblMusteriAd.Size = new Size(34, 21);
            lblMusteriAd.TabIndex = 0;
            lblMusteriAd.Text = "Ad:";
            // 
            // txtMusteriAd
            // 
            txtMusteriAd.BackColor = Color.FromArgb(30, 30, 40);
            txtMusteriAd.BaseColor = Color.FromArgb(30, 30, 40);
            txtMusteriAd.BorderColorA = Color.FromArgb(180, 120, 220);
            txtMusteriAd.BorderColorB = Color.FromArgb(140, 80, 180);
            txtMusteriAd.Font = new Font("Segoe UI", 11F);
            txtMusteriAd.ForeColor = Color.White;
            txtMusteriAd.Location = new Point(20, 55);
            txtMusteriAd.Name = "txtMusteriAd";
            txtMusteriAd.PasswordChar = '\0';
            txtMusteriAd.Size = new Size(280, 35);
            txtMusteriAd.TabIndex = 1;
            txtMusteriAd.UseSystemPasswordChar = false;
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Font = new Font("Segoe UI", 12F);
            lblSoyad.ForeColor = Color.Gainsboro;
            lblSoyad.Location = new Point(315, 30);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(57, 21);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad:";
            // 
            // txtMusteriSoyad
            // 
            txtMusteriSoyad.BackColor = Color.FromArgb(30, 30, 40);
            txtMusteriSoyad.BaseColor = Color.FromArgb(30, 30, 40);
            txtMusteriSoyad.BorderColorA = Color.FromArgb(180, 120, 220);
            txtMusteriSoyad.BorderColorB = Color.FromArgb(140, 80, 180);
            txtMusteriSoyad.Font = new Font("Segoe UI", 11F);
            txtMusteriSoyad.ForeColor = Color.White;
            txtMusteriSoyad.Location = new Point(315, 55);
            txtMusteriSoyad.Name = "txtMusteriSoyad";
            txtMusteriSoyad.PasswordChar = '\0';
            txtMusteriSoyad.Size = new Size(285, 35);
            txtMusteriSoyad.TabIndex = 3;
            txtMusteriSoyad.UseSystemPasswordChar = false;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Font = new Font("Segoe UI", 12F);
            lblTelefon.ForeColor = Color.Gainsboro;
            lblTelefon.Location = new Point(20, 105);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(69, 21);
            lblTelefon.TabIndex = 4;
            lblTelefon.Text = "Telefon:";
            // 
            // txtMusteriTelefon
            // 
            txtMusteriTelefon.BackColor = Color.FromArgb(30, 30, 40);
            txtMusteriTelefon.BaseColor = Color.FromArgb(30, 30, 40);
            txtMusteriTelefon.BorderColorA = Color.FromArgb(180, 120, 220);
            txtMusteriTelefon.BorderColorB = Color.FromArgb(140, 80, 180);
            txtMusteriTelefon.Font = new Font("Segoe UI", 11F);
            txtMusteriTelefon.ForeColor = Color.White;
            txtMusteriTelefon.Location = new Point(20, 130);
            txtMusteriTelefon.Name = "txtMusteriTelefon";
            txtMusteriTelefon.PasswordChar = '\0';
            txtMusteriTelefon.Size = new Size(580, 35);
            txtMusteriTelefon.TabIndex = 5;
            txtMusteriTelefon.UseSystemPasswordChar = false;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Font = new Font("Segoe UI", 12F);
            lblBaslangic.ForeColor = Color.Gainsboro;
            lblBaslangic.Location = new Point(20, 180);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(80, 21);
            lblBaslangic.TabIndex = 6;
            lblBaslangic.Text = "Başlangıç:";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.CalendarMonthBackground = Color.FromArgb(30, 30, 40);
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBaslangic.Font = new Font("Segoe UI", 11F);
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.Location = new Point(20, 205);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(280, 27);
            dtpBaslangic.TabIndex = 7;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Font = new Font("Segoe UI", 12F);
            lblBitis.ForeColor = Color.Gainsboro;
            lblBitis.Location = new Point(315, 180);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(44, 21);
            lblBitis.TabIndex = 8;
            lblBitis.Text = "Bitiş:";
            // 
            // dtpBitis
            // 
            dtpBitis.CalendarMonthBackground = Color.FromArgb(30, 30, 40);
            dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBitis.Font = new Font("Segoe UI", 11F);
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Location = new Point(315, 205);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(285, 27);
            dtpBitis.TabIndex = 9;
            // 
            // lblKisiSayisi
            // 
            lblKisiSayisi.AutoSize = true;
            lblKisiSayisi.Font = new Font("Segoe UI", 12F);
            lblKisiSayisi.ForeColor = Color.Gainsboro;
            lblKisiSayisi.Location = new Point(20, 250);
            lblKisiSayisi.Name = "lblKisiSayisi";
            lblKisiSayisi.Size = new Size(90, 21);
            lblKisiSayisi.TabIndex = 10;
            lblKisiSayisi.Text = "Kişi Sayısı:";
            // 
            // nudKisiSayisi
            // 
            nudKisiSayisi.BackColor = Color.FromArgb(30, 30, 40);
            nudKisiSayisi.BorderStyle = BorderStyle.FixedSingle;
            nudKisiSayisi.Font = new Font("Segoe UI", 11F);
            nudKisiSayisi.ForeColor = Color.White;
            nudKisiSayisi.Location = new Point(20, 275);
            nudKisiSayisi.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudKisiSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisiSayisi.Name = "nudKisiSayisi";
            nudKisiSayisi.Size = new Size(120, 27);
            nudKisiSayisi.TabIndex = 11;
            nudKisiSayisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMasa
            // 
            lblMasa.AutoSize = true;
            lblMasa.Font = new Font("Segoe UI", 12F);
            lblMasa.ForeColor = Color.Gainsboro;
            lblMasa.Location = new Point(20, 320);
            lblMasa.Name = "lblMasa";
            lblMasa.Size = new Size(53, 21);
            lblMasa.TabIndex = 12;
            lblMasa.Text = "Masa:";
            // 
            // cmbMasa
            // 
            cmbMasa.DrawMode = DrawMode.OwnerDrawFixed;
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FlatStyle = FlatStyle.Flat;
            cmbMasa.Font = new Font("Segoe UI", 11F);
            cmbMasa.ForeColor = Color.FromArgb(40, 45, 55);
            cmbMasa.FormattingEnabled = true;
            cmbMasa.ItemHeight = 24;
            cmbMasa.Location = new Point(20, 345);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(280, 30);
            cmbMasa.TabIndex = 13;
            // 
            // lblNotlar
            // 
            lblNotlar.AutoSize = true;
            lblNotlar.Font = new Font("Segoe UI", 12F);
            lblNotlar.ForeColor = Color.Gainsboro;
            lblNotlar.Location = new Point(20, 395);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new Size(60, 21);
            lblNotlar.TabIndex = 14;
            lblNotlar.Text = "Notlar:";
            // 
            // txtNot
            // 
            txtNot.BackColor = Color.FromArgb(30, 30, 40);
            txtNot.BaseColor = Color.FromArgb(30, 30, 40);
            txtNot.BorderColorA = Color.FromArgb(180, 120, 220);
            txtNot.BorderColorB = Color.FromArgb(140, 80, 180);
            txtNot.Font = new Font("Segoe UI", 10F);
            txtNot.ForeColor = Color.White;
            txtNot.Location = new Point(20, 420);
            txtNot.Multiline = true;
            txtNot.Name = "txtNot";
            txtNot.PasswordChar = '\0';
            txtNot.Size = new Size(580, 100);
            txtNot.TabIndex = 15;
            txtNot.UseSystemPasswordChar = false;
            // 
            // panelButonlar
            // 
            panelButonlar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelButonlar.Controls.Add(btnYenile);
            panelButonlar.Controls.Add(btnTemizle);
            panelButonlar.Controls.Add(btnIptal);
            panelButonlar.Controls.Add(btnOnayla);
            panelButonlar.Controls.Add(btnKaydet);
            panelButonlar.Location = new Point(20, 730);
            panelButonlar.Name = "panelButonlar";
            panelButonlar.Size = new Size(580, 105);
            panelButonlar.TabIndex = 16;
            // 
            // btnKaydet
            // 
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKaydet.Location = new Point(0, 5);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnKaydet.Size = new Size(140, 45);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "💾 KAYDET";
            btnKaydet.TextColor = Color.White;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnOnayla
            // 
            btnOnayla.Cursor = Cursors.Hand;
            btnOnayla.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOnayla.Location = new Point(150, 5);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.PrimaryColor = Color.FromArgb(100, 150, 255);
            btnOnayla.Size = new Size(140, 45);
            btnOnayla.TabIndex = 1;
            btnOnayla.Text = "✅ ONAYLA";
            btnOnayla.TextColor = Color.White;
            btnOnayla.Click += btnOnayla_Click;
            // 
            // btnIptal
            // 
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIptal.Location = new Point(300, 5);
            btnIptal.Name = "btnIptal";
            btnIptal.PrimaryColor = Color.FromArgb(220, 70, 70);
            btnIptal.Size = new Size(140, 45);
            btnIptal.TabIndex = 2;
            btnIptal.Text = "❌ İPTAL";
            btnIptal.TextColor = Color.White;
            btnIptal.Click += btnIptal_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTemizle.Location = new Point(0, 55);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.PrimaryColor = Color.FromArgb(150, 150, 150);
            btnTemizle.Size = new Size(280, 45);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "🔄 TEMİZLE";
            btnTemizle.TextColor = Color.White;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnYenile
            // 
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYenile.Location = new Point(290, 55);
            btnYenile.Name = "btnYenile";
            btnYenile.PrimaryColor = Color.FromArgb(180, 120, 220);
            btnYenile.Size = new Size(290, 45);
            btnYenile.TabIndex = 4;
            btnYenile.Text = "🔄 YENİLE";
            btnYenile.TextColor = Color.White;
            btnYenile.Click += btnYenile_Click;
            // 
            // FrmRezervasyonlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 930);
            Controls.Add(grpDetay);
            Controls.Add(grpListe);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRezervasyonlar";
            Text = "Rezervasyonlar";
            Load += FrmRezervasyonlar_Load;
            panelUst.ResumeLayout(false);
            grpListe.ResumeLayout(false);
            grpListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).EndInit();
            grpDetay.ResumeLayout(false);
            grpDetay.PerformLayout();
            panelButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudKisiSayisi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private ReaLTaiizor.Controls.CyberGroupBox grpListe;
        private CheckBox chkGecmisGoster;
        private DataGridView dgvRezervasyonlar;
        private ReaLTaiizor.Controls.CyberGroupBox grpDetay;
        private Label lblMusteriAd;
        private ReaLTaiizor.Controls.HopeTextBox txtMusteriAd;
        private Label lblSoyad;
        private ReaLTaiizor.Controls.HopeTextBox txtMusteriSoyad;
        private Label lblTelefon;
        private ReaLTaiizor.Controls.HopeTextBox txtMusteriTelefon;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Label lblKisiSayisi;
        private NumericUpDown nudKisiSayisi;
        private Label lblMasa;
        private ReaLTaiizor.Controls.HopeComboBox cmbMasa;
        private Label lblNotlar;
        private ReaLTaiizor.Controls.HopeTextBox txtNot;
        private Panel panelButonlar;
        private ReaLTaiizor.Controls.HopeButton btnKaydet;
        private ReaLTaiizor.Controls.HopeButton btnOnayla;
        private ReaLTaiizor.Controls.HopeButton btnIptal;
        private ReaLTaiizor.Controls.HopeButton btnTemizle;
        private ReaLTaiizor.Controls.HopeButton btnYenile;
    }
}