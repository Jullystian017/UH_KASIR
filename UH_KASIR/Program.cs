using System;
using System.Windows.Forms;

namespace UH_KASIR
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // pastikan startup form = FormLogin
            Application.Run(new FormLogin());
        }
    }
}
