using FershaOtomasyon.Classes;
using System;
using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    public partial class FrmAnaSayfa : Form
    {
        private Form _aktifForm = null;

        public FrmAnaSayfa()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                btnCikis_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Oturum.TamAd))
            {
                lblKullanici.Text = $"👤 {Oturum.TamAd}";
            }
            else
            {
                lblKullanici.Text = $"👤 {Oturum.KullaniciAdi}";
            }

            this.FormClosed += (s, args) => timerTarih.Dispose();
            timerTarih = new System.Windows.Forms.Timer();
            timerTarih.Interval = 1000;
            timerTarih.Tick += TimerTarih_Tick;
            timerTarih.Start();

            TarihGuncelle();

            if (!Oturum.AdminMi)
            {
                btnYonetim.Enabled = false;
                btnYonetim.ColorBackground = System.Drawing.Color.FromArgb(80, 80, 80);
                btnRaporlar.Enabled = false;
                btnRaporlar.ColorBackground = System.Drawing.Color.FromArgb(80, 80, 80);
            }

            // Hoş geldiniz mesajı göster
            HosGeldinizGoster();
        }

        private void TimerTarih_Tick(object sender, EventArgs e)
        {
            TarihGuncelle();
        }

        private void TarihGuncelle()
        {
            DateTime simdi = DateTime.Now;
            lblTarih.Text = $"📅 {simdi:dd MMMM yyyy - HH:mm:ss}";
        }

        // Panel içinde form gösterme metodu
        private void FormAc(Form childForm)
        {
            // Önceki formu kapat
            if (_aktifForm != null)
            {
                _aktifForm.Close();
                _aktifForm.Dispose();
            }

            _aktifForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelIcerik.Controls.Clear();
            panelIcerik.Controls.Add(childForm);
            panelIcerik.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HosGeldinizGoster()
        {
            // Hoş geldiniz paneli
            Panel hosGeldinizPanel = new Panel();
            hosGeldinizPanel.Dock = DockStyle.Fill;
            hosGeldinizPanel.BackColor = System.Drawing.Color.FromArgb(40, 45, 55);

            Label lblHosGeldiniz = new Label();
            lblHosGeldiniz.Text = $"Hoş Geldiniz\n{(string.IsNullOrEmpty(Oturum.TamAd) ? Oturum.KullaniciAdi : Oturum.TamAd)}";
            lblHosGeldiniz.Font = new System.Drawing.Font("Segoe UI", 24, System.Drawing.FontStyle.Bold);
            lblHosGeldiniz.ForeColor = System.Drawing.Color.FromArgb(0, 200, 255);
            lblHosGeldiniz.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblHosGeldiniz.Dock = DockStyle.Fill;

            hosGeldinizPanel.Controls.Add(lblHosGeldiniz);
            panelIcerik.Controls.Add(hosGeldinizPanel);
        }

        private void btnMasalar_Click(object sender, EventArgs e)
        {
            AcilisAnimasyonu();
            FormAc(new FrmMasalar());
        }

        private void btnSiparis_Click(object sender, EventArgs e)
        {
            AcilisAnimasyonu();
            FormAc(new FrmSiparis());
        }

        private void btnKasa_Click(object sender, EventArgs e)
        {
            AcilisAnimasyonu();
            FormAc(new FrmKasa());
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            AcilisAnimasyonu();
            FormAc(new FrmMenu());
        }

        private void btnRezervasyon_Click(object sender, EventArgs e)
        {
            AcilisAnimasyonu();
            FormAc(new FrmRezervasyonlar());
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi) return;

            AcilisAnimasyonu();
            FormAc(new FrmRaporlar());
        }

        private void btnYonetim_Click(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu alana erişim yetkiniz yok!", "Yetkisiz Erişim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AcilisAnimasyonu();
            FormAc(new FrmYonetim());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
                "Çıkış yapmak istediğinize emin misiniz?",
                "Çıkış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void AcilisAnimasyonu()
        {
            this.Opacity = 0.95;
            var zamanlayici = new System.Windows.Forms.Timer { Interval = 50 };
            zamanlayici.Tick += (s, args) =>
            {
                zamanlayici.Dispose();
                if (!this.IsDisposed) this.Opacity = 1.0;
            };
            zamanlayici.Start();
        }
    }
}