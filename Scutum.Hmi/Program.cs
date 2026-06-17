using System;
using System.Windows.Forms;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            AppConfiguration.LoadDevelopmentSettings();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!EnsureAuthenticated())
                return;

            try
            {
                PrintTemplateSyncService.EnsureCloudTemplatesSeeded();
                PrintTemplateSyncService.SyncAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "模板同步失败，将尝试使用本地缓存。\n" + ex.Message,
                    "Scutum HMI",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new FormMain());
        }

        private static bool EnsureAuthenticated()
        {
            if (TokenValidator.IsTokenValid(GlobalArgs.Token))
                return true;

            using (var login = new FormLogin())
            {
                return login.ShowDialog() == DialogResult.OK;
            }
        }
    }
}
