using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    partial class FrmRaporlar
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
            panelFiltre = new Panel();
            btnBuAy = new ReaLTaiizor.Controls.HopeButton();
            btnBuHafta = new ReaLTaiizor.Controls.HopeButton();
            btnBugün = new ReaLTaiizor.Controls.HopeButton();
            btnFiltrele = new ReaLTaiizor.Controls.HopeButton();
            dtpBitis = new DateTimePicker();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            lblBaslangic = new Label();
            panelRaporTur = new Panel();
            btnKategoriSatis = new ReaLTaiizor.Controls.HopeButton();
            btnGarsonPerformans = new ReaLTaiizor.Controls.HopeButton();
            btnEnCokSatanlar = new ReaLTaiizor.Controls.HopeButton();
            btnGunlukRapor = new ReaLTaiizor.Controls.HopeButton();
            grpRapor = new ReaLTaiizor.Controls.CyberGroupBox();
            dgvRapor = new DataGridView();
            panelOzet = new Panel();
            lblIptalSayisi = new Label();
            lblIptalBaslik = new Label();
            lblSiparisSayisi = new Label();
            lblSiparisBaslik = new Label();
            lblQRToplam = new Label();
            lblQRBaslik = new Label();
            lblKartToplam = new Label();
            lblKartBaslik = new Label();
            lblNakitToplam = new Label();
            lblNakitBaslik = new Label();
            lblToplamTutar = new Label();
            lblToplamBaslik = new Label();
            panelUst.SuspendLayout();
            panelFiltre.SuspendLayout();
            panelRaporTur.SuspendLayout();
            grpRapor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            panelOzet.SuspendLayout();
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
            lblBaslik.ForeColor = Color.FromArgb(100, 150, 255);
            lblBaslik.Location = new Point(12, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "📊 RAPORLAR";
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
            // panelFiltre
            // 
            panelFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFiltre.BackColor = Color.FromArgb(35, 40, 50);
            panelFiltre.Controls.Add(btnBuAy);
            panelFiltre.Controls.Add(btnBuHafta);
            panelFiltre.Controls.Add(btnBugün);
            panelFiltre.Controls.Add(btnFiltrele);
            panelFiltre.Controls.Add(dtpBitis);
            panelFiltre.Controls.Add(dtpBaslangic);
            panelFiltre.Controls.Add(lblBitis);
            panelFiltre.Controls.Add(lblBaslangic);
            panelFiltre.Location = new Point(12, 70);
            panelFiltre.Name = "panelFiltre";
            panelFiltre.Size = new Size(1716, 70);
            panelFiltre.TabIndex = 1;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Font = new Font("Segoe UI", 11F);
            lblBaslangic.ForeColor = Color.Gainsboro;
            lblBaslangic.Location = new Point(15, 25);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(117, 20);
            lblBaslangic.TabIndex = 0;
            lblBaslangic.Text = "Başlangıç Tarihi:";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.CalendarMonthBackground = Color.FromArgb(30, 30, 40);
            dtpBaslangic.Font = new Font("Segoe UI", 11F);
            dtpBaslangic.Location = new Point(140, 22);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(200, 27);
            dtpBaslangic.TabIndex = 1;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Font = new Font("Segoe UI", 11F);
            lblBitis.ForeColor = Color.Gainsboro;
            lblBitis.Location = new Point(360, 25);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(83, 20);
            lblBitis.TabIndex = 2;
            lblBitis.Text = "Bitiş Tarihi:";
            // 
            // dtpBitis
            // 
            dtpBitis.CalendarMonthBackground = Color.FromArgb(30, 30, 40);
            dtpBitis.Font = new Font("Segoe UI", 11F);
            dtpBitis.Location = new Point(450, 22);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(200, 27);
            dtpBitis.TabIndex = 3;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Cursor = Cursors.Hand;
            btnFiltrele.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFiltrele.Location = new Point(670, 17);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.PrimaryColor = Color.FromArgb(100, 150, 255);
            btnFiltrele.Size = new Size(120, 38);
            btnFiltrele.TabIndex = 4;
            btnFiltrele.Text = "🔍 FİLTRELE";
            btnFiltrele.TextColor = Color.White;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // btnBugün
            // 
            btnBugün.Cursor = Cursors.Hand;
            btnBugün.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBugün.Location = new Point(810, 17);
            btnBugün.Name = "btnBugün";
            btnBugün.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnBugün.Size = new Size(100, 38);
            btnBugün.TabIndex = 5;
            btnBugün.Text = "BUGÜN";
            btnBugün.TextColor = Color.White;
            btnBugün.Click += btnBugün_Click;
            // 
            // btnBuHafta
            // 
            btnBuHafta.Cursor = Cursors.Hand;
            btnBuHafta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuHafta.Location = new Point(925, 17);
            btnBuHafta.Name = "btnBuHafta";
            btnBuHafta.PrimaryColor = Color.FromArgb(255, 200, 80);
            btnBuHafta.Size = new Size(100, 38);
            btnBuHafta.TabIndex = 6;
            btnBuHafta.Text = "BU HAFTA";
            btnBuHafta.TextColor = Color.Black;
            btnBuHafta.Click += btnBuHafta_Click;
            // 
            // btnBuAy
            // 
            btnBuAy.Cursor = Cursors.Hand;
            btnBuAy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuAy.Location = new Point(1040, 17);
            btnBuAy.Name = "btnBuAy";
            btnBuAy.PrimaryColor = Color.FromArgb(180, 120, 220);
            btnBuAy.Size = new Size(100, 38);
            btnBuAy.TabIndex = 7;
            btnBuAy.Text = "BU AY";
            btnBuAy.TextColor = Color.White;
            btnBuAy.Click += btnBuAy_Click;
            // 
            // panelRaporTur
            // 
            panelRaporTur.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelRaporTur.BackColor = Color.FromArgb(35, 40, 50);
            panelRaporTur.Controls.Add(btnKategoriSatis);
            panelRaporTur.Controls.Add(btnGarsonPerformans);
            panelRaporTur.Controls.Add(btnEnCokSatanlar);
            panelRaporTur.Controls.Add(btnGunlukRapor);
            panelRaporTur.Location = new Point(12, 150);
            panelRaporTur.Name = "panelRaporTur";
            panelRaporTur.Size = new Size(1716, 70);
            panelRaporTur.TabIndex = 2;
            // 
            // btnGunlukRapor
            // 
            btnGunlukRapor.Cursor = Cursors.Hand;
            btnGunlukRapor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGunlukRapor.Location = new Point(15, 15);
            btnGunlukRapor.Name = "btnGunlukRapor";
            btnGunlukRapor.PrimaryColor = Color.FromArgb(100, 150, 255);
            btnGunlukRapor.Size = new Size(200, 45);
            btnGunlukRapor.TabIndex = 0;
            btnGunlukRapor.Text = "📅 GÜNLÜK RAPOR";
            btnGunlukRapor.TextColor = Color.White;
            btnGunlukRapor.Click += btnGunlukRapor_Click;
            // 
            // btnEnCokSatanlar
            // 
            btnEnCokSatanlar.Cursor = Cursors.Hand;
            btnEnCokSatanlar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEnCokSatanlar.Location = new Point(230, 15);
            btnEnCokSatanlar.Name = "btnEnCokSatanlar";
            btnEnCokSatanlar.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnEnCokSatanlar.Size = new Size(220, 45);
            btnEnCokSatanlar.TabIndex = 1;
            btnEnCokSatanlar.Text = "⭐ EN ÇOK SATANLAR";
            btnEnCokSatanlar.TextColor = Color.White;
            btnEnCokSatanlar.Click += btnEnCokSatanlar_Click;
            // 
            // btnGarsonPerformans
            // 
            btnGarsonPerformans.Cursor = Cursors.Hand;
            btnGarsonPerformans.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGarsonPerformans.Location = new Point(465, 15);
            btnGarsonPerformans.Name = "btnGarsonPerformans";
            btnGarsonPerformans.PrimaryColor = Color.FromArgb(255, 200, 80);
            btnGarsonPerformans.Size = new Size(240, 45);
            btnGarsonPerformans.TabIndex = 2;
            btnGarsonPerformans.Text = "👤 GARSON PERFORMANS";
            btnGarsonPerformans.TextColor = Color.Black;
            btnGarsonPerformans.Click += btnGarsonPerformans_Click;
            // 
            // btnKategoriSatis
            // 
            btnKategoriSatis.Cursor = Cursors.Hand;
            btnKategoriSatis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKategoriSatis.Location = new Point(720, 15);
            btnKategoriSatis.Name = "btnKategoriSatis";
            btnKategoriSatis.PrimaryColor = Color.FromArgb(180, 120, 220);
            btnKategoriSatis.Size = new Size(220, 45);
            btnKategoriSatis.TabIndex = 3;
            btnKategoriSatis.Text = "📊 KATEGORİ SATIŞ";
            btnKategoriSatis.TextColor = Color.White;
            btnKategoriSatis.Click += btnKategoriSatis_Click;
            // 
            // grpRapor
            // 
            grpRapor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpRapor.BackColor = Color.Transparent;
            grpRapor.Controls.Add(dgvRapor);
            grpRapor.ForeColor = Color.Gainsboro;
            grpRapor.Location = new Point(12, 230);
            grpRapor.RoundingInt = 5;
            grpRapor.Name = "grpRapor";
            grpRapor.Size = new Size(1716, 530);
            grpRapor.TabIndex = 3;
            grpRapor.TabStop = false;
            grpRapor.Text = "Rapor Detayı";
            // 
            // dgvRapor
            // 
            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.AllowUserToDeleteRows = false;
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRapor.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvRapor.BorderStyle = BorderStyle.None;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapor.Dock = DockStyle.Fill;
            dgvRapor.Location = new Point(3, 19);
            dgvRapor.Name = "dgvRapor";
            dgvRapor.ReadOnly = true;
            dgvRapor.RowTemplate.Height = 35;
            dgvRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRapor.Size = new Size(1710, 508);
            dgvRapor.TabIndex = 0;
            // 
            // panelOzet
            // 
            panelOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelOzet.BackColor = Color.FromArgb(35, 40, 50);
            panelOzet.Controls.Add(lblIptalSayisi);
            panelOzet.Controls.Add(lblIptalBaslik);
            panelOzet.Controls.Add(lblSiparisSayisi);
            panelOzet.Controls.Add(lblSiparisBaslik);
            panelOzet.Controls.Add(lblQRToplam);
            panelOzet.Controls.Add(lblQRBaslik);
            panelOzet.Controls.Add(lblKartToplam);
            panelOzet.Controls.Add(lblKartBaslik);
            panelOzet.Controls.Add(lblNakitToplam);
            panelOzet.Controls.Add(lblNakitBaslik);
            panelOzet.Controls.Add(lblToplamTutar);
            panelOzet.Controls.Add(lblToplamBaslik);
            panelOzet.Location = new Point(12, 770);
            panelOzet.Name = "panelOzet";
            panelOzet.Size = new Size(1716, 150);
            panelOzet.TabIndex = 4;
            // 
            // lblToplamBaslik
            // 
            lblToplamBaslik.AutoSize = true;
            lblToplamBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblToplamBaslik.ForeColor = Color.Gainsboro;
            lblToplamBaslik.Location = new Point(20, 20);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.Size = new Size(148, 25);
            lblToplamBaslik.TabIndex = 0;
            lblToplamBaslik.Text = "Toplam Tutar:";
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblToplamTutar.ForeColor = Color.FromArgb(80, 200, 120);
            lblToplamTutar.Location = new Point(20, 50);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(200, 40);
            lblToplamTutar.TabIndex = 1;
            lblToplamTutar.Text = "0,00 ₺";
            // 
            // lblNakitBaslik, lblNakitToplam, etc.
            // ... (diğer label'lar benzer şekilde)
            lblNakitBaslik = new Label { Text = "Nakit:", Location = new Point(250, 20), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true };
            lblNakitToplam = new Label { Text = "0,00 ₺", Location = new Point(250, 50), Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(80, 200, 120), AutoSize = true };
            lblKartBaslik = new Label { Text = "Kart:", Location = new Point(450, 20), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true };
            lblKartToplam = new Label { Text = "0,00 ₺", Location = new Point(450, 50), Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 255), AutoSize = true };
            lblQRBaslik = new Label { Text = "QR:", Location = new Point(650, 20), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true };
            lblQRToplam = new Label { Text = "0,00 ₺", Location = new Point(650, 50), Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(180, 120, 220), AutoSize = true };
            lblSiparisBaslik = new Label { Text = "Sipariş:", Location = new Point(850, 20), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true };
            lblSiparisSayisi = new Label { Text = "0", Location = new Point(850, 50), Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true };
            lblIptalBaslik = new Label { Text = "İptal:", Location = new Point(1000, 20), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.Gainsboro, AutoSize = true };
            lblIptalSayisi = new Label { Text = "0", Location = new Point(1000, 50), Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(220, 70, 70), AutoSize = true };

            panelOzet.Controls.AddRange(new Control[] { lblNakitBaslik, lblNakitToplam, lblKartBaslik, lblKartToplam, lblQRBaslik, lblQRToplam, lblSiparisBaslik, lblSiparisSayisi, lblIptalBaslik, lblIptalSayisi });
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 930);
            Controls.Add(panelOzet);
            Controls.Add(grpRapor);
            Controls.Add(panelRaporTur);
            Controls.Add(panelFiltre);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRaporlar";
            Text = "Raporlar";
            Load += FrmRaporlar_Load;
            panelUst.ResumeLayout(false);
            panelFiltre.ResumeLayout(false);
            panelFiltre.PerformLayout();
            panelRaporTur.ResumeLayout(false);
            grpRapor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            panelOzet.ResumeLayout(false);
            panelOzet.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private Panel panelFiltre;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private ReaLTaiizor.Controls.HopeButton btnFiltrele;
        private ReaLTaiizor.Controls.HopeButton btnBugün;
        private ReaLTaiizor.Controls.HopeButton btnBuHafta;
        private ReaLTaiizor.Controls.HopeButton btnBuAy;
        private Panel panelRaporTur;
        private ReaLTaiizor.Controls.HopeButton btnGunlukRapor;
        private ReaLTaiizor.Controls.HopeButton btnEnCokSatanlar;
        private ReaLTaiizor.Controls.HopeButton btnGarsonPerformans;
        private ReaLTaiizor.Controls.HopeButton btnKategoriSatis;
        private ReaLTaiizor.Controls.CyberGroupBox grpRapor;
        private DataGridView dgvRapor;
        private Panel panelOzet;
        private Label lblToplamBaslik;
        private Label lblToplamTutar;
        private Label lblNakitBaslik;
        private Label lblNakitToplam;
        private Label lblKartBaslik;
        private Label lblKartToplam;
        private Label lblQRBaslik;
        private Label lblQRToplam;
        private Label lblSiparisBaslik;
        private Label lblSiparisSayisi;
        private Label lblIptalBaslik;
        private Label lblIptalSayisi;
    }
}