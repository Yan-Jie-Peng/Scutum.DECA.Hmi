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
                Application.Run(new FormMain());
            }
            finally
            {
                // 异常退出等路径也清掉会话，避免下次自动登录
                GlobalArgs.ClearSession();
                DataPermissionService.Clear();
            }
        }

        private static bool EnsureAuthenticated()
        {
            if (TokenValidator.IsTokenValid(GlobalArgs.Token))
            {
                try
                {
                    DataPermissionService.LoadForCurrentUser();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("加载用户车间权限失败：" + ex.Message + "\n请重新登录。", "提醒",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    GlobalArgs.Token = "";
                    DataPermissionService.Clear();
                }
            }

            using (var login = new FormLogin())
            {
                return login.ShowDialog() == DialogResult.OK;
            }
        }
    }
}
