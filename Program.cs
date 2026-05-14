using AMBAR_DINER.Views; // Вот эта "дорога" к твоим формам!
using System;
using System.Windows.Forms;

namespace AMBAR_DINER
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Укажи здесь ту форму, которая должна открыться первой (например, MENU)
            Application.Run(new Form1());
        }
    }
}