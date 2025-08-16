using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DokumanTakipSistemi
{
    internal static class Program
    {

        public static int GirisYapanKullaniciId = 0;
        public static int GirisYapanKullaniciRolId = 0;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 


        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm()); //f5basıp çalıştırdığımda ilk karşına çıkacak
        }
    }
}
