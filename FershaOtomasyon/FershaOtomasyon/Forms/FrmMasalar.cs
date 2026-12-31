using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FershaOtomasyon.Classes;

namespace FershaOtomasyon.Forms
{
    public partial class FrmMasalar : Form
    {
        private TableLayoutPanel tableLayoutMasalar;

        public FrmMasalar()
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

        private void FrmMasalar_Load(object sender, EventArgs e)
        {
            // TableLayoutPanel oluştur ve panelMasalar'a ekle
            tableLayoutMasalar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(40, 45, 55),
                Padding = new Padding(10),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };

            panelMasalar.Controls.Clear();
            panelMasalar.Controls.Add(tableLayoutMasalar);

            MasalariYukle();
        }

        private void MasalariYukle()
        {
            // TableLayoutPanel'i temizle
            tableLayoutMasalar.Controls.Clear();
            tableLayoutMasalar.ColumnStyles.Clear();
            tableLayoutMasalar.RowStyles.Clear();

            RezerveleriEsitle();

            // Masaları getir
            string query = @"SELECT m.MasaID, m.MasaKod, m.MasaKapasite, m.MasaDurum,
                            s.SiparisID, s.SiparisTutar
                            FROM Masa m
                            LEFT JOIN Siparis s ON m.MasaID = s.MasaID 
                            AND s.SiparisDurum IN ('HAZIRLANIYOR', 'HAZIR')
                            ORDER BY m.MasaKod";

            DataTable dt = Database.ExecuteQuery(query);
            int masaSayisi = dt.Rows.Count;

            if (masaSayisi == 0)
            {
                // Masa yoksa bilgi göster
                Label lblBilgi = new Label
                {
                    Text = "Henüz masa eklenmemiş",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.Gray,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                tableLayoutMasalar.Controls.Add(lblBilgi);
                return;
            }

            // ===== OPTİMAL SATIR/SÜTUN HESAPLAMA =====
            var layout = OptimalLayoutHesapla(masaSayisi);
            int sutunSayisi = layout.sutun;
            int satirSayisi = layout.satir;

            // TableLayoutPanel yapılandırması
            tableLayoutMasalar.ColumnCount = sutunSayisi;
            tableLayoutMasalar.RowCount = satirSayisi;

            // Yüzdelik sütun genişlikleri (eşit dağıtım)
            float sutunYuzde = 100f / sutunSayisi;
            for (int i = 0; i < sutunSayisi; i++)
            {
                tableLayoutMasalar.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, sutunYuzde)
                );
            }

            // Yüzdelik satır yükseklikleri (eşit dağıtım)
            float satirYuzde = 100f / satirSayisi;
            for (int i = 0; i < satirSayisi; i++)
            {
                tableLayoutMasalar.RowStyles.Add(
                    new RowStyle(SizeType.Percent, satirYuzde)
                );
            }

            // Masaları ekle
            int index = 0;
            foreach (DataRow row in dt.Rows)
            {
                // Masa butonu oluştur
                ReaLTaiizor.Controls.HopeButton btnMasa = new ReaLTaiizor.Controls.HopeButton
                {
                    Name = "btnMasa_" + row["MasaID"].ToString(),
                    Tag = row["MasaID"],
                    Dock = DockStyle.Fill, // ✅ Hücreyi tamamen doldur
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    TextColor = Color.White,
                    Margin = new Padding(5) // Butonlar arası boşluk
                };

                // Masa bilgisi
                string masaKod = row["MasaKod"].ToString();
                string durum = row["MasaDurum"].ToString();
                int kapasite = Convert.ToInt32(row["MasaKapasite"]);
                decimal tutar = row["SiparisTutar"] != DBNull.Value
                    ? Convert.ToDecimal(row["SiparisTutar"]) : 0;

                btnMasa.Text = $"{masaKod}\n👥 {kapasite} Kişi";
                if (tutar > 0)
                    btnMasa.Text += $"\n💰 {tutar:C0}";

                // Duruma göre renk
                switch (durum)
                {
                    case "UYGUN":
                        btnMasa.PrimaryColor = Color.FromArgb(80, 200, 120);
                        break;
                    case "DOLU":
                        btnMasa.PrimaryColor = Color.FromArgb(255, 120, 120);
                        break;
                    case "REZERVE":
                        btnMasa.PrimaryColor = Color.FromArgb(255, 200, 80);
                        btnMasa.TextColor = Color.Black;
                        break;
                    case "TEMIZLIKTE":
                        btnMasa.PrimaryColor = Color.FromArgb(150, 150, 150);
                        break;
                    default:
                        btnMasa.PrimaryColor = Color.FromArgb(100, 100, 100);
                        break;
                }

                // Tıklama eventi
                btnMasa.Click += BtnMasa_Click;

                // TableLayoutPanel'e ekle
                int satir = index / sutunSayisi;
                int sutun = index % sutunSayisi;
                tableLayoutMasalar.Controls.Add(btnMasa, sutun, satir);

                index++;
            }
        }

        /// <summary>
        /// Bugün onaylı rezervasyonu olan boş masaları REZERVE yapar, rezervasyonu
        /// iptal olan ya da saati geçen masaları yeniden boşa çıkarır.
        /// </summary>
        private void RezerveleriEsitle()
        {
            const string bekleyen = @"EXISTS (SELECT 1 FROM Rezervasyon r
                WHERE r.MasaID = Masa.MasaID AND r.RezervasyonDurum = 'ONAYLI'
                AND CAST(r.RezervasyonBaslangic AS DATE) = CAST(GETDATE() AS DATE)
                AND r.RezervasyonBitis > GETDATE()
                AND NOT EXISTS (SELECT 1 FROM Siparis s WHERE s.RezervasyonID = r.RezervasyonID))";

            Database.ExecuteNonQuery($@"
                UPDATE Masa SET MasaDurum = 'REZERVE' WHERE MasaDurum = 'UYGUN' AND {bekleyen};
                UPDATE Masa SET MasaDurum = 'UYGUN' WHERE MasaDurum = 'REZERVE' AND NOT {bekleyen}
                AND EXISTS (SELECT 1 FROM Rezervasyon r WHERE r.MasaID = Masa.MasaID
                    AND r.RezervasyonBaslangic >= DATEADD(DAY, -7, GETDATE()));");
        }

        /// <summary>
        /// Rezerve masaya gelen müşteri için sipariş açar.
        /// </summary>
        private void RezerveMasayiAc(int masaID)
        {
            DataTable dt = Database.ExecuteQuery(@"
                SELECT TOP 1 r.RezervasyonID, r.RezervasyonBaslangic, m.MusteriAd + ' ' + m.MusteriSoyad AS Musteri
                FROM Rezervasyon r
                INNER JOIN Musteri m ON r.MusteriID = m.MusteriID
                WHERE r.MasaID = @MasaID AND r.RezervasyonDurum = 'ONAYLI'
                AND CAST(r.RezervasyonBaslangic AS DATE) = CAST(GETDATE() AS DATE)
                AND r.RezervasyonBitis > GETDATE()
                AND NOT EXISTS (SELECT 1 FROM Siparis s WHERE s.RezervasyonID = r.RezervasyonID)
                ORDER BY r.RezervasyonBaslangic",
                new System.Data.SqlClient.SqlParameter[] {
                    new System.Data.SqlClient.SqlParameter("@MasaID", masaID)
                });

            string bilgi = "Bu masa rezerve.";
            int rezervasyonID = 0;
            if (dt.Rows.Count > 0)
            {
                DateTime baslangic = Convert.ToDateTime(dt.Rows[0]["RezervasyonBaslangic"]);
                bilgi = $"Bu masa {baslangic:HH:mm} için {dt.Rows[0]["Musteri"]} adına rezerve.";

                // Saatine bir saatten fazla varsa oturan kişi rezervasyon sahibi sayılmaz
                if (DateTime.Now >= baslangic.AddHours(-1))
                    rezervasyonID = Convert.ToInt32(dt.Rows[0]["RezervasyonID"]);
            }

            DialogResult sonuc = MessageBox.Show(
                bilgi + "\n\nSipariş açmak ister misiniz?",
                "Rezerve Masa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                FrmSiparis frm = new FrmSiparis(masaID, rezervasyonID);
                frm.ShowDialog();
                MasalariYukle(); // Yenile
            }
        }

        /// <summary>
        /// Masa sayısına göre optimal satır/sütun düzeni hesaplar
        /// Amaç: Kareye yakın, dengeli bir ızgara oluşturmak
        /// </summary>
        private (int satir, int sutun) OptimalLayoutHesapla(int masaSayisi)
        {
            if (masaSayisi <= 0) return (1, 1);

            // Karekök hesapla (ideal kare düzen)
            double karekok = Math.Sqrt(masaSayisi);
            int sutun = (int)Math.Ceiling(karekok);
            int satir = (int)Math.Ceiling((double)masaSayisi / sutun);

            // En-boy oranını optimize et (fazla basık olmasın)
            // Oran 2:1'den fazlaysa sütun sayısını artır
            while (sutun > 0 && (double)satir / sutun > 2.0)
            {
                sutun++;
                satir = (int)Math.Ceiling((double)masaSayisi / sutun);
            }

            // Maksimum sütun limiti (çok fazla yan yana olmasın)
            int maxSutun = 12; // Örnek: En fazla 12 sütun
            if (sutun > maxSutun)
            {
                sutun = maxSutun;
                satir = (int)Math.Ceiling((double)masaSayisi / sutun);
            }

            // Minimum sütun (çok az olmasın)
            int minSutun = 3;
            if (masaSayisi > 3 && sutun < minSutun)
            {
                sutun = minSutun;
                satir = (int)Math.Ceiling((double)masaSayisi / sutun);
            }

            return (satir, sutun);
        }

        private void BtnMasa_Click(object sender, EventArgs e)
        {
            ReaLTaiizor.Controls.HopeButton btn = (ReaLTaiizor.Controls.HopeButton)sender;
            int masaID = Convert.ToInt32(btn.Tag);

            // Masa durumunu kontrol et
            string query = "SELECT MasaDurum FROM Masa WHERE MasaID = @MasaID";
            DataTable dt = Database.ExecuteQuery(query, new System.Data.SqlClient.SqlParameter[] {
                new System.Data.SqlClient.SqlParameter("@MasaID", masaID)
            });

            if (dt.Rows.Count > 0)
            {
                string durum = dt.Rows[0]["MasaDurum"].ToString();

                if (durum == "UYGUN")
                {
                    // Yeni sipariş aç
                    DialogResult sonuc = MessageBox.Show(
                        "Bu masaya sipariş açmak ister misiniz?",
                        "Sipariş Aç",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (sonuc == DialogResult.Yes)
                    {
                        FrmSiparis frm = new FrmSiparis(masaID);
                        frm.ShowDialog();
                        MasalariYukle(); // Yenile
                    }
                }
                else if (durum == "DOLU")
                {
                    // Mevcut siparişi aç
                    FrmSiparis frm = new FrmSiparis(masaID);
                    frm.ShowDialog();
                    MasalariYukle(); // Yenile
                }
                else if (durum == "REZERVE")
                {
                    RezerveMasayiAc(masaID);
                }
                else if (durum == "TEMIZLIKTE")
                {
                    DialogResult sonuc = MessageBox.Show(
                        "Masayı uygun duruma getirmek ister misiniz?",
                        "Masa Temizliği",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (sonuc == DialogResult.Yes)
                    {
                        Database.ExecuteProcedureNonQuery("sp_MasaDurumGuncelle", new System.Data.SqlClient.SqlParameter[] {
                            new System.Data.SqlClient.SqlParameter("@MasaID", masaID),
                            new System.Data.SqlClient.SqlParameter("@YeniDurum", "UYGUN")
                        });
                        MasalariYukle(); // Yenile
                    }
                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}