using System;
using System.Windows.Forms;
using AutodJaOmanikud.Forms;

namespace AutodJaOmanikud
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}