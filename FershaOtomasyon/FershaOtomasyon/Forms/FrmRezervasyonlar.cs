using FershaOtomasyon.Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    public partial class FrmRezervasyonlar : Form
    {
        private int _seciliRezervasyonID = 0;

        public FrmRezervasyonlar()
        {
            InitializeComponent();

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

        private void FrmRezervasyonlar_Load(object sender, EventArgs e)
        {
            // Panel üst için mouse down event'i ekle
            panelUst.MouseDown += panelUst_MouseDown;

            // DataGridView stil ayarları
            dgvRezervasyonlar.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvRezervasyonlar.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvRezervasyonlar.DefaultCellStyle.ForeColor = Color.White;
            dgvRezervasyonlar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(120, 220, 220);
            dgvRezervasyonlar.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRezervasyonlar.EnableHeadersVisualStyles = false;

            MasalariYukle();
            RezervasyonlariYukle();
            FormuTemizle();
        }

        private void MasalariYukle()
        {
            string query = "SELECT MasaID, MasaKod + ' (' + CAST(MasaKapasite AS NVARCHAR) + ' Kişi)' AS MasaBilgi FROM Masa ORDER BY MasaKod";
            DataTable dt = Database.ExecuteQuery(query);

            cmbMasa.DataSource = dt;
            cmbMasa.DisplayMember = "MasaBilgi";
            cmbMasa.ValueMember = "MasaID";
            cmbMasa.SelectedIndex = -1;
        }

        private void RezervasyonlariYukle()
        {
            string query = @"SELECT r.RezervasyonID, 
                    m.MusteriAd + ' ' + m.MusteriSoyad AS Musteri,
                    m.MusteriTelefon AS Telefon,
                    ma.MasaKod AS Masa,
                    r.RezervasyonBaslangic AS Baslangic,
                    r.RezervasyonBitis AS Bitis,
                    r.RezervasyonKisiSayisi AS KisiSayisi,
                    r.RezervasyonDurum AS Durum,
                    r.RezervasyonNot AS Notlar
                    FROM Rezervasyon r
                    INNER JOIN Musteri m ON r.MusteriID = m.MusteriID
                    INNER JOIN Masa ma ON r.MasaID = ma.MasaID
                    WHERE CAST(r.RezervasyonBaslangic AS DATE) >= CAST(GETDATE() AS DATE)
                    ORDER BY r.RezervasyonBaslangic";

            DataTable dt = Database.ExecuteQuery(query);
            dgvRezervasyonlar.DataSource = dt;

            if (dgvRezervasyonlar.Columns.Count > 0)
            {
                dgvRezervasyonlar.Columns["RezervasyonID"].Visible = false;
                dgvRezervasyonlar.Columns["Musteri"].HeaderText = "Müşteri";
                dgvRezervasyonlar.Columns["Musteri"].Width = 120;
                dgvRezervasyonlar.Columns["Telefon"].Width = 100;
                dgvRezervasyonlar.Columns["Masa"].Width = 60;
                dgvRezervasyonlar.Columns["Baslangic"].HeaderText = "Başlangıç";
                dgvRezervasyonlar.Columns["Baslangic"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgvRezervasyonlar.Columns["Baslangic"].Width = 120;
                dgvRezervasyonlar.Columns["Bitis"].HeaderText = "Bitiş";
                dgvRezervasyonlar.Columns["Bitis"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgvRezervasyonlar.Columns["Bitis"].Width = 120;
                dgvRezervasyonlar.Columns["KisiSayisi"].HeaderText = "Kişi";
                dgvRezervasyonlar.Columns["KisiSayisi"].Width = 50;
                dgvRezervasyonlar.Columns["Durum"].Width = 80;
                dgvRezervasyonlar.Columns["Notlar"].HeaderText = "Not";
                dgvRezervasyonlar.Columns["Notlar"].Width = 100;

                // Duruma göre satır renklendirme (Dark tema için)
                foreach (DataGridViewRow row in dgvRezervasyonlar.Rows)
                {
                    string durum = row.Cells["Durum"].Value?.ToString();
                    switch (durum)
                    {
                        case "ONAYLI":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(80, 200, 120);
                            row.DefaultCellStyle.ForeColor = Color.White;
                            break;
                        case "BEKLIYOR":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 80);
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                        case "IPTAL":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 120, 120);
                            row.DefaultCellStyle.ForeColor = Color.White;
                            break;
                    }
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliRezervasyonID = 0;
            txtMusteriAd.Text = "";
            txtMusteriSoyad.Text = "";
            txtMusteriTelefon.Text = "";
            cmbMasa.SelectedIndex = -1;
            dtpBaslangic.Value = DateTime.Now.Date.AddHours(19); // Varsayılan 19:00
            dtpBitis.Value = DateTime.Now.Date.AddHours(21); // Varsayılan 21:00
            nudKisiSayisi.Value = 2;
            txtNot.Text = "";
            btnKaydet.Text = "💾 KAYDET";
        }

        private void dgvRezervasyonlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRezervasyonlar.Rows[e.RowIndex];

                _seciliRezervasyonID = Convert.ToInt32(row.Cells["RezervasyonID"].Value);

                // Müşteri bilgilerini ayrıştır
                string musteriTam = row.Cells["Musteri"].Value.ToString();
                string[] musteriParcalar = musteriTam.Split(' ');
                if (musteriParcalar.Length >= 2)
                {
                    txtMusteriAd.Text = musteriParcalar[0];
                    txtMusteriSoyad.Text = musteriParcalar[1];
                }

                txtMusteriTelefon.Text = row.Cells["Telefon"].Value?.ToString();

                // Masa seç
                string masaKod = row.Cells["Masa"].Value.ToString();
                for (int i = 0; i < cmbMasa.Items.Count; i++)
                {
                    DataRowView drv = (DataRowView)cmbMasa.Items[i];
                    if (drv["MasaBilgi"].ToString().StartsWith(masaKod))
                    {
                        cmbMasa.SelectedIndex = i;
                        break;
                    }
                }

                dtpBaslangic.Value = Convert.ToDateTime(row.Cells["Baslangic"].Value);
                dtpBitis.Value = Convert.ToDateTime(row.Cells["Bitis"].Value);
                nudKisiSayisi.Value = Convert.ToInt32(row.Cells["KisiSayisi"].Value);
                txtNot.Text = row.Cells["Notlar"].Value?.ToString();

                btnKaydet.Text = "✏️ GÜNCELLE";
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtMusteriAd.Text) || string.IsNullOrWhiteSpace(txtMusteriSoyad.Text))
            {
                MessageBox.Show("Müşteri adı ve soyadı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMasa.SelectedValue == null)
            {
                MessageBox.Show("Lütfen masa seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpBaslangic.Value >= dtpBitis.Value)
            {
                MessageBox.Show("Bitiş zamanı başlangıçtan sonra olmalı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int masaID = Convert.ToInt32(cmbMasa.SelectedValue);
            string telefon = string.IsNullOrWhiteSpace(txtMusteriTelefon.Text) ? null : txtMusteriTelefon.Text.Trim();
            string not = string.IsNullOrWhiteSpace(txtNot.Text) ? null : txtNot.Text.Trim();

            if (_seciliRezervasyonID == 0)
            {
                // Yeni rezervasyon
                DataTable dt = Database.ExecuteProcedure("sp_RezervasyonEkle", new SqlParameter[] {
                    new SqlParameter("@MusteriAd", txtMusteriAd.Text.Trim()),
                    new SqlParameter("@MusteriSoyad", txtMusteriSoyad.Text.Trim()),
                    new SqlParameter("@MusteriTelefon", (object)telefon ?? DBNull.Value),
                    new SqlParameter("@MasaID", masaID),
                    new SqlParameter("@Baslangic", dtpBaslangic.Value),
                    new SqlParameter("@Bitis", dtpBitis.Value),
                    new SqlParameter("@KisiSayisi", (int)nudKisiSayisi.Value),
                    new SqlParameter("@Not", (object)not ?? DBNull.Value)
                });

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Rezervasyon eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RezervasyonlariYukle();
                    FormuTemizle();
                }
            }
            else
            {
                // Güncelle - Basit güncelleme (sadece not ve kişi sayısı)
                string query = @"UPDATE Rezervasyon SET 
                                RezervasyonKisiSayisi = @KisiSayisi,
                                RezervasyonNot = @Not
                                WHERE RezervasyonID = @ID";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@KisiSayisi", (int)nudKisiSayisi.Value),
                    new SqlParameter("@Not", (object)not ?? DBNull.Value),
                    new SqlParameter("@ID", _seciliRezervasyonID)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Rezervasyon güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RezervasyonlariYukle();
                    FormuTemizle();
                }
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (_seciliRezervasyonID == 0)
            {
                MessageBox.Show("Lütfen onaylanacak rezervasyonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Bu rezervasyonu onaylamak istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                Database.ExecuteProcedure("sp_RezervasyonOnayla", new SqlParameter[] {
                    new SqlParameter("@RezervasyonID", _seciliRezervasyonID)
                });

                MessageBox.Show("Rezervasyon onaylandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RezervasyonlariYukle();
                FormuTemizle();
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (_seciliRezervasyonID == 0)
            {
                MessageBox.Show("Lütfen iptal edilecek rezervasyonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Bu rezervasyonu iptal etmek istiyor musunuz?",
                "İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                Database.ExecuteProcedure("sp_RezervasyonIptal", new SqlParameter[] {
                    new SqlParameter("@RezervasyonID", _seciliRezervasyonID)
                });

                // Log kaydet
                Database.ExecuteProcedure("sp_LogKaydet", new SqlParameter[] {
                    new SqlParameter("@KullaniciID", Oturum.KullaniciID),
                    new SqlParameter("@IslemTipi", "REZERVASYON_IPTAL"),
                    new SqlParameter("@IslemDetay", $"Rezervasyon #{_seciliRezervasyonID} iptal edildi")
                });

                MessageBox.Show("Rezervasyon iptal edildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RezervasyonlariYukle();
                FormuTemizle();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RezervasyonlariYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkGecmisGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGecmisGoster.Checked)
            {
                // Tüm rezervasyonları göster
                string query = @"SELECT r.RezervasyonID, 
                        m.MusteriAd + ' ' + m.MusteriSoyad AS Musteri,
                        m.MusteriTelefon AS Telefon,
                        ma.MasaKod AS Masa,
                        r.RezervasyonBaslangic AS Baslangic,
                        r.RezervasyonBitis AS Bitis,
                        r.RezervasyonKisiSayisi AS KisiSayisi,
                        r.RezervasyonDurum AS Durum,
                        r.RezervasyonNot AS Notlar
                        FROM Rezervasyon r
                        INNER JOIN Musteri m ON r.MusteriID = m.MusteriID
                        INNER JOIN Masa ma ON r.MasaID = ma.MasaID
                        ORDER BY r.RezervasyonBaslangic DESC";

                DataTable dt = Database.ExecuteQuery(query);
                dgvRezervasyonlar.DataSource = dt;

                // Duruma göre satır renklendirme
                foreach (DataGridViewRow row in dgvRezervasyonlar.Rows)
                {
                    string durum = row.Cells["Durum"].Value?.ToString();
                    switch (durum)
                    {
                        case "ONAYLI":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(80, 200, 120);
                            row.DefaultCellStyle.ForeColor = Color.White;
                            break;
                        case "BEKLIYOR":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 80);
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                        case "IPTAL":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 120, 120);
                            row.DefaultCellStyle.ForeColor = Color.White;
                            break;
                    }
                }
            }
            else
            {
                RezervasyonlariYukle();
            }
        }
    }
}