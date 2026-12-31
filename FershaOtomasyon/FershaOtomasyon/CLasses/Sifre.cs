using System;
using System.Security.Cryptography;
using System.Text;

namespace FershaOtomasyon.Classes
{
    /// <summary>
    /// Şifreleri PBKDF2 (SHA-256) ile özetler. Biçim: pbkdf2$tekrar$tuz$özet
    /// </summary>
    public static class Sifre
    {
        private const string Onek = "pbkdf2$";
        private const int Tekrar = 100000;

        public static string Ozetle(string sifre)
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(16);
            byte[] ozet = Turet(sifre, tuz, Tekrar, 32);
            return $"{Onek}{Tekrar}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(ozet)}";
        }

        private static byte[] Turet(string sifre, byte[] tuz, int tekrar, int uzunluk)
        {
            using (var turetici = new Rfc2898DeriveBytes(sifre, tuz, tekrar, HashAlgorithmName.SHA256))
                return turetici.GetBytes(uzunluk);
        }

        public static bool OzetMi(string kayitli) => kayitli.StartsWith(Onek, StringComparison.Ordinal);

        public static bool Dogrula(string sifre, string kayitli)
        {
            // Eski veritabanlarındaki düz metin şifreler de kabul edilir, girişte özete çevrilir
            if (!OzetMi(kayitli))
                return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(sifre), Encoding.UTF8.GetBytes(kayitli));

            string[] parca = kayitli.Split('$');
            if (parca.Length != 4 || !int.TryParse(parca[1], out int tekrar)) return false;

            byte[] beklenen = Convert.FromBase64String(parca[3]);
            byte[] ozet = Turet(sifre, Convert.FromBase64String(parca[2]), tekrar, beklenen.Length);
            return CryptographicOperations.FixedTimeEquals(ozet, beklenen);
        }
    }
}
