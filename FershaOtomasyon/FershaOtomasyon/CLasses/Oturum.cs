using System;

namespace FershaOtomasyon.Classes
{
    public static class Oturum
    {
        public static int KullaniciID { get; set; }
        public static int CalisanID { get; set; }
        public static string KullaniciAdi { get; set; }
        public static string Rol { get; set; }
        public static string CalisanAd { get; set; }
        public static string CalisanSoyad { get; set; }

        public static string TamAd
        {
            get { return $"{CalisanAd} {CalisanSoyad}".Trim(); }
        }

        public static bool AdminMi
        {
            get { return Rol == "ADMIN" || Rol == "MUDUR"; }
        }

        public static void Temizle()
        {
            KullaniciID = 0;
            CalisanID = 0;
            KullaniciAdi = string.Empty;
            Rol = string.Empty;
            CalisanAd = string.Empty;
            CalisanSoyad = string.Empty;
        }
    }
}