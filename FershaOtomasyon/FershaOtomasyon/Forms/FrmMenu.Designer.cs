using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    partial class FrmMenu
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
            dgvMenu = new DataGridView();
            cmbFiltreKategori = new ReaLTaiizor.Controls.HopeComboBox();
            lblFiltre = new Label();
            grpDetay = new ReaLTaiizor.Controls.CyberGroupBox();
            cmbStok = new ReaLTaiizor.Controls.HopeComboBox();
            lblStok = new Label();
            txtSure = new ReaLTaiizor.Controls.HopeTextBox();
            lblSure = new Label();
            txtFiyat = new ReaLTaiizor.Controls.HopeTextBox();
            lblFiyat = new Label();
            txtUrunAdi = new ReaLTaiizor.Controls.HopeTextBox();
            lblUrunAdi = new Label();
            cmbKategori = new ReaLTaiizor.Controls.HopeComboBox();
            lblKategori = new Label();
            panelButonlar = new Panel();
            btnTemizle = new ReaLTaiizor.Controls.HopeButton();
            btnSil = new ReaLTaiizor.Controls.HopeButton();
            btnKaydet = new ReaLTaiizor.Controls.HopeButton();
            panelUst.SuspendLayout();
            grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            grpDetay.SuspendLayout();
            panelButonlar.SuspendLayout();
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
            lblBaslik.ForeColor = Color.FromArgb(255, 120, 120);
            lblBaslik.Location = new Point(12, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "📋 MENÜ YÖNETİMİ";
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
            grpListe.Controls.Add(dgvMenu);
            grpListe.Controls.Add(cmbFiltreKategori);
            grpListe.Controls.Add(lblFiltre);
            grpListe.ForeColor = Color.Gainsboro;
            grpListe.Location = new Point(12, 70);
            grpListe.RoundingInt = 5;
            grpListe.Name = "grpListe";
            grpListe.Size = new Size(1080, 850);
            grpListe.TabIndex = 1;
            grpListe.TabStop = false;
            grpListe.Text = "Ürün Listesi";
            // 
            // lblFiltre
            // 
            lblFiltre.AutoSize = true;
            lblFiltre.Font = new Font("Segoe UI", 10F);
            lblFiltre.ForeColor = Color.Gainsboro;
            lblFiltre.Location = new Point(15, 30);
            lblFiltre.Name = "lblFiltre";
            lblFiltre.Size = new Size(68, 19);
            lblFiltre.TabIndex = 0;
            lblFiltre.Text = "Kategori:";
            // 
            // cmbFiltreKategori
            // 
            cmbFiltreKategori.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFiltreKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreKategori.FlatStyle = FlatStyle.Flat;
            cmbFiltreKategori.Font = new Font("Segoe UI", 11F);
            cmbFiltreKategori.ForeColor = Color.FromArgb(40, 45, 55);
            cmbFiltreKategori.FormattingEnabled = true;
            cmbFiltreKategori.ItemHeight = 24;
            cmbFiltreKategori.Location = new Point(90, 27);
            cmbFiltreKategori.Name = "cmbFiltreKategori";
            cmbFiltreKategori.Size = new Size(250, 30);
            cmbFiltreKategori.TabIndex = 1;
            cmbFiltreKategori.SelectedIndexChanged += cmbFiltreKategori_SelectedIndexChanged;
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
            dgvMenu.Size = new Size(1050, 765);
            dgvMenu.TabIndex = 2;
            dgvMenu.CellClick += dgvMenu_CellClick;
            // 
            // grpDetay
            // 
            grpDetay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpDetay.BackColor = Color.Transparent;
            grpDetay.Controls.Add(panelButonlar);
            grpDetay.Controls.Add(cmbStok);
            grpDetay.Controls.Add(lblStok);
            grpDetay.Controls.Add(txtSure);
            grpDetay.Controls.Add(lblSure);
            grpDetay.Controls.Add(txtFiyat);
            grpDetay.Controls.Add(lblFiyat);
            grpDetay.Controls.Add(txtUrunAdi);
            grpDetay.Controls.Add(lblUrunAdi);
            grpDetay.Controls.Add(cmbKategori);
            grpDetay.Controls.Add(lblKategori);
            grpDetay.ForeColor = Color.Gainsboro;
            grpDetay.Location = new Point(1105, 70);
            grpDetay.RoundingInt = 5;
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new Size(623, 850);
            grpDetay.TabIndex = 2;
            grpDetay.TabStop = false;
            grpDetay.Text = "Ürün Detayları";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 12F);
            lblKategori.ForeColor = Color.Gainsboro;
            lblKategori.Location = new Point(20, 40);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(76, 21);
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
            cmbKategori.Location = new Point(20, 70);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(580, 30);
            cmbKategori.TabIndex = 1;
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Font = new Font("Segoe UI", 12F);
            lblUrunAdi.ForeColor = Color.Gainsboro;
            lblUrunAdi.Location = new Point(20, 120);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(80, 21);
            lblUrunAdi.TabIndex = 2;
            lblUrunAdi.Text = "Ürün Adı:";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.BackColor = Color.FromArgb(30, 30, 40);
            txtUrunAdi.BaseColor = Color.FromArgb(30, 30, 40);
            txtUrunAdi.BorderColorA = Color.FromArgb(255, 120, 120);
            txtUrunAdi.BorderColorB = Color.FromArgb(200, 80, 80);
            txtUrunAdi.Font = new Font("Segoe UI", 11F);
            txtUrunAdi.ForeColor = Color.White;
            txtUrunAdi.Location = new Point(20, 150);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.PasswordChar = '\0';
            txtUrunAdi.Size = new Size(580, 38);
            txtUrunAdi.TabIndex = 3;
            txtUrunAdi.UseSystemPasswordChar = false;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Font = new Font("Segoe UI", 12F);
            lblFiyat.ForeColor = Color.Gainsboro;
            lblFiyat.Location = new Point(20, 210);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(48, 21);
            lblFiyat.TabIndex = 4;
            lblFiyat.Text = "Fiyat:";
            // 
            // txtFiyat
            // 
            txtFiyat.BackColor = Color.FromArgb(30, 30, 40);
            txtFiyat.BaseColor = Color.FromArgb(30, 30, 40);
            txtFiyat.BorderColorA = Color.FromArgb(255, 120, 120);
            txtFiyat.BorderColorB = Color.FromArgb(200, 80, 80);
            txtFiyat.Font = new Font("Segoe UI", 11F);
            txtFiyat.ForeColor = Color.White;
            txtFiyat.Location = new Point(20, 240);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.PasswordChar = '\0';
            txtFiyat.Size = new Size(280, 38);
            txtFiyat.TabIndex = 5;
            txtFiyat.UseSystemPasswordChar = false;
            txtFiyat.KeyPress += txtFiyat_KeyPress;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Font = new Font("Segoe UI", 12F);
            lblSure.ForeColor = Color.Gainsboro;
            lblSure.Location = new Point(320, 210);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(88, 21);
            lblSure.TabIndex = 6;
            lblSure.Text = "Süre (dk):";
            // 
            // txtSure
            // 
            txtSure.BackColor = Color.FromArgb(30, 30, 40);
            txtSure.BaseColor = Color.FromArgb(30, 30, 40);
            txtSure.BorderColorA = Color.FromArgb(255, 120, 120);
            txtSure.BorderColorB = Color.FromArgb(200, 80, 80);
            txtSure.Font = new Font("Segoe UI", 11F);
            txtSure.ForeColor = Color.White;
            txtSure.Location = new Point(320, 240);
            txtSure.Name = "txtSure";
            txtSure.PasswordChar = '\0';
            txtSure.Size = new Size(280, 38);
            txtSure.TabIndex = 7;
            txtSure.UseSystemPasswordChar = false;
            txtSure.KeyPress += txtSure_KeyPress;
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Font = new Font("Segoe UI", 12F);
            lblStok.ForeColor = Color.Gainsboro;
            lblStok.Location = new Point(20, 300);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(109, 21);
            lblStok.TabIndex = 8;
            lblStok.Text = "Stok Durumu:";
            // 
            // cmbStok
            // 
            cmbStok.DrawMode = DrawMode.OwnerDrawFixed;
            cmbStok.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStok.FlatStyle = FlatStyle.Flat;
            cmbStok.Font = new Font("Segoe UI", 11F);
            cmbStok.ForeColor = Color.FromArgb(40, 45, 55);
            cmbStok.FormattingEnabled = true;
            cmbStok.ItemHeight = 24;
            cmbStok.Items.AddRange(new object[] { "VAR", "YOK" });
            cmbStok.Location = new Point(20, 330);
            cmbStok.Name = "cmbStok";
            cmbStok.Size = new Size(280, 30);
            cmbStok.TabIndex = 9;
            // 
            // panelButonlar
            // 
            panelButonlar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelButonlar.Controls.Add(btnTemizle);
            panelButonlar.Controls.Add(btnSil);
            panelButonlar.Controls.Add(btnKaydet);
            panelButonlar.Location = new Point(20, 730);
            panelButonlar.Name = "panelButonlar";
            panelButonlar.Size = new Size(580, 100);
            panelButonlar.TabIndex = 10;
            // 
            // btnKaydet
            // 
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKaydet.Location = new Point(0, 10);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.PrimaryColor = Color.FromArgb(80, 200, 120);
            btnKaydet.Size = new Size(180, 80);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "💾 KAYDET";
            btnKaydet.TextColor = Color.White;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.Cursor = Cursors.Hand;
            btnSil.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSil.Location = new Point(200, 10);
            btnSil.Name = "btnSil";
            btnSil.PrimaryColor = Color.FromArgb(220, 70, 70);
            btnSil.Size = new Size(180, 80);
            btnSil.TabIndex = 1;
            btnSil.Text = "🗑️ SİL";
            btnSil.TextColor = Color.White;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTemizle.Location = new Point(400, 10);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.PrimaryColor = Color.FromArgb(100, 150, 255);
            btnTemizle.Size = new Size(180, 80);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "🔄 TEMİZLE";
            btnTemizle.TextColor = Color.White;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 40);
            ClientSize = new Size(1740, 930);
            Controls.Add(grpDetay);
            Controls.Add(grpListe);
            Controls.Add(panelUst);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FrmMenu";
            Text = "Menü Yönetimi";
            Load += FrmMenu_Load;
            panelUst.ResumeLayout(false);
            grpListe.ResumeLayout(false);
            grpListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            grpDetay.ResumeLayout(false);
            grpDetay.PerformLayout();
            panelButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblBaslik;
        private ReaLTaiizor.Controls.HopeButton btnKapat;
        private ReaLTaiizor.Controls.CyberGroupBox grpListe;
        private Label lblFiltre;
        private ReaLTaiizor.Controls.HopeComboBox cmbFiltreKategori;
        private DataGridView dgvMenu;
        private ReaLTaiizor.Controls.CyberGroupBox grpDetay;
        private Label lblKategori;
        private ReaLTaiizor.Controls.HopeComboBox cmbKategori;
        private Label lblUrunAdi;
        private ReaLTaiizor.Controls.HopeTextBox txtUrunAdi;
        private Label lblFiyat;
        private ReaLTaiizor.Controls.HopeTextBox txtFiyat;
        private Label lblSure;
        private ReaLTaiizor.Controls.HopeTextBox txtSure;
        private Label lblStok;
        private ReaLTaiizor.Controls.HopeComboBox cmbStok;
        private Panel panelButonlar;
        private ReaLTaiizor.Controls.HopeButton btnKaydet;
        private ReaLTaiizor.Controls.HopeButton btnSil;
        private ReaLTaiizor.Controls.HopeButton btnTemizle;
    }
}