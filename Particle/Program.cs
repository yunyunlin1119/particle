using System;
using System.Windows.Forms;
using Particle.Forms;
using Particle.Helpers;

namespace Particle
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                string errorMessage = $"Fatal error: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";
                Logger.Log($"Application crashed: {errorMessage}");
                MessageBox.Show(errorMessage, "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            string errorMessage = $"Thread Exception: {e.Exception.Message}\n\nStack Trace:\n{e.Exception.StackTrace}";
            Logger.Log(errorMessage);
            MessageBox.Show(errorMessage, "Thread Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception? ex = e.ExceptionObject as Exception;
            string errorMessage = $"Unhandled Exception: {ex?.Message}\n\nStack Trace:\n{ex?.StackTrace}";
            Logger.Log(errorMessage);

            if (e.IsTerminating)
            {
                MessageBox.Show($"{errorMessage}\n\nApplication will terminate.", "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
