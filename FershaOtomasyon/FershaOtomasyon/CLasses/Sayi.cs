using System.Globalization;

namespace FershaOtomasyon.Classes
{
    public static class Sayi
    {
        /// <summary>
        /// Kullanıcının yazdığı tutarı okur. "1.250,50", "1250,50" ve "1250.50" aynı sayıdır.
        /// </summary>
        public static bool Oku(string metin, out decimal deger)
        {
            metin = (metin ?? "").Trim();

            // Virgül yoksa ve noktadan sonra en çok iki hane varsa nokta ondalık ayracıdır
            int nokta = metin.LastIndexOf('.');
            if (!metin.Contains(',') && nokta >= 0 && metin.IndexOf('.') == nokta && metin.Length - nokta <= 3)
                metin = metin.Replace('.', ',');

            return decimal.TryParse(metin, NumberStyles.Number, new CultureInfo("tr-TR"), out deger);
        }

        /// <summary>Boş metni 0 sayar, eksi ve okunamayan değerleri reddeder.</summary>
        public static bool OkuYaDaSifir(string metin, out decimal deger)
        {
            deger = 0;
            return string.IsNullOrWhiteSpace(metin) || (Oku(metin, out deger) && deger >= 0);
        }
    }
}
