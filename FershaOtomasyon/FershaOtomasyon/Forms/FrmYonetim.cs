using FershaOtomasyon.Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    public partial class FrmYonetim : Form
    {
        private string _aktifTablo = "Calisan";
        private int _seciliID = 0;

        public FrmYonetim()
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

        private void FrmYonetim_Load(object sender, EventArgs e)
        {
            // Panel üst için mouse down event'i ekle
            panelUst.MouseDown += panelUst_MouseDown;

            // DataGridView stil ayarları
            dgvListe.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvListe.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvListe.DefaultCellStyle.ForeColor = Color.White;
            dgvListe.DefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 150, 150);
            dgvListe.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvListe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvListe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvListe.EnableHeadersVisualStyles = false;
            dgvListe.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 25, 35);
            dgvListe.RowHeadersVisible = false;
            dgvListe.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvListe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // Admin kontrolü
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu sayfaya erişim yetkiniz yok!", "Yetkisiz Erişim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            CalisanlariYukle();
        }

        #region Çalışan İşlemleri

        private void CalisanlariYukle()
        {
            _aktifTablo = "Calisan";
            string query = @"SELECT CalisanID, CalisanAd AS Ad, CalisanSoyad AS Soyad, 
                            CalisanTelefon AS Telefon, CalisanGorev AS Gorev, 
                            CalisanMaas AS Maas, CalisanDurum AS Durum
                            FROM Calisan ORDER BY CalisanAd";

            DataTable dt = Database.ExecuteQuery(query);
            dgvListe.DataSource = dt;

            if (dgvListe.Columns.Count > 0)
            {
                dgvListe.Columns["CalisanID"].Visible = false;
                dgvListe.Columns["Ad"].Width = 100;
                dgvListe.Columns["Soyad"].Width = 100;
                dgvListe.Columns["Telefon"].Width = 110;
                dgvListe.Columns["Gorev"].Width = 80;
                dgvListe.Columns["Maas"].DefaultCellStyle.Format = "C2";
                dgvListe.Columns["Maas"].Width = 90;
                dgvListe.Columns["Durum"].Width = 70;
            }

            // Formu hazırla
            panelCalisan.Visible = true;
            panelKullanici.Visible = false;
            panelMasa.Visible = false;
            panelKategori.Visible = false;
            panelStok.Visible = false;

            FormuTemizle();
        }

        private void btnCalisanKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCalisanAd.Text) || string.IsNullOrWhiteSpace(txtCalisanSoyad.Text))
            {
                MessageBox.Show("Ad ve soyad boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Sayi.OkuYaDaSifir(txtCalisanMaas.Text, out decimal maas))
            {
                MessageBox.Show("Geçerli bir maaş girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_seciliID == 0)
            {
                string query = @"INSERT INTO Calisan (CalisanAd, CalisanSoyad, CalisanTelefon, CalisanGorev, CalisanMaas, CalisanDurum)
                                VALUES (@Ad, @Soyad, @Telefon, @Gorev, @Maas, @Durum)";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Ad", txtCalisanAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtCalisanSoyad.Text.Trim()),
                    new SqlParameter("@Telefon", txtCalisanTelefon.Text.Trim()),
                    new SqlParameter("@Gorev", cmbCalisanGorev.Text),
                    new SqlParameter("@Maas", maas),
                    new SqlParameter("@Durum", cmbCalisanDurum.Text)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Çalışan eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CalisanlariYukle();
                }
            }
            else
            {
                string query = @"UPDATE Calisan SET CalisanAd = @Ad, CalisanSoyad = @Soyad, 
                                CalisanTelefon = @Telefon, CalisanGorev = @Gorev, 
                                CalisanMaas = @Maas, CalisanDurum = @Durum
                                WHERE CalisanID = @ID";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Ad", txtCalisanAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtCalisanSoyad.Text.Trim()),
                    new SqlParameter("@Telefon", txtCalisanTelefon.Text.Trim()),
                    new SqlParameter("@Gorev", cmbCalisanGorev.Text),
                    new SqlParameter("@Maas", maas),
                    new SqlParameter("@Durum", cmbCalisanDurum.Text),
                    new SqlParameter("@ID", _seciliID)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Çalışan güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CalisanlariYukle();
                }
            }
        }

        #endregion

        #region Kullanıcı İşlemleri

        private void KullanicilariYukle()
        {
            _aktifTablo = "Kullanici";
            string query = @"SELECT k.KullaniciID, k.CalisanID, k.KullaniciAdi, k.Rol, k.Durum,
                            c.CalisanAd + ' ' + c.CalisanSoyad AS Calisan,
                            k.SonGiris
                            FROM Kullanici k
                            LEFT JOIN Calisan c ON k.CalisanID = c.CalisanID
                            ORDER BY k.KullaniciAdi";

            DataTable dt = Database.ExecuteQuery(query);
            dgvListe.DataSource = dt;

            if (dgvListe.Columns.Count > 0)
            {
                dgvListe.Columns["KullaniciID"].Visible = false;
                dgvListe.Columns["CalisanID"].Visible = false;
                dgvListe.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
                dgvListe.Columns["KullaniciAdi"].Width = 120;
                dgvListe.Columns["Rol"].Width = 80;
                dgvListe.Columns["Durum"].Width = 70;
                dgvListe.Columns["Calisan"].HeaderText = "Çalışan";
                dgvListe.Columns["Calisan"].Width = 130;
                dgvListe.Columns["SonGiris"].HeaderText = "Son Giriş";
                dgvListe.Columns["SonGiris"].Width = 130;
            }

            // Çalışan listesini yükle
            string queryCalisanlar = "SELECT CalisanID, CalisanAd + ' ' + CalisanSoyad AS AdSoyad FROM Calisan WHERE CalisanDurum <> 'AYRILDI' OR CalisanID IN (SELECT CalisanID FROM Kullanici)";
            DataTable dtCalisanlar = Database.ExecuteQuery(queryCalisanlar);
            DataRow dr = dtCalisanlar.NewRow();
            dr["CalisanID"] = DBNull.Value;
            dr["AdSoyad"] = "(Seçiniz)";
            dtCalisanlar.Rows.InsertAt(dr, 0);

            cmbKullaniciCalisan.DataSource = dtCalisanlar;
            cmbKullaniciCalisan.DisplayMember = "AdSoyad";
            cmbKullaniciCalisan.ValueMember = "CalisanID";

            panelCalisan.Visible = false;
            panelKullanici.Visible = true;
            panelMasa.Visible = false;
            panelKategori.Visible = false;
            panelStok.Visible = false;

            FormuTemizle();
        }

        private void btnKullaniciKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Kullanıcı adı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object calisanID = cmbKullaniciCalisan.SelectedValue;
            if (calisanID == DBNull.Value) calisanID = null;

            if (_seciliID == 0)
            {
                if (string.IsNullOrWhiteSpace(txtKullaniciSifre.Text))
                {
                    MessageBox.Show("Şifre boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"INSERT INTO Kullanici (KullaniciAdi, Sifre, Rol, CalisanID, Durum)
                                VALUES (@KullaniciAdi, @Sifre, @Rol, @CalisanID, @Durum)";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@KullaniciAdi", txtKullaniciAdi.Text.Trim()),
                    new SqlParameter("@Sifre", Sifre.Ozetle(txtKullaniciSifre.Text)),
                    new SqlParameter("@Rol", cmbKullaniciRol.Text),
                    new SqlParameter("@CalisanID", calisanID ?? (object)DBNull.Value),
                    new SqlParameter("@Durum", cmbKullaniciDurum.Text)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Kullanıcı eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KullanicilariYukle();
                }
            }
            else
            {
                string query;
                SqlParameter[] parameters;

                if (!string.IsNullOrWhiteSpace(txtKullaniciSifre.Text))
                {
                    query = @"UPDATE Kullanici SET KullaniciAdi = @KullaniciAdi, Sifre = @Sifre, 
                             Rol = @Rol, CalisanID = @CalisanID, Durum = @Durum
                             WHERE KullaniciID = @ID";
                    parameters = new SqlParameter[] {
                        new SqlParameter("@KullaniciAdi", txtKullaniciAdi.Text.Trim()),
                        new SqlParameter("@Sifre", Sifre.Ozetle(txtKullaniciSifre.Text)),
                        new SqlParameter("@Rol", cmbKullaniciRol.Text),
                        new SqlParameter("@CalisanID", calisanID ?? (object)DBNull.Value),
                        new SqlParameter("@Durum", cmbKullaniciDurum.Text),
                        new SqlParameter("@ID", _seciliID)
                    };
                }
                else
                {
                    query = @"UPDATE Kullanici SET KullaniciAdi = @KullaniciAdi, 
                             Rol = @Rol, CalisanID = @CalisanID, Durum = @Durum
                             WHERE KullaniciID = @ID";
                    parameters = new SqlParameter[] {
                        new SqlParameter("@KullaniciAdi", txtKullaniciAdi.Text.Trim()),
                        new SqlParameter("@Rol", cmbKullaniciRol.Text),
                        new SqlParameter("@CalisanID", calisanID ?? (object)DBNull.Value),
                        new SqlParameter("@Durum", cmbKullaniciDurum.Text),
                        new SqlParameter("@ID", _seciliID)
                    };
                }

                int sonuc = Database.ExecuteNonQuery(query, parameters);

                if (sonuc > 0)
                {
                    MessageBox.Show("Kullanıcı güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KullanicilariYukle();
                }
            }
        }

        #endregion

        #region Masa İşlemleri

        private void MasalariYukle()
        {
            _aktifTablo = "Masa";
            string query = "SELECT MasaID, MasaKod AS Kod, MasaKapasite AS Kapasite, MasaDurum AS Durum FROM Masa ORDER BY MasaKod";

            DataTable dt = Database.ExecuteQuery(query);
            dgvListe.DataSource = dt;

            if (dgvListe.Columns.Count > 0)
            {
                dgvListe.Columns["MasaID"].Visible = false;
                dgvListe.Columns["Kod"].Width = 80;
                dgvListe.Columns["Kapasite"].Width = 80;
                dgvListe.Columns["Durum"].Width = 100;
            }

            panelCalisan.Visible = false;
            panelKullanici.Visible = false;
            panelMasa.Visible = true;
            panelKategori.Visible = false;
            panelStok.Visible = false;

            FormuTemizle();
        }

        private void btnMasaKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMasaKod.Text))
            {
                MessageBox.Show("Masa kodu boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kapasite = 0;
            int.TryParse(txtMasaKapasite.Text, out kapasite);
            if (kapasite <= 0) kapasite = 2;

            if (_seciliID == 0)
            {
                string query = "INSERT INTO Masa (MasaKod, MasaKapasite, MasaDurum) VALUES (@Kod, @Kapasite, @Durum)";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Kod", txtMasaKod.Text.Trim().ToUpper()),
                    new SqlParameter("@Kapasite", kapasite),
                    new SqlParameter("@Durum", cmbMasaDurum.Text)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Masa eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MasalariYukle();
                }
            }
            else
            {
                string query = "UPDATE Masa SET MasaKod = @Kod, MasaKapasite = @Kapasite, MasaDurum = @Durum WHERE MasaID = @ID";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Kod", txtMasaKod.Text.Trim().ToUpper()),
                    new SqlParameter("@Kapasite", kapasite),
                    new SqlParameter("@Durum", cmbMasaDurum.Text),
                    new SqlParameter("@ID", _seciliID)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Masa güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MasalariYukle();
                }
            }
        }

        #endregion

        #region Kategori İşlemleri

        private void KategorileriYukle()
        {
            _aktifTablo = "Kategori";
            string query = "SELECT KategoriID, KategoriAd AS Ad, KategoriSira AS Sira FROM Kategori ORDER BY KategoriSira";

            DataTable dt = Database.ExecuteQuery(query);
            dgvListe.DataSource = dt;

            if (dgvListe.Columns.Count > 0)
            {
                dgvListe.Columns["KategoriID"].Visible = false;
                dgvListe.Columns["Ad"].Width = 150;
                dgvListe.Columns["Sira"].Width = 60;
            }

            panelCalisan.Visible = false;
            panelKullanici.Visible = false;
            panelMasa.Visible = false;
            panelKategori.Visible = true;
            panelStok.Visible = false;

            FormuTemizle();
        }

        private void btnKategoriKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAd.Text))
            {
                MessageBox.Show("Kategori adı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sira = 0;
            int.TryParse(txtKategoriSira.Text, out sira);

            if (_seciliID == 0)
            {
                string query = "INSERT INTO Kategori (KategoriAd, KategoriSira) VALUES (@Ad, @Sira)";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Ad", txtKategoriAd.Text.Trim()),
                    new SqlParameter("@Sira", sira)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Kategori eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KategorileriYukle();
                }
            }
            else
            {
                string query = "UPDATE Kategori SET KategoriAd = @Ad, KategoriSira = @Sira WHERE KategoriID = @ID";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Ad", txtKategoriAd.Text.Trim()),
                    new SqlParameter("@Sira", sira),
                    new SqlParameter("@ID", _seciliID)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Kategori güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KategorileriYukle();
                }
            }
        }

        #endregion

        #region Stok İşlemleri

        private void StoklariYukle()
        {
            _aktifTablo = "Stok";
            string query = "SELECT StokID, UrunAd AS Urun, Birim, Miktar, MinMiktar AS [Min], BirimFiyat AS Fiyat FROM Stok ORDER BY UrunAd";

            DataTable dt = Database.ExecuteQuery(query);
            dgvListe.DataSource = dt;

            if (dgvListe.Columns.Count > 0)
            {
                dgvListe.Columns["StokID"].Visible = false;
                dgvListe.Columns["Urun"].Width = 120;
                dgvListe.Columns["Birim"].Width = 70;
                dgvListe.Columns["Miktar"].Width = 70;
                dgvListe.Columns["Min"].Width = 50;
                dgvListe.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
                dgvListe.Columns["Fiyat"].Width = 80;
            }

            panelCalisan.Visible = false;
            panelKullanici.Visible = false;
            panelMasa.Visible = false;
            panelKategori.Visible = false;
            panelStok.Visible = true;

            FormuTemizle();
        }

        private void btnStokKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStokUrun.Text))
            {
                MessageBox.Show("Ürün adı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Sayi.OkuYaDaSifir(txtStokMiktar.Text, out decimal miktar)
                | !Sayi.OkuYaDaSifir(txtStokMin.Text, out decimal minMiktar)
                | !Sayi.OkuYaDaSifir(txtStokFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Miktar ve fiyat için geçerli sayılar girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_seciliID == 0)
            {
                string query = "INSERT INTO Stok (UrunAd, Birim, Miktar, MinMiktar, BirimFiyat) VALUES (@Urun, @Birim, @Miktar, @Min, @Fiyat)";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Urun", txtStokUrun.Text.Trim()),
                    new SqlParameter("@Birim", cmbStokBirim.Text),
                    new SqlParameter("@Miktar", miktar),
                    new SqlParameter("@Min", minMiktar),
                    new SqlParameter("@Fiyat", fiyat)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Stok eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    StoklariYukle();
                }
            }
            else
            {
                string query = "UPDATE Stok SET UrunAd = @Urun, Birim = @Birim, Miktar = @Miktar, MinMiktar = @Min, BirimFiyat = @Fiyat WHERE StokID = @ID";

                int sonuc = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@Urun", txtStokUrun.Text.Trim()),
                    new SqlParameter("@Birim", cmbStokBirim.Text),
                    new SqlParameter("@Miktar", miktar),
                    new SqlParameter("@Min", minMiktar),
                    new SqlParameter("@Fiyat", fiyat),
                    new SqlParameter("@ID", _seciliID)
                });

                if (sonuc > 0)
                {
                    MessageBox.Show("Stok güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    StoklariYukle();
                }
            }
        }

        #endregion

        #region Ortak İşlemler

        private void dgvListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvListe.Rows[e.RowIndex];

                switch (_aktifTablo)
                {
                    case "Calisan":
                        _seciliID = Convert.ToInt32(row.Cells["CalisanID"].Value);
                        txtCalisanAd.Text = row.Cells["Ad"].Value.ToString();
                        txtCalisanSoyad.Text = row.Cells["Soyad"].Value.ToString();
                        txtCalisanTelefon.Text = row.Cells["Telefon"].Value?.ToString();
                        cmbCalisanGorev.Text = row.Cells["Gorev"].Value.ToString();
                        txtCalisanMaas.Text = row.Cells["Maas"].Value?.ToString();
                        cmbCalisanDurum.Text = row.Cells["Durum"].Value.ToString();
                        break;

                    case "Kullanici":
                        _seciliID = Convert.ToInt32(row.Cells["KullaniciID"].Value);
                        txtKullaniciAdi.Text = row.Cells["KullaniciAdi"].Value.ToString();
                        txtKullaniciSifre.Text = "";
                        cmbKullaniciCalisan.SelectedIndex = 0;
                        if (row.Cells["CalisanID"].Value is int calisanID)
                            cmbKullaniciCalisan.SelectedValue = calisanID;
                        cmbKullaniciRol.Text = row.Cells["Rol"].Value.ToString();
                        cmbKullaniciDurum.Text = row.Cells["Durum"].Value.ToString();
                        break;

                    case "Masa":
                        _seciliID = Convert.ToInt32(row.Cells["MasaID"].Value);
                        txtMasaKod.Text = row.Cells["Kod"].Value.ToString();
                        txtMasaKapasite.Text = row.Cells["Kapasite"].Value.ToString();
                        cmbMasaDurum.Text = row.Cells["Durum"].Value.ToString();
                        break;

                    case "Kategori":
                        _seciliID = Convert.ToInt32(row.Cells["KategoriID"].Value);
                        txtKategoriAd.Text = row.Cells["Ad"].Value.ToString();
                        txtKategoriSira.Text = row.Cells["Sira"].Value.ToString();
                        break;

                    case "Stok":
                        _seciliID = Convert.ToInt32(row.Cells["StokID"].Value);
                        txtStokUrun.Text = row.Cells["Urun"].Value.ToString();
                        cmbStokBirim.Text = row.Cells["Birim"].Value.ToString();
                        txtStokMiktar.Text = row.Cells["Miktar"].Value.ToString();
                        txtStokMin.Text = row.Cells["Min"].Value.ToString();
                        txtStokFiyat.Text = row.Cells["Fiyat"].Value?.ToString();
                        break;
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliID == 0)
            {
                MessageBox.Show("Lütfen silinecek kaydı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_aktifTablo == "Kullanici" && _seciliID == Oturum.KullaniciID)
            {
                MessageBox.Show("Açık olan kendi hesabınızı silemezsiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Bu kaydı silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                string query = "";

                switch (_aktifTablo)
                {
                    case "Calisan":
                        query = "DELETE FROM Calisan WHERE CalisanID = @ID";
                        break;
                    case "Kullanici":
                        query = "DELETE FROM Kullanici WHERE KullaniciID = @ID";
                        break;
                    case "Masa":
                        query = "DELETE FROM Masa WHERE MasaID = @ID";
                        break;
                    case "Kategori":
                        query = "DELETE FROM Kategori WHERE KategoriID = @ID";
                        break;
                    case "Stok":
                        query = "DELETE FROM Stok WHERE StokID = @ID";
                        break;
                }

                int result = Database.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@ID", _seciliID)
                });

                if (result > 0)
                {
                    MessageBox.Show("Kayıt silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    switch (_aktifTablo)
                    {
                        case "Calisan": CalisanlariYukle(); break;
                        case "Kullanici": KullanicilariYukle(); break;
                        case "Masa": MasalariYukle(); break;
                        case "Kategori": KategorileriYukle(); break;
                        case "Stok": StoklariYukle(); break;
                    }
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            _seciliID = 0;

            // Çalışan
            txtCalisanAd.Text = "";
            txtCalisanSoyad.Text = "";
            txtCalisanTelefon.Text = "";
            cmbCalisanGorev.SelectedIndex = 0;
            txtCalisanMaas.Text = "";
            cmbCalisanDurum.SelectedIndex = 0;

            // Kullanıcı
            txtKullaniciAdi.Text = "";
            txtKullaniciSifre.Text = "";
            cmbKullaniciRol.SelectedIndex = 0;
            if (cmbKullaniciCalisan.Items.Count > 0) cmbKullaniciCalisan.SelectedIndex = 0;
            cmbKullaniciDurum.SelectedIndex = 0;

            // Masa
            txtMasaKod.Text = "";
            txtMasaKapasite.Text = "";
            cmbMasaDurum.SelectedIndex = 0;

            // Kategori
            txtKategoriAd.Text = "";
            txtKategoriSira.Text = "";

            // Stok
            txtStokUrun.Text = "";
            cmbStokBirim.SelectedIndex = 0;
            txtStokMiktar.Text = "";
            txtStokMin.Text = "";
            txtStokFiyat.Text = "";
        }

        #endregion

        #region Menü Butonları

        private void btnCalisanlar_Click(object sender, EventArgs e)
        {
            CalisanlariYukle();
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            KullanicilariYukle();
        }

        private void btnMasalar_Click(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            KategorileriYukle();
        }

        private void btnStoklar_Click(object sender, EventArgs e)
        {
            StoklariYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}