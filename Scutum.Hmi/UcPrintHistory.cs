using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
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

        private static readonly (string Field, int Percent)[] ColumnWidthPercents =
        {
            (nameof(PrintHistoryDto.MfgOrderNo), 10),
            (nameof(PrintHistoryDto.AreaName), 10),
            (nameof(PrintHistoryDto.ProductCode), 15),
            (nameof(PrintHistoryDto.OrderTypeName), 8),
            (nameof(PrintHistoryDto.PrintTemplateName), 15),
            (nameof(PrintHistoryDto.DynamicFields), 22),
            (nameof(PrintHistoryDto.PageCount), 5),
            (nameof(PrintHistoryDto.PrintedAt), 12),
            (nameof(PrintHistoryDto.PrintedByName), 8),
        };

        private void StyleGrid()
        {
            gridControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            gridControl1.LookAndFeel.Style = LookAndFeelStyle.Flat;
            gridControl1.BackColor = PanelBg;

            gridView1.OptionsView.ShowGroupPanel = false;
            // 关闭自动均分，改由 ApplyColumnWidthPercents 按百分比写像素宽度
            gridView1.OptionsView.ColumnAutoWidth = false;
            gridView1.OptionsView.RowAutoHeight = true;
            gridView1.OptionsView.EnableAppearanceEvenRow = true;
            gridView1.OptionsView.ShowIndicator = false;
            gridView1.OptionsDetail.EnableMasterViewMode = false;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView1.FocusRectStyle = DrawFocusRectStyle.None;
            gridView1.OptionsBehavior.Editable = false;
            gridView1.HorzScrollVisibility = ScrollVisibility.Never;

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

            gridControl1.SizeChanged -= gridControl1_SizeChanged;
            gridControl1.SizeChanged += gridControl1_SizeChanged;

            SetupDynamicFieldsToolTip();
            gridView1.DoubleClick -= gridView1_DoubleClick;
            gridView1.DoubleClick += gridView1_DoubleClick;
        }

        private void SetupDynamicFieldsToolTip()
        {
            var tip = gridControl1.ToolTipController;
            if (tip == null)
            {
                tip = new ToolTipController
                {
                    AutoPopDelay = 20000,
                    InitialDelay = 400,
                    ReshowDelay = 100,
                    ToolTipType = ToolTipType.SuperTip,
                    AllowHtmlText = false,
                };
                gridControl1.ToolTipController = tip;
            }

            tip.GetActiveObjectInfo -= tip_GetActiveObjectInfo;
            tip.GetActiveObjectInfo += tip_GetActiveObjectInfo;
        }

        private void tip_GetActiveObjectInfo(object sender, ToolTipControllerGetActiveObjectInfoEventArgs e)
        {
            if (e.SelectedControl != gridControl1)
                return;

            var hit = gridView1.CalcHitInfo(e.ControlMousePosition);
            if (!hit.InRowCell || hit.Column == null
                || hit.Column.FieldName != nameof(PrintHistoryDto.DynamicFields))
                return;

            var raw = gridView1.GetRowCellValue(hit.RowHandle, hit.Column) as string;
            var text = LabelCustomFieldPrintHelper.FormatDynamicFieldsForDisplay(raw);
            if (string.IsNullOrWhiteSpace(text))
                return;

            var key = string.Format("df-{0}-{1}", hit.RowHandle, hit.Column.FieldName);
            if (e.Info != null && Equals(e.Info.Object, key))
                return;

            var info = new ToolTipControlInfo(key, text)
            {
                ToolTipType = ToolTipType.SuperTip,
            };
            var superTip = new SuperToolTip();
            var title = new ToolTipTitleItem { Text = "动态字段（完整内容）" };
            var body = new ToolTipItem
            {
                Text = text,
                MaxWidth = 420,
            };
            body.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            body.Appearance.Options.UseTextOptions = true;
            superTip.Items.Add(title);
            superTip.Items.Add(body);
            info.SuperTip = superTip;
            e.Info = info;
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            var hit = gridView1.CalcHitInfo(gridControl1.PointToClient(Control.MousePosition));
            if (!hit.InRowCell || hit.Column == null
                || hit.Column.FieldName != nameof(PrintHistoryDto.DynamicFields))
                return;

            var raw = gridView1.GetRowCellValue(hit.RowHandle, hit.Column) as string;
            ShowDynamicFieldsDetail(raw);
        }

        private void ShowDynamicFieldsDetail(string rawJson)
        {
            var display = LabelCustomFieldPrintHelper.FormatDynamicFieldsForDisplay(rawJson);
            if (string.IsNullOrWhiteSpace(display) && string.IsNullOrWhiteSpace(rawJson))
            {
                FormMsg.Info(this, "本条打印记录没有动态字段。", "动态字段");
                return;
            }

            using (var form = new XtraForm())
            {
                form.Text = "动态字段详情";
                form.StartPosition = FormStartPosition.CenterParent;
                form.MinimizeBox = false;
                form.MaximizeBox = true;
                form.ShowInTaskbar = false;
                form.Size = new Size(560, 420);
                form.MinimumSize = new Size(420, 300);
                form.Font = new Font("微软雅黑", 10F);
                form.LookAndFeel.UseDefaultLookAndFeel = false;
                form.LookAndFeel.Style = LookAndFeelStyle.Flat;
                form.Appearance.BackColor = ContentBg;
                form.Appearance.Options.UseBackColor = true;

                var memo = new MemoEdit
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                };
                memo.Properties.ScrollBars = ScrollBars.Both;
                memo.Properties.WordWrap = true;
                memo.Properties.Appearance.Font = new Font("微软雅黑", 10F);
                memo.Properties.Appearance.ForeColor = TextMain;
                memo.Properties.Appearance.BackColor = PanelBg;
                memo.Properties.Appearance.Options.UseFont = true;
                memo.Properties.Appearance.Options.UseForeColor = true;
                memo.Properties.Appearance.Options.UseBackColor = true;
                memo.Properties.BorderStyle = BorderStyles.NoBorder;

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("【可读内容】");
                sb.AppendLine(string.IsNullOrWhiteSpace(display) ? "（无）" : display);
                sb.AppendLine();
                sb.AppendLine("【原始 JSON】");
                sb.Append(string.IsNullOrWhiteSpace(rawJson) ? "（无）" : rawJson.Trim());
                memo.Text = sb.ToString();

                var btnClose = new SimpleButton
                {
                    Text = "关闭",
                    Dock = DockStyle.Bottom,
                    Height = 40,
                    DialogResult = DialogResult.OK,
                    Cursor = Cursors.Hand,
                };
                StylePrimaryButton(btnClose);

                form.Controls.Add(btnClose);
                form.Controls.Add(memo);
                form.AcceptButton = btnClose;
                form.CancelButton = btnClose;
                form.ShowDialog(this);
            }
        }

        private void gridControl1_SizeChanged(object sender, EventArgs e) => ApplyColumnWidthPercents();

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
            BeginInvoke(new Action(ApplyColumnWidthPercents));
        }

        private void SetupGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.MfgOrderNo), "ERP工单号");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.AreaName), "车间");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.ProductCode), "产品编码");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.OrderTypeName), "单据类型");
            var colPrintTemplateName = gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PrintTemplateName), "打印模板");
            var colDynamicFields = gridView1.Columns.AddVisible(nameof(PrintHistoryDto.DynamicFields), "动态字段");
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PageCount), "页数");
            var printedAt = gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PrintedAt), "打印时间");
            printedAt.DisplayFormat.FormatType = FormatType.DateTime;
            printedAt.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm:ss";
            gridView1.Columns.AddVisible(nameof(PrintHistoryDto.PrintedByName), "打印人");

            EnableCellWordWrap(colDynamicFields);
            EnableCellWordWrap(colPrintTemplateName);

            foreach (GridColumn col in gridView1.Columns)
            {
                col.OptionsColumn.AllowEdit = false;
                col.OptionsColumn.AllowFocus = false;
                col.OptionsColumn.FixedWidth = true;
                col.MinWidth = 1;
                col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near;
                col.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near;
            }

            // 动态字段允许聚焦，便于双击打开详情
            colDynamicFields.OptionsColumn.AllowFocus = true;
            colDynamicFields.ToolTip = "悬停查看全文，双击打开详情";

            gridView1.CustomColumnDisplayText -= gridView1_CustomColumnDisplayText;
            gridView1.CustomColumnDisplayText += gridView1_CustomColumnDisplayText;
            ApplyColumnWidthPercents();
        }

        private void ApplyColumnWidthPercents()
        {
            if (gridView1.Columns.Count == 0)
                return;

            int totalWidth = gridView1.ViewRect.Width;
            if (totalWidth <= 10)
                totalWidth = gridControl1.ClientSize.Width;
            if (totalWidth <= 10)
                return;

            int percentSum = 0;
            foreach (var item in ColumnWidthPercents)
                percentSum += item.Percent;
            if (percentSum <= 0)
                return;

            int assigned = 0;
            for (int i = 0; i < ColumnWidthPercents.Length; i++)
            {
                var item = ColumnWidthPercents[i];
                var col = gridView1.Columns[item.Field];
                if (col == null || !col.Visible)
                    continue;

                int width;
                if (i == ColumnWidthPercents.Length - 1)
                    width = Math.Max(1, totalWidth - assigned);
                else
                    width = Math.Max(1, totalWidth * item.Percent / percentSum);

                col.Width = width;
                assigned += width;
            }
        }

        private static void EnableCellWordWrap(GridColumn column)
        {
            column.AppearanceCell.TextOptions.WordWrap = WordWrap.Wrap;
            column.AppearanceCell.TextOptions.VAlignment = VertAlignment.Center;
            column.AppearanceCell.Options.UseTextOptions = true;
        }

        private void gridView1_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == null || e.Column.FieldName != nameof(PrintHistoryDto.DynamicFields))
                return;

            e.DisplayText = LabelCustomFieldPrintHelper.FormatDynamicFieldsForDisplay(e.Value as string);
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
