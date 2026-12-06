using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Newtonsoft.Json;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    /// <summary>
    /// 打印页自定义字段：界面编辑值用于当次打印，并在提交打印记录时以 JSON 快照落库。
    /// </summary>
    public class LabelCustomFieldPrintValue
    {
        public string FieldName { get; set; }
        public string Value { get; set; }
    }

    public static class LabelCustomFieldPrintHelper
    {
        private const int DynamicFieldsMaxLength = 500;

        private static readonly Color PanelBg = Color.FromArgb(255, 255, 255);
        private static readonly Color InputBg = Color.FromArgb(241, 243, 248);
        private static readonly Color InputFocus = Color.FromArgb(255, 236, 238);
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextLabel = Color.FromArgb(70, 76, 90);
        private static readonly Color GridAlt = Color.FromArgb(248, 249, 252);
        private static readonly Color GridHeader = Color.FromArgb(245, 246, 250);

        public static BindingList<LabelCustomFieldPrintValue> CreateBindingList()
        {
            return new BindingList<LabelCustomFieldPrintValue>();
        }

        public static void SetupGrid(GridControl grid, GridView view, BindingList<LabelCustomFieldPrintValue> data)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            if (view == null) throw new ArgumentNullException(nameof(view));

            grid.MainView = view;
            if (!grid.ViewCollection.Contains(view))
                grid.ViewCollection.Add(view);
            grid.DataSource = data;

            grid.LookAndFeel.UseDefaultLookAndFeel = false;
            grid.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            grid.BackColor = PanelBg;

            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ColumnAutoWidth = true;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsBehavior.Editable = true;
            view.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            view.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            view.OptionsCustomization.AllowSort = false;
            view.OptionsCustomization.AllowGroup = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = true;
            view.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
            view.HorzScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
            view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            view.RowHeight = 32;
            view.ColumnPanelRowHeight = 30;

            view.Appearance.Row.Font = new Font("微软雅黑", 12F);
            view.Appearance.Row.ForeColor = TextMain;
            view.Appearance.Row.Options.UseFont = true;
            view.Appearance.Row.Options.UseForeColor = true;

            view.Appearance.EvenRow.BackColor = GridAlt;
            view.Appearance.EvenRow.Options.UseBackColor = true;

            view.Appearance.FocusedRow.BackColor = InputFocus;
            view.Appearance.FocusedRow.ForeColor = TextMain;
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;

            view.Appearance.SelectedRow.BackColor = InputFocus;
            view.Appearance.SelectedRow.ForeColor = TextMain;
            view.Appearance.SelectedRow.Options.UseBackColor = true;
            view.Appearance.SelectedRow.Options.UseForeColor = true;

            view.Appearance.HeaderPanel.BackColor = GridHeader;
            view.Appearance.HeaderPanel.ForeColor = TextLabel;
            view.Appearance.HeaderPanel.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            view.Appearance.HeaderPanel.Options.UseBackColor = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.Appearance.HeaderPanel.Options.UseFont = true;

            view.Appearance.FocusedCell.BackColor = InputFocus;
            view.Appearance.FocusedCell.ForeColor = TextMain;
            view.Appearance.FocusedCell.Options.UseBackColor = true;
            view.Appearance.FocusedCell.Options.UseForeColor = true;

            view.Columns.Clear();
            var colName = view.Columns.AddVisible(nameof(LabelCustomFieldPrintValue.FieldName), "字段");
            colName.OptionsColumn.AllowEdit = false;
            colName.OptionsColumn.ReadOnly = true;
            colName.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            colName.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            colName.AppearanceCell.BackColor = InputBg;
            colName.AppearanceCell.Options.UseBackColor = true;
            colName.Width = 90;

            var colValue = view.Columns.AddVisible(nameof(LabelCustomFieldPrintValue.Value), "值");
            colValue.OptionsColumn.AllowEdit = true;
            colValue.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            colValue.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            colValue.Width = 120;
            view.ClearSorting();

            var valueEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            valueEdit.LookAndFeel.UseDefaultLookAndFeel = false;
            valueEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            valueEdit.Appearance.BackColor = InputBg;
            valueEdit.Appearance.ForeColor = TextMain;
            valueEdit.Appearance.Font = new Font("微软雅黑", 12F);
            valueEdit.Appearance.Options.UseBackColor = true;
            valueEdit.Appearance.Options.UseForeColor = true;
            valueEdit.Appearance.Options.UseFont = true;
            valueEdit.AppearanceFocused.BackColor = InputFocus;
            valueEdit.AppearanceFocused.BorderColor = Accent;
            valueEdit.AppearanceFocused.Options.UseBackColor = true;
            valueEdit.AppearanceFocused.Options.UseBorderColor = true;
            valueEdit.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            valueEdit.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            grid.RepositoryItems.Add(valueEdit);
            colValue.ColumnEdit = valueEdit;
        }

        public static LayoutControlItem AttachToPrintGroup(
            LayoutControl layout,
            LayoutControlGroup printGroup,
            BaseLayoutItem insertAfter,
            GridControl grid)
        {
            if (layout == null) throw new ArgumentNullException(nameof(layout));
            if (printGroup == null) throw new ArgumentNullException(nameof(printGroup));
            if (insertAfter == null) throw new ArgumentNullException(nameof(insertAfter));
            if (grid == null) throw new ArgumentNullException(nameof(grid));

            if (!layout.Controls.Contains(grid))
                layout.Controls.Add(grid);

            var item = printGroup.AddItem("自定义字段", grid);
            item.TextLocation = DevExpress.Utils.Locations.Top;
            item.TextAlignMode = TextAlignModeItem.CustomSize;
            item.TextSize = new Size(0, 22);
            item.SizeConstraintsType = SizeConstraintsType.Custom;
            item.MinSize = new Size(120, 54);
            item.MaxSize = new Size(0, 54);
            item.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            item.AppearanceItemCaption.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            item.AppearanceItemCaption.ForeColor = TextLabel;
            item.AppearanceItemCaption.Options.UseFont = true;
            item.AppearanceItemCaption.Options.UseForeColor = true;
            item.Move(insertAfter, DevExpress.XtraLayout.Utils.InsertType.Bottom);
            item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            return item;
        }

        public static void ReloadFromTemplate(BindingList<LabelCustomFieldPrintValue> list, int? printTemplateId)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            list.Clear();

            if (!printTemplateId.HasValue || printTemplateId.Value <= 0)
                return;

            var detail = PrintTemplateService.GetById(printTemplateId.Value);
            if (detail?.TemplateCustomField == null)
                return;

            var ordered = detail.TemplateCustomField
                .Where(field => field != null && !string.IsNullOrEmpty((field.FieldName ?? string.Empty).Trim()))
                .OrderBy(field => field.Id);

            foreach (var field in ordered)
            {
                list.Add(new LabelCustomFieldPrintValue
                {
                    FieldName = (field.FieldName ?? string.Empty).Trim(),
                    Value = field.DefaultValue ?? string.Empty,
                });
            }
        }

        public static void ApplyVisibility(
            LayoutControlItem item,
            BindingList<LabelCustomFieldPrintValue> list,
            GridView view = null)
        {
            if (item == null) return;

            int count = list?.Count ?? 0;
            if (count <= 0)
            {
                item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                return;
            }

            int gridHeight = EstimateGridHeight(view, count);
            int captionHeight = item.TextSize.Height > 0 ? item.TextSize.Height : 22;
            int padding = item.Padding.Top + item.Padding.Bottom;
            int totalHeight = captionHeight + padding + gridHeight;

            item.SizeConstraintsType = SizeConstraintsType.Custom;
            item.MinSize = new Size(120, totalHeight);
            item.MaxSize = new Size(0, totalHeight);
            item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

            if (item.Control != null)
                item.Control.Height = gridHeight;

            item.Update();
            if (item.Owner is LayoutControl layout)
            {
                layout.BeginUpdate();
                layout.EndUpdate();
            }
        }

        private static int EstimateGridHeight(GridView view, int rowCount)
        {
            int rowHeight = view != null && view.RowHeight > 0 ? view.RowHeight : 32;
            int headerHeight = view != null && view.ColumnPanelRowHeight > 0
                ? view.ColumnPanelRowHeight
                : 30;
            // 表头 + 数据行 + 边框
            return headerHeight + rowCount * rowHeight + 2;
        }

        public static IList<LabelCustomFieldPrintValue> CollectValues(
            GridView view,
            BindingList<LabelCustomFieldPrintValue> list)
        {
            if (view != null)
            {
                view.PostEditor();
                view.UpdateCurrentRow();
            }

            var result = new List<LabelCustomFieldPrintValue>();
            if (list == null)
                return result;

            foreach (var item in list)
            {
                if (item == null) continue;
                var name = (item.FieldName ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(name))
                    continue;

                result.Add(new LabelCustomFieldPrintValue
                {
                    FieldName = name,
                    Value = item.Value ?? string.Empty,
                });
            }

            return result;
        }

        /// <summary>
        /// 将自定义字段序列化为 JSON 对象字符串（超长截断到 500）；无字段返回 null。
        /// </summary>
        public static string SerializeDynamicFields(IList<LabelCustomFieldPrintValue> customFields)
        {
            if (customFields == null || customFields.Count == 0)
                return null;

            var dict = new Dictionary<string, string>();
            foreach (var item in customFields)
            {
                if (item == null) continue;
                var name = (item.FieldName ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(name))
                    continue;
                if (!dict.ContainsKey(name))
                    dict[name] = item.Value ?? string.Empty;
            }

            if (dict.Count == 0)
                return null;

            var json = JsonConvert.SerializeObject(dict);
            if (json.Length <= DynamicFieldsMaxLength)
                return json;
            return json.Substring(0, DynamicFieldsMaxLength);
        }

        /// <summary>
        /// 将 DynamicFields JSON 格式化为可读文本；解析失败时返回原文。
        /// </summary>
        public static string FormatDynamicFieldsForDisplay(string dynamicFieldsJson)
        {
            if (string.IsNullOrWhiteSpace(dynamicFieldsJson))
                return string.Empty;

            try
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(dynamicFieldsJson);
                if (dict == null || dict.Count == 0)
                    return dynamicFieldsJson.Trim();

                return string.Join("; ", dict.Select(kv =>
                    string.Format("{0}={1}", kv.Key, kv.Value ?? string.Empty)));
            }
            catch
            {
                return dynamicFieldsJson.Trim();
            }
        }

        /// <summary>
        /// 将主数据 DTO 与自定义字段打平成 DataTable，供报表按字段名绑定。
        /// </summary>
        public static DataTable BuildPrintTable(
            object rowDto,
            IList<LabelCustomFieldPrintValue> customFields,
            int labelCount)
        {
            if (rowDto == null)
                throw new ArgumentNullException(nameof(rowDto));
            if (labelCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(labelCount));

            var table = new DataTable("PrintData");
            var props = rowDto.GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .ToList();

            foreach (var prop in props)
            {
                var colType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                if (colType.IsEnum)
                    colType = Enum.GetUnderlyingType(colType);
                if (colType == typeof(byte[]))
                    continue;
                table.Columns.Add(prop.Name, colType);
            }

            if (customFields != null)
            {
                foreach (var field in customFields)
                {
                    if (field == null) continue;
                    var name = (field.FieldName ?? string.Empty).Trim();
                    if (string.IsNullOrEmpty(name))
                        continue;
                    if (!table.Columns.Contains(name))
                        table.Columns.Add(name, typeof(string));
                }
            }

            for (int i = 0; i < labelCount; i++)
            {
                var row = table.NewRow();
                foreach (var prop in props)
                {
                    if (!table.Columns.Contains(prop.Name))
                        continue;
                    var value = prop.GetValue(rowDto, null);
                    row[prop.Name] = value ?? DBNull.Value;
                }

                if (customFields != null)
                {
                    foreach (var field in customFields)
                    {
                        if (field == null) continue;
                        var name = (field.FieldName ?? string.Empty).Trim();
                        if (string.IsNullOrEmpty(name) || !table.Columns.Contains(name))
                            continue;
                        row[name] = field.Value ?? string.Empty;
                    }
                }

                table.Rows.Add(row);
            }

            return table;
        }
    }
}
