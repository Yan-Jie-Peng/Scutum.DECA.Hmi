using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scutum.Hmi
{
    public partial class FormPrintLabel : DevExpress.XtraEditors.XtraForm
    {
        public LabelSetting LabelSettingItem = new LabelSetting();

        public FormPrintLabel()
        {
            InitializeComponent();
        }

        public FormPrintLabel(decimal totalQty)
        {
            InitializeComponent();
            txtTotalQty.Text = totalQty.ToString();
            txtTotalQty.ReadOnly = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            LabelSettingItem.LabelQty = decimal.Parse(txtLabelQty.Text);
            LabelSettingItem.LabelCount = int.Parse(txtLabelCount.Text);
            LabelSettingItem.NeedPrintRemain = chkNeedPrintRemain.Checked;
            LabelSettingItem.RemainQty = decimal.Parse(txtRemainQty.Text);
            LabelSettingItem.NeedPreview = true;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtLabelQty_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                decimal totalQty = decimal.Parse(txtTotalQty.Text);
                decimal labelQty = decimal.Parse(txtLabelQty.Text);
                int labelCount = (int)(totalQty / labelQty);
                decimal remainQty = totalQty % labelQty;
                txtLabelCount.Text = labelCount.ToString();
                txtRemainQty.Text = remainQty.ToString();
            }
            catch { }
        }
    }
}