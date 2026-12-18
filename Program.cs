using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace TechStock
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            CultureInfo culturaPtBr = new CultureInfo("pt-BR");
            Thread.CurrentThread.CurrentCulture = culturaPtBr;
            Thread.CurrentThread.CurrentUICulture = culturaPtBr;
            CultureInfo.DefaultThreadCurrentCulture = culturaPtBr;
            CultureInfo.DefaultThreadCurrentUICulture = culturaPtBr;

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
