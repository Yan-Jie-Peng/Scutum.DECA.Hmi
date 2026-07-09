using System;
using System.Windows.Forms;
using DevExpress.Utils.Extensions;
using DevExpress.XtraBars;

namespace Scutum.Hmi
{
    public partial class FormMain : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnContainerPrint_Click(object sender, EventArgs e)
        {
            ShowUc(new UcContainer());
        }

        private void btnPackagePrint_Click(object sender, EventArgs e)
        {
            ShowUc(new UcPackage());
        }

        private void ShowUc(Control uc)
        {
            ucContainer.Controls.Clear();
            ucContainer.AddControl(uc);
            uc.Dock = DockStyle.Fill;
            uc.Show();
        }

        private void btnLabelDesigner_Click(object sender, EventArgs e)
        {
            using (var designer = new FormLabelDesigner())
            {
                designer.ShowDialog(this);
            }
        }
    }
}
