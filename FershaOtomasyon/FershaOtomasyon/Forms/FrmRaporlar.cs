using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FershaOtomasyon.Classes;

namespace FershaOtomasyon.Forms
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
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

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            // Panel üst için mouse down event'i ekle
            panelUst.MouseDown += panelUst_MouseDown;

            // DataGridView stil ayarları
            dgvRapor.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvRapor.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvRapor.DefaultCellStyle.ForeColor = Color.White;
            dgvRapor.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 120, 220);
            dgvRapor.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRapor.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvRapor.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRapor.EnableHeadersVisualStyles = false;
            dgvRapor.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 25, 35);
            dgvRapor.RowHeadersVisible = false;
            dgvRapor.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvRapor.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // Varsayılan tarih aralığı (bu ay)
            dtpBaslangic.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpBitis.Value = DateTime.Now;

            // Günlük raporu yükle
            GunlukRaporYukle();
        }

        private void GunlukRaporYukle()
        {
            string query = @"SELECT 
                            CAST(s.SiparisZaman AS DATE) AS Tarih,
                            COUNT(DISTINCT s.SiparisID) AS SiparisSayisi,
                            SUM(CASE WHEN s.SiparisDurum != 'IPTAL' THEN s.SiparisTutar ELSE 0 END) AS ToplamTutar,
                            SUM(CASE WHEN o.OdemeYontem = 'NAKIT' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar ELSE 0 END) AS Nakit,
                            SUM(CASE WHEN o.OdemeYontem = 'KART' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar ELSE 0 END) AS Kart,
                            SUM(CASE WHEN o.OdemeYontem = 'QR' AND o.OdemeDurum = 'ODENDI' THEN o.OdemeTutar ELSE 0 END) AS QR,
                            COUNT(CASE WHEN s.SiparisDurum = 'IPTAL' THEN 1 END) AS IptalSayisi
                            FROM Siparis s
                            LEFT JOIN Odeme o ON s.SiparisID = o.SiparisID
                            WHERE CAST(s.SiparisZaman AS DATE) BETWEEN @BaslangicTarih AND @BitisTarih
                            GROUP BY CAST(s.SiparisZaman AS DATE)
                            ORDER BY Tarih DESC";

            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@BaslangicTarih", dtpBaslangic.Value.Date),
                new SqlParameter("@BitisTarih", dtpBitis.Value.Date)
            });

            dgvRapor.DataSource = dt;

            // Kolon ayarları
            if (dgvRapor.Columns.Count > 0)
            {
                dgvRapor.Columns["Tarih"].HeaderText = "Tarih";
                dgvRapor.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvRapor.Columns["Tarih"].Width = 100;
                dgvRapor.Columns["SiparisSayisi"].HeaderText = "Sipariş";
                dgvRapor.Columns["SiparisSayisi"].Width = 70;
                dgvRapor.Columns["ToplamTutar"].HeaderText = "Toplam";
                dgvRapor.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["ToplamTutar"].Width = 100;
                dgvRapor.Columns["Nakit"].HeaderText = "Nakit";
                dgvRapor.Columns["Nakit"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["Nakit"].Width = 90;
                dgvRapor.Columns["Kart"].HeaderText = "Kart";
                dgvRapor.Columns["Kart"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["Kart"].Width = 90;
                dgvRapor.Columns["QR"].HeaderText = "QR";
                dgvRapor.Columns["QR"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["QR"].Width = 90;
                dgvRapor.Columns["IptalSayisi"].HeaderText = "İptal";
                dgvRapor.Columns["IptalSayisi"].Width = 50;
            }

            // Özet hesapla
            OzetHesapla(dt);
        }

        private void OzetHesapla(DataTable dt)
        {
            decimal toplamTutar = 0;
            decimal nakitToplam = 0;
            decimal kartToplam = 0;
            decimal qrToplam = 0;
            int siparisSayisi = 0;
            int iptalSayisi = 0;

            foreach (DataRow row in dt.Rows)
            {
                toplamTutar += row["ToplamTutar"] != DBNull.Value ? Convert.ToDecimal(row["ToplamTutar"]) : 0;
                nakitToplam += row["Nakit"] != DBNull.Value ? Convert.ToDecimal(row["Nakit"]) : 0;
                kartToplam += row["Kart"] != DBNull.Value ? Convert.ToDecimal(row["Kart"]) : 0;
                qrToplam += row["QR"] != DBNull.Value ? Convert.ToDecimal(row["QR"]) : 0;
                siparisSayisi += row["SiparisSayisi"] != DBNull.Value ? Convert.ToInt32(row["SiparisSayisi"]) : 0;
                iptalSayisi += row["IptalSayisi"] != DBNull.Value ? Convert.ToInt32(row["IptalSayisi"]) : 0;
            }

            lblToplamTutar.Text = toplamTutar.ToString("C2");
            lblNakitToplam.Text = nakitToplam.ToString("C2");
            lblKartToplam.Text = kartToplam.ToString("C2");
            lblQRToplam.Text = qrToplam.ToString("C2");
            lblSiparisSayisi.Text = siparisSayisi.ToString();
            lblIptalSayisi.Text = iptalSayisi.ToString();
        }

        private void EnCokSatanlarYukle()
        {
            string query = @"SELECT TOP 10
                            m.MenuDetay AS Urun,
                            k.KategoriAd AS Kategori,
                            SUM(sd.SiparisAdet) AS ToplamSatis,
                            SUM(sd.SiparisAdet * sd.SiparisBirimFiyat) AS ToplamTutar
                            FROM SiparisDetay sd
                            INNER JOIN Menu m ON sd.MenuID = m.MenuID
                            LEFT JOIN Kategori k ON m.KategoriID = k.KategoriID
                            INNER JOIN Siparis s ON sd.SiparisID = s.SiparisID
                            WHERE s.SiparisDurum != 'IPTAL'
                            AND CAST(s.SiparisZaman AS DATE) BETWEEN @BaslangicTarih AND @BitisTarih
                            GROUP BY m.MenuDetay, k.KategoriAd
                            ORDER BY ToplamSatis DESC";

            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@BaslangicTarih", dtpBaslangic.Value.Date),
                new SqlParameter("@BitisTarih", dtpBitis.Value.Date)
            });

            dgvRapor.DataSource = dt;

            // Kolon ayarları
            if (dgvRapor.Columns.Count > 0)
            {
                dgvRapor.Columns["Urun"].HeaderText = "Ürün";
                dgvRapor.Columns["Urun"].Width = 150;
                dgvRapor.Columns["Kategori"].HeaderText = "Kategori";
                dgvRapor.Columns["Kategori"].Width = 100;
                dgvRapor.Columns["ToplamSatis"].HeaderText = "Satış Adedi";
                dgvRapor.Columns["ToplamSatis"].Width = 100;
                dgvRapor.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
                dgvRapor.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["ToplamTutar"].Width = 120;
            }
        }

        private void GarsonPerformansYukle()
        {
            string query = @"SELECT 
                            c.CalisanAd + ' ' + c.CalisanSoyad AS Garson,
                            COUNT(DISTINCT s.SiparisID) AS SiparisSayisi,
                            SUM(s.SiparisTutar) AS ToplamTutar,
                            COUNT(DISTINCT s.MasaID) AS MasaSayisi
                            FROM Siparis s
                            INNER JOIN Calisan c ON s.CalisanID = c.CalisanID
                            WHERE c.CalisanGorev = 'GARSON'
                            AND CAST(s.SiparisZaman AS DATE) BETWEEN @BaslangicTarih AND @BitisTarih
                            AND s.SiparisDurum != 'IPTAL'
                            GROUP BY c.CalisanAd, c.CalisanSoyad
                            ORDER BY ToplamTutar DESC";

            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@BaslangicTarih", dtpBaslangic.Value.Date),
                new SqlParameter("@BitisTarih", dtpBitis.Value.Date)
            });

            dgvRapor.DataSource = dt;

            // Kolon ayarları
            if (dgvRapor.Columns.Count > 0)
            {
                dgvRapor.Columns["Garson"].HeaderText = "Garson";
                dgvRapor.Columns["Garson"].Width = 150;
                dgvRapor.Columns["SiparisSayisi"].HeaderText = "Sipariş Sayısı";
                dgvRapor.Columns["SiparisSayisi"].Width = 100;
                dgvRapor.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
                dgvRapor.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["ToplamTutar"].Width = 120;
                dgvRapor.Columns["MasaSayisi"].HeaderText = "Masa Sayısı";
                dgvRapor.Columns["MasaSayisi"].Width = 100;
            }
        }

        private void KategoriSatisYukle()
        {
            string query = @"SELECT 
                            k.KategoriAd AS Kategori,
                            SUM(sd.SiparisAdet) AS ToplamSatis,
                            SUM(sd.SiparisAdet * sd.SiparisBirimFiyat) AS ToplamTutar
                            FROM SiparisDetay sd
                            INNER JOIN Menu m ON sd.MenuID = m.MenuID
                            LEFT JOIN Kategori k ON m.KategoriID = k.KategoriID
                            INNER JOIN Siparis s ON sd.SiparisID = s.SiparisID
                            WHERE s.SiparisDurum != 'IPTAL'
                            AND CAST(s.SiparisZaman AS DATE) BETWEEN @BaslangicTarih AND @BitisTarih
                            GROUP BY k.KategoriAd
                            ORDER BY ToplamTutar DESC";

            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@BaslangicTarih", dtpBaslangic.Value.Date),
                new SqlParameter("@BitisTarih", dtpBitis.Value.Date)
            });

            dgvRapor.DataSource = dt;

            // Kolon ayarları
            if (dgvRapor.Columns.Count > 0)
            {
                dgvRapor.Columns["Kategori"].HeaderText = "Kategori";
                dgvRapor.Columns["Kategori"].Width = 150;
                dgvRapor.Columns["ToplamSatis"].HeaderText = "Satış Adedi";
                dgvRapor.Columns["ToplamSatis"].Width = 100;
                dgvRapor.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
                dgvRapor.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                dgvRapor.Columns["ToplamTutar"].Width = 120;
            }
        }

        private void btnGunlukRapor_Click(object sender, EventArgs e)
        {
            GunlukRaporYukle();
        }

        private void btnEnCokSatanlar_Click(object sender, EventArgs e)
        {
            EnCokSatanlarYukle();
        }

        private void btnGarsonPerformans_Click(object sender, EventArgs e)
        {
            GarsonPerformansYukle();
        }

        private void btnKategoriSatis_Click(object sender, EventArgs e)
        {
            KategoriSatisYukle();
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            GunlukRaporYukle();
        }

        private void btnBugün_Click(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Now.Date;
            dtpBitis.Value = DateTime.Now.Date;
            GunlukRaporYukle();
        }

        private void btnBuHafta_Click(object sender, EventArgs e)
        {
            DateTime bugun = DateTime.Now;
            int gunFarki = (int)bugun.DayOfWeek;
            if (gunFarki == 0) gunFarki = 7; // Pazar
            dtpBaslangic.Value = bugun.AddDays(-(gunFarki - 1));
            dtpBitis.Value = bugun;
            GunlukRaporYukle();
        }

        private void btnBuAy_Click(object sender, EventArgs e)
        {
            dtpBaslangic.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpBitis.Value = DateTime.Now;
            GunlukRaporYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}