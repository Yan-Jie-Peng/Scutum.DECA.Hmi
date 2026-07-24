namespace Scutum.Hmi
{
    partial class FormPrintTemplateEdit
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
            this.layoutControl = new DevExpress.XtraLayout.LayoutControl();
            this.lblEyebrow = new DevExpress.XtraEditors.LabelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblSubtitle = new DevExpress.XtraEditors.LabelControl();
            this.txtName = new DevExpress.XtraEditors.TextEdit();
            this.cbxDataSource = new DevExpress.XtraEditors.LookUpEdit();
            this.txtMemo = new DevExpress.XtraEditors.TextEdit();
            this.gridCustomFields = new DevExpress.XtraGrid.GridControl();
            this.viewCustomFields = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnAddField = new DevExpress.XtraEditors.SimpleButton();
            this.btnRemoveField = new DevExpress.XtraEditors.SimpleButton();
            this.btnOk = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.rootGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            this.itemEyebrow = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemTitle = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemSubtitle = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemName = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemDataSource = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemMemo = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptyFieldButtons = new DevExpress.XtraLayout.EmptySpaceItem();
            this.itemAddField = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemRemoveField = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptyButtons = new DevExpress.XtraLayout.EmptySpaceItem();
            this.itemCancel = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemOk = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbxDataSource.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMemo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCustomFields)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCustomFields)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rootGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemEyebrow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemSubtitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemDataSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemMemo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptyFieldButtons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemAddField)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemRemoveField)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptyButtons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemOk)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.lblEyebrow);
            this.layoutControl.Controls.Add(this.lblTitle);
            this.layoutControl.Controls.Add(this.lblSubtitle);
            this.layoutControl.Controls.Add(this.txtName);
            this.layoutControl.Controls.Add(this.cbxDataSource);
            this.layoutControl.Controls.Add(this.txtMemo);
            this.layoutControl.Controls.Add(this.gridCustomFields);
            this.layoutControl.Controls.Add(this.btnAddField);
            this.layoutControl.Controls.Add(this.btnRemoveField);
            this.layoutControl.Controls.Add(this.btnOk);
            this.layoutControl.Controls.Add(this.btnCancel);
            this.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 0);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.Root = this.rootGroup;
            this.layoutControl.Size = new System.Drawing.Size(720, 620);
            this.layoutControl.TabIndex = 0;
            this.layoutControl.Text = "layoutControl";
            // 
            // lblEyebrow
            // 
            this.lblEyebrow.Location = new System.Drawing.Point(0, 0);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Size = new System.Drawing.Size(100, 20);
            this.lblEyebrow.StyleController = this.layoutControl;
            this.lblEyebrow.TabIndex = 0;
            this.lblEyebrow.Text = "PRINT TEMPLATE";
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(100, 20);
            this.lblTitle.StyleController = this.layoutControl;
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "新建模板";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Location = new System.Drawing.Point(0, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(100, 20);
            this.lblSubtitle.StyleController = this.layoutControl;
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "起个好认的名字，选好数据源，还可维护自定义字段。";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(0, 0);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 20);
            this.txtName.StyleController = this.layoutControl;
            this.txtName.TabIndex = 3;
            // 
            // cbxDataSource
            // 
            this.cbxDataSource.Location = new System.Drawing.Point(0, 0);
            this.cbxDataSource.Name = "cbxDataSource";
            this.cbxDataSource.Properties.Buttons.Clear();
            this.cbxDataSource.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.cbxDataSource.Properties.NullText = "";
            this.cbxDataSource.Properties.ShowFooter = false;
            this.cbxDataSource.Properties.ShowHeader = false;
            this.cbxDataSource.Size = new System.Drawing.Size(100, 20);
            this.cbxDataSource.StyleController = this.layoutControl;
            this.cbxDataSource.TabIndex = 4;
            // 
            // txtMemo
            // 
            this.txtMemo.Location = new System.Drawing.Point(0, 0);
            this.txtMemo.Name = "txtMemo";
            this.txtMemo.Size = new System.Drawing.Size(100, 20);
            this.txtMemo.StyleController = this.layoutControl;
            this.txtMemo.TabIndex = 5;
            // 
            // gridCustomFields
            // 
            this.gridCustomFields.Location = new System.Drawing.Point(0, 0);
            this.gridCustomFields.MainView = this.viewCustomFields;
            this.gridCustomFields.Name = "gridCustomFields";
            this.gridCustomFields.Size = new System.Drawing.Size(400, 200);
            this.gridCustomFields.TabIndex = 6;
            this.gridCustomFields.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewCustomFields});
            // 
            // viewCustomFields
            // 
            this.viewCustomFields.GridControl = this.gridCustomFields;
            this.viewCustomFields.Name = "viewCustomFields";
            // 
            // btnAddField
            // 
            this.btnAddField.Location = new System.Drawing.Point(0, 0);
            this.btnAddField.Name = "btnAddField";
            this.btnAddField.Size = new System.Drawing.Size(100, 30);
            this.btnAddField.StyleController = this.layoutControl;
            this.btnAddField.TabIndex = 7;
            this.btnAddField.Text = "添加字段";
            this.btnAddField.Click += new System.EventHandler(this.BtnAddField_Click);
            // 
            // btnRemoveField
            // 
            this.btnRemoveField.Location = new System.Drawing.Point(0, 0);
            this.btnRemoveField.Name = "btnRemoveField";
            this.btnRemoveField.Size = new System.Drawing.Size(100, 30);
            this.btnRemoveField.StyleController = this.layoutControl;
            this.btnRemoveField.TabIndex = 8;
            this.btnRemoveField.Text = "删除字段";
            this.btnRemoveField.Click += new System.EventHandler(this.BtnRemoveField_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(0, 0);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(108, 30);
            this.btnOk.StyleController = this.layoutControl;
            this.btnOk.TabIndex = 9;
            this.btnOk.Text = "保存";
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(0, 0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(108, 30);
            this.btnCancel.StyleController = this.layoutControl;
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "取消";
            // 
            // rootGroup
            // 
            this.rootGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.rootGroup.GroupBordersVisible = false;
            this.rootGroup.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.itemEyebrow,
            this.itemTitle,
            this.itemSubtitle,
            this.itemName,
            this.itemDataSource,
            this.itemMemo,
            this.emptyFieldButtons,
            this.itemAddField,
            this.itemRemoveField,
            this.itemGrid,
            this.emptyButtons,
            this.itemCancel,
            this.itemOk});
            this.rootGroup.Name = "rootGroup";
            this.rootGroup.Padding = new DevExpress.XtraLayout.Utils.Padding(24, 24, 20, 20);
            this.rootGroup.Size = new System.Drawing.Size(720, 620);
            this.rootGroup.TextVisible = false;
            // 
            // itemEyebrow
            // 
            this.itemEyebrow.Control = this.lblEyebrow;
            this.itemEyebrow.Location = new System.Drawing.Point(0, 0);
            this.itemEyebrow.MaxSize = new System.Drawing.Size(0, 22);
            this.itemEyebrow.MinSize = new System.Drawing.Size(10, 22);
            this.itemEyebrow.Name = "itemEyebrow";
            this.itemEyebrow.Size = new System.Drawing.Size(672, 22);
            this.itemEyebrow.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemEyebrow.TextSize = new System.Drawing.Size(0, 0);
            this.itemEyebrow.TextVisible = false;
            // 
            // itemTitle
            // 
            this.itemTitle.Control = this.lblTitle;
            this.itemTitle.Location = new System.Drawing.Point(0, 22);
            this.itemTitle.MaxSize = new System.Drawing.Size(0, 34);
            this.itemTitle.MinSize = new System.Drawing.Size(10, 34);
            this.itemTitle.Name = "itemTitle";
            this.itemTitle.Size = new System.Drawing.Size(672, 34);
            this.itemTitle.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemTitle.TextSize = new System.Drawing.Size(0, 0);
            this.itemTitle.TextVisible = false;
            // 
            // itemSubtitle
            // 
            this.itemSubtitle.Control = this.lblSubtitle;
            this.itemSubtitle.Location = new System.Drawing.Point(0, 56);
            this.itemSubtitle.MaxSize = new System.Drawing.Size(0, 28);
            this.itemSubtitle.MinSize = new System.Drawing.Size(10, 28);
            this.itemSubtitle.Name = "itemSubtitle";
            this.itemSubtitle.Size = new System.Drawing.Size(672, 28);
            this.itemSubtitle.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemSubtitle.TextSize = new System.Drawing.Size(0, 0);
            this.itemSubtitle.TextVisible = false;
            // 
            // itemName
            // 
            this.itemName.Control = this.txtName;
            this.itemName.Location = new System.Drawing.Point(0, 84);
            this.itemName.MaxSize = new System.Drawing.Size(0, 36);
            this.itemName.MinSize = new System.Drawing.Size(120, 36);
            this.itemName.Name = "itemName";
            this.itemName.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.itemName.Size = new System.Drawing.Size(672, 36);
            this.itemName.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemName.Text = "模板名称";
            this.itemName.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemName.TextSize = new System.Drawing.Size(72, 21);
            // 
            // itemDataSource
            // 
            this.itemDataSource.Control = this.cbxDataSource;
            this.itemDataSource.Location = new System.Drawing.Point(0, 120);
            this.itemDataSource.MaxSize = new System.Drawing.Size(0, 36);
            this.itemDataSource.MinSize = new System.Drawing.Size(120, 36);
            this.itemDataSource.Name = "itemDataSource";
            this.itemDataSource.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.itemDataSource.Size = new System.Drawing.Size(672, 36);
            this.itemDataSource.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemDataSource.Text = "数据源";
            this.itemDataSource.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemDataSource.TextSize = new System.Drawing.Size(72, 21);
            // 
            // itemMemo
            // 
            this.itemMemo.Control = this.txtMemo;
            this.itemMemo.Location = new System.Drawing.Point(0, 156);
            this.itemMemo.MaxSize = new System.Drawing.Size(0, 36);
            this.itemMemo.MinSize = new System.Drawing.Size(120, 36);
            this.itemMemo.Name = "itemMemo";
            this.itemMemo.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.itemMemo.Size = new System.Drawing.Size(672, 36);
            this.itemMemo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemMemo.Text = "白名单";
            this.itemMemo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemMemo.TextSize = new System.Drawing.Size(72, 21);
            // 
            // emptyFieldButtons
            // 
            this.emptyFieldButtons.AllowHotTrack = false;
            this.emptyFieldButtons.Location = new System.Drawing.Point(0, 192);
            this.emptyFieldButtons.MaxSize = new System.Drawing.Size(0, 34);
            this.emptyFieldButtons.MinSize = new System.Drawing.Size(10, 34);
            this.emptyFieldButtons.Name = "emptyFieldButtons";
            this.emptyFieldButtons.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 0, 6, 2);
            this.emptyFieldButtons.Size = new System.Drawing.Size(472, 34);
            this.emptyFieldButtons.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptyFieldButtons.TextSize = new System.Drawing.Size(0, 0);
            // 
            // itemAddField
            // 
            this.itemAddField.Control = this.btnAddField;
            this.itemAddField.Location = new System.Drawing.Point(472, 192);
            this.itemAddField.MaxSize = new System.Drawing.Size(100, 34);
            this.itemAddField.MinSize = new System.Drawing.Size(100, 34);
            this.itemAddField.Name = "itemAddField";
            this.itemAddField.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 8, 6, 2);
            this.itemAddField.Size = new System.Drawing.Size(100, 34);
            this.itemAddField.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemAddField.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);
            this.itemAddField.TextSize = new System.Drawing.Size(0, 0);
            this.itemAddField.TextVisible = false;
            // 
            // itemRemoveField
            // 
            this.itemRemoveField.Control = this.btnRemoveField;
            this.itemRemoveField.Location = new System.Drawing.Point(572, 192);
            this.itemRemoveField.MaxSize = new System.Drawing.Size(100, 34);
            this.itemRemoveField.MinSize = new System.Drawing.Size(100, 34);
            this.itemRemoveField.Name = "itemRemoveField";
            this.itemRemoveField.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 2, 6, 2);
            this.itemRemoveField.Size = new System.Drawing.Size(100, 34);
            this.itemRemoveField.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemRemoveField.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);
            this.itemRemoveField.TextSize = new System.Drawing.Size(0, 0);
            this.itemRemoveField.TextVisible = false;
            // 
            // itemGrid
            // 
            this.itemGrid.Control = this.gridCustomFields;
            this.itemGrid.Location = new System.Drawing.Point(0, 226);
            this.itemGrid.MinSize = new System.Drawing.Size(400, 240);
            this.itemGrid.Name = "itemGrid";
            this.itemGrid.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.itemGrid.Size = new System.Drawing.Size(672, 316);
            this.itemGrid.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemGrid.Text = "自定义字段";
            this.itemGrid.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemGrid.TextLocation = DevExpress.Utils.Locations.Top;
            this.itemGrid.TextSize = new System.Drawing.Size(0, 22);
            // 
            // emptyButtons
            // 
            this.emptyButtons.AllowHotTrack = false;
            this.emptyButtons.Location = new System.Drawing.Point(0, 542);
            this.emptyButtons.MaxSize = new System.Drawing.Size(0, 38);
            this.emptyButtons.MinSize = new System.Drawing.Size(10, 38);
            this.emptyButtons.Name = "emptyButtons";
            this.emptyButtons.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 0, 8, 2);
            this.emptyButtons.Size = new System.Drawing.Size(456, 38);
            this.emptyButtons.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptyButtons.TextSize = new System.Drawing.Size(0, 0);
            // 
            // itemCancel
            // 
            this.itemCancel.Control = this.btnCancel;
            this.itemCancel.Location = new System.Drawing.Point(456, 542);
            this.itemCancel.MaxSize = new System.Drawing.Size(108, 38);
            this.itemCancel.MinSize = new System.Drawing.Size(108, 38);
            this.itemCancel.Name = "itemCancel";
            this.itemCancel.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 8, 8, 2);
            this.itemCancel.Size = new System.Drawing.Size(108, 38);
            this.itemCancel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemCancel.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);
            this.itemCancel.TextSize = new System.Drawing.Size(0, 0);
            this.itemCancel.TextVisible = false;
            // 
            // itemOk
            // 
            this.itemOk.Control = this.btnOk;
            this.itemOk.Location = new System.Drawing.Point(564, 542);
            this.itemOk.MaxSize = new System.Drawing.Size(108, 38);
            this.itemOk.MinSize = new System.Drawing.Size(108, 38);
            this.itemOk.Name = "itemOk";
            this.itemOk.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 2, 8, 2);
            this.itemOk.Size = new System.Drawing.Size(108, 38);
            this.itemOk.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemOk.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);
            this.itemOk.TextSize = new System.Drawing.Size(0, 0);
            this.itemOk.TextVisible = false;
            // 
            // FormPrintTemplateEdit
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(720, 620);
            this.Controls.Add(this.layoutControl);
            this.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPrintTemplateEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "添加打印模板";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbxDataSource.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMemo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCustomFields)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCustomFields)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rootGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemEyebrow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemSubtitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemDataSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemMemo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptyFieldButtons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemAddField)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemRemoveField)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptyButtons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemOk)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraEditors.LabelControl lblEyebrow;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblSubtitle;
        private DevExpress.XtraEditors.TextEdit txtName;
        private DevExpress.XtraEditors.LookUpEdit cbxDataSource;
        private DevExpress.XtraEditors.TextEdit txtMemo;
        private DevExpress.XtraGrid.GridControl gridCustomFields;
        private DevExpress.XtraGrid.Views.Grid.GridView viewCustomFields;
        private DevExpress.XtraEditors.SimpleButton btnAddField;
        private DevExpress.XtraEditors.SimpleButton btnRemoveField;
        private DevExpress.XtraEditors.SimpleButton btnOk;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraLayout.LayoutControlGroup rootGroup;
        private DevExpress.XtraLayout.LayoutControlItem itemEyebrow;
        private DevExpress.XtraLayout.LayoutControlItem itemTitle;
        private DevExpress.XtraLayout.LayoutControlItem itemSubtitle;
        private DevExpress.XtraLayout.LayoutControlItem itemName;
        private DevExpress.XtraLayout.LayoutControlItem itemDataSource;
        private DevExpress.XtraLayout.LayoutControlItem itemMemo;
        private DevExpress.XtraLayout.EmptySpaceItem emptyFieldButtons;
        private DevExpress.XtraLayout.LayoutControlItem itemAddField;
        private DevExpress.XtraLayout.LayoutControlItem itemRemoveField;
        private DevExpress.XtraLayout.LayoutControlItem itemGrid;
        private DevExpress.XtraLayout.EmptySpaceItem emptyButtons;
        private DevExpress.XtraLayout.LayoutControlItem itemCancel;
        private DevExpress.XtraLayout.LayoutControlItem itemOk;
    }
}
