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
    }
}
