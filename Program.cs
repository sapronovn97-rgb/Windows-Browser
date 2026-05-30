using System;
using System.Windows.Forms;

namespace WindowsBrowser
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для суверенного веб-комбайна Windows Browser.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Нативный запуск нашей формы на базе Chromium (WebView2)
            Application.Run(new BrowserForm());
        }
    }
}
