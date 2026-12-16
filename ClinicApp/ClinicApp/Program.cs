using ClinicApp.Forms;
using System;
using System.Windows.Forms;

namespace ClinicApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}