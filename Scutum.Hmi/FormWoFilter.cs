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
    public partial class FormWoFilter : DevExpress.XtraEditors.XtraForm
    {
        public DateTime _StartDateTime;
        public DateTime _EndDateTime;

        public FormWoFilter()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            _StartDateTime = Convert.ToDateTime(dateStart.EditValue);
            _EndDateTime = Convert.ToDateTime(dateEnd.EditValue);
            this.DialogResult = DialogResult.OK;
        }
    }
}