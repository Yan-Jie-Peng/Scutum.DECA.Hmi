using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class UcContainer : XtraUserControl
    {
        private const int PageSize = 20;

        private static readonly string[] FullDisplayFields =
        {
            nameof(WorkOrderDto.MfgOrderNo),
            nameof(WorkOrderDto.ProductCode),
            nameof(WorkOrderDto.Qty),
            nameof(WorkOrderDto.CpltQty),
        };

        private static readonly string[] FlexibleWidthFields =
        {
            nameof(WorkOrderDto.ProductName),
        };

        private static readonly int[] FlexibleWidthWeights = { 1 };

        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color AccentPressed = Color.FromArgb(200, 28, 42);
        private static readonly Color ContentBg = Color.FromArgb(252, 252, 254);
        private static readonly Color PanelBg = Color.FromArgb(255, 255, 255);
        private static readonly Color InputBg = Color.FromArgb(241, 243, 248);
        private static readonly Color InputFocus = Color.FromArgb(255, 236, 238);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextMute = Color.FromArgb(128, 136, 152);
        private static readonly Color TextLabel = Color.FromArgb(70, 76, 90);
        private static readonly Color GridAlt = Color.FromArgb(248, 249, 252);
        private static readonly Color GridHeader = Color.FromArgb(245, 246, 250);
        private static readonly Color GridSelected = Color.FromArgb(255, 205, 212);
        private static readonly Color SecondaryBtnBg = Color.FromArgb(241, 243, 248);

        private bool _loadingRow;
        private bool _syncingSelection;
        private int _pageIndex = 1;
        private int _pageCount;
        private GridControl _gridCustomFields;
        private GridView _viewCustomFields;
        private BindingList<LabelCustomFieldPrintValue> _customFields;
        private LayoutControlItem _itemCustomFields;

        public UcContainer()
        {
            InitializeComponent();
            ApplyYouthfulStyle();
        }

        private void ApplyYouthfulStyle()
        {
            LookAndFeel.UseDefaultLookAndFeel = false;
            LookAndFeel.Style = LookAndFeelStyle.Flat;
            Appearance.BackColor = ContentBg;
            Appearance.Options.UseBackColor = true;
            BackColor = ContentBg;

            layoutControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            layoutControl1.LookAndFeel.Style = LookAndFeelStyle.Flat;
            layoutControl1.BackColor = ContentBg;
            layoutControl1.OptionsView.HighlightFocusedItem = false;

            StyleLayoutGroup(layoutGroupFilter);
            StyleLayoutGroup(layoutGroupGrid);
            StyleLayoutGroup(layoutGroupPrint);
            StyleLayoutItemLabels();
            itemFilterWorkCenter.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            itemFilterWorkOrderNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            AlignFilterFields();
            AlignPrintOrderLabels();

            StyleLookUp(cbxArea);
            StyleLookUp(cbxLabelTemplate);
            StyleDateEdit(dtDate);
            StyleTextEdit(txtFilterWorkCenter);
            StyleTextEdit(txtFilterMfgOrderNo);
            StyleTextEdit(txtFilterWorkOrderNo);
            StyleTextEdit(txtFilterProductCode);
            StyleTextEdit(txtPrintMfgOrderNo);
            StyleTextEdit(txtWoNo);
            StyleTextEdit(txtInvCode);
            StyleTextEdit(txtProductName);
            StyleTextEdit(txtQty1);
            StyleTextEdit(txtCpltQty);
            StyleTextEdit(txtRptQty);
            SetOrderInfoReadOnly();

            StylePrimaryButton(btnSearch);
            StylePrimaryButton(btnPrint);
            StyleSecondaryButton(btnPreview);
            StyleSecondaryButton(btnPrevPage);
            StyleSecondaryButton(btnNextPage);
            StylePageInfo();
            StyleGrid();
        }

        private void AlignFilterFields()
        {
            var fields = new[] { itemFilterArea, itemFilterMfgOrderNo, itemFilterProductCode };
            using (var font = new Font("微软雅黑", 12F, FontStyle.Bold))
            {
                int captionWidth = 0;
                foreach (var item in fields)
                {
                    var measured = TextRenderer.MeasureText(
                        item.Text,
                        font,
                        Size.Empty,
                        TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                    if (measured.Width > captionWidth)
                        captionWidth = measured.Width;
                }

                captionWidth += 10;
                var captionSize = new Size(captionWidth, font.Height + 4);
                var itemMin = new Size(captionWidth + 4 + 180, 36);
                foreach (var item in fields)
                {
                    item.TextAlignMode = TextAlignModeItem.CustomSize;
                    item.TextToControlDistance = 4;
                    item.TextSize = captionSize;
                    item.AppearanceItemCaption.TextOptions.Trimming = Trimming.None;
                    item.AppearanceItemCaption.TextOptions.WordWrap = WordWrap.NoWrap;
                    item.AppearanceItemCaption.Options.UseTextOptions = true;
                    item.FillControlToClientArea = true;
                    item.SizeConstraintsType = SizeConstraintsType.Custom;
                    item.MinSize = itemMin;
                    item.MaxSize = new Size(0, 36);
                    item.Size = new Size(itemMin.Width, 36);
                }
            }
        }

        private void AlignPrintOrderLabels()
        {
            var fields = new[]
            {
                itemPrintMfgOrderNo,
                layoutControlItem3,
                layoutControlItem2,
                layoutControlItem5,
                layoutControlItem4,
                itemPrintCpltQty,
                layoutControlItem9,
                lblLabelTemplate,
                layoutControlItem6,
            };

            using (var font = new Font("微软雅黑", 12F, FontStyle.Bold))
            {
                int captionWidth = 0;
                foreach (var item in fields)
                {
                    var measured = TextRenderer.MeasureText(
                        item.Text,
                        font,
                        Size.Empty,
                        TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                    if (measured.Width > captionWidth)
                        captionWidth = measured.Width;
                }

                captionWidth += 10;
                var captionSize = new Size(captionWidth, font.Height + 4);
                foreach (var item in fields)
                {
                    item.TextAlignMode = TextAlignModeItem.CustomSize;
                    item.TextSize = captionSize;
                    item.AppearanceItemCaption.TextOptions.Trimming = Trimming.None;
                    item.AppearanceItemCaption.TextOptions.WordWrap = WordWrap.NoWrap;
                    item.AppearanceItemCaption.Options.UseTextOptions = true;
                }
            }
        }

        private void StyleLayoutGroup(LayoutControlGroup group)
        {
            group.AppearanceGroup.BackColor = PanelBg;
            group.AppearanceGroup.Options.UseBackColor = true;
            group.AppearanceGroup.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            group.AppearanceGroup.ForeColor = Accent;
            group.AppearanceGroup.Options.UseFont = true;
            group.AppearanceGroup.Options.UseForeColor = true;
            group.AppearanceGroup.BorderColor = Color.FromArgb(232, 234, 240);
            group.AppearanceGroup.Options.UseBorderColor = true;
        }

        private void StyleLayoutItemLabels()
        {
            foreach (BaseLayoutItem item in layoutControl1.Items)
            {
                if (!(item is LayoutControlItem layoutItem) || layoutItem.TextVisible == false)
                    continue;

                layoutItem.AppearanceItemCaption.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
                layoutItem.AppearanceItemCaption.ForeColor = TextLabel;
                layoutItem.AppearanceItemCaption.Options.UseFont = true;
                layoutItem.AppearanceItemCaption.Options.UseForeColor = true;
            }
        }

        private void StyleTextEdit(TextEdit edit)
        {
            edit.Properties.Appearance.BackColor = InputBg;
            edit.Properties.Appearance.ForeColor = TextMain;
            edit.Properties.Appearance.Font = new Font("微软雅黑", 12F);
            edit.Properties.Appearance.Options.UseBackColor = true;
            edit.Properties.Appearance.Options.UseForeColor = true;
            edit.Properties.Appearance.Options.UseFont = true;

            edit.Properties.AppearanceFocused.BackColor = InputFocus;
            edit.Properties.AppearanceFocused.ForeColor = TextMain;
            edit.Properties.AppearanceFocused.BorderColor = Accent;
            edit.Properties.AppearanceFocused.Options.UseBackColor = true;
            edit.Properties.AppearanceFocused.Options.UseForeColor = true;
            edit.Properties.AppearanceFocused.Options.UseBorderColor = true;

            edit.Properties.BorderStyle = BorderStyles.NoBorder;
            edit.Properties.Padding = new Padding(10, 0, 10, 0);
            edit.LookAndFeel.UseDefaultLookAndFeel = false;
            edit.LookAndFeel.Style = LookAndFeelStyle.Flat;
        }

        private void StyleDateEdit(DateEdit edit)
        {
            StyleTextEdit(edit);
            var font = new Font("微软雅黑", 12F);
            edit.Properties.AppearanceDropDown.Font = font;
            edit.Properties.AppearanceDropDown.ForeColor = TextMain;
            edit.Properties.AppearanceDropDown.Options.UseFont = true;
            edit.Properties.AppearanceDropDown.Options.UseForeColor = true;

            var cal = edit.Properties.AppearanceCalendar;
            StyleCalendarPart(cal.DayCell, font);
            StyleCalendarPart(cal.DayCellSelected, font);
            StyleCalendarPart(cal.DayCellToday, font);
            StyleCalendarPart(cal.DayCellHighlighted, font);
            StyleCalendarPart(cal.DayCellInactive, font);
            StyleCalendarPart(cal.CalendarHeader, font);
            StyleCalendarPart(cal.Header, font);
            StyleCalendarPart(cal.WeekNumber, font);
            StyleCalendarPart(cal.Button, font);

            edit.Properties.CalendarTimeProperties.Appearance.Font = font;
            edit.Properties.CalendarTimeProperties.Appearance.Options.UseFont = true;
        }

        private void SetOrderInfoReadOnly()
        {
            SetReadOnly(txtPrintMfgOrderNo);
            SetReadOnly(txtWoNo);
            SetReadOnly(txtInvCode);
            SetReadOnly(txtProductName);
            SetReadOnly(txtQty1);
            SetReadOnly(txtCpltQty);
            SetReadOnly(dtDate);
        }

        private static void SetReadOnly(BaseEdit edit)
        {
            edit.Properties.ReadOnly = true;
            edit.TabStop = false;

            if (edit is DateEdit dateEdit)
            {
                dateEdit.Properties.Buttons.Clear();
                dateEdit.Properties.ShowDropDown = ShowDropDown.Never;
                dateEdit.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            }
        }

        private void StyleCalendarPart(AppearanceObject appearance, Font font)
        {
            appearance.Font = font;
            appearance.ForeColor = TextMain;
            appearance.Options.UseFont = true;
            appearance.Options.UseForeColor = true;
        }

        private void StyleLookUp(LookUpEdit edit)
        {
            StyleTextEdit(edit);
            var font = new Font("微软雅黑", 12F);
            edit.Properties.AppearanceDropDown.Font = font;
            edit.Properties.AppearanceDropDown.ForeColor = TextMain;
            edit.Properties.AppearanceDropDown.BackColor = PanelBg;
            edit.Properties.AppearanceDropDown.Options.UseFont = true;
            edit.Properties.AppearanceDropDown.Options.UseForeColor = true;
            edit.Properties.AppearanceDropDown.Options.UseBackColor = true;
            edit.Properties.DropDownItemHeight = 28;
            edit.Properties.ShowHeader = false;
            edit.Properties.ShowFooter = false;
        }

        private void StylePrimaryButton(SimpleButton button)
        {
            button.ImageOptions.Image = null;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = Accent;
            button.Appearance.ForeColor = Color.White;
            button.Appearance.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.AppearanceHovered.BackColor = AccentHover;
            button.AppearanceHovered.ForeColor = Color.White;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearancePressed.BackColor = AccentPressed;
            button.AppearancePressed.ForeColor = Color.White;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
            button.Cursor = Cursors.Hand;
        }

        private void StyleSecondaryButton(SimpleButton button)
        {
            button.ImageOptions.Image = null;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = SecondaryBtnBg;
            button.Appearance.ForeColor = Accent;
            button.Appearance.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.AppearanceHovered.BackColor = InputFocus;
            button.AppearanceHovered.ForeColor = AccentHover;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearancePressed.BackColor = Color.FromArgb(255, 220, 224);
            button.AppearancePressed.ForeColor = AccentPressed;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
            button.Cursor = Cursors.Hand;
        }

        private void StylePageInfo()
        {
            lblPageInfo.Appearance.Font = new Font("微软雅黑", 12F);
            lblPageInfo.Appearance.ForeColor = TextMute;
            lblPageInfo.Appearance.Options.UseFont = true;
            lblPageInfo.Appearance.Options.UseForeColor = true;
            lblPageInfo.Appearance.Options.UseTextOptions = true;
            lblPageInfo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        }

        private void StyleGrid()
        {
            gridControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            gridControl1.LookAndFeel.Style = LookAndFeelStyle.Flat;
            gridControl1.BackColor = PanelBg;

            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ColumnAutoWidth = true;
            gridView1.OptionsView.EnableAppearanceEvenRow = true;
            gridView1.OptionsView.ShowIndicator = false;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView1.OptionsSelection.MultiSelect = true;
            gridView1.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;
            gridView1.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DefaultBoolean.False;
            gridView1.OptionsSelection.ShowCheckBoxSelectorInGroupRow = DefaultBoolean.False;
            gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridView1.RowHeight = 36;

            gridView1.Appearance.Row.Font = new Font("微软雅黑", 12F);
            gridView1.Appearance.Row.ForeColor = TextMain;
            gridView1.Appearance.Row.Options.UseFont = true;
            gridView1.Appearance.Row.Options.UseForeColor = true;

            gridView1.Appearance.EvenRow.BackColor = GridAlt;
            gridView1.Appearance.EvenRow.Options.UseBackColor = true;

            gridView1.Appearance.FocusedRow.BackColor = GridSelected;
            gridView1.Appearance.FocusedRow.ForeColor = TextMain;
            gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            gridView1.Appearance.FocusedRow.Options.UseForeColor = true;

            gridView1.Appearance.SelectedRow.BackColor = GridSelected;
            gridView1.Appearance.SelectedRow.ForeColor = TextMain;
            gridView1.Appearance.SelectedRow.Options.UseBackColor = true;
            gridView1.Appearance.SelectedRow.Options.UseForeColor = true;

            gridView1.Appearance.HeaderPanel.BackColor = GridHeader;
            gridView1.Appearance.HeaderPanel.ForeColor = TextLabel;
            gridView1.Appearance.HeaderPanel.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            gridView1.Appearance.HeaderPanel.Options.UseForeColor = true;
            gridView1.Appearance.HeaderPanel.Options.UseFont = true;

            gridView1.CustomDrawColumnHeader -= gridView1_CustomDrawColumnHeader;
            gridView1.CustomDrawColumnHeader += gridView1_CustomDrawColumnHeader;
            ClearCheckBoxSelectorCaption();
        }

        private void ClearCheckBoxSelectorCaption()
        {
            var col = gridView1.Columns.ColumnByFieldName(GridView.CheckBoxSelectorColumnName);
            if (col == null)
                return;
            col.Caption = string.Empty;
            col.CustomizationCaption = string.Empty;
            col.OptionsColumn.ShowCaption = false;
        }

        private void gridView1_CustomDrawColumnHeader(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            if (e.Column == null || e.Column.FieldName != GridView.CheckBoxSelectorColumnName)
                return;

            e.Info.Caption = string.Empty;
        }

        private void UcContainer_Load(object sender, EventArgs e)
        {
            dtDate.DateTime = DateTime.Now;
            txtRptQty.Text = "1";

            try
            {
                var templates = PrintTemplateService.GetByDataSource(PrintTemplateCatalog.DataSourceWorkOrder);
                LabelLookupHelper.BindTemplateLookUp(
                    cbxLabelTemplate,
                    templates,
                    LabelTemplatePreferenceStore.GetLastContainerTemplateId());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "加载打印模板", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LabelLookupHelper.BindTemplateLookUp(cbxLabelTemplate, new System.Collections.Generic.List<PrintTemplateDto>());
            }

            try
            {
                LabelLookupHelper.BindAreaLookUp(cbxArea, FactoryModelService.GetAreas(), includeAll: false);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "加载车间", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LabelLookupHelper.BindAreaLookUp(cbxArea, null, includeAll: false);
            }

            cbxArea.Properties.AllowNullInput = DefaultBoolean.False;

            SetupGridColumns();
            SetupCustomFieldsUi();
            gridView1.SelectionChanged += gridView1_SelectionChanged;
            gridView1.CustomColumnDisplayText += gridView1_CustomColumnDisplayText;
            cbxLabelTemplate.EditValueChanged += cbxLabelTemplate_EditValueChanged;
            UpdatePagerUi();
            SearchWorkOrders(resetPage: true);
            ReloadCustomFieldsFromSelectedTemplate();
        }

        private void SetupCustomFieldsUi()
        {
            _customFields = LabelCustomFieldPrintHelper.CreateBindingList();
            _gridCustomFields = new GridControl();
            _viewCustomFields = new GridView(_gridCustomFields);
            LabelCustomFieldPrintHelper.SetupGrid(_gridCustomFields, _viewCustomFields, _customFields);
            _itemCustomFields = LabelCustomFieldPrintHelper.AttachToPrintGroup(
                layoutControl1,
                layoutGroupPrint,
                lblLabelTemplate,
                _gridCustomFields);
        }

        private void cbxLabelTemplate_EditValueChanged(object sender, EventArgs e)
        {
            if (TryGetSelectedTemplateId(out int templateId))
                LabelTemplatePreferenceStore.SetLastContainerTemplateId(templateId);
            ReloadCustomFieldsFromSelectedTemplate();
        }

        private void ReloadCustomFieldsFromSelectedTemplate()
        {
            try
            {
                int? templateId = null;
                if (TryGetSelectedTemplateId(out int id))
                    templateId = id;

                LabelCustomFieldPrintHelper.ReloadFromTemplate(_customFields, templateId);
                LabelCustomFieldPrintHelper.ApplyVisibility(_itemCustomFields, _customFields, _viewCustomFields);
            }
            catch (Exception ex)
            {
                _customFields?.Clear();
                LabelCustomFieldPrintHelper.ApplyVisibility(_itemCustomFields, _customFields, _viewCustomFields);
                XtraMessageBox.Show(this, ex.Message, "加载自定义字段", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool TryGetSelectedTemplateId(out int templateId)
        {
            templateId = 0;
            if (cbxLabelTemplate.EditValue == null)
                return false;
            try
            {
                templateId = Convert.ToInt32(cbxLabelTemplate.EditValue);
                return templateId > 0;
            }
            catch
            {
                return false;
            }
        }

        private void SetupGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.MfgOrderNo), "ERP工单号");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.ProductCode), "产品编码");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.ProductName), "产品名称");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.Qty), "数量");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.CpltQty), "报工数量");

            foreach (GridColumn col in gridView1.Columns)
            {
                bool fullDisplay = FullDisplayFields.Contains(col.FieldName);
                col.AppearanceCell.TextOptions.Trimming = fullDisplay ? Trimming.None : Trimming.EllipsisCharacter;
                col.AppearanceCell.Options.UseTextOptions = true;
                col.AppearanceHeader.TextOptions.Trimming = fullDisplay ? Trimming.None : Trimming.EllipsisCharacter;
                col.AppearanceHeader.Options.UseTextOptions = true;
            }

            ClearCheckBoxSelectorCaption();
        }

        private void ApplyColumnLayout()
        {
            foreach (GridColumn col in gridView1.Columns)
                col.OptionsColumn.FixedWidth = false;

            gridView1.BestFitColumns();

            foreach (var field in FullDisplayFields)
            {
                var col = gridView1.Columns[field];
                if (col == null)
                    continue;

                col.BestFit();
                int minWidth = GetFullDisplayMinWidth(field);
                if (col.Width < minWidth)
                    col.Width = minWidth;
                col.OptionsColumn.FixedWidth = true;
            }

            ApplyFlexibleColumnPriority();
        }

        private void ApplyFlexibleColumnPriority()
        {
            // ColumnAutoWidth 会按当前 Width 比例瓜分剩余空间
            for (int i = 0; i < FlexibleWidthFields.Length && i < FlexibleWidthWeights.Length; i++)
            {
                var col = gridView1.Columns[FlexibleWidthFields[i]];
                if (col == null || !col.Visible)
                    continue;

                col.Width = Math.Max(72, FlexibleWidthWeights[i] * 80);
                col.OptionsColumn.FixedWidth = false;
            }
        }

        private static int GetFullDisplayMinWidth(string fieldName)
        {
            if (fieldName == nameof(WorkOrderDto.Qty)) return 64;
            if (fieldName == nameof(WorkOrderDto.CpltQty)) return 72;
            if (fieldName == nameof(WorkOrderDto.MfgOrderNo)) return 120;
            if (fieldName == nameof(WorkOrderDto.ProductCode)) return 110;
            return 60;
        }

        private void gridView1_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Value == null)
                return;

            if (e.Column.FieldName == nameof(WorkOrderDto.Qty)
                || e.Column.FieldName == nameof(WorkOrderDto.CpltQty))
            {
                if (e.Value is decimal dec)
                    e.DisplayText = dec.ToString("G29");
                else if (decimal.TryParse(e.Value.ToString(), out var parsed))
                    e.DisplayText = parsed.ToString("G29");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!EnsureAreaSelected())
                return;
            SearchWorkOrders(resetPage: true);
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_pageIndex <= 1)
                return;
            if (!EnsureAreaSelected())
                return;
            _pageIndex--;
            SearchWorkOrders(resetPage: false);
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_pageCount > 0 && _pageIndex >= _pageCount)
                return;
            if (!EnsureAreaSelected())
                return;
            _pageIndex++;
            SearchWorkOrders(resetPage: false);
        }

        private bool EnsureAreaSelected()
        {
            if (GetSelectedAreaId().HasValue)
                return true;

            XtraMessageBox.Show(this, "请选择车间。", "查询工单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cbxArea.Focus();
            return false;
        }

        private void SearchWorkOrders(bool resetPage)
        {
            if (resetPage)
                _pageIndex = 1;

            var areaId = GetSelectedAreaId();
            if (!areaId.HasValue)
            {
                _loadingRow = true;
                try
                {
                    gridControl1.DataSource = new System.Collections.Generic.List<WorkOrderDto>();
                    gridView1.ClearSelection();
                    ClearPrintOrderInfo();
                }
                finally
                {
                    _loadingRow = false;
                }
                UpdatePagerUi(0);
                return;
            }

            try
            {
                var result = WorkOrderService.Search(
                    areaId,
                    string.Empty,
                    txtFilterMfgOrderNo.Text,
                    string.Empty,
                    txtFilterProductCode.Text,
                    _pageIndex,
                    PageSize);

                _pageIndex = result.PageNumber > 0 ? result.PageNumber : _pageIndex;
                _pageCount = result.PageCount;
                if (_pageCount <= 0 && result.TotalCount > 0)
                    _pageCount = (result.TotalCount + PageSize - 1) / PageSize;

                _loadingRow = true;
                try
                {
                    gridControl1.DataSource = result.Collection ?? new System.Collections.Generic.List<WorkOrderDto>();
                    gridView1.ClearSelection();
                    ClearPrintOrderInfo();
                }
                finally
                {
                    _loadingRow = false;
                }

                ApplyColumnLayout();
                UpdatePagerUi(result.TotalCount);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "查询工单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdatePagerUi(int totalCount = 0)
        {
            var page = _pageCount <= 0 ? 0 : _pageIndex;
            var pages = _pageCount;
            lblPageInfo.Text = string.Format("第 {0} / {1} 页，共 {2} 条", page, pages, totalCount);
            btnPrevPage.Enabled = _pageIndex > 1;
            btnNextPage.Enabled = _pageCount > 0 && _pageIndex < _pageCount;
        }

        private void gridView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_loadingRow || _syncingSelection)
                return;

            var selected = gridView1.GetSelectedRows();
            if (selected.Length > 1)
            {
                _syncingSelection = true;
                try
                {
                    int keep = selected[selected.Length - 1];
                    if (e.Action == CollectionChangeAction.Add && e.ControllerRow >= 0)
                        keep = e.ControllerRow;
                    gridView1.ClearSelection();
                    gridView1.SelectRow(keep);
                }
                finally
                {
                    _syncingSelection = false;
                }
                selected = gridView1.GetSelectedRows();
            }

            if (selected.Length == 1 && gridView1.GetRow(selected[0]) is WorkOrderDto wo)
                ApplyWorkOrder(wo);
            else
                ClearPrintOrderInfo();
        }

        private void ApplyWorkOrder(WorkOrderDto wo)
        {
            _loadingRow = true;
            try
            {
                txtPrintMfgOrderNo.Text = wo.MfgOrderNo;
                txtWoNo.Text = wo.WorkOrderNo;
                txtInvCode.Text = wo.ProductCode;
                txtProductName.Text = wo.ProductName;
                txtQty1.Text = wo.Qty.ToString("G29");
                txtCpltQty.Text = wo.CpltQty.ToString("G29");
                dtDate.DateTime = wo.WorkOrderDate == default ? DateTime.Now : wo.WorkOrderDate;
            }
            finally
            {
                _loadingRow = false;
            }
        }

        private void ClearPrintOrderInfo()
        {
            txtPrintMfgOrderNo.Text = string.Empty;
            txtWoNo.Text = string.Empty;
            txtInvCode.Text = string.Empty;
            txtProductName.Text = string.Empty;
            txtQty1.Text = string.Empty;
            txtCpltQty.Text = string.Empty;
            dtDate.DateTime = DateTime.Now;
        }

        private WorkOrderDto GetCheckedWorkOrder()
        {
            var rows = gridView1.GetSelectedRows();
            if (rows == null || rows.Length == 0)
                return null;
            return gridView1.GetRow(rows[0]) as WorkOrderDto;
        }

        private void btnPreview_Click(object sender, EventArgs e) => PreviewReport();

        private void btnPrint_Click(object sender, EventArgs e) => PrintReport();

        private void PreviewReport()
        {
            try
            {
                var report = BuildReport();
                if (report == null) return;
                report.CreateDocument();
                using (var tool = new ReportPrintTool(report))
                    tool.ShowRibbonPreviewDialog();
            }
            catch (Exception ex)
            {
                FormMsg.Warn(this, ex.Message, "预览失败");
            }
        }

        private void PrintReport()
        {
            try
            {
                var order = GetCheckedWorkOrder();
                if (order == null || order.WorkOrderId <= 0)
                {
                    FormMsg.Warn(this, "请先在列表中勾选工单，以便记录打印历史。", "还差一点");
                    return;
                }

                if (!LabelPrintPageHelper.TryGetSelectedTemplate(this, cbxLabelTemplate.EditValue, out int printTemplateId))
                    return;

                var report = BuildReport();
                if (report == null) return;
                report.CreateDocument();
                using (var printDialog = new PrintDialog())
                {
                    printDialog.UseEXDialog = true;
                    if (printDialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    report.PrintingSystem.PageSettings.PrinterName = printDialog.PrinterSettings.PrinterName;
                    report.Print();
                }

                var pageCount = report.Pages.Count > 0 ? report.Pages.Count : 1;
                try
                {
                    var dynamicFields = LabelCustomFieldPrintHelper.SerializeDynamicFields(
                        LabelCustomFieldPrintHelper.CollectValues(_viewCustomFields, _customFields));
                    PrintHistoryService.Create(
                        printTemplateId,
                        OrderTypeCodes.WorkOrder,
                        order.WorkOrderId,
                        pageCount,
                        dynamicFields);
                }
                catch (Exception ex)
                {
                    FormMsg.Warn(this, "标签已打印，但打印记录提交失败：\n" + ex.Message, "打印记录");
                }
            }
            catch (Exception ex)
            {
                FormMsg.Warn(this, ex.Message, "打印失败");
            }
        }

        private XtraReport BuildReport()
        {
            if (!LabelPrintPageHelper.TryGetSelectedTemplate(this, cbxLabelTemplate.EditValue, out int printTemplateId))
                return null;
            if (!LabelPrintPageHelper.TryGetLabelCount(this, txtRptQty.Text, out int labelCount))
                return null;

            var dto = LabelPrintPageHelper.BuildContainerWorkOrder(
                txtPrintMfgOrderNo.Text,
                txtWoNo.Text,
                txtInvCode.Text,
                txtProductName.Text,
                txtQty1.Text,
                txtCpltQty.Text,
                dtDate.DateTime);

            var selected = GetCheckedWorkOrder();
            if (selected != null)
            {
                dto.ProductModelNo = selected.ProductModelNo;
                dto.Memo = selected.Memo;
                dto.OpUserName = selected.OpUserName;
                dto.CavityQty = selected.CavityQty;
            }

            return LabelPrintPageHelper.LoadPrintReport(
                printTemplateId,
                dto,
                labelCount,
                LabelCustomFieldPrintHelper.CollectValues(_viewCustomFields, _customFields));
        }

        private int? GetSelectedAreaId()
        {
            if (cbxArea.EditValue == null)
                return null;
            if (int.TryParse(cbxArea.EditValue.ToString(), out var areaId) && areaId > 0)
                return areaId;
            return null;
        }
    }
}
