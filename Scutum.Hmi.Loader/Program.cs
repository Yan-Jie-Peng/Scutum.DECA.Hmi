using System;
using System.Windows.Forms;

namespace Scutum.Hmi.Loader
{
    internal static class Program
    {
        [STAThread]
        private static int Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                return new LoaderOrchestrator().Run();
            }
            catch (Exception ex)
            {
                LoaderLogger.Error("Loader 未处理异常", ex);
                MessageBox.Show(
                    "启动失败：\n" + ex.Message,
                    "Scutum HMI Loader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
