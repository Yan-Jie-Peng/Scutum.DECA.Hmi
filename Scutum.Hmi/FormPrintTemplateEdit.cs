using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class FormPrintTemplateEdit : XtraForm
    {
        private static readonly Color FormBg = Color.FromArgb(252, 252, 254);
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color AccentPressed = Color.FromArgb(200, 28, 42);
        private static readonly Color InputBg = Color.FromArgb(236, 239, 246);
        private static readonly Color InputFocus = Color.FromArgb(255, 236, 238);
        private static readonly Color InputBorder = Color.FromArgb(210, 216, 228);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextLabel = Color.FromArgb(70, 76, 90);
        private static readonly Color SecondaryBtnBg = Color.FromArgb(241, 243, 248);
        private static readonly Color PanelBg = Color.FromArgb(255, 255, 255);
        private static readonly Color GridAlt = Color.FromArgb(248, 249, 252);
        private static readonly Color GridHeader = Color.FromArgb(245, 246, 250);

        private readonly PrintTemplateDto _editing;
        private BindingList<TemplateCustomFieldDto> _customFields;
        private PrintTemplateDto _detail;

        public FormPrintTemplateEdit(PrintTemplateDto editing = null)
        {
            _editing = editing;
            InitializeComponent();
            _customFields = new BindingList<TemplateCustomFieldDto>();
            gridCustomFields.DataSource = _customFields;
            ApplyRuntimeTexts();
            ApplyFormStyle();
            LoadData();
        }

        private void ApplyRuntimeTexts()
        {
            Text = _editing == null ? "添加打印模板" : "编辑打印模板";
            lblTitle.Text = _editing == null ? "新建模板" : "编辑模板";
            lblSubtitle.Text = _editing == null
                ? "起个好认的名字，选好数据源，还可维护自定义字段。"
                : "改基础信息与自定义字段；版式设计在列表里点「设计」。";
        }

        private void ApplyFormStyle()
        {
            LookAndFeel.UseDefaultLookAndFeel = false;
            LookAndFeel.Style = LookAndFeelStyle.Flat;
            Appearance.BackColor = FormBg;
            Appearance.Options.UseBackColor = true;
            BackColor = FormBg;

            layoutControl.LookAndFeel.UseDefaultLookAndFeel = false;
            layoutControl.LookAndFeel.Style = LookAndFeelStyle.Flat;
            layoutControl.BackColor = FormBg;
            layoutControl.OptionsView.HighlightFocusedItem = false;
            layoutControl.OptionsView.ShareLookAndFeelWithChildren = false;

            // 脱离 StyleController 后再设样式，保证底色/边框生效
            txtName.StyleController = null;
            cbxDataSource.StyleController = null;
            txtMemo.StyleController = null;
            btnAddField.StyleController = null;
            btnRemoveField.StyleController = null;
            btnOk.StyleController = null;
            btnCancel.StyleController = null;

            StyleHeaderLabels();
            StyleTextEdit(txtName);
            StyleLookUpEdit(cbxDataSource);
            StyleTextEdit(txtMemo);
            StyleSecondaryButton(btnAddField);
            StyleSecondaryButton(btnRemoveField);
            StylePrimaryButton(btnOk);
            StyleSecondaryButton(btnCancel);
            StyleLayoutItem(itemName);
            StyleLayoutItem(itemDataSource);

            itemMemo.Text = "白名单";
            txtMemo.Properties.NullValuePrompt = "CPUID，逗号分隔；空=不限制";
            txtMemo.Properties.NullValuePromptShowForEmptyValue = true;

            StyleLayoutItem(itemMemo);
            StyleLayoutItem(itemGrid);
            SetupCustomFieldGrid();
        }

        private void SetupCustomFieldGrid()
        {
            gridCustomFields.LookAndFeel.UseDefaultLookAndFeel = false;
            gridCustomFields.LookAndFeel.Style = LookAndFeelStyle.Flat;
            gridCustomFields.BackColor = PanelBg;

            viewCustomFields.OptionsView.ShowGroupPanel = false;
            viewCustomFields.OptionsView.ColumnAutoWidth = true;
            viewCustomFields.OptionsView.EnableAppearanceEvenRow = true;
            viewCustomFields.OptionsView.ShowIndicator = false;
            viewCustomFields.OptionsSelection.EnableAppearanceFocusedCell = true;
            viewCustomFields.OptionsBehavior.Editable = true;
            viewCustomFields.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            viewCustomFields.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            viewCustomFields.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            viewCustomFields.RowHeight = 32;

            viewCustomFields.Appearance.Row.Font = new Font("微软雅黑", 10F);
            viewCustomFields.Appearance.Row.ForeColor = TextMain;
            viewCustomFields.Appearance.Row.Options.UseFont = true;
            viewCustomFields.Appearance.Row.Options.UseForeColor = true;

            viewCustomFields.Appearance.EvenRow.BackColor = GridAlt;
            viewCustomFields.Appearance.EvenRow.Options.UseBackColor = true;

            viewCustomFields.Appearance.FocusedRow.BackColor = InputFocus;
            viewCustomFields.Appearance.FocusedRow.ForeColor = TextMain;
            viewCustomFields.Appearance.FocusedRow.Options.UseBackColor = true;
            viewCustomFields.Appearance.FocusedRow.Options.UseForeColor = true;

            viewCustomFields.Appearance.HeaderPanel.BackColor = GridHeader;
            viewCustomFields.Appearance.HeaderPanel.ForeColor = TextLabel;
            viewCustomFields.Appearance.HeaderPanel.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            viewCustomFields.Appearance.HeaderPanel.Options.UseBackColor = true;
            viewCustomFields.Appearance.HeaderPanel.Options.UseForeColor = true;
            viewCustomFields.Appearance.HeaderPanel.Options.UseFont = true;

            viewCustomFields.Columns.Clear();
            viewCustomFields.Columns.AddVisible(nameof(TemplateCustomFieldDto.FieldName), "字段名");
            viewCustomFields.Columns.AddVisible(nameof(TemplateCustomFieldDto.DefaultValue), "默认值");
        }

        private void StyleHeaderLabels()
        {
            lblEyebrow.Appearance.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            lblEyebrow.Appearance.ForeColor = Accent;
            lblEyebrow.Appearance.Options.UseFont = true;
            lblEyebrow.Appearance.Options.UseForeColor = true;

            lblTitle.Appearance.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = TextMain;
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseForeColor = true;

            lblSubtitle.Appearance.Font = new Font("微软雅黑", 9.5F);
            lblSubtitle.Appearance.ForeColor = TextLabel;
            lblSubtitle.Appearance.Options.UseFont = true;
            lblSubtitle.Appearance.Options.UseForeColor = true;
        }

        private static void StyleLayoutItem(LayoutControlItem item)
        {
            item.AppearanceItemCaption.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            item.AppearanceItemCaption.ForeColor = TextLabel;
            item.AppearanceItemCaption.Options.UseFont = true;
            item.AppearanceItemCaption.Options.UseForeColor = true;
        }

        private static void StyleTextEdit(TextEdit edit)
        {
            StyleInputBase(edit);
            edit.Properties.Padding = new Padding(10, 0, 10, 0);
        }

        private static void StyleLookUpEdit(LookUpEdit edit)
        {
            StyleInputBase(edit);
            edit.Properties.Padding = new Padding(8, 0, 8, 0);
            edit.Cursor = Cursors.Hand;

            var font = new Font("微软雅黑", 10F);
            edit.Properties.AppearanceDropDown.Font = font;
            edit.Properties.AppearanceDropDown.ForeColor = TextMain;
            edit.Properties.AppearanceDropDown.BackColor = FormBg;
            edit.Properties.AppearanceDropDown.Options.UseFont = true;
            edit.Properties.AppearanceDropDown.Options.UseForeColor = true;
            edit.Properties.AppearanceDropDown.Options.UseBackColor = true;
            edit.Properties.DropDownItemHeight = 28;
        }

        private static void StyleInputBase(BaseEdit edit)
        {
            edit.Properties.Appearance.BackColor = InputBg;
            edit.Properties.Appearance.ForeColor = TextMain;
            edit.Properties.Appearance.Font = new Font("微软雅黑", 10F);
            edit.Properties.Appearance.BorderColor = InputBorder;
            edit.Properties.Appearance.Options.UseBackColor = true;
            edit.Properties.Appearance.Options.UseForeColor = true;
            edit.Properties.Appearance.Options.UseFont = true;
            edit.Properties.Appearance.Options.UseBorderColor = true;

            edit.Properties.AppearanceFocused.BackColor = InputFocus;
            edit.Properties.AppearanceFocused.ForeColor = TextMain;
            edit.Properties.AppearanceFocused.BorderColor = Accent;
            edit.Properties.AppearanceFocused.Options.UseBackColor = true;
            edit.Properties.AppearanceFocused.Options.UseForeColor = true;
            edit.Properties.AppearanceFocused.Options.UseBorderColor = true;

            edit.Properties.BorderStyle = BorderStyles.Simple;
            edit.LookAndFeel.UseDefaultLookAndFeel = false;
            edit.LookAndFeel.Style = LookAndFeelStyle.Flat;
        }

        private static void StylePrimaryButton(SimpleButton button)
        {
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

        private static void StyleSecondaryButton(SimpleButton button)
        {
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

        private void LoadData()
        {
            var options = PrintTemplateService.GetDataSourceOptions();
            var list = new List<DataSourceOption>();
            foreach (var kv in options)
            {
                list.Add(new DataSourceOption
                {
                    DisplayName = PrintTemplateCatalog.GetDisplayNameForDto(kv.Key),
                    Value = kv.Value,
                });
            }

            cbxDataSource.Properties.DataSource = list;
            cbxDataSource.Properties.DisplayMember = nameof(DataSourceOption.DisplayName);
            cbxDataSource.Properties.ValueMember = nameof(DataSourceOption.Value);
            cbxDataSource.Properties.Columns.Clear();
            cbxDataSource.Properties.Columns.Add(
                new LookUpColumnInfo(nameof(DataSourceOption.DisplayName), "数据源"));

            if (_editing != null)
            {
                try
                {
                    _detail = PrintTemplateService.GetById(_editing.PrintTemplateId);
                }
                catch (Exception ex)
                {
                    FormMsg.Warn(this, ex.Message, "加载失败");
                    _detail = _editing;
                }

                txtName.Text = _detail.PrintTemplateName;
                cbxDataSource.EditValue = _detail.DataSourceName;
                txtMemo.Text = _detail.Memo;

                _customFields.Clear();
                if (_detail.TemplateCustomField != null)
                {
                    foreach (var item in _detail.TemplateCustomField)
                    {
                        if (item == null) continue;
                        _customFields.Add(new TemplateCustomFieldDto
                        {
                            Id = item.Id,
                            PrintTemplateId = item.PrintTemplateId,
                            FieldName = item.FieldName ?? string.Empty,
                            DefaultValue = item.DefaultValue ?? string.Empty,
                        });
                    }
                }
            }
            else if (list.Count > 0)
            {
                cbxDataSource.EditValue = list[0].Value;
            }
        }

        private void BtnAddField_Click(object sender, EventArgs e)
        {
            viewCustomFields.PostEditor();
            viewCustomFields.UpdateCurrentRow();
            _customFields.Add(new TemplateCustomFieldDto
            {
                Id = 0,
                PrintTemplateId = _editing?.PrintTemplateId ?? 0,
                FieldName = string.Empty,
                DefaultValue = string.Empty,
            });
            viewCustomFields.FocusedRowHandle = viewCustomFields.RowCount - 1;
            viewCustomFields.FocusedColumn = viewCustomFields.Columns[nameof(TemplateCustomFieldDto.FieldName)];
            viewCustomFields.ShowEditor();
        }

        private void BtnRemoveField_Click(object sender, EventArgs e)
        {
            viewCustomFields.PostEditor();
            viewCustomFields.UpdateCurrentRow();

            var row = viewCustomFields.GetFocusedRow() as TemplateCustomFieldDto;
            if (row == null)
            {
                FormMsg.Warn(this, "先选中要删除的自定义字段。", "还差一点");
                return;
            }

            _customFields.Remove(row);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var name = (txtName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                FormMsg.Warn(this, "先给模板起个名字吧。", "还差一点");
                return;
            }

            var dataSource = cbxDataSource.EditValue as string;
            if (string.IsNullOrWhiteSpace(dataSource))
            {
                FormMsg.Warn(this, "选一个数据源，打印时才会有字段可用。", "还差一点");
                return;
            }

            List<TemplateCustomFieldDto> customFields;
            if (!TryBuildCustomFields(out customFields))
                return;

            try
            {
                if (_editing == null)
                {
                    PrintTemplateService.Create(new PrintTemplateDto
                    {
                        PrintTemplateName = name,
                        DataSourceName = dataSource,
                        Memo = txtMemo.Text?.Trim() ?? string.Empty,
                        TemplateCustomField = customFields,
                    });
                }
                else
                {
                    var source = _detail ?? _editing;
                    // 保留已有附件路径，避免 UpdatePrintTemplate 覆盖为空
                    PrintTemplateService.Update(new PrintTemplateDto
                    {
                        PrintTemplateId = _editing.PrintTemplateId,
                        PrintTemplateName = name,
                        DataSourceName = dataSource,
                        Memo = txtMemo.Text?.Trim() ?? string.Empty,
                        ServerPath = source.ServerPath,
                        FileName = source.FileName,
                        FileType = source.FileType,
                        ServerFileName = source.ServerFileName,
                        TemplateCustomField = customFields,
                    });
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                FormMsg.Warn(this, ex.Message, "保存失败");
            }
        }

        private bool TryBuildCustomFields(out List<TemplateCustomFieldDto> result)
        {
            result = new List<TemplateCustomFieldDto>();
            viewCustomFields.PostEditor();
            viewCustomFields.UpdateCurrentRow();

            foreach (var item in _customFields)
            {
                if (item == null) continue;

                var fieldName = (item.FieldName ?? string.Empty).Trim();
                var defaultValue = (item.DefaultValue ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(fieldName) && string.IsNullOrEmpty(defaultValue))
                    continue;

                if (string.IsNullOrEmpty(fieldName))
                {
                    FormMsg.Warn(this, "自定义字段的字段名不能为空。", "还差一点");
                    return false;
                }

                if (fieldName.Length > 50)
                {
                    FormMsg.Warn(this, "字段名最长 50 个字符：「" + fieldName + "」", "还差一点");
                    return false;
                }

                if (defaultValue.Length > 50)
                {
                    FormMsg.Warn(this, "默认值最长 50 个字符：「" + fieldName + "」", "还差一点");
                    return false;
                }

                if (result.Any(x => string.Equals(x.FieldName, fieldName, StringComparison.OrdinalIgnoreCase)))
                {
                    FormMsg.Warn(this, "字段名重复：「" + fieldName + "」", "还差一点");
                    return false;
                }

                result.Add(new TemplateCustomFieldDto
                {
                    Id = item.Id,
                    PrintTemplateId = _editing?.PrintTemplateId ?? 0,
                    FieldName = fieldName,
                    DefaultValue = defaultValue,
                });
            }

            return true;
        }

        private class DataSourceOption
        {
            public string DisplayName { get; set; }
            public string Value { get; set; }
        }
    }
}
