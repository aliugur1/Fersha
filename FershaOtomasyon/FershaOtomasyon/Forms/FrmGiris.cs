using FershaOtomasyon.Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FershaOtomasyon.Forms
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();

            // Cyber / Dark ayarlar
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            // Veritabanı bağlantı testi
            if (!Database.TestConnection())
            {
                MessageBox.Show(
                    "Veritabanına bağlanılamadı!",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            txtKullaniciAdi.Focus();
        }

        // ===== FORM SÜRÜKLEME (CYBER UI) =====
        [DllImport("user32.dll")]
        private static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern void SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void panelUst_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(
                    "Kullanıcı adı ve şifre boş olamaz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DataTable dt = Database.ExecuteQuery(
                @"SELECT k.KullaniciID, k.KullaniciAdi, k.Sifre, k.Rol, k.CalisanID, c.CalisanAd, c.CalisanSoyad
                  FROM Kullanici k
                  LEFT JOIN Calisan c ON k.CalisanID = c.CalisanID
                  WHERE k.KullaniciAdi = @KullaniciAdi AND k.Durum = 'AKTIF'",
                new SqlParameter[] { new SqlParameter("@KullaniciAdi", kullaniciAdi) });

            // Bağlantı hatası zaten gösterildi, "şifre hatalı" deme
            if (!Database.SonIslemBasarili) return;

            if (dt.Rows.Count > 0 && Sifre.Dogrula(sifre, dt.Rows[0]["Sifre"].ToString()))
            {
                DataRow kullanici = dt.Rows[0];
                Oturum.KullaniciID = Convert.ToInt32(kullanici["KullaniciID"]);
                Oturum.CalisanID = kullanici["CalisanID"] != DBNull.Value ? Convert.ToInt32(kullanici["CalisanID"]) : 0;
                Oturum.KullaniciAdi = kullanici["KullaniciAdi"].ToString();
                Oturum.Rol = kullanici["Rol"].ToString();
                Oturum.CalisanAd = kullanici["CalisanAd"].ToString();
                Oturum.CalisanSoyad = kullanici["CalisanSoyad"].ToString();

                string kayitli = kullanici["Sifre"].ToString();
                Database.ExecuteNonQuery(
                    "UPDATE Kullanici SET SonGiris = GETDATE(), Sifre = @Sifre WHERE KullaniciID = @ID",
                    new SqlParameter[] {
                        new SqlParameter("@Sifre", Sifre.OzetMi(kayitli) ? kayitli : Sifre.Ozetle(sifre)),
                        new SqlParameter("@ID", Oturum.KullaniciID)
                    });

                FrmAnaSayfa frmAnaSayfa = new FrmAnaSayfa();
                // Ana sayfa kapanınca giriş ekranına dönülür, program arka planda açık kalmaz
                frmAnaSayfa.FormClosed += (s, args) =>
                {
                    Oturum.Temizle();
                    txtKullaniciAdi.Text = "";
                    txtSifre.Text = "";
                    this.Show();
                    txtKullaniciAdi.Focus();
                };
                frmAnaSayfa.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Kullanıcı adı veya şifre hatalı!",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                txtSifre.Clear();
                txtSifre.Focus();
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Enter ile giriş
        private void txtKullaniciAdi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // sender, kutunun içindeki asıl metin alanıdır; bu yüzden şifrenin doluluğuna bakılır
                if (string.IsNullOrEmpty(txtSifre.Text))
                    txtSifre.Focus();
                else
                    btnGiris_Click(sender, e);
            }
        }
    }
}
