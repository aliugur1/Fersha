using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FershaOtomasyon.Classes;

namespace FershaOtomasyon.Forms
{
    public partial class FrmMenu : Form
    {
        private int _seciliMenuID = 0;

        public FrmMenu()
        {
            InitializeComponent();

            // Modern görünüm
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            // DataGridView stil ayarları
            dgvMenu.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvMenu.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvMenu.DefaultCellStyle.ForeColor = Color.White;
            dgvMenu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 120, 120);
            dgvMenu.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMenu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvMenu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMenu.EnableHeadersVisualStyles = false;
            dgvMenu.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 25, 35);
            dgvMenu.RowHeadersVisible = false;
            dgvMenu.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvMenu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // DataGridView boyut ayarları - TAM EKRAN KULLAN
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.RowTemplate.Height = 35; // Satır yüksekliğini artır

            KategorileriYukle();
            MenuYukle();
            FormuTemizle();
        }

        private void KategorileriYukle()
        {
            string query = "SELECT KategoriID, KategoriAd FROM Kategori ORDER BY KategoriSira";
            DataTable dt = Database.ExecuteQuery(query);

            cmbKategori.DataSource = dt;
            cmbKategori.DisplayMember = "KategoriAd";
            cmbKategori.ValueMember = "KategoriID";
            cmbKategori.SelectedIndex = -1;

            // Filtre için kopyala
            DataTable dtFiltre = dt.Copy();
            DataRow dr = dtFiltre.NewRow();
            dr["KategoriID"] = 0;
            dr["KategoriAd"] = "Tümü";
            dtFiltre.Rows.InsertAt(dr, 0);

            cmbFiltreKategori.DataSource = dtFiltre;
            cmbFiltreKategori.DisplayMember = "KategoriAd";
            cmbFiltreKategori.ValueMember = "KategoriID";
        }

        private void MenuYukle(int kategoriID = 0)
        {
            string query = @"SELECT m.MenuID, k.KategoriAd AS Kategori, m.MenuDetay AS UrunAdi, 
                            m.MenuTutar AS Fiyat, m.MenuSure AS Sure, m.MenuStokDurum AS Stok
                            FROM Menu m
                            LEFT JOIN Kategori k ON m.KategoriID = k.KategoriID";

            if (kategoriID > 0)
                query += " WHERE m.KategoriID = @KategoriID";

            query += " ORDER BY k.KategoriSira, m.MenuDetay";

            SqlParameter[] parameters = kategoriID > 0
                ? new SqlParameter[] { new SqlParameter("@KategoriID", kategoriID) }
                : null;

            DataTable dt = Database.ExecuteQuery(query, parameters);
            dgvMenu.DataSource = dt;

            // Kolon ayarları - RESPONSIVE
            if (dgvMenu.Columns.Count > 0)
            {
                dgvMenu.Columns["MenuID"].Visible = false;

                // Yüzdelik genişlikler
                dgvMenu.Columns["Kategori"].HeaderText = "Kategori";
                dgvMenu.Columns["Kategori"].FillWeight = 15; // %15

                dgvMenu.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dgvMenu.Columns["UrunAdi"].FillWeight = 40; // %40

                dgvMenu.Columns["Fiyat"].HeaderText = "Fiyat";
                dgvMenu.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
                dgvMenu.Columns["Fiyat"].FillWeight = 15; // %15

                dgvMenu.Columns["Sure"].HeaderText = "Süre (dk)";
                dgvMenu.Columns["Sure"].FillWeight = 15; // %15

                dgvMenu.Columns["Stok"].HeaderText = "Stok";
                dgvMenu.Columns["Stok"].FillWeight = 15; // %15
            }
        }

        private void FormuTemizle()
        {
            _seciliMenuID = 0;
            txtUrunAdi.Text = "";
            txtFiyat.Text = "";
            txtSure.Text = "";
            cmbKategori.SelectedIndex = -1;
            cmbStok.SelectedIndex = 0;
            btnKaydet.Text = "💾 KAYDET";
        }

        private void cmbFiltreKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltreKategori.SelectedValue != null)
            {
                try
                {
                    int kategoriID = Convert.ToInt32(cmbFiltreKategori.SelectedValue);
                    MenuYukle(kategoriID);
                }
                catch { }
            }
        }

        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMenu.Rows[e.RowIndex];

                _seciliMenuID = Convert.ToInt32(row.Cells["MenuID"].Value);

                // Kategori bul ve seç
                string kategoriAd = row.Cells["Kategori"].Value?.ToString();
                for (int i = 0; i < cmbKategori.Items.Count; i++)
                {
                    DataRowView drv = (DataRowView)cmbKategori.Items[i];
                    if (drv["KategoriAd"].ToString() == kategoriAd)
                    {
                        cmbKategori.SelectedIndex = i;
                        break;
                    }
                }

                txtUrunAdi.Text = row.Cells["UrunAdi"].Value.ToString();
                txtFiyat.Text = row.Cells["Fiyat"].Value.ToString();
                txtSure.Text = row.Cells["Sure"].Value?.ToString();
                cmbStok.Text = row.Cells["Stok"].Value.ToString();

                btnKaydet.Text = "✏️ GÜNCELLE";
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (cmbKategori.SelectedValue == null)
            {
                MessageBox.Show("Lütfen kategori seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Lütfen ürün adı girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal fiyat;
            if (!Sayi.Oku(txtFiyat.Text, out fiyat) || fiyat < 0)
            {
                MessageBox.Show("Geçerli bir fiyat girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sure = 0;
            if (!string.IsNullOrWhiteSpace(txtSure.Text))
            {
                if (!int.TryParse(txtSure.Text, out sure) || sure < 0)
                {
                    MessageBox.Show("Geçerli bir süre girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int kategoriID = Convert.ToInt32(cmbKategori.SelectedValue);
            string stok = cmbStok.Text;

            if (_seciliMenuID == 0)
            {
                // Yeni kayıt
                string query = @"INSERT INTO Menu (KategoriID, MenuDetay, MenuTutar, MenuSure, MenuStokDurum)
                                VALUES (@KategoriID, @MenuDetay, @MenuTutar, @MenuSure, @MenuStokDurum)";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@KategoriID", kategoriID),
                    new SqlParameter("@MenuDetay", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@MenuTutar", fiyat),
                    new SqlParameter("@MenuSure", sure),
                    new SqlParameter("@MenuStokDurum", stok)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Ürün başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MenuYukle();
                    FormuTemizle();
                }
            }
            else
            {
                // Güncelle
                string query = @"UPDATE Menu SET KategoriID = @KategoriID, MenuDetay = @MenuDetay, 
                                MenuTutar = @MenuTutar, MenuSure = @MenuSure, MenuStokDurum = @MenuStokDurum
                                WHERE MenuID = @MenuID";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@KategoriID", kategoriID),
                    new SqlParameter("@MenuDetay", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@MenuTutar", fiyat),
                    new SqlParameter("@MenuSure", sure),
                    new SqlParameter("@MenuStokDurum", stok),
                    new SqlParameter("@MenuID", _seciliMenuID)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Ürün başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MenuYukle();
                    FormuTemizle();
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliMenuID == 0)
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Bu ürünü silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                string query = "DELETE FROM Menu WHERE MenuID = @MenuID";

                int result = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@MenuID", _seciliMenuID)
                });

                if (result > 0)
                {
                    MessageBox.Show("Ürün başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MenuYukle();
                    FormuTemizle();
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFiyat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtSure_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}