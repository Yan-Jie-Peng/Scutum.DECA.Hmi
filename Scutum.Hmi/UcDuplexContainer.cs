using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Scutum.Hmi
{
    public partial class UcDuplexContainer : DevExpress.XtraEditors.XtraUserControl
    {
        public UcDuplexContainer()
        {
            InitializeComponent();
        }

        private void UcDuplexContainer_Load(object sender, EventArgs e)
        {
            dtDate.DateTime = DateTime.Now;
        }
    }
}
