using System;
using System.Windows.Forms;
namespace AplikasiPenjualan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(
                new AplikasiPenjualan.Forms.FrmMain()
            );
        }
    }
}
