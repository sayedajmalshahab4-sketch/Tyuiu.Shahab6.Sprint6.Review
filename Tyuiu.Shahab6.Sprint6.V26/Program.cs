using System;
using System.Windows.Forms;

namespace Tyuiu.Shahab6.Sprint6.V26
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain()); // ОШИБКА: должно быть FormMain, а не FromMain
        }
    }
}