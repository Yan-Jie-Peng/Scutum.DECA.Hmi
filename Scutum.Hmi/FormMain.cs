using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Utils.Extensions;
using DevExpress.XtraBars;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public partial class FormMain : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnDuplexContainer_Click(object sender, EventArgs e)
        {
            ShowUc(new UcDuplexContainer());
        }

        private void btnSimpleContainer_Click(object sender, EventArgs e)
        {
            ShowUc(new UcSimpleContainer());
        }

        private void btnStandardPack_Click(object sender, EventArgs e)
        {
            ShowUc(new UcStandardContainer());
        }

        private void btnMwPack_Click(object sender, EventArgs e)
        {
            ShowUc(new UcMwContainer());
        }

        private void btnSimpleOldPack_Click(object sender, EventArgs e)
        {
            ShowUc(new UcSimple2Container(PrintTemplateCatalog.SimpleOldContainer));
        }

        private void btnSimple2Pack_Click(object sender, EventArgs e)
        {
            ShowUc(new UcSimple2Container(PrintTemplateCatalog.Simple2Container));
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
