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
            UcDuplexContainer ucDuplexContainer = new UcDuplexContainer();
            ucContainer.Controls.Clear();
            ucContainer.AddControl(ucDuplexContainer);
            ucDuplexContainer.Dock = DockStyle.Fill;
            ucDuplexContainer.Show();
        }

        private void btnSimpleContainer_Click(object sender, EventArgs e)
        {
            UcSimpleContainer ucSimpleContainer = new UcSimpleContainer();
            ucContainer.Controls.Clear();
            ucContainer.AddControl(ucSimpleContainer);
            ucSimpleContainer.Dock = DockStyle.Fill;
            ucSimpleContainer.Show();
        }

        private void btnStandardPack_Click(object sender, EventArgs e)
        {
            UcStandardContainer ucStandardContainer = new UcStandardContainer();
            ucContainer.Controls.Clear();
            ucContainer.AddControl(ucStandardContainer);
            ucStandardContainer.Dock = DockStyle.Fill;
            ucStandardContainer.Show();
        }

        private void btnMwPack_Click(object sender, EventArgs e)
        {
            UcMwContainer ucMwContainer = new UcMwContainer();
            ucContainer.Controls.Clear();
            ucContainer.AddControl(ucMwContainer);
            ucMwContainer.Dock = DockStyle.Fill;
            ucMwContainer.Show();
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
