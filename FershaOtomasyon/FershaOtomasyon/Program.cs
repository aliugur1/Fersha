using FershaOtomasyon.Forms;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace FershaOtomasyon
{
    static class Program
    {
        /// <summary>
        /// Fersha Otomasyon uygulamasının ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Fiyat ve tarihler Windows'un dilinden bağımsız olarak Türkçe biçimde gösterilir
            var kultur = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = kultur;
            CultureInfo.DefaultThreadCurrentUICulture = kultur;
            CultureInfo.CurrentCulture = kultur;
            CultureInfo.CurrentUICulture = kultur;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmGiris());
        }
    }
}