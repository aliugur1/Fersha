using FershaOtomasyon.Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    public partial class FrmSiparis : Form
    {
        private int _masaID;
        private int _siparisID;

        public FrmSiparis()
        {
            InitializeComponent();
            _masaID = 0;

            // Modern görünüm
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
        }

        public FrmSiparis(int masaID)
        {
            InitializeComponent();
            _masaID = masaID;

            // Modern görünüm
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
        }

        // ===== FORM SÜRÜKLEME =====
        [DllImport("user32.dll")]
        private static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern void SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void panelUst_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void FrmSiparis_Load(object sender, EventArgs e)
        {
            // Panel üst için mouse down event'i ekle
            panelUst.MouseDown += panelUst_MouseDown;

            // DataGridView stil ayarları - Menu
            dgvMenu.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvMenu.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvMenu.DefaultCellStyle.ForeColor = Color.White;
            dgvMenu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 200, 120);
            dgvMenu.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMenu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvMenu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMenu.EnableHeadersVisualStyles = false;

            // DataGridView stil ayarları - Sipariş
            dgvSiparis.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvSiparis.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvSiparis.DefaultCellStyle.ForeColor = Color.White;
            dgvSiparis.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 150, 255);
            dgvSiparis.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSiparis.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvSiparis.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSiparis.EnableHeadersVisualStyles = false;

            MasalariYukle();
            KategorileriYukle();
            CalisanlariYukle();

            if (_masaID > 0)
            {
                cmbMasa.SelectedValue = _masaID;
                MevcutSiparisiGetir();
            }
        }

        private void MasalariYukle()
        {
            string query = "SELECT MasaID, MasaKod + ' (' + MasaDurum + ')' AS MasaBilgi FROM Masa ORDER BY MasaKod";
            DataTable dt = Database.ExecuteQuery(query);

            cmbMasa.DataSource = dt;
            cmbMasa.DisplayMember = "MasaBilgi";
            cmbMasa.ValueMember = "MasaID";
            cmbMasa.SelectedIndex = -1;
        }

        private void CalisanlariYukle()
        {
            string query = @"SELECT CalisanID, CalisanAd + ' ' + CalisanSoyad AS CalisanTamAd 
                            FROM Calisan 
                            WHERE CalisanDurum = 'AKTIF'
                            ORDER BY CalisanAd, CalisanSoyad";
            DataTable dt = Database.ExecuteQuery(query);

            cmbCalisan.DataSource = dt;
            cmbCalisan.DisplayMember = "CalisanTamAd";
            cmbCalisan.ValueMember = "CalisanID";

            // Varsayılan olarak oturum açan kullanıcıyı seç
            if (Oturum.KullaniciID > 0)
            {
                cmbCalisan.SelectedValue = Oturum.KullaniciID;
            }
            else
            {
                cmbCalisan.SelectedIndex = -1;
            }
        }

        private void KategorileriYukle()
        {
            string query = "SELECT KategoriID, KategoriAd FROM Kategori ORDER BY KategoriSira";
            DataTable dt = Database.ExecuteQuery(query);

            DataRow dr = dt.NewRow();
            dr["KategoriID"] = 0;
            dr["KategoriAd"] = "Tümü";
            dt.Rows.InsertAt(dr, 0);

            cmbKategori.DataSource = dt;
            cmbKategori.DisplayMember = "KategoriAd";
            cmbKategori.ValueMember = "KategoriID";
        }

        private void MenuYukle(int kategoriID = 0)
        {
            string query = @"SELECT MenuID, MenuDetay, MenuTutar, MenuSure 
                            FROM Menu WHERE MenuStokDurum = 'VAR'";

            if (kategoriID > 0)
                query += " AND KategoriID = @KategoriID";

            query += " ORDER BY MenuDetay";

            SqlParameter[] parameters = kategoriID > 0
                ? new SqlParameter[] { new SqlParameter("@KategoriID", kategoriID) }
                : null;

            DataTable dt = Database.ExecuteQuery(query, parameters);
            dgvMenu.DataSource = dt;

            if (dgvMenu.Columns.Count > 0)
            {
                dgvMenu.Columns["MenuID"].Visible = false;
                dgvMenu.Columns["MenuDetay"].HeaderText = "Ürün";
                dgvMenu.Columns["MenuDetay"].Width = 150;
                dgvMenu.Columns["MenuTutar"].HeaderText = "Fiyat";
                dgvMenu.Columns["MenuTutar"].DefaultCellStyle.Format = "C2";
                dgvMenu.Columns["MenuSure"].HeaderText = "Süre (dk)";
            }
        }

        private void MevcutSiparisiGetir()
        {
            if (cmbMasa.SelectedValue == null) return;

            int masaID;
            try
            {
                masaID = Convert.ToInt32(cmbMasa.SelectedValue);
            }
            catch
            {
                return;
            }

            string query = @"SELECT SiparisID, CalisanID FROM Siparis 
                            WHERE MasaID = @MasaID AND SiparisDurum IN ('HAZIRLANIYOR', 'HAZIR')";
            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@MasaID", masaID)
            });

            if (dt.Rows.Count > 0)
            {
                _siparisID = Convert.ToInt32(dt.Rows[0]["SiparisID"]);

                // Mevcut siparişin çalışanını göster
                int calisanID = Convert.ToInt32(dt.Rows[0]["CalisanID"]);
                cmbCalisan.SelectedValue = calisanID;

                SiparisDetayYukle();
            }
            else
            {
                _siparisID = 0;
                dgvSiparis.DataSource = null;
                lblToplam.Text = "Toplam: 0,00 ₺";

                // Yeni sipariş için oturum açan kullanıcıyı seç
                if (Oturum.KullaniciID > 0)
                {
                    cmbCalisan.SelectedValue = Oturum.KullaniciID;
                }
            }
        }

        private void SiparisDetayYukle()
        {
            if (_siparisID == 0) return;

            string query = @"SELECT sd.SiparisDetayID, m.MenuDetay AS Urun, sd.SiparisAdet AS Adet,
                            sd.SiparisBirimFiyat AS BirimFiyat,
                            (sd.SiparisAdet * sd.SiparisBirimFiyat) AS ToplamFiyat,
                            sd.SiparisDetayDurum AS Durum
                            FROM SiparisDetay sd
                            INNER JOIN Menu m ON sd.MenuID = m.MenuID
                            WHERE sd.SiparisID = @SiparisID";

            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@SiparisID", _siparisID)
            });

            dgvSiparis.DataSource = dt;

            if (dgvSiparis.Columns.Count > 0)
            {
                dgvSiparis.Columns["SiparisDetayID"].Visible = false;
                dgvSiparis.Columns["Urun"].HeaderText = "Ürün";
                dgvSiparis.Columns["Urun"].Width = 120;
                dgvSiparis.Columns["Adet"].Width = 50;
                dgvSiparis.Columns["BirimFiyat"].HeaderText = "Birim";
                dgvSiparis.Columns["BirimFiyat"].DefaultCellStyle.Format = "C2";
                dgvSiparis.Columns["ToplamFiyat"].HeaderText = "Toplam";
                dgvSiparis.Columns["ToplamFiyat"].DefaultCellStyle.Format = "C2";
                dgvSiparis.Columns["Durum"].Width = 80;
            }

            ToplamHesapla();
        }

        private void ToplamHesapla()
        {
            if (_siparisID == 0)
            {
                lblToplam.Text = "Toplam: 0,00 ₺";
                return;
            }

            string query = "SELECT SiparisTutar FROM Siparis WHERE SiparisID = @SiparisID";
            object result = Database.ExecuteScalar(query, new SqlParameter[] {
                new SqlParameter("@SiparisID", _siparisID)
            });

            decimal toplam = result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            lblToplam.Text = $"Toplam: {toplam:C2}";
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKategori.SelectedValue != null && cmbKategori.SelectedIndex >= 0)
            {
                try
                {
                    int kategoriID = Convert.ToInt32(cmbKategori.SelectedValue);
                    MenuYukle(kategoriID);
                }
                catch
                {
                    MenuYukle(0);
                }
            }
        }

        private void cmbMasa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedValue != null && cmbMasa.SelectedIndex >= 0)
            {
                try
                {
                    _masaID = Convert.ToInt32(cmbMasa.SelectedValue);
                    MevcutSiparisiGetir();
                }
                catch
                {
                    _masaID = 0;
                }
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedValue == null || cmbMasa.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen masa seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCalisan.SelectedValue == null || cmbCalisan.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen garson/çalışan seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvMenu.CurrentRow == null)
            {
                MessageBox.Show("Lütfen menüden ürün seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int menuID = Convert.ToInt32(dgvMenu.CurrentRow.Cells["MenuID"].Value);
            int adet = (int)nudAdet.Value;
            int calisanID = Convert.ToInt32(cmbCalisan.SelectedValue);

            if (_siparisID == 0)
            {
                DataTable dt = Database.ExecuteProcedure("sp_YeniSiparis", new SqlParameter[] {
                    new SqlParameter("@MasaID", _masaID),
                    new SqlParameter("@CalisanID", calisanID)
                });

                if (dt.Rows.Count > 0)
                {
                    _siparisID = Convert.ToInt32(dt.Rows[0]["SiparisID"]);
                }
            }

            if (_siparisID > 0)
            {
                Database.ExecuteProcedure("sp_SiparisUrunEkle", new SqlParameter[] {
                    new SqlParameter("@SiparisID", _siparisID),
                    new SqlParameter("@MenuID", menuID),
                    new SqlParameter("@Adet", adet)
                });

                SiparisDetayYukle();
                nudAdet.Value = 1;
                MessageBox.Show("Ürün eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSiparis.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int detayID = Convert.ToInt32(dgvSiparis.CurrentRow.Cells["SiparisDetayID"].Value);

            DialogResult sonuc = MessageBox.Show(
                "Bu ürünü silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                Database.ExecuteProcedure("sp_SiparisUrunSil", new SqlParameter[] {
                    new SqlParameter("@SiparisDetayID", detayID)
                });

                SiparisDetayYukle();
                MessageBox.Show("Ürün silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (_siparisID == 0)
            {
                MessageBox.Show("Aktif sipariş yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmKasa frm = new FrmKasa(_siparisID);
            frm.ShowDialog();
            MevcutSiparisiGetir();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMenu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEkle_Click(sender, e);
            }
        }
    }
}