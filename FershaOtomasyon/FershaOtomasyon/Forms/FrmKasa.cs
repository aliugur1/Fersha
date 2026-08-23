using FershaOtomasyon.Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    public partial class FrmKasa : Form
    {
        private int _siparisID;

        // Parametresiz constructor
        public FrmKasa()
        {
            InitializeComponent();
            _siparisID = 0;

            // Modern görünüm
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
        }

        // Parametreli constructor (Siparişten açılınca)
        public FrmKasa(int siparisID)
        {
            InitializeComponent();
            _siparisID = siparisID;

            // Modern görünüm
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
        }

        private void FrmKasa_Load(object sender, EventArgs e)
        {
            // DataGridView stil ayarları
            dgvDetay.BackgroundColor = Color.FromArgb(40, 45, 55);
            dgvDetay.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 55);
            dgvDetay.DefaultCellStyle.ForeColor = Color.White;
            dgvDetay.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 200, 255);
            dgvDetay.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvDetay.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 35);
            dgvDetay.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetay.EnableHeadersVisualStyles = false;

            // Responsive ayarlar
            dgvDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetay.RowTemplate.Height = 35;

            AcikHesaplariYukle();

            if (_siparisID > 0)
            {
                cmbSiparis.SelectedValue = _siparisID;
            }
        }

        private void AcikHesaplariYukle()
        {
            string query = @"SELECT s.SiparisID, 
                            m.MasaKod + ' - ' + CAST(s.SiparisTutar AS NVARCHAR) + ' ₺' AS SiparisBilgi,
                            s.SiparisTutar
                            FROM Siparis s
                            INNER JOIN Masa m ON s.MasaID = m.MasaID
                            WHERE s.SiparisDurum IN ('HAZIRLANIYOR', 'HAZIR')
                            ORDER BY m.MasaKod";

            DataTable dt = Database.ExecuteQuery(query);

            cmbSiparis.DataSource = dt;
            cmbSiparis.DisplayMember = "SiparisBilgi";
            cmbSiparis.ValueMember = "SiparisID";

            if (dt.Rows.Count == 0)
            {
                cmbSiparis.SelectedIndex = -1;
            }
        }

        private void cmbSiparis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSiparis.SelectedValue != null && cmbSiparis.SelectedIndex >= 0)
            {
                try
                {
                    if (cmbSiparis.SelectedValue is int)
                    {
                        _siparisID = (int)cmbSiparis.SelectedValue;
                    }
                    else
                    {
                        _siparisID = Convert.ToInt32(cmbSiparis.SelectedValue);
                    }

                    SiparisDetayYukle();
                }
                catch
                {
                    _siparisID = 0;
                }
            }
        }

        private void SiparisDetayYukle()
        {
            if (_siparisID == 0) return;

            // Sipariş detayları
            string query = @"SELECT m.MenuDetay AS Urun, sd.SiparisAdet AS Adet,
                            sd.SiparisBirimFiyat AS BirimFiyat,
                            (sd.SiparisAdet * sd.SiparisBirimFiyat) AS ToplamFiyat
                            FROM SiparisDetay sd
                            INNER JOIN Menu m ON sd.MenuID = m.MenuID
                            WHERE sd.SiparisID = @SiparisID";

            DataTable dt = Database.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@SiparisID", _siparisID)
            });

            dgvDetay.DataSource = dt;

            // Kolon ayarları - RESPONSIVE YÜZDELER
            if (dgvDetay.Columns.Count > 0)
            {
                dgvDetay.Columns["Urun"].HeaderText = "Ürün";
                dgvDetay.Columns["Urun"].FillWeight = 50; // %50

                dgvDetay.Columns["Adet"].FillWeight = 15; // %15

                dgvDetay.Columns["BirimFiyat"].HeaderText = "Birim Fiyat";
                dgvDetay.Columns["BirimFiyat"].DefaultCellStyle.Format = "C2";
                dgvDetay.Columns["BirimFiyat"].FillWeight = 17.5f; // %17.5

                dgvDetay.Columns["ToplamFiyat"].HeaderText = "Toplam";
                dgvDetay.Columns["ToplamFiyat"].DefaultCellStyle.Format = "C2";
                dgvDetay.Columns["ToplamFiyat"].FillWeight = 17.5f; // %17.5
            }

            // Toplam tutarı getir
            string queryToplam = "SELECT SiparisTutar FROM Siparis WHERE SiparisID = @SiparisID";
            object result = Database.ExecuteScalar(queryToplam, new SqlParameter[] {
                new SqlParameter("@SiparisID", _siparisID)
            });

            decimal toplam = result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            lblToplam.Text = $"{toplam:C2}";
            txtOdenen.Text = toplam.ToString("0.00");
        }

        private void btnNakit_Click(object sender, EventArgs e)
        {
            OdemeYap("NAKIT");
        }

        private void btnKart_Click(object sender, EventArgs e)
        {
            OdemeYap("KART");
        }

        private void btnQR_Click(object sender, EventArgs e)
        {
            OdemeYap("QR");
        }

        private void OdemeYap(string yontem)
        {
            if (_siparisID == 0)
            {
                MessageBox.Show("Lütfen sipariş seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal odenen;
            if (!decimal.TryParse(txtOdenen.Text, out odenen) || odenen <= 0)
            {
                MessageBox.Show("Geçerli bir tutar girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal toplam = decimal.Parse(lblToplam.Text.Replace("₺", "").Replace(" ", "").Replace(".", ","));

            if (odenen < toplam)
            {
                MessageBox.Show("Ödenen tutar toplam tutardan az olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal paraUstu = odenen - toplam;

            DialogResult sonuc = MessageBox.Show(
                $"Toplam: {toplam:C2}\nÖdenen: {odenen:C2}\nPara Üstü: {paraUstu:C2}\n\nÖdemeyi onaylıyor musunuz?",
                "Ödeme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                string queryKontrol = "SELECT OdemeID FROM Odeme WHERE SiparisID = @SiparisID";
                object odemeVar = Database.ExecuteScalar(queryKontrol, new SqlParameter[] {
                    new SqlParameter("@SiparisID", _siparisID)
                });

                if (odemeVar == null)
                {
                    Database.ExecuteProcedure("sp_OdemeEkle", new SqlParameter[] {
                        new SqlParameter("@SiparisID", _siparisID),
                        new SqlParameter("@OdemeYontem", yontem)
                    });
                }

                Database.ExecuteProcedure("sp_OdemeTamamla", new SqlParameter[] {
                    new SqlParameter("@SiparisID", _siparisID)
                });

                Database.ExecuteProcedure("sp_LogKaydet", new SqlParameter[] {
                    new SqlParameter("@KullaniciID", Oturum.KullaniciID),
                    new SqlParameter("@IslemTipi", "ODEME_AL"),
                    new SqlParameter("@IslemDetay", $"Sipariş #{_siparisID} - {toplam:C2} - {yontem}")
                });

                MessageBox.Show($"Ödeme başarıyla alındı!\nPara Üstü: {paraUstu:C2}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _siparisID = 0;
                AcikHesaplariYukle();
                dgvDetay.DataSource = null;
                lblToplam.Text = "0,00 ₺";
                txtOdenen.Text = "";
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            AcikHesaplariYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtOdenen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
    }
}