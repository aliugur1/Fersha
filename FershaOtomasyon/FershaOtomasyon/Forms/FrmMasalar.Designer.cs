using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    partial class FrmMasalar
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
            panelMasalar = new Panel();
            panelUst = new Panel();
            btnKapat = new ReaLTaiizor.Controls.HopeButton();
            btnYenile = new ReaLTaiizor.Controls.HopeButton();
            lblBaslik = new Label();
            panelAciklama = new Panel();
            lblTemizlik = new Label();
            lblRezerve = new Label();
            lblDolu = new Label();
            lblUygun = new Label();
            panelUst.SuspendLayout();
            panelAciklama.SuspendLayout();
            SuspendLayout();
            // 
            // panelMasalar
            // 
            panelMasalar.AutoScroll = true;
            panelMasalar.BackColor = Color.FromArgb(40, 45, 55);
            panelMasalar.BorderStyle = BorderStyle.FixedSingle;
            panelMasalar.Dock = DockStyle.Fill;
            panelMasalar.Location = new Point(0, 60);
            panelMasalar.Name = "panelMasalar";
            panelMasalar.Padding = new Padding(10);
            panelMasalar.Size = new Size(1740, 900);
            panelMasalar.TabIndex = 0;
            // 
            // panelUst
            // 
            panelUst.BackColor = Color.FromArgb(20, 25, 35);
            panelUst.Controls.Add(btnKapat);
            panelUst.Controls.Add(btnYenile);
            panelUst.Controls.Add(lblBaslik);
            panelUst.Dock = DockStyle.Top;
            panelUst.Location = new Point(0, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1740, 60);
            panelUst.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(100, 180, 255);
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "🪑 MASA DURUMU";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnYenile
            // 
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYenile.Location = new Point(1550, 12);
            btnYenile.Name = "btnYenile";
            btnYenile.PrimaryColor = Color.FromArgb(100, 180, 255);
            btnYenile.Size = new Size(90, 35);
            btnYenile.TabIndex = 1;
            btnYenile.Text = "🔄 YENİLE";
            btnYenile.TextColor = Color.White;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKapat.Location = new Point(1650, 12);
            btnKapat.Name = "btnKapat";
            btnKapat.PrimaryColor = Color.FromArgb(220, 70, 70);
            btnKapat.Size = new Size(80, 35);
            btnKapat.TabIndex = 2;
            btnKapat.Text = "KAPAT";
            btnKapat.TextColor = Color.White;
            btnKapat.Click += btnKapat_Click;
            // 
            // panelAciklama
            // 
            panelAciklama.BackColor = Color.FromArgb(30, 30, 40);
            panelAciklama.BorderStyle = BorderStyle.FixedSingle;
            panelAciklama.Controls.Add(lblTemizlik);
            panelAciklama.Controls.Add(lblRezerve);
            panelAciklama.Controls.Add(lblDolu);
            panelAciklama.Controls.Add(lblUygun);
            panelAciklama.Dock = DockStyle.Bottom;
            panelAciklama.Location = new Point(0, 960);
            panelAciklama.Name = "panelAciklama";
            panelAciklama.Size = new Size(1740, 50);
            panelAciklama.TabIndex = 2;
            // 
            // lblUygun
            // 
            lblUygun.BackColor = Color.FromArgb(80, 200, 120);
            lblUygun.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUygun.ForeColor = Color.White;
            lblUygun.Location = new Point(20, 13);
            lblUygun.Name = "lblUygun";
            lblUygun.Size = new Size(120, 24);
            lblUygun.TabIndex = 0;
            lblUygun.Text = "✓ Uygun";
            lblUygun.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDolu
            // 
            lblDolu.BackColor = Color.FromArgb(255, 120, 120);
            lblDolu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDolu.ForeColor = Color.White;
            lblDolu.Location = new Point(150, 13);
            lblDolu.Name = "lblDolu";
            lblDolu.Size = new Size(120, 24);
            lblDolu.TabIndex = 1;
            lblDolu.Text = "● Dolu";
            lblDolu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRezerve
            // 
            lblRezerve.BackColor = Color.FromArgb(255, 200, 80);
            lblRezerve.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRezerve.ForeColor = Color.Black;
            lblRezerve.Location = new Point(280, 13);
            lblRezerve.Name = "lblRezerve";
            lblRezerve.Size = new Size(120, 24);
            lblRezerve.TabIndex = 2;
            lblRezerve.Text = "📅 Rezerve";
            lblRezerve.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTemizlik
            // 
            lblTemizlik.BackColor = Color.FromArgb(150, 150, 150);
            lblTemizlik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTemizlik.ForeColor = Color.White;
            lblTemizlik.Location = new Point(410, 13);
            lblTemizlik.Name = "lblTemizlik";
            lblTemizlik.Size = new Size(120, 24);
            lblTemizlik.TabIndex = 3;
            lblTemizlik.Text = "🧹 Temizlikte";
            lblTemizlik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmMasalar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 1010);
            Controls.Add(panelMasalar);
            Controls.Add(panelAciklama);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmMasalar";
            Text = "Masa Durumu";
            Load += FrmMasalar_Load;
            panelUst.ResumeLayout(false);
            panelAciklama.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMasalar;
        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnYenile;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private Panel panelAciklama;
        private Label lblUygun;
        private Label lblDolu;
        private Label lblRezerve;
        private Label lblTemizlik;
    }
}