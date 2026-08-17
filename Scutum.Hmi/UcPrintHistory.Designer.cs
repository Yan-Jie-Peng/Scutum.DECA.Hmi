namespace Scutum.Hmi
{
    partial class UcPrintHistory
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.dtPrintedTo = new DevExpress.XtraEditors.DateEdit();
            this.dtPrintedFrom = new DevExpress.XtraEditors.DateEdit();
            this.txtFilterProductCode = new DevExpress.XtraEditors.TextEdit();
            this.cbxArea = new DevExpress.XtraEditors.LookUpEdit();
            this.txtOrderNo = new DevExpress.XtraEditors.TextEdit();
            this.btnNextPage = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrevPage = new DevExpress.XtraEditors.SimpleButton();
            this.lblPageInfo = new DevExpress.XtraEditors.LabelControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutGroupFilter = new DevExpress.XtraLayout.LayoutControlGroup();
            this.itemFilterOrderNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemFilterArea = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemFilterProductCode = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemFilterFrom = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemFilterTo = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItemFilter = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItemFilterDates = new DevExpress.XtraLayout.EmptySpaceItem();
            this.itemFilterSearch = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutGroupGrid = new DevExpress.XtraLayout.LayoutControlGroup();
            this.itemGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemPrevPage = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemPageInfo = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemNextPage = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItemPager = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilterProductCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbxArea.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOrderNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterOrderNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterProductCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemFilterDates)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemPrevPage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemPageInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemNextPage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemPager)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.btnSearch);
            this.layoutControl1.Controls.Add(this.dtPrintedTo);
            this.layoutControl1.Controls.Add(this.dtPrintedFrom);
            this.layoutControl1.Controls.Add(this.txtFilterProductCode);
            this.layoutControl1.Controls.Add(this.cbxArea);
            this.layoutControl1.Controls.Add(this.txtOrderNo);
            this.layoutControl1.Controls.Add(this.btnNextPage);
            this.layoutControl1.Controls.Add(this.btnPrevPage);
            this.layoutControl1.Controls.Add(this.lblPageInfo);
            this.layoutControl1.Controls.Add(this.gridControl1);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1196, 764);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(1072, 45);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(92, 28);
            this.btnSearch.StyleController = this.layoutControl1;
            this.btnSearch.TabIndex = 22;
            this.btnSearch.Text = "查询";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dtPrintedTo
            // 
            this.dtPrintedTo.EditValue = null;
            this.dtPrintedTo.Location = new System.Drawing.Point(404, 77);
            this.dtPrintedTo.Name = "dtPrintedTo";
            this.dtPrintedTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtPrintedTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtPrintedTo.Size = new System.Drawing.Size(180, 28);
            this.dtPrintedTo.StyleController = this.layoutControl1;
            this.dtPrintedTo.TabIndex = 21;
            // 
            // dtPrintedFrom
            // 
            this.dtPrintedFrom.EditValue = null;
            this.dtPrintedFrom.Location = new System.Drawing.Point(124, 77);
            this.dtPrintedFrom.Name = "dtPrintedFrom";
            this.dtPrintedFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtPrintedFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtPrintedFrom.Size = new System.Drawing.Size(180, 28);
            this.dtPrintedFrom.StyleController = this.layoutControl1;
            this.dtPrintedFrom.TabIndex = 20;
            // 
            // txtFilterProductCode
            // 
            this.txtFilterProductCode.Location = new System.Drawing.Point(700, 45);
            this.txtFilterProductCode.Name = "txtFilterProductCode";
            this.txtFilterProductCode.Size = new System.Drawing.Size(200, 28);
            this.txtFilterProductCode.StyleController = this.layoutControl1;
            this.txtFilterProductCode.TabIndex = 24;
            // 
            // cbxArea
            // 
            this.cbxArea.Location = new System.Drawing.Point(404, 45);
            this.cbxArea.Name = "cbxArea";
            this.cbxArea.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbxArea.Size = new System.Drawing.Size(200, 28);
            this.cbxArea.StyleController = this.layoutControl1;
            this.cbxArea.TabIndex = 23;
            // 
            // txtOrderNo
            // 
            this.txtOrderNo.Location = new System.Drawing.Point(124, 45);
            this.txtOrderNo.Name = "txtOrderNo";
            this.txtOrderNo.Size = new System.Drawing.Size(180, 28);
            this.txtOrderNo.StyleController = this.layoutControl1;
            this.txtOrderNo.TabIndex = 19;
            // 
            // btnNextPage
            // 
            this.btnNextPage.Location = new System.Drawing.Point(328, 732);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(96, 28);
            this.btnNextPage.StyleController = this.layoutControl1;
            this.btnNextPage.TabIndex = 26;
            this.btnNextPage.Text = "下一页";
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            // 
            // btnPrevPage
            // 
            this.btnPrevPage.Location = new System.Drawing.Point(24, 732);
            this.btnPrevPage.Name = "btnPrevPage";
            this.btnPrevPage.Size = new System.Drawing.Size(96, 28);
            this.btnPrevPage.StyleController = this.layoutControl1;
            this.btnPrevPage.TabIndex = 25;
            this.btnPrevPage.Text = "上一页";
            this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Appearance.Options.UseTextOptions = true;
            this.lblPageInfo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblPageInfo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblPageInfo.Location = new System.Drawing.Point(124, 732);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(200, 28);
            this.lblPageInfo.StyleController = this.layoutControl1;
            this.lblPageInfo.TabIndex = 27;
            this.lblPageInfo.Text = "第 0 / 0 页，共 0 条";
            // 
            // gridControl1
            // 
            this.gridControl1.Location = new System.Drawing.Point(24, 173);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(1148, 523);
            this.gridControl1.TabIndex = 3;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutGroupFilter,
            this.layoutGroupGrid});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(12, 12, 12, 12);
            this.layoutControlGroup1.Size = new System.Drawing.Size(1196, 764);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutGroupFilter
            // 
            this.layoutGroupFilter.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.itemFilterOrderNo,
            this.itemFilterArea,
            this.itemFilterProductCode,
            this.itemFilterFrom,
            this.itemFilterTo,
            this.emptySpaceItemFilter,
            this.itemFilterSearch});
            this.layoutGroupFilter.Location = new System.Drawing.Point(0, 0);
            this.layoutGroupFilter.Name = "layoutGroupFilter";
            this.layoutGroupFilter.Padding = new DevExpress.XtraLayout.Utils.Padding(6, 6, 6, 6);
            this.layoutGroupFilter.Size = new System.Drawing.Size(1172, 73);
            this.layoutGroupFilter.Text = "查询条件";
            // 
            // itemFilterOrderNo
            // 
            this.itemFilterOrderNo.Control = this.txtOrderNo;
            this.itemFilterOrderNo.Location = new System.Drawing.Point(0, 0);
            this.itemFilterOrderNo.Name = "itemFilterOrderNo";
            this.itemFilterOrderNo.Size = new System.Drawing.Size(200, 32);
            this.itemFilterOrderNo.Text = "ERP工单号";
            this.itemFilterOrderNo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemFilterOrderNo.TextSize = new System.Drawing.Size(72, 21);
            this.itemFilterOrderNo.TextToControlDistance = 4;
            // 
            // itemFilterArea
            // 
            this.itemFilterArea.Control = this.cbxArea;
            this.itemFilterArea.Location = new System.Drawing.Point(200, 0);
            this.itemFilterArea.Name = "itemFilterArea";
            this.itemFilterArea.Size = new System.Drawing.Size(170, 32);
            this.itemFilterArea.Text = "车间";
            this.itemFilterArea.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemFilterArea.TextSize = new System.Drawing.Size(40, 21);
            this.itemFilterArea.TextToControlDistance = 4;
            // 
            // itemFilterProductCode
            // 
            this.itemFilterProductCode.Control = this.txtFilterProductCode;
            this.itemFilterProductCode.Location = new System.Drawing.Point(370, 0);
            this.itemFilterProductCode.Name = "itemFilterProductCode";
            this.itemFilterProductCode.Size = new System.Drawing.Size(190, 32);
            this.itemFilterProductCode.Text = "产品编码";
            this.itemFilterProductCode.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemFilterProductCode.TextSize = new System.Drawing.Size(60, 21);
            this.itemFilterProductCode.TextToControlDistance = 4;
            // 
            // itemFilterFrom
            // 
            this.itemFilterFrom.Control = this.dtPrintedFrom;
            this.itemFilterFrom.Location = new System.Drawing.Point(560, 0);
            this.itemFilterFrom.Name = "itemFilterFrom";
            this.itemFilterFrom.Size = new System.Drawing.Size(190, 32);
            this.itemFilterFrom.Text = "打印开始";
            this.itemFilterFrom.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemFilterFrom.TextSize = new System.Drawing.Size(60, 21);
            this.itemFilterFrom.TextToControlDistance = 4;
            // 
            // itemFilterTo
            // 
            this.itemFilterTo.Control = this.dtPrintedTo;
            this.itemFilterTo.Location = new System.Drawing.Point(750, 0);
            this.itemFilterTo.Name = "itemFilterTo";
            this.itemFilterTo.Size = new System.Drawing.Size(190, 32);
            this.itemFilterTo.Text = "打印结束";
            this.itemFilterTo.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemFilterTo.TextSize = new System.Drawing.Size(60, 21);
            this.itemFilterTo.TextToControlDistance = 4;
            // 
            // emptySpaceItemFilter
            // 
            this.emptySpaceItemFilter.AllowHotTrack = false;
            this.emptySpaceItemFilter.Location = new System.Drawing.Point(940, 0);
            this.emptySpaceItemFilter.Name = "emptySpaceItemFilter";
            this.emptySpaceItemFilter.Size = new System.Drawing.Size(100, 32);
            this.emptySpaceItemFilter.TextSize = new System.Drawing.Size(0, 0);
            // 
            // itemFilterSearch
            // 
            this.itemFilterSearch.Control = this.btnSearch;
            this.itemFilterSearch.Location = new System.Drawing.Point(1040, 0);
            this.itemFilterSearch.MaxSize = new System.Drawing.Size(92, 32);
            this.itemFilterSearch.MinSize = new System.Drawing.Size(92, 32);
            this.itemFilterSearch.Name = "itemFilterSearch";
            this.itemFilterSearch.Size = new System.Drawing.Size(92, 32);
            this.itemFilterSearch.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemFilterSearch.TextSize = new System.Drawing.Size(0, 0);
            this.itemFilterSearch.TextVisible = false;
            // 
            // emptySpaceItemFilterDates
            // 
            this.emptySpaceItemFilterDates.AllowHotTrack = false;
            this.emptySpaceItemFilterDates.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItemFilterDates.Name = "emptySpaceItemFilterDates";
            this.emptySpaceItemFilterDates.Size = new System.Drawing.Size(0, 0);
            this.emptySpaceItemFilterDates.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.emptySpaceItemFilterDates.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutGroupGrid
            // 
            this.layoutGroupGrid.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.itemGrid,
            this.itemPrevPage,
            this.itemPageInfo,
            this.itemNextPage,
            this.emptySpaceItemPager});
            this.layoutGroupGrid.Location = new System.Drawing.Point(0, 73);
            this.layoutGroupGrid.Name = "layoutGroupGrid";
            this.layoutGroupGrid.Padding = new DevExpress.XtraLayout.Utils.Padding(8, 8, 8, 8);
            this.layoutGroupGrid.Size = new System.Drawing.Size(1172, 655);
            this.layoutGroupGrid.Text = "打印记录列表";
            // 
            // itemGrid
            // 
            this.itemGrid.Control = this.gridControl1;
            this.itemGrid.Location = new System.Drawing.Point(0, 0);
            this.itemGrid.Name = "itemGrid";
            this.itemGrid.Size = new System.Drawing.Size(1148, 559);
            this.itemGrid.TextSize = new System.Drawing.Size(0, 0);
            this.itemGrid.TextVisible = false;
            // 
            // itemPrevPage
            // 
            this.itemPrevPage.Control = this.btnPrevPage;
            this.itemPrevPage.Location = new System.Drawing.Point(0, 559);
            this.itemPrevPage.MaxSize = new System.Drawing.Size(100, 32);
            this.itemPrevPage.MinSize = new System.Drawing.Size(100, 32);
            this.itemPrevPage.Name = "itemPrevPage";
            this.itemPrevPage.Size = new System.Drawing.Size(100, 32);
            this.itemPrevPage.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemPrevPage.TextSize = new System.Drawing.Size(0, 0);
            this.itemPrevPage.TextVisible = false;
            // 
            // itemPageInfo
            // 
            this.itemPageInfo.Control = this.lblPageInfo;
            this.itemPageInfo.Location = new System.Drawing.Point(100, 559);
            this.itemPageInfo.MaxSize = new System.Drawing.Size(200, 32);
            this.itemPageInfo.MinSize = new System.Drawing.Size(200, 32);
            this.itemPageInfo.Name = "itemPageInfo";
            this.itemPageInfo.Size = new System.Drawing.Size(200, 32);
            this.itemPageInfo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemPageInfo.TextSize = new System.Drawing.Size(0, 0);
            this.itemPageInfo.TextVisible = false;
            // 
            // itemNextPage
            // 
            this.itemNextPage.Control = this.btnNextPage;
            this.itemNextPage.Location = new System.Drawing.Point(300, 559);
            this.itemNextPage.MaxSize = new System.Drawing.Size(100, 32);
            this.itemNextPage.MinSize = new System.Drawing.Size(100, 32);
            this.itemNextPage.Name = "itemNextPage";
            this.itemNextPage.Size = new System.Drawing.Size(100, 32);
            this.itemNextPage.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemNextPage.TextSize = new System.Drawing.Size(0, 0);
            this.itemNextPage.TextVisible = false;
            // 
            // emptySpaceItemPager
            // 
            this.emptySpaceItemPager.AllowHotTrack = false;
            this.emptySpaceItemPager.Location = new System.Drawing.Point(400, 559);
            this.emptySpaceItemPager.Name = "emptySpaceItemPager";
            this.emptySpaceItemPager.Size = new System.Drawing.Size(748, 32);
            this.emptySpaceItemPager.TextSize = new System.Drawing.Size(0, 0);
            // 
            // UcPrintHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "UcPrintHistory";
            this.Size = new System.Drawing.Size(1196, 764);
            this.Load += new System.EventHandler(this.UcPrintHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtPrintedFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilterProductCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbxArea.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOrderNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterOrderNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterProductCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemFilterDates)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemPrevPage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemPageInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemNextPage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemPager)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutGroupFilter;
        private DevExpress.XtraLayout.LayoutControlGroup layoutGroupGrid;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraLayout.LayoutControlItem itemGrid;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemFilter;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemFilterDates;
        private DevExpress.XtraEditors.TextEdit txtOrderNo;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterOrderNo;
        private DevExpress.XtraEditors.LookUpEdit cbxArea;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterArea;
        private DevExpress.XtraEditors.TextEdit txtFilterProductCode;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterProductCode;
        private DevExpress.XtraEditors.DateEdit dtPrintedFrom;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterFrom;
        private DevExpress.XtraEditors.DateEdit dtPrintedTo;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterTo;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterSearch;
        private DevExpress.XtraEditors.SimpleButton btnPrevPage;
        private DevExpress.XtraLayout.LayoutControlItem itemPrevPage;
        private DevExpress.XtraEditors.LabelControl lblPageInfo;
        private DevExpress.XtraLayout.LayoutControlItem itemPageInfo;
        private DevExpress.XtraEditors.SimpleButton btnNextPage;
        private DevExpress.XtraLayout.LayoutControlItem itemNextPage;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemPager;
    }
}
