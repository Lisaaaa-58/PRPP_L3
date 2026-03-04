using System;
using System.Windows.Forms;

namespace Task3
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain()); // ← было MainForm, исправлено на FormMain
        }
    }
}