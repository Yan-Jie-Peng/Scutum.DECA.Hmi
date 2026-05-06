namespace Scutum.Hmi
{
    partial class FormPrintLabel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrintLabel));
            this.lycMain = new DevExpress.XtraLayout.LayoutControl();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.txtTotalQty = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtLabelQty = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtLabelCount = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.btnOK = new DevExpress.XtraEditors.SimpleButton();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.chkNeedPrintRemain = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtRemainQty = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lycMain)).BeginInit();
            this.lycMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalQty.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLabelQty.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLabelCount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkNeedPrintRemain.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemainQty.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            this.SuspendLayout();
            // 
            // lycMain
            // 
            this.lycMain.Controls.Add(this.txtRemainQty);
            this.lycMain.Controls.Add(this.chkNeedPrintRemain);
            this.lycMain.Controls.Add(this.btnCancel);
            this.lycMain.Controls.Add(this.btnOK);
            this.lycMain.Controls.Add(this.txtLabelCount);
            this.lycMain.Controls.Add(this.txtLabelQty);
            this.lycMain.Controls.Add(this.txtTotalQty);
            this.lycMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lycMain.Location = new System.Drawing.Point(0, 0);
            this.lycMain.Name = "lycMain";
            this.lycMain.Root = this.Root;
            this.lycMain.Size = new System.Drawing.Size(318, 190);
            this.lycMain.TabIndex = 0;
            this.lycMain.Text = "layoutControl1";
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem8,
            this.layoutControlItem5,
            this.layoutControlItem6,
            this.emptySpaceItem2,
            this.layoutControlItem7});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(318, 190);
            this.Root.TextVisible = false;
            // 
            // txtTotalQty
            // 
            this.txtTotalQty.Location = new System.Drawing.Point(88, 12);
            this.txtTotalQty.Name = "txtTotalQty";
            this.txtTotalQty.Properties.BeepOnError = true;
            this.txtTotalQty.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtTotalQty.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            this.txtTotalQty.Properties.MaskSettings.Set("mask", "f");
            this.txtTotalQty.Properties.MaskSettings.Set("valueType", typeof(decimal));
            this.txtTotalQty.Properties.UseMaskAsDisplayFormat = true;
            this.txtTotalQty.Size = new System.Drawing.Size(218, 28);
            this.txtTotalQty.StyleController = this.lycMain;
            this.txtTotalQty.TabIndex = 4;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.txtTotalQty;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(298, 32);
            this.layoutControlItem1.Text = "产品数量";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(64, 21);
            // 
            // txtLabelQty
            // 
            this.txtLabelQty.Location = new System.Drawing.Point(88, 44);
            this.txtLabelQty.Name = "txtLabelQty";
            this.txtLabelQty.Properties.BeepOnError = true;
            this.txtLabelQty.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtLabelQty.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            this.txtLabelQty.Properties.MaskSettings.Set("mask", "f");
            this.txtLabelQty.Properties.MaskSettings.Set("valueType", typeof(decimal));
            this.txtLabelQty.Properties.UseMaskAsDisplayFormat = true;
            this.txtLabelQty.Size = new System.Drawing.Size(218, 28);
            this.txtLabelQty.StyleController = this.lycMain;
            this.txtLabelQty.TabIndex = 5;
            this.txtLabelQty.EditValueChanged += new System.EventHandler(this.txtLabelQty_EditValueChanged);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.txtLabelQty;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 32);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(298, 32);
            this.layoutControlItem2.Text = "单位数量";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(64, 21);
            // 
            // txtLabelCount
            // 
            this.txtLabelCount.Location = new System.Drawing.Point(88, 76);
            this.txtLabelCount.Name = "txtLabelCount";
            this.txtLabelCount.Properties.BeepOnError = true;
            this.txtLabelCount.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtLabelCount.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            this.txtLabelCount.Properties.MaskSettings.Set("mask", "d");
            this.txtLabelCount.Properties.MaskSettings.Set("valueType", typeof(int));
            this.txtLabelCount.Properties.UseMaskAsDisplayFormat = true;
            this.txtLabelCount.Size = new System.Drawing.Size(218, 28);
            this.txtLabelCount.StyleController = this.lycMain;
            this.txtLabelCount.TabIndex = 6;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.txtLabelCount;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 64);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(298, 32);
            this.layoutControlItem3.Text = "标签数量";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(64, 21);
            // 
            // btnCancel
            // 
            this.btnCancel.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.btnCancel.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnCancel.ImageOptions.SvgImage")));
            this.btnCancel.Location = new System.Drawing.Point(197, 140);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(109, 37);
            this.btnCancel.StyleController = this.lycMain;
            this.btnCancel.TabIndex = 24;
            this.btnCancel.Text = "取消";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.btnOK.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnOK.ImageOptions.SvgImage")));
            this.btnOK.Location = new System.Drawing.Point(81, 140);
            this.btnOK.Margin = new System.Windows.Forms.Padding(5);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(112, 37);
            this.btnOK.StyleController = this.lycMain;
            this.btnOK.TabIndex = 23;
            this.btnOK.Text = "确定";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.btnCancel;
            this.layoutControlItem5.Location = new System.Drawing.Point(185, 128);
            this.layoutControlItem5.MaxSize = new System.Drawing.Size(113, 41);
            this.layoutControlItem5.MinSize = new System.Drawing.Size(113, 41);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(113, 42);
            this.layoutControlItem5.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem5.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem5.TextVisible = false;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.btnOK;
            this.layoutControlItem6.Location = new System.Drawing.Point(69, 128);
            this.layoutControlItem6.MaxSize = new System.Drawing.Size(116, 41);
            this.layoutControlItem6.MinSize = new System.Drawing.Size(116, 41);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(116, 42);
            this.layoutControlItem6.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem6.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem6.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(0, 128);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(69, 42);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // chkNeedPrintRemain
            // 
            this.chkNeedPrintRemain.Location = new System.Drawing.Point(12, 108);
            this.chkNeedPrintRemain.Name = "chkNeedPrintRemain";
            this.chkNeedPrintRemain.Properties.Caption = "尾数";
            this.chkNeedPrintRemain.Size = new System.Drawing.Size(75, 25);
            this.chkNeedPrintRemain.StyleController = this.lycMain;
            this.chkNeedPrintRemain.TabIndex = 26;
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.Control = this.chkNeedPrintRemain;
            this.layoutControlItem8.Location = new System.Drawing.Point(0, 96);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.Size = new System.Drawing.Size(79, 32);
            this.layoutControlItem8.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem8.TextVisible = false;
            // 
            // txtRemainQty
            // 
            this.txtRemainQty.Location = new System.Drawing.Point(91, 108);
            this.txtRemainQty.Name = "txtRemainQty";
            this.txtRemainQty.Properties.BeepOnError = true;
            this.txtRemainQty.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtRemainQty.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            this.txtRemainQty.Properties.MaskSettings.Set("mask", "f");
            this.txtRemainQty.Properties.MaskSettings.Set("valueType", typeof(decimal));
            this.txtRemainQty.Properties.UseMaskAsDisplayFormat = true;
            this.txtRemainQty.Size = new System.Drawing.Size(215, 28);
            this.txtRemainQty.StyleController = this.lycMain;
            this.txtRemainQty.TabIndex = 27;
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.Control = this.txtRemainQty;
            this.layoutControlItem7.Location = new System.Drawing.Point(79, 96);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(219, 32);
            this.layoutControlItem7.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem7.TextVisible = false;
            // 
            // FormPrintLabel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(318, 190);
            this.Controls.Add(this.lycMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormPrintLabel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "标签打印设置";
            ((System.ComponentModel.ISupportInitialize)(this.lycMain)).EndInit();
            this.lycMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalQty.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLabelQty.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLabelCount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkNeedPrintRemain.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemainQty.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lycMain;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.TextEdit txtLabelCount;
        private DevExpress.XtraEditors.TextEdit txtLabelQty;
        private DevExpress.XtraEditors.TextEdit txtTotalQty;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.SimpleButton btnOK;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraEditors.TextEdit txtRemainQty;
        private DevExpress.XtraEditors.CheckEdit chkNeedPrintRemain;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
    }
}