using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    partial class FrmSiparis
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
            grpMasa = new ReaLTaiizor.Controls.CyberGroupBox();
            cmbCalisan = new ReaLTaiizor.Controls.HopeComboBox();
            lblCalisan = new Label();
            cmbMasa = new ReaLTaiizor.Controls.HopeComboBox();
            lblMasa = new Label();
            grpMenu = new ReaLTaiizor.Controls.CyberGroupBox();
            dgvMenu = new DataGridView();
            cmbKategori = new ReaLTaiizor.Controls.HopeComboBox();
            lblKategori = new Label();
            grpSiparis = new ReaLTaiizor.Controls.CyberGroupBox();
            dgvSiparis = new DataGridView();
            lblToplam = new Label();
            panelIslem = new Panel();
            btnOdemeAl = new ReaLTaiizor.Controls.HopeButton();
            btnSil = new ReaLTaiizor.Controls.HopeButton();
            btnEkle = new ReaLTaiizor.Controls.HopeButton();
            nudAdet = new NumericUpDown();
            lblAdet = new Label();
            panelUst.SuspendLayout();
            grpMasa.SuspendLayout();
            grpMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            grpSiparis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiparis).BeginInit();
            panelIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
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
            lblBaslik.ForeColor = Color.FromArgb(80, 200, 120);
            lblBaslik.Location = new Point(12, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "🍽️ SİPARİŞ İŞLEMLERİ";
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
            // grpMasa
            // 
            grpMasa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpMasa.BackColor = Color.Transparent;
            grpMasa.Controls.Add(cmbCalisan);
            grpMasa.Controls.Add(lblCalisan);
            grpMasa.Controls.Add(cmbMasa);
            grpMasa.Controls.Add(lblMasa);
            grpMasa.ForeColor = Color.Gainsboro;
            grpMasa.Location = new Point(12, 70);
            grpMasa.RoundingInt = 5;
            grpMasa.Name = "grpMasa";
            grpMasa.Size = new Size(1716, 90);
            grpMasa.TabIndex = 1;
            grpMasa.TabStop = false;
            grpMasa.Text = "Masa & Çalışan";
            // 
            // lblMasa
            // 
            lblMasa.AutoSize = true;
            lblMasa.Font = new Font("Segoe UI", 11F);
            lblMasa.ForeColor = Color.Gainsboro;
            lblMasa.Location = new Point(15, 30);
            lblMasa.Name = "lblMasa";
            lblMasa.Size = new Size(50, 20);
            lblMasa.TabIndex = 0;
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
            cmbMasa.Location = new Point(80, 27);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(350, 30);
            cmbMasa.TabIndex = 1;
            cmbMasa.SelectedIndexChanged += cmbMasa_SelectedIndexChanged;
            // 
            // lblCalisan
            // 
            lblCalisan.AutoSize = true;
            lblCalisan.Font = new Font("Segoe UI", 11F);
            lblCalisan.ForeColor = Color.Gainsboro;
            lblCalisan.Location = new Point(460, 30);
            lblCalisan.Name = "lblCalisan";
            lblCalisan.Size = new Size(62, 20);
            lblCalisan.TabIndex = 2;
            lblCalisan.Text = "Çalışan:";
            // 
            // cmbCalisan
            // 
            cmbCalisan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCalisan.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCalisan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCalisan.FlatStyle = FlatStyle.Flat;
            cmbCalisan.Font = new Font("Segoe UI", 11F);
            cmbCalisan.ForeColor = Color.FromArgb(40, 45, 55);
            cmbCalisan.FormattingEnabled = true;
            cmbCalisan.ItemHeight = 24;
            cmbCalisan.Location = new Point(530, 27);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(1170, 30);
            cmbCalisan.TabIndex = 3;
            // 
            // grpMenu
            // 
            grpMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpMenu.BackColor = Color.Transparent;
            grpMenu.Controls.Add(dgvMenu);
            grpMenu.Controls.Add(cmbKategori);
            grpMenu.Controls.Add(lblKategori);
            grpMenu.ForeColor = Color.Gainsboro;
            grpMenu.Location = new Point(12, 170);
            grpMenu.RoundingInt = 5;
            grpMenu.Name = "grpMenu";
            grpMenu.Size = new Size(850, 750);
            grpMenu.TabIndex = 2;
            grpMenu.TabStop = false;
            grpMenu.Text = "Menü";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 11F);
            lblKategori.ForeColor = Color.Gainsboro;
            lblKategori.Location = new Point(15, 30);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(71, 20);
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            cmbKategori.DrawMode = DrawMode.OwnerDrawFixed;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FlatStyle = FlatStyle.Flat;
            cmbKategori.Font = new Font("Segoe UI", 11F);
            cmbKategori.ForeColor = Color.FromArgb(40, 45, 55);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.ItemHeight = 24;
            cmbKategori.Location = new Point(95, 27);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(300, 30);
            cmbKategori.TabIndex = 1;
            cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;
            // 
            // dgvMenu
            // 
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvMenu.BorderStyle = BorderStyle.None;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Location = new Point(15, 70);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.ReadOnly = true;
            dgvMenu.RowTemplate.Height = 35;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.Size = new Size(820, 665);
            dgvMenu.TabIndex = 2;
            dgvMenu.CellDoubleClick += dgvMenu_CellDoubleClick;
            // 
            // grpSiparis
            // 
            grpSiparis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpSiparis.BackColor = Color.Transparent;
            grpSiparis.Controls.Add(panelIslem);
            grpSiparis.Controls.Add(dgvSiparis);
            grpSiparis.Controls.Add(lblToplam);
            grpSiparis.ForeColor = Color.Gainsboro;
            grpSiparis.Location = new Point(875, 170);
            grpSiparis.RoundingInt = 5;
            grpSiparis.Name = "grpSiparis";
            grpSiparis.Size = new Size(853, 750);
            grpSiparis.TabIndex = 3;
            grpSiparis.TabStop = false;
            grpSiparis.Text = "Sipariş Detayı";
            // 
            // dgvSiparis
            // 
            dgvSiparis.AllowUserToAddRows = false;
            dgvSiparis.AllowUserToDeleteRows = false;
            dgvSiparis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSiparis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparis.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvSiparis.BorderStyle = BorderStyle.None;
            dgvSiparis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiparis.Location = new Point(15, 30);
            dgvSiparis.Name = "dgvSiparis";
            dgvSiparis.ReadOnly = true;
            dgvSiparis.RowTemplate.Height = 35;
            dgvSiparis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparis.Size = new Size(823, 480);
            dgvSiparis.TabIndex = 0;
            // 
            // lblToplam
            // 
            lblToplam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblToplam.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(80, 200, 120);
            lblToplam.Location = new Point(15, 520);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(400, 40);
            lblToplam.TabIndex = 1;
            lblToplam.Text = "Toplam: ₺0,00";
            lblToplam.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelIslem
            // 
            panelIslem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelIslem.Controls.Add(btnOdemeAl);
            panelIslem.Controls.Add(btnSil);
            panelIslem.Controls.Add(btnEkle);
            panelIslem.Controls.Add(nudAdet);
            panelIslem.Controls.Add(lblAdet);
            panelIslem.Location = new Point(15, 570);
            panelIslem.Name = "panelIslem";
            panelIslem.Size = new Size(823, 165);
            panelIslem.TabIndex = 2;
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAdet.ForeColor = Color.Gainsboro;
            lblAdet.Location = new Point(5, 15);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(54, 21);
            lblAdet.TabIndex = 0;
            lblAdet.Text = "Adet:";
            // 
            // nudAdet
            // 
            nudAdet.BackColor = Color.FromArgb(30, 30, 40);
            nudAdet.BorderStyle = BorderStyle.FixedSingle;
            nudAdet.Font = new Font("Segoe UI", 14F);
            nudAdet.ForeColor = Color.White;
            nudAdet.Location = new Point(70, 10);
            nudAdet.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(120, 32);
            nudAdet.TabIndex = 1;
            nudAdet.TextAlign = HorizontalAlignment.Center;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnEkle
            // 
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnEkle.Location = new Point(5, 60);
            btnEkle.Name = "btnEkle";
            btnEkle.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnEkle.Size = new Size(260, 90);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "➕ EKLE";
            btnEkle.TextColor = Color.White;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Cursor = Cursors.Hand;
            btnSil.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSil.Location = new Point(280, 60);
            btnSil.Name = "btnSil";
            btnSil.PrimaryColor = Color.FromArgb(220, 70, 70);
            btnSil.Size = new Size(260, 90);
            btnSil.TabIndex = 3;
            btnSil.Text = "🗑️ SİL";
            btnSil.TextColor = Color.White;
            btnSil.Click += btnSil_Click;
            // 
            // btnOdemeAl
            // 
            btnOdemeAl.Cursor = Cursors.Hand;
            btnOdemeAl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOdemeAl.Location = new Point(555, 60);
            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.PrimaryColor = Color.FromArgb(255, 200, 80);
            btnOdemeAl.Size = new Size(260, 90);
            btnOdemeAl.TabIndex = 4;
            btnOdemeAl.Text = "💰 ÖDEME AL";
            btnOdemeAl.TextColor = Color.Black;
            btnOdemeAl.Click += btnOdemeAl_Click;
            // 
            // FrmSiparis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 930);
            Controls.Add(grpSiparis);
            Controls.Add(grpMenu);
            Controls.Add(grpMasa);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmSiparis";
            Text = "Sipariş İşlemleri";
            Load += FrmSiparis_Load;
            panelUst.ResumeLayout(false);
            grpMasa.ResumeLayout(false);
            grpMasa.PerformLayout();
            grpMenu.ResumeLayout(false);
            grpMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            grpSiparis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSiparis).EndInit();
            panelIslem.ResumeLayout(false);
            panelIslem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private ReaLTaiizor.Controls.CyberGroupBox grpMasa;
        private Label lblMasa;
        private ReaLTaiizor.Controls.HopeComboBox cmbMasa;
        private Label lblCalisan;
        private ReaLTaiizor.Controls.HopeComboBox cmbCalisan;
        private ReaLTaiizor.Controls.CyberGroupBox grpMenu;
        private Label lblKategori;
        private ReaLTaiizor.Controls.HopeComboBox cmbKategori;
        private DataGridView dgvMenu;
        private ReaLTaiizor.Controls.CyberGroupBox grpSiparis;
        private DataGridView dgvSiparis;
        private Label lblToplam;
        private Panel panelIslem;
        private Label lblAdet;
        private NumericUpDown nudAdet;
        private ReaLTaiizor.Controls.HopeButton btnEkle;
        private ReaLTaiizor.Controls.HopeButton btnSil;
        private ReaLTaiizor.Controls.HopeButton btnOdemeAl;
    }
}