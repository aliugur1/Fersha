namespace FershaOtomasyon.Forms
{
    partial class FrmKasa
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
            grpSiparis = new ReaLTaiizor.Controls.CyberGroupBox();
            btnYenile = new ReaLTaiizor.Controls.HopeButton();
            cmbSiparis = new ReaLTaiizor.Controls.HopeComboBox();
            grpDetay = new ReaLTaiizor.Controls.CyberGroupBox();
            dgvDetay = new DataGridView();
            grpOdeme = new ReaLTaiizor.Controls.CyberGroupBox();
            btnQR = new ReaLTaiizor.Controls.HopeButton();
            btnKart = new ReaLTaiizor.Controls.HopeButton();
            btnNakit = new ReaLTaiizor.Controls.HopeButton();
            txtOdenen = new ReaLTaiizor.Controls.HopeTextBox();
            lblOdenen = new Label();
            lblToplam = new Label();
            lblToplamBaslik = new Label();
            panelUst.SuspendLayout();
            grpSiparis.SuspendLayout();
            grpDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetay).BeginInit();
            grpOdeme.SuspendLayout();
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
            lblBaslik.ForeColor = Color.FromArgb(255, 200, 80);
            lblBaslik.Location = new Point(12, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "💰 KASA İŞLEMLERİ";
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
            // grpSiparis
            // 
            grpSiparis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSiparis.BackColor = Color.Transparent;
            grpSiparis.Controls.Add(btnYenile);
            grpSiparis.Controls.Add(cmbSiparis);
            grpSiparis.ForeColor = Color.Gainsboro;
            grpSiparis.Location = new Point(12, 70);
            grpSiparis.RoundingInt = 5;
            grpSiparis.Name = "grpSiparis";
            grpSiparis.Size = new Size(1716, 90);
            grpSiparis.TabIndex = 1;
            grpSiparis.TabStop = false;
            grpSiparis.Text = "Açık Hesaplar";
            // 
            // cmbSiparis
            // 
            cmbSiparis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbSiparis.DrawMode = DrawMode.OwnerDrawFixed;
            cmbSiparis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSiparis.FlatStyle = FlatStyle.Flat;
            cmbSiparis.Font = new Font("Segoe UI", 12F);
            cmbSiparis.ForeColor = Color.FromArgb(40, 45, 55);
            cmbSiparis.FormattingEnabled = true;
            cmbSiparis.ItemHeight = 28;
            cmbSiparis.Location = new Point(15, 35);
            cmbSiparis.Name = "cmbSiparis";
            cmbSiparis.Size = new Size(1560, 34);
            cmbSiparis.TabIndex = 0;
            cmbSiparis.SelectedIndexChanged += cmbSiparis_SelectedIndexChanged;
            // 
            // btnYenile
            // 
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYenile.Location = new Point(1585, 33);
            btnYenile.Name = "btnYenile";
            btnYenile.PrimaryColor = Color.FromArgb(100, 180, 255);
            btnYenile.Size = new Size(120, 40);
            btnYenile.TabIndex = 1;
            btnYenile.Text = "🔄 YENİLE";
            btnYenile.TextColor = Color.White;
            btnYenile.Click += btnYenile_Click;
            // 
            // grpDetay
            // 
            grpDetay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDetay.BackColor = Color.Transparent;
            grpDetay.Controls.Add(dgvDetay);
            grpDetay.ForeColor = Color.Gainsboro;
            grpDetay.Location = new Point(12, 170);
            grpDetay.RoundingInt = 5;
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new Size(1716, 560);
            grpDetay.TabIndex = 2;
            grpDetay.TabStop = false;
            grpDetay.Text = "Sipariş Detayı";
            // 
            // dgvDetay
            // 
            dgvDetay.AllowUserToAddRows = false;
            dgvDetay.AllowUserToDeleteRows = false;
            dgvDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetay.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvDetay.BorderStyle = BorderStyle.None;
            dgvDetay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetay.Dock = DockStyle.Fill;
            dgvDetay.Location = new Point(3, 19);
            dgvDetay.Name = "dgvDetay";
            dgvDetay.ReadOnly = true;
            dgvDetay.RowTemplate.Height = 35;
            dgvDetay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetay.Size = new Size(1710, 538);
            dgvDetay.TabIndex = 0;
            // 
            // grpOdeme
            // 
            grpOdeme.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpOdeme.BackColor = Color.Transparent;
            grpOdeme.Controls.Add(btnQR);
            grpOdeme.Controls.Add(btnKart);
            grpOdeme.Controls.Add(btnNakit);
            grpOdeme.Controls.Add(txtOdenen);
            grpOdeme.Controls.Add(lblOdenen);
            grpOdeme.Controls.Add(lblToplam);
            grpOdeme.Controls.Add(lblToplamBaslik);
            grpOdeme.ForeColor = Color.Gainsboro;
            grpOdeme.Location = new Point(12, 740);
            grpOdeme.RoundingInt = 5;
            grpOdeme.Name = "grpOdeme";
            grpOdeme.Size = new Size(1716, 180);
            grpOdeme.TabIndex = 3;
            grpOdeme.TabStop = false;
            grpOdeme.Text = "Ödeme";
            // 
            // lblToplamBaslik
            // 
            lblToplamBaslik.AutoSize = true;
            lblToplamBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblToplamBaslik.ForeColor = Color.Gainsboro;
            lblToplamBaslik.Location = new Point(20, 40);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.Size = new Size(107, 30);
            lblToplamBaslik.TabIndex = 0;
            lblToplamBaslik.Text = "Toplam:";
            // 
            // lblToplam
            // 
            lblToplam.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(80, 200, 120);
            lblToplam.Location = new Point(140, 30);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(250, 50);
            lblToplam.TabIndex = 1;
            lblToplam.Text = "₺0,00";
            lblToplam.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOdenen
            // 
            lblOdenen.AutoSize = true;
            lblOdenen.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblOdenen.ForeColor = Color.Gainsboro;
            lblOdenen.Location = new Point(20, 110);
            lblOdenen.Name = "lblOdenen";
            lblOdenen.Size = new Size(97, 25);
            lblOdenen.TabIndex = 2;
            lblOdenen.Text = "Ödenen:";
            // 
            // txtOdenen
            // 
            txtOdenen.BackColor = Color.FromArgb(30, 30, 40);
            txtOdenen.BaseColor = Color.FromArgb(30, 30, 40);
            txtOdenen.BorderColorA = Color.FromArgb(255, 200, 80);
            txtOdenen.BorderColorB = Color.FromArgb(200, 150, 60);
            txtOdenen.Font = new Font("Segoe UI", 18F);
            txtOdenen.ForeColor = Color.White;
            txtOdenen.Location = new Point(140, 100);
            txtOdenen.Name = "txtOdenen";
            txtOdenen.PasswordChar = '\0';
            txtOdenen.Size = new Size(250, 50);
            txtOdenen.TabIndex = 3;
            txtOdenen.UseSystemPasswordChar = false;
            txtOdenen.KeyPress += txtOdenen_KeyPress;
            // 
            // btnNakit
            // 
            btnNakit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNakit.Cursor = Cursors.Hand;
            btnNakit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnNakit.Location = new Point(1226, 40);
            btnNakit.Name = "btnNakit";
            btnNakit.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnNakit.Size = new Size(150, 120);
            btnNakit.TabIndex = 4;
            btnNakit.Text = "💵\r\nNAKİT";
            btnNakit.TextColor = Color.White;
            btnNakit.Click += btnNakit_Click;
            // 
            // btnKart
            // 
            btnKart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKart.Cursor = Cursors.Hand;
            btnKart.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnKart.Location = new Point(1390, 40);
            btnKart.Name = "btnKart";
            btnKart.PrimaryColor = Color.FromArgb(100, 150, 255);
            btnKart.Size = new Size(150, 120);
            btnKart.TabIndex = 5;
            btnKart.Text = "💳\r\nKART";
            btnKart.TextColor = Color.White;
            btnKart.Click += btnKart_Click;
            // 
            // btnQR
            // 
            btnQR.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQR.Cursor = Cursors.Hand;
            btnQR.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnQR.Location = new Point(1554, 40);
            btnQR.Name = "btnQR";
            btnQR.PrimaryColor = Color.FromArgb(180, 120, 220);
            btnQR.Size = new Size(150, 120);
            btnQR.TabIndex = 6;
            btnQR.Text = "📱\r\nQR KOD";
            btnQR.TextColor = Color.White;
            btnQR.Click += btnQR_Click;
            // 
            // FrmKasa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 930);
            Controls.Add(grpOdeme);
            Controls.Add(grpDetay);
            Controls.Add(grpSiparis);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FrmKasa";
            Text = "Kasa İşlemleri";
            Load += FrmKasa_Load;
            panelUst.ResumeLayout(false);
            grpSiparis.ResumeLayout(false);
            grpDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetay).EndInit();
            grpOdeme.ResumeLayout(false);
            grpOdeme.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private ReaLTaiizor.Controls.CyberGroupBox grpSiparis;
        private ReaLTaiizor.Controls.HopeComboBox cmbSiparis;
        private ReaLTaiizor.Controls.HopeButton btnYenile;
        private ReaLTaiizor.Controls.CyberGroupBox grpDetay;
        private DataGridView dgvDetay;
        private ReaLTaiizor.Controls.CyberGroupBox grpOdeme;
        private Label lblToplamBaslik;
        private Label lblToplam;
        private Label lblOdenen;
        private ReaLTaiizor.Controls.HopeTextBox txtOdenen;
        private ReaLTaiizor.Controls.HopeButton btnNakit;
        private ReaLTaiizor.Controls.HopeButton btnKart;
        private ReaLTaiizor.Controls.HopeButton btnQR;
    }
}