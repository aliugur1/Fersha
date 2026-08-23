namespace FershaOtomasyon.Forms
{
    partial class FrmAnaSayfa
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
            lblTarih = new Label();
            lblKullanici = new Label();
            lblBaslik = new Label();
            panelMenu = new Panel();
            btnCikis = new ReaLTaiizor.Controls.CyberButton();
            btnYonetim = new ReaLTaiizor.Controls.CyberButton();
            btnRaporlar = new ReaLTaiizor.Controls.CyberButton();
            btnRezervasyon = new ReaLTaiizor.Controls.CyberButton();
            btnMenu = new ReaLTaiizor.Controls.CyberButton();
            btnKasa = new ReaLTaiizor.Controls.CyberButton();
            btnSiparis = new ReaLTaiizor.Controls.CyberButton();
            btnMasalar = new ReaLTaiizor.Controls.CyberButton();
            panelIcerik = new Panel();
            panelUst.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelUst
            // 
            panelUst.BackColor = Color.FromArgb(20, 25, 35);
            panelUst.Controls.Add(lblTarih);
            panelUst.Controls.Add(lblKullanici);
            panelUst.Controls.Add(lblBaslik);
            panelUst.Dock = DockStyle.Top;
            panelUst.Location = new Point(0, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1920, 70);
            panelUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(0, 200, 255);
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(350, 40);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "🍴 FERSHA RESTORAN";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKullanici
            // 
            lblKullanici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKullanici.Font = new Font("Segoe UI", 11F);
            lblKullanici.ForeColor = Color.Gainsboro;
            lblKullanici.Location = new Point(1500, 15);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(400, 25);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "👤 Kullanıcı";
            lblKullanici.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTarih
            // 
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.Font = new Font("Segoe UI", 10F);
            lblTarih.ForeColor = Color.Gainsboro;
            lblTarih.Location = new Point(1500, 40);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(400, 25);
            lblTarih.TabIndex = 2;
            lblTarih.Text = "📅 Tarih";
            lblTarih.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(30, 35, 45);
            panelMenu.Controls.Add(btnCikis);
            panelMenu.Controls.Add(btnYonetim);
            panelMenu.Controls.Add(btnRaporlar);
            panelMenu.Controls.Add(btnRezervasyon);
            panelMenu.Controls.Add(btnMenu);
            panelMenu.Controls.Add(btnKasa);
            panelMenu.Controls.Add(btnSiparis);
            panelMenu.Controls.Add(btnMasalar);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 70);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(180, 1010);
            panelMenu.TabIndex = 1;
            // 
            // btnMasalar
            // 
            btnMasalar.Alpha = 20;
            btnMasalar.BackColor = Color.Transparent;
            btnMasalar.Background = true;
            btnMasalar.Background_WidthPen = 4F;
            btnMasalar.BackgroundPen = true;
            btnMasalar.ColorBackground = Color.FromArgb(100, 180, 255);
            btnMasalar.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnMasalar.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnMasalar.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnMasalar.ColorLighting = Color.FromArgb(29, 200, 238);
            btnMasalar.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnMasalar.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnMasalar.Cursor = Cursors.Hand;
            btnMasalar.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnMasalar.Effect_1 = true;
            btnMasalar.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnMasalar.Effect_1_Transparency = 25;
            btnMasalar.Effect_2 = true;
            btnMasalar.Effect_2_ColorBackground = Color.White;
            btnMasalar.Effect_2_Transparency = 20;
            btnMasalar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasalar.ForeColor = Color.White;
            btnMasalar.Lighting = false;
            btnMasalar.LinearGradient_Background = false;
            btnMasalar.LinearGradientPen = false;
            btnMasalar.Location = new Point(10, 20);
            btnMasalar.Name = "btnMasalar";
            btnMasalar.PenWidth = 15;
            btnMasalar.Rounding = true;
            btnMasalar.RoundingInt = 20;
            btnMasalar.Size = new Size(160, 100);
            btnMasalar.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnMasalar.TabIndex = 0;
            btnMasalar.Tag = "Cyber";
            btnMasalar.TextButton = "🪑 MASALAR";
            btnMasalar.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnMasalar.Timer_Effect_1 = 5;
            btnMasalar.Timer_RGB = 300;
            btnMasalar.Click += btnMasalar_Click;
            // 
            // btnSiparis
            // 
            btnSiparis.Alpha = 20;
            btnSiparis.BackColor = Color.Transparent;
            btnSiparis.Background = true;
            btnSiparis.Background_WidthPen = 4F;
            btnSiparis.BackgroundPen = true;
            btnSiparis.ColorBackground = Color.FromArgb(80, 200, 120);
            btnSiparis.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnSiparis.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnSiparis.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnSiparis.ColorLighting = Color.FromArgb(29, 200, 238);
            btnSiparis.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnSiparis.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnSiparis.Cursor = Cursors.Hand;
            btnSiparis.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnSiparis.Effect_1 = true;
            btnSiparis.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnSiparis.Effect_1_Transparency = 25;
            btnSiparis.Effect_2 = true;
            btnSiparis.Effect_2_ColorBackground = Color.White;
            btnSiparis.Effect_2_Transparency = 20;
            btnSiparis.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSiparis.ForeColor = Color.White;
            btnSiparis.Lighting = false;
            btnSiparis.LinearGradient_Background = false;
            btnSiparis.LinearGradientPen = false;
            btnSiparis.Location = new Point(10, 130);
            btnSiparis.Name = "btnSiparis";
            btnSiparis.PenWidth = 15;
            btnSiparis.Rounding = true;
            btnSiparis.RoundingInt = 20;
            btnSiparis.Size = new Size(160, 100);
            btnSiparis.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnSiparis.TabIndex = 1;
            btnSiparis.Tag = "Cyber";
            btnSiparis.TextButton = "📋 SİPARİŞ";
            btnSiparis.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnSiparis.Timer_Effect_1 = 5;
            btnSiparis.Timer_RGB = 300;
            btnSiparis.Click += btnSiparis_Click;
            // 
            // btnKasa
            // 
            btnKasa.Alpha = 20;
            btnKasa.BackColor = Color.Transparent;
            btnKasa.Background = true;
            btnKasa.Background_WidthPen = 4F;
            btnKasa.BackgroundPen = true;
            btnKasa.ColorBackground = Color.FromArgb(255, 200, 80);
            btnKasa.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnKasa.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnKasa.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnKasa.ColorLighting = Color.FromArgb(29, 200, 238);
            btnKasa.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnKasa.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnKasa.Cursor = Cursors.Hand;
            btnKasa.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnKasa.Effect_1 = true;
            btnKasa.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnKasa.Effect_1_Transparency = 25;
            btnKasa.Effect_2 = true;
            btnKasa.Effect_2_ColorBackground = Color.White;
            btnKasa.Effect_2_Transparency = 20;
            btnKasa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKasa.ForeColor = Color.Black;
            btnKasa.Lighting = false;
            btnKasa.LinearGradient_Background = false;
            btnKasa.LinearGradientPen = false;
            btnKasa.Location = new Point(10, 240);
            btnKasa.Name = "btnKasa";
            btnKasa.PenWidth = 15;
            btnKasa.Rounding = true;
            btnKasa.RoundingInt = 20;
            btnKasa.Size = new Size(160, 100);
            btnKasa.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnKasa.TabIndex = 2;
            btnKasa.Tag = "Cyber";
            btnKasa.TextButton = "💰 KASA";
            btnKasa.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnKasa.Timer_Effect_1 = 5;
            btnKasa.Timer_RGB = 300;
            btnKasa.Click += btnKasa_Click;
            // 
            // btnMenu
            // 
            btnMenu.Alpha = 20;
            btnMenu.BackColor = Color.Transparent;
            btnMenu.Background = true;
            btnMenu.Background_WidthPen = 4F;
            btnMenu.BackgroundPen = true;
            btnMenu.ColorBackground = Color.FromArgb(255, 120, 120);
            btnMenu.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnMenu.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnMenu.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnMenu.ColorLighting = Color.FromArgb(29, 200, 238);
            btnMenu.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnMenu.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnMenu.Cursor = Cursors.Hand;
            btnMenu.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnMenu.Effect_1 = true;
            btnMenu.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnMenu.Effect_1_Transparency = 25;
            btnMenu.Effect_2 = true;
            btnMenu.Effect_2_ColorBackground = Color.White;
            btnMenu.Effect_2_Transparency = 20;
            btnMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMenu.ForeColor = Color.White;
            btnMenu.Lighting = false;
            btnMenu.LinearGradient_Background = false;
            btnMenu.LinearGradientPen = false;
            btnMenu.Location = new Point(10, 350);
            btnMenu.Name = "btnMenu";
            btnMenu.PenWidth = 15;
            btnMenu.Rounding = true;
            btnMenu.RoundingInt = 20;
            btnMenu.Size = new Size(160, 100);
            btnMenu.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnMenu.TabIndex = 3;
            btnMenu.Tag = "Cyber";
            btnMenu.TextButton = "📖 MENÜ";
            btnMenu.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnMenu.Timer_Effect_1 = 5;
            btnMenu.Timer_RGB = 300;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnRezervasyon
            // 
            btnRezervasyon.Alpha = 20;
            btnRezervasyon.BackColor = Color.Transparent;
            btnRezervasyon.Background = true;
            btnRezervasyon.Background_WidthPen = 4F;
            btnRezervasyon.BackgroundPen = true;
            btnRezervasyon.ColorBackground = Color.FromArgb(180, 120, 220);
            btnRezervasyon.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnRezervasyon.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnRezervasyon.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnRezervasyon.ColorLighting = Color.FromArgb(29, 200, 238);
            btnRezervasyon.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnRezervasyon.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnRezervasyon.Cursor = Cursors.Hand;
            btnRezervasyon.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnRezervasyon.Effect_1 = true;
            btnRezervasyon.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnRezervasyon.Effect_1_Transparency = 25;
            btnRezervasyon.Effect_2 = true;
            btnRezervasyon.Effect_2_ColorBackground = Color.White;
            btnRezervasyon.Effect_2_Transparency = 20;
            btnRezervasyon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRezervasyon.ForeColor = Color.White;
            btnRezervasyon.Lighting = false;
            btnRezervasyon.LinearGradient_Background = false;
            btnRezervasyon.LinearGradientPen = false;
            btnRezervasyon.Location = new Point(10, 460);
            btnRezervasyon.Name = "btnRezervasyon";
            btnRezervasyon.PenWidth = 15;
            btnRezervasyon.Rounding = true;
            btnRezervasyon.RoundingInt = 20;
            btnRezervasyon.Size = new Size(160, 100);
            btnRezervasyon.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnRezervasyon.TabIndex = 4;
            btnRezervasyon.Tag = "Cyber";
            btnRezervasyon.TextButton = "📅 REZERVE";
            btnRezervasyon.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnRezervasyon.Timer_Effect_1 = 5;
            btnRezervasyon.Timer_RGB = 300;
            btnRezervasyon.Click += btnRezervasyon_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.Alpha = 20;
            btnRaporlar.BackColor = Color.Transparent;
            btnRaporlar.Background = true;
            btnRaporlar.Background_WidthPen = 4F;
            btnRaporlar.BackgroundPen = true;
            btnRaporlar.ColorBackground = Color.FromArgb(100, 150, 255);
            btnRaporlar.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnRaporlar.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnRaporlar.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnRaporlar.ColorLighting = Color.FromArgb(29, 200, 238);
            btnRaporlar.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnRaporlar.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnRaporlar.Cursor = Cursors.Hand;
            btnRaporlar.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnRaporlar.Effect_1 = true;
            btnRaporlar.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnRaporlar.Effect_1_Transparency = 25;
            btnRaporlar.Effect_2 = true;
            btnRaporlar.Effect_2_ColorBackground = Color.White;
            btnRaporlar.Effect_2_Transparency = 20;
            btnRaporlar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRaporlar.ForeColor = Color.White;
            btnRaporlar.Lighting = false;
            btnRaporlar.LinearGradient_Background = false;
            btnRaporlar.LinearGradientPen = false;
            btnRaporlar.Location = new Point(10, 570);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.PenWidth = 15;
            btnRaporlar.Rounding = true;
            btnRaporlar.RoundingInt = 20;
            btnRaporlar.Size = new Size(160, 100);
            btnRaporlar.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnRaporlar.TabIndex = 5;
            btnRaporlar.Tag = "Cyber";
            btnRaporlar.TextButton = "📊 RAPORLAR";
            btnRaporlar.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnRaporlar.Timer_Effect_1 = 5;
            btnRaporlar.Timer_RGB = 300;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // btnYonetim
            // 
            btnYonetim.Alpha = 20;
            btnYonetim.BackColor = Color.Transparent;
            btnYonetim.Background = true;
            btnYonetim.Background_WidthPen = 4F;
            btnYonetim.BackgroundPen = true;
            btnYonetim.ColorBackground = Color.FromArgb(220, 70, 70);
            btnYonetim.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnYonetim.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnYonetim.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnYonetim.ColorLighting = Color.FromArgb(29, 200, 238);
            btnYonetim.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnYonetim.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnYonetim.Cursor = Cursors.Hand;
            btnYonetim.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnYonetim.Effect_1 = true;
            btnYonetim.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnYonetim.Effect_1_Transparency = 25;
            btnYonetim.Effect_2 = true;
            btnYonetim.Effect_2_ColorBackground = Color.White;
            btnYonetim.Effect_2_Transparency = 20;
            btnYonetim.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnYonetim.ForeColor = Color.White;
            btnYonetim.Lighting = false;
            btnYonetim.LinearGradient_Background = false;
            btnYonetim.LinearGradientPen = false;
            btnYonetim.Location = new Point(10, 680);
            btnYonetim.Name = "btnYonetim";
            btnYonetim.PenWidth = 15;
            btnYonetim.Rounding = true;
            btnYonetim.RoundingInt = 20;
            btnYonetim.Size = new Size(160, 100);
            btnYonetim.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnYonetim.TabIndex = 6;
            btnYonetim.Tag = "Cyber";
            btnYonetim.TextButton = "⚙️ YÖNETİM";
            btnYonetim.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnYonetim.Timer_Effect_1 = 5;
            btnYonetim.Timer_RGB = 300;
            btnYonetim.Click += btnYonetim_Click;
            // 
            // btnCikis
            // 
            btnCikis.Alpha = 20;
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCikis.BackColor = Color.Transparent;
            btnCikis.Background = true;
            btnCikis.Background_WidthPen = 4F;
            btnCikis.BackgroundPen = true;
            btnCikis.ColorBackground = Color.FromArgb(150, 150, 150);
            btnCikis.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnCikis.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnCikis.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnCikis.ColorLighting = Color.FromArgb(29, 200, 238);
            btnCikis.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnCikis.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnCikis.Effect_1 = true;
            btnCikis.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnCikis.Effect_1_Transparency = 25;
            btnCikis.Effect_2 = true;
            btnCikis.Effect_2_ColorBackground = Color.White;
            btnCikis.Effect_2_Transparency = 20;
            btnCikis.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Lighting = false;
            btnCikis.LinearGradient_Background = false;
            btnCikis.LinearGradientPen = false;
            btnCikis.Location = new Point(10, 890);
            btnCikis.Name = "btnCikis";
            btnCikis.PenWidth = 15;
            btnCikis.Rounding = true;
            btnCikis.RoundingInt = 20;
            btnCikis.Size = new Size(160, 100);
            btnCikis.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnCikis.TabIndex = 7;
            btnCikis.Tag = "Cyber";
            btnCikis.TextButton = "🚪 ÇIKIŞ";
            btnCikis.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnCikis.Timer_Effect_1 = 5;
            btnCikis.Timer_RGB = 300;
            btnCikis.Click += btnCikis_Click;
            // 
            // panelIcerik
            // 
            panelIcerik.BackColor = Color.FromArgb(40, 45, 55);
            panelIcerik.Dock = DockStyle.Fill;
            panelIcerik.Location = new Point(180, 70);
            panelIcerik.Name = "panelIcerik";
            panelIcerik.Size = new Size(1740, 1010);
            panelIcerik.TabIndex = 2;
            // 
            // FrmAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1920, 1080);
            Controls.Add(panelIcerik);
            Controls.Add(panelMenu);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmAnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fersha Restoran - Ana Sayfa";
            WindowState = FormWindowState.Maximized;
            Load += FrmAnaSayfa_Load;
            panelUst.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private Label lblKullanici;
        private Label lblTarih;
        private System.Windows.Forms.Timer timerTarih;
        private Panel panelMenu;
        private ReaLTaiizor.Controls.CyberButton btnMasalar;
        private ReaLTaiizor.Controls.CyberButton btnSiparis;
        private ReaLTaiizor.Controls.CyberButton btnKasa;
        private ReaLTaiizor.Controls.CyberButton btnMenu;
        private ReaLTaiizor.Controls.CyberButton btnRezervasyon;
        private ReaLTaiizor.Controls.CyberButton btnRaporlar;
        private ReaLTaiizor.Controls.CyberButton btnYonetim;
        private ReaLTaiizor.Controls.CyberButton btnCikis;
        private Panel panelIcerik;
    }
}