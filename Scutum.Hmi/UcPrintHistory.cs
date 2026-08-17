using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class UcPrintHistory : XtraUserControl
    {
        private const int PageSize = 20;

        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color AccentPressed = Color.FromArgb(200, 28, 42);
        private static readonly Color ContentBg = Color.FromArgb(252, 252, 254);
        private static readonly Color PanelBg = Color.FromArgb(255, 255, 255);
        private static readonly Color InputBg = Color.FromArgb(241, 243, 248);
        private static readonly Color InputFocus = Color.FromArgb(255, 236, 238);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextLabel = Color.FromArgb(70, 76, 90);
        private static readonly Color TextMute = Color.FromArgb(128, 136, 152);
        private static readonly Color GridAlt = Color.FromArgb(248, 249, 252);
        private static readonly Color GridHeader = Color.FromArgb(245, 246, 250);
        private static readonly Color SecondaryBtnBg = Color.FromArgb(241, 243, 248);

        private int _pageIndex = 1;
        private int _pageCount;

        public UcPrintHistory()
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
            StyleLayoutItemLabels();

            StyleTextEdit(txtOrderNo);
            StyleTextEdit(txtFilterProductCode);
            StyleLookUp(cbxArea);
            StyleDateEdit(dtPrintedFrom);
            StyleDateEdit(dtPrintedTo);
            StylePrimaryButton(btnSearch);
            StyleSecondaryButton(btnPrevPage);
            StyleSecondaryButton(btnNextPage);
            StylePagerLabel();
            StyleGrid();
        }

        private void StyleLayoutGroup(LayoutControlGroup group)
        {
            group.AppearanceGroup.BackColor = PanelBg;
            group.AppearanceGroup.Options.UseBackColor = true;
            group.AppearanceGroup.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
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

                layoutItem.AppearanceItemCaption.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                layoutItem.AppearanceItemCaption.ForeColor = TextLabel;
                layoutItem.AppearanceItemCaption.Options.UseFont = true;
                layoutItem.AppearanceItemCaption.Options.UseForeColor = true;
            }
        }

        private void StyleTextEdit(TextEdit edit)
        {
            edit.Properties.Appearance.BackColor = InputBg;
            edit.Properties.Appearance.ForeColor = TextMain;
            edit.Properties.Appearance.Font = new Font("微软雅黑", 10F);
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
            edit.Properties.AllowNullInput = DefaultBoolean.True;
            edit.Properties.NullText = string.Empty;
            edit.EditValue = null;

            var font = new Font("微软雅黑", 10F);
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

        private void StyleLookUp(LookUpEdit edit)
        {
            StyleTextEdit(edit);
            var font = new Font("微软雅黑", 10F);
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

        private void StyleCalendarPart(AppearanceObject appearance, Font font)
        {
            appearance.Font = font;
            appearance.ForeColor = TextMain;
            appearance.Options.UseFont = true;
            appearance.Options.UseForeColor = true;
        }

        private void StylePrimaryButton(SimpleButton button)
        {
            button.ImageOptions.Image = null;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = Accent;
            button.Appearance.ForeColor = Color.White;
            button.Appearance.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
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
            button.Appearance.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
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

        private void StylePagerLabel()
        {
            lblPageInfo.Appearance.Font = new Font("微软雅黑", 9F);
            lblPageInfo.Appearance.ForeColor = TextMute;
            lblPageInfo.Appearance.Options.UseFont = true;
            lblPageInfo.Appearance.Options.UseForeColor = true;
            lblPageInfo.Appearance.Options.UseTextOptions = true;
            lblPageInfo.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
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
            gridView1.OptionsDetail.EnableMasterViewMode = false;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView1.FocusRectStyle = DrawFocusRectStyle.None;
            gridView1.RowHeight = 40;
            gridView1.OptionsBehavior.Editable = false;

            gridView1.Appearance.Row.Font = new Font("微软雅黑", 10F);
            gridView1.Appearance.Row.ForeColor = TextMain;
            gridView1.Appearance.Row.Options.UseFont = true;
            gridView1.Appearance.Row.Options.UseForeColor = true;

            gridView1.Appearance.EvenRow.BackColor = GridAlt;
            gridView1.Appearance.EvenRow.Options.UseBackColor = true;

            gridView1.Appearance.FocusedRow.BackColor = InputFocus;
            gridView1.Appearance.FocusedRow.ForeColor = TextMain;
            gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            gridView1.Appearance.FocusedRow.Options.UseForeColor = true;

            gridView1.Appearance.SelectedRow.BackColor = InputFocus;
            gridView1.Appearance.SelectedRow.ForeColor = TextMain;
            gridView1.Appearance.SelectedRow.Options.UseBackColor = true;
            gridView1.Appearance.SelectedRow.Options.UseForeColor = true;

            gridView1.Appearance.HeaderPanel.BackColor = GridHeader;
            gridView1.Appearance.HeaderPanel.ForeColor = TextLabel;
            gridView1.Appearance.HeaderPanel.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            gridView1.Appearance.HeaderPanel.Options.UseForeColor = true;
            gridView1.Appearance.HeaderPanel.Options.UseFont = true;
        }

        private void UcPrintHistory_Load(object sender, EventArgs e)
        {
            try
            {
                LabelLookupHelper.BindAreaLookUp(cbxArea, FactoryModelService.GetAreas(), includeAll: true);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "加载车间", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LabelLookupHelper.BindAreaLookUp(cbxArea, null, includeAll: true);
            }

            SetupGridColumns();
            SearchHistory(resetPage: true);
        }

        private void SetupGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.MfgOrderNo), "ERP工单号");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.AreaName), "车间");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.ProductCode), "产品编码");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.OrderTypeName), "单据类型");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PrintTemplateName), "打印模板");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PageCount), "页数");
            var printedAt = gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PrintedAt), "打印时间");
            printedAt.DisplayFormat.FormatType = FormatType.DateTime;
            printedAt.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm:ss";
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PrintedByName), "打印人");

            foreach (GridColumn col in gridView1.Columns)
            {
                col.OptionsColumn.AllowEdit = false;
                col.OptionsColumn.AllowFocus = false;
                col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near;
                col.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => SearchHistory(resetPage: true);

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_pageIndex <= 1)
                return;
            _pageIndex--;
            SearchHistory(resetPage: false);
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_pageCount > 0 && _pageIndex >= _pageCount)
                return;
            _pageIndex++;
            SearchHistory(resetPage: false);
        }

        private void SearchHistory(bool resetPage)
        {
            if (resetPage)
                _pageIndex = 1;

            try
            {
                var result = PrintHistoryService.Search(
                    txtOrderNo.Text,
                    GetSelectedAreaId(),
                    txtFilterProductCode.Text,
                    GetDateOrNull(dtPrintedFrom),
                    GetDateOrNull(dtPrintedTo),
                    _pageIndex,
                    PageSize);

                _pageIndex = result.PageNumber > 0 ? result.PageNumber : _pageIndex;
                _pageCount = result.PageCount;
                if (_pageCount <= 0 && result.TotalCount > 0)
                    _pageCount = (result.TotalCount + PageSize - 1) / PageSize;

                gridControl1.DataSource = result.Collection ?? new List<PrintHistoryDto>();
                UpdatePagerUi(result.TotalCount);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "查询打印记录", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static DateTime? GetDateOrNull(DateEdit edit)
        {
            if (edit.EditValue == null || edit.EditValue == DBNull.Value)
                return null;
            var value = edit.DateTime;
            if (value == DateTime.MinValue)
                return null;
            return value;
        }

        private int? GetSelectedAreaId()
        {
            if (cbxArea.EditValue == null)
                return null;
            if (int.TryParse(cbxArea.EditValue.ToString(), out var areaId) && areaId > 0)
                return areaId;
            return null;
        }

        private void UpdatePagerUi(int totalCount = 0)
        {
            var page = _pageCount <= 0 ? 0 : _pageIndex;
            var pages = _pageCount;
            lblPageInfo.Text = string.Format("第 {0} / {1} 页，共 {2} 条", page, pages, totalCount);
            btnPrevPage.Enabled = _pageIndex > 1;
            btnNextPage.Enabled = _pageCount > 0 && _pageIndex < _pageCount;
        }
    }
}
