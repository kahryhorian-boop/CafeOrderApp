using System;
using System.Windows.Forms;

namespace CafeOrderApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // запуск головної форми
        }
    }
}
