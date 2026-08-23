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
            string sifre = txtSifre.Text.Trim();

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

            SqlParameter[] parameters =
            {
                new SqlParameter("@KullaniciAdi", kullaniciAdi),
                new SqlParameter("@Sifre", sifre)
            };

            DataTable dt = Database.ExecuteProcedure("sp_KullaniciGiris", parameters);

            if (dt.Rows.Count > 0 && dt.Rows[0]["KullaniciID"] != DBNull.Value)
            {
                Oturum.KullaniciID = Convert.ToInt32(dt.Rows[0]["KullaniciID"]);
                Oturum.KullaniciAdi = dt.Rows[0]["KullaniciAdi"].ToString();
                Oturum.Rol = dt.Rows[0]["Rol"].ToString();
                Oturum.CalisanAd = dt.Rows[0]["CalisanAd"]?.ToString() ?? "";
                Oturum.CalisanSoyad = dt.Rows[0]["CalisanSoyad"]?.ToString() ?? "";

                FrmAnaSayfa frmAnaSayfa = new FrmAnaSayfa();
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
                if (sender == txtKullaniciAdi)
                    txtSifre.Focus();
                else
                    btnGiris_Click(sender, e);
            }
        }
    }
}
