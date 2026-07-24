using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    internal static class Program
    {
        private const string SingleInstanceMutexName = @"Local\Scutum.DECA.Hmi";

        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, SingleInstanceMutexName, out createdNew))
            {
                if (!createdNew)
                {
                    TryActivateExistingInstance();
                    return;
                }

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

        private static void TryActivateExistingInstance()
        {
            try
            {
                var current = Process.GetCurrentProcess();
                foreach (var process in Process.GetProcessesByName(current.ProcessName))
                {
                    if (process.Id == current.Id)
                        continue;

                    var handle = process.MainWindowHandle;
                    if (handle == IntPtr.Zero)
                        continue;

                    if (IsIconic(handle))
                        ShowWindow(handle, SwRestore);

                    SetForegroundWindow(handle);
                    break;
                }
            }
            catch
            {
                // 激活失败时静默退出即可，已保证不会开出第二个实例
            }
        }

        private const int SwRestore = 9;

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);
    }
}
