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

            // نعرض شاشة الدخول أولاً
            LoginForm login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                // إذا نجح الدخول نفتح الشاشة الرئيسية
                Application.Run(new MainForm(login.LoggedUser));
            }
        }
    }
}
