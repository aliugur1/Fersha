using FershaOtomasyon.Forms;
using System;
using System.Windows.Forms;

namespace FershaOtomasyon
{
    static class Program
    {
        /// <summary>
        /// Fersha Otomasyon uygulamasýnýn ana giriþ noktasý.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmGiris());
        }
    }
}