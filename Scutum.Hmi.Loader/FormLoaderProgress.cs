using System;
using System.Windows.Forms;

namespace Scutum.Hmi.Loader
{
    public partial class FormLoaderProgress : Form, ILoaderProgress
    {
        public FormLoaderProgress()
        {
            InitializeComponent();
        }

        public void SetStatus(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(SetStatus), message);
                return;
            }
            lblStatus.Text = message;
        }

        public void SetProgress(int percent)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<int>(SetProgress), percent);
                return;
            }
            progressBar.Value = Math.Max(0, Math.Min(100, percent));
        }

        public void ShowError(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(ShowError), message);
                return;
            }
            lblStatus.Text = message;
            progressBar.Style = ProgressBarStyle.Continuous;
        }
    }
}
