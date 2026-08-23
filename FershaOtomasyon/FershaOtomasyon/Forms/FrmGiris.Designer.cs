namespace FershaOtomasyon.Forms
{
    partial class FrmGiris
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
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            lblSifre = new Label();
            txtKullaniciAdi = new ReaLTaiizor.Controls.HopeTextBox();
            txtSifre = new ReaLTaiizor.Controls.HopeTextBox();
            btnGiris = new ReaLTaiizor.Controls.HopeButton();
            btnCikis = new ReaLTaiizor.Controls.HopeButton();
            panelUst.SuspendLayout();
            SuspendLayout();
            // 
            // panelUst
            // 
            panelUst.BackColor = Color.FromArgb(20, 25, 35);
            panelUst.Controls.Add(lblBaslik);
            panelUst.Dock = DockStyle.Top;
            panelUst.Location = new Point(0, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(350, 60);
            panelUst.TabIndex = 0;
            panelUst.MouseDown += panelUst_MouseDown;
            // 
            // lblBaslik
            // 
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(0, 200, 255);
            lblBaslik.Location = new Point(0, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(350, 60);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "FERSHA OTOMASYON";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 10F);
            lblKullaniciAdi.ForeColor = Color.Gainsboro;
            lblKullaniciAdi.Location = new Point(50, 80);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(90, 19);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.FromArgb(30, 30, 40);
            txtKullaniciAdi.BaseColor = Color.FromArgb(30, 30, 40);
            txtKullaniciAdi.BorderColorA = Color.FromArgb(0, 200, 255);
            txtKullaniciAdi.BorderColorB = Color.FromArgb(0, 150, 200);
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.ForeColor = Color.White;
            txtKullaniciAdi.Location = new Point(50, 102);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.PasswordChar = '\0';
            txtKullaniciAdi.Size = new Size(250, 38);
            txtKullaniciAdi.TabIndex = 2;
            txtKullaniciAdi.UseSystemPasswordChar = false;
            txtKullaniciAdi.KeyDown += txtKullaniciAdi_KeyDown;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10F);
            lblSifre.ForeColor = Color.Gainsboro;
            lblSifre.Location = new Point(50, 150);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(40, 19);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(30, 30, 40);
            txtSifre.BaseColor = Color.FromArgb(30, 30, 40);
            txtSifre.BorderColorA = Color.FromArgb(0, 200, 255);
            txtSifre.BorderColorB = Color.FromArgb(0, 150, 200);
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.ForeColor = Color.White;
            txtSifre.Location = new Point(50, 172);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(250, 38);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            txtSifre.KeyDown += txtKullaniciAdi_KeyDown;
            // 
            // btnGiris
            // 
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGiris.Location = new Point(50, 230);
            btnGiris.Name = "btnGiris";
            btnGiris.PrimaryColor = Color.FromArgb(0, 200, 255);
            btnGiris.Size = new Size(120, 40);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "GİRİŞ YAP";
            btnGiris.TextColor = Color.Black;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnCikis
            // 
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.Location = new Point(180, 230);
            btnCikis.Name = "btnCikis";
            btnCikis.PrimaryColor = Color.FromArgb(220, 70, 70);
            btnCikis.Size = new Size(120, 40);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "ÇIKIŞ";
            btnCikis.TextColor = Color.White;
            btnCikis.Click += btnCikis_Click;
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(350, 300);
            Controls.Add(btnCikis);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(panelUst);
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş - Fersha Restoran";
            Load += FrmGiris_Load;
            panelUst.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private Label lblSifre;
        private ReaLTaiizor.Controls.HopeTextBox txtKullaniciAdi;
        private ReaLTaiizor.Controls.HopeTextBox txtSifre;
        private ReaLTaiizor.Controls.HopeButton btnGiris;
        private ReaLTaiizor.Controls.HopeButton btnCikis;
    }
}
