namespace Scutum.Hmi
{
    partial class UcPrintTemplate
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
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.txtPrintTemplateName = new DevExpress.XtraEditors.TextEdit();
            this.btnNextPage = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrevPage = new DevExpress.XtraEditors.SimpleButton();
            this.lblPageInfo = new DevExpress.XtraEditors.LabelControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutGroupFilter = new DevExpress.XtraLayout.LayoutControlGroup();
            this.itemFilterName = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItemFilter = new DevExpress.XtraLayout.EmptySpaceItem();
            this.itemFilterAdd = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemFilterSearch = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutGroupGrid = new DevExpress.XtraLayout.LayoutControlGroup();
            this.itemGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemPrevPage = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemPageInfo = new DevExpress.XtraLayout.LayoutControlItem();
            this.itemNextPage = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItemPager = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrintTemplateName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterAdd)).BeginInit();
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
            this.layoutControl1.Controls.Add(this.btnAdd);
            this.layoutControl1.Controls.Add(this.btnSearch);
            this.layoutControl1.Controls.Add(this.txtPrintTemplateName);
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
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(972, 45);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(92, 28);
            this.btnAdd.StyleController = this.layoutControl1;
            this.btnAdd.TabIndex = 23;
            this.btnAdd.Text = "添加";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(1068, 45);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(92, 28);
            this.btnSearch.StyleController = this.layoutControl1;
            this.btnSearch.TabIndex = 22;
            this.btnSearch.Text = "查询";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtPrintTemplateName
            // 
            this.txtPrintTemplateName.Location = new System.Drawing.Point(100, 45);
            this.txtPrintTemplateName.Name = "txtPrintTemplateName";
            this.txtPrintTemplateName.Size = new System.Drawing.Size(264, 28);
            this.txtPrintTemplateName.StyleController = this.layoutControl1;
            this.txtPrintTemplateName.TabIndex = 19;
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
            this.gridControl1.Location = new System.Drawing.Point(24, 141);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(1148, 555);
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
            this.itemFilterName,
            this.emptySpaceItemFilter,
            this.itemFilterAdd,
            this.itemFilterSearch});
            this.layoutGroupFilter.Location = new System.Drawing.Point(0, 0);
            this.layoutGroupFilter.Name = "layoutGroupFilter";
            this.layoutGroupFilter.Padding = new DevExpress.XtraLayout.Utils.Padding(6, 6, 6, 6);
            this.layoutGroupFilter.Size = new System.Drawing.Size(1172, 73);
            this.layoutGroupFilter.Text = "查询条件";
            // 
            // itemFilterName
            // 
            this.itemFilterName.Control = this.txtPrintTemplateName;
            this.itemFilterName.Location = new System.Drawing.Point(0, 0);
            this.itemFilterName.Name = "itemFilterName";
            this.itemFilterName.Size = new System.Drawing.Size(340, 32);
            this.itemFilterName.Text = "模板名称";
            this.itemFilterName.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.itemFilterName.TextSize = new System.Drawing.Size(72, 21);
            this.itemFilterName.TextToControlDistance = 4;
            // 
            // emptySpaceItemFilter
            // 
            this.emptySpaceItemFilter.AllowHotTrack = false;
            this.emptySpaceItemFilter.Location = new System.Drawing.Point(340, 0);
            this.emptySpaceItemFilter.Name = "emptySpaceItemFilter";
            this.emptySpaceItemFilter.Size = new System.Drawing.Size(608, 32);
            this.emptySpaceItemFilter.TextSize = new System.Drawing.Size(0, 0);
            // 
            // itemFilterAdd
            // 
            this.itemFilterAdd.Control = this.btnAdd;
            this.itemFilterAdd.Location = new System.Drawing.Point(948, 0);
            this.itemFilterAdd.MaxSize = new System.Drawing.Size(92, 32);
            this.itemFilterAdd.MinSize = new System.Drawing.Size(92, 32);
            this.itemFilterAdd.Name = "itemFilterAdd";
            this.itemFilterAdd.Size = new System.Drawing.Size(92, 32);
            this.itemFilterAdd.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.itemFilterAdd.TextSize = new System.Drawing.Size(0, 0);
            this.itemFilterAdd.TextVisible = false;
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
            this.layoutGroupGrid.Text = "打印模板列表";
            // 
            // itemGrid
            // 
            this.itemGrid.Control = this.gridControl1;
            this.itemGrid.Location = new System.Drawing.Point(0, 0);
            this.itemGrid.Name = "itemGrid";
            this.itemGrid.Size = new System.Drawing.Size(1148, 579);
            this.itemGrid.TextSize = new System.Drawing.Size(0, 0);
            this.itemGrid.TextVisible = false;
            // 
            // itemPrevPage
            // 
            this.itemPrevPage.Control = this.btnPrevPage;
            this.itemPrevPage.Location = new System.Drawing.Point(0, 579);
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
            this.itemPageInfo.Location = new System.Drawing.Point(100, 579);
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
            this.itemNextPage.Location = new System.Drawing.Point(300, 579);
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
            this.emptySpaceItemPager.Location = new System.Drawing.Point(400, 579);
            this.emptySpaceItemPager.Name = "emptySpaceItemPager";
            this.emptySpaceItemPager.Size = new System.Drawing.Size(748, 32);
            this.emptySpaceItemPager.TextSize = new System.Drawing.Size(0, 0);
            // 
            // UcPrintTemplate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "UcPrintTemplate";
            this.Size = new System.Drawing.Size(1196, 764);
            this.Load += new System.EventHandler(this.UcPrintTemplate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtPrintTemplateName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutGroupFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItemFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemFilterAdd)).EndInit();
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
        private DevExpress.XtraEditors.TextEdit txtPrintTemplateName;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterName;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterSearch;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraLayout.LayoutControlItem itemFilterAdd;
        private DevExpress.XtraEditors.SimpleButton btnPrevPage;
        private DevExpress.XtraLayout.LayoutControlItem itemPrevPage;
        private DevExpress.XtraEditors.LabelControl lblPageInfo;
        private DevExpress.XtraLayout.LayoutControlItem itemPageInfo;
        private DevExpress.XtraEditors.SimpleButton btnNextPage;
        private DevExpress.XtraLayout.LayoutControlItem itemNextPage;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemPager;
    }
}
