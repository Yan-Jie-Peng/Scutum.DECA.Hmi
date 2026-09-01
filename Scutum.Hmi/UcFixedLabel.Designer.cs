namespace Scutum.Hmi
{
    partial class UcFixedLabel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.cbxLabelTemplate = new DevExpress.XtraEditors.LookUpEdit();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.btnPreview = new DevExpress.XtraEditors.SimpleButton();
            this.txtRptQty = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItemLeft = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutGroupPrint = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lblLabelTemplate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItemPrint = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItemRight = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbxLabelTemplate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRptQty.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLabelTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemRight)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.cbxLabelTemplate);
            this.layoutControl1.Controls.Add(this.btnPrint);
            this.layoutControl1.Controls.Add(this.btnPreview);
            this.layoutControl1.Controls.Add(this.txtRptQty);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(900, 600);
            this.layoutControl1.TabIndex = 0;
            // 
            // cbxLabelTemplate
            // 
            this.cbxLabelTemplate.Location = new System.Drawing.Point(358, 62);
            this.cbxLabelTemplate.Name = "cbxLabelTemplate";
            this.cbxLabelTemplate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbxLabelTemplate.Properties.NullText = "";
            this.cbxLabelTemplate.Size = new System.Drawing.Size(184, 28);
            this.cbxLabelTemplate.StyleController = this.layoutControl1;
            this.cbxLabelTemplate.TabIndex = 0;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(476, 134);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(66, 40);
            this.btnPrint.StyleController = this.layoutControl1;
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "打印";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(358, 134);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(66, 40);
            this.btnPreview.StyleController = this.layoutControl1;
            this.btnPreview.TabIndex = 2;
            this.btnPreview.Text = "预览";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // txtRptQty
            // 
            this.txtRptQty.Location = new System.Drawing.Point(358, 98);
            this.txtRptQty.Name = "txtRptQty";
            this.txtRptQty.Size = new System.Drawing.Size(184, 28);
            this.txtRptQty.StyleController = this.layoutControl1;
            this.txtRptQty.TabIndex = 1;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItemLeft,
            this.layoutGroupPrint,
            this.emptySpaceItemRight});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup1.Size = new System.Drawing.Size(900, 600);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // emptySpaceItemLeft
            // 
            this.emptySpaceItemLeft.AllowHotTrack = false;
            this.emptySpaceItemLeft.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItemLeft.Name = "emptySpaceItemLeft";
            this.emptySpaceItemLeft.Size = new System.Drawing.Size(290, 600);
            this.emptySpaceItemLeft.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutGroupPrint
            // 
            this.layoutGroupPrint.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lblLabelTemplate,
            this.layoutControlItem6,
            this.layoutControlItem7,
            this.layoutControlItem8,
            this.emptySpaceItemPrint});
            this.layoutGroupPrint.Location = new System.Drawing.Point(290, 0);
            this.layoutGroupPrint.MaxSize = new System.Drawing.Size(320, 0);
            this.layoutGroupPrint.MinSize = new System.Drawing.Size(280, 120);
            this.layoutGroupPrint.Name = "layoutGroupPrint";
            this.layoutGroupPrint.Padding = new DevExpress.XtraLayout.Utils.Padding(8, 8, 8, 8);
            this.layoutGroupPrint.Size = new System.Drawing.Size(320, 600);
            this.layoutGroupPrint.Text = "固定标签打印";
            // 
            // lblLabelTemplate
            // 
            this.lblLabelTemplate.Control = this.cbxLabelTemplate;
            this.lblLabelTemplate.Location = new System.Drawing.Point(0, 0);
            this.lblLabelTemplate.MaxSize = new System.Drawing.Size(0, 36);
            this.lblLabelTemplate.MinSize = new System.Drawing.Size(120, 36);
            this.lblLabelTemplate.Name = "lblLabelTemplate";
            this.lblLabelTemplate.Size = new System.Drawing.Size(296, 36);
            this.lblLabelTemplate.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lblLabelTemplate.Text = "标签模板";
            this.lblLabelTemplate.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lblLabelTemplate.TextSize = new System.Drawing.Size(72, 21);
            this.lblLabelTemplate.TextToControlDistance = 4;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.txtRptQty;
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 36);
            this.layoutControlItem6.MaxSize = new System.Drawing.Size(0, 36);
            this.layoutControlItem6.MinSize = new System.Drawing.Size(120, 36);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(296, 36);
            this.layoutControlItem6.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem6.Text = "标签数量";
            this.layoutControlItem6.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.layoutControlItem6.TextSize = new System.Drawing.Size(72, 21);
            this.layoutControlItem6.TextToControlDistance = 4;
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.Control = this.btnPreview;
            this.layoutControlItem7.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItem7.MaxSize = new System.Drawing.Size(0, 44);
            this.layoutControlItem7.MinSize = new System.Drawing.Size(100, 44);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(148, 44);
            this.layoutControlItem7.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem7.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem7.TextVisible = false;
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.Control = this.btnPrint;
            this.layoutControlItem8.Location = new System.Drawing.Point(148, 72);
            this.layoutControlItem8.MaxSize = new System.Drawing.Size(0, 44);
            this.layoutControlItem8.MinSize = new System.Drawing.Size(100, 44);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.Size = new System.Drawing.Size(148, 44);
            this.layoutControlItem8.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem8.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem8.TextVisible = false;
            // 
            // emptySpaceItemPrint
            // 
            this.emptySpaceItemPrint.AllowHotTrack = false;
            this.emptySpaceItemPrint.Location = new System.Drawing.Point(0, 116);
            this.emptySpaceItemPrint.Name = "emptySpaceItemPrint";
            this.emptySpaceItemPrint.Size = new System.Drawing.Size(296, 443);
            this.emptySpaceItemPrint.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItemRight
            // 
            this.emptySpaceItemRight.AllowHotTrack = false;
            this.emptySpaceItemRight.Location = new System.Drawing.Point(610, 0);
            this.emptySpaceItemRight.Name = "emptySpaceItemRight";
            this.emptySpaceItemRight.Size = new System.Drawing.Size(290, 600);
            this.emptySpaceItemRight.TextSize = new System.Drawing.Size(0, 0);
            // 
            // UcFixedLabel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "UcFixedLabel";
            this.Size = new System.Drawing.Size(900, 600);
            this.Load += new System.EventHandler(this.UcFixedLabel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbxLabelTemplate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRptQty.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLabelTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemRight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutGroupPrint;
        private DevExpress.XtraEditors.LookUpEdit cbxLabelTemplate;
        private DevExpress.XtraLayout.LayoutControlItem lblLabelTemplate;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.SimpleButton btnPreview;
        private DevExpress.XtraEditors.TextEdit txtRptQty;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemPrint;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemLeft;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemRight;
    }
}
