using System.Globalization;

namespace ClinicSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // عرض التواريخ بالميلادي
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
