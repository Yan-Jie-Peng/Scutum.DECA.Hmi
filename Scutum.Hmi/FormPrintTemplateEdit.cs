using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public class FormPrintTemplateEdit : XtraForm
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

        private readonly PrintTemplateDto _editing;
        private TextEdit _txtName;
        private LookUpEdit _cbxDataSource;
        private TextEdit _txtMemo;
        private LabelControl _lblEyebrow;
        private LabelControl _lblTitle;
        private LabelControl _lblSubtitle;

        public FormPrintTemplateEdit(PrintTemplateDto editing = null)
        {
            _editing = editing;
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            Text = _editing == null ? "添加打印模板" : "编辑打印模板";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 360);
            Font = new Font("微软雅黑", 10F);

            LookAndFeel.UseDefaultLookAndFeel = false;
            LookAndFeel.Style = LookAndFeelStyle.Flat;
            Appearance.BackColor = FormBg;
            Appearance.Options.UseBackColor = true;
            BackColor = FormBg;

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            layout.LookAndFeel.UseDefaultLookAndFeel = false;
            layout.LookAndFeel.Style = LookAndFeelStyle.Flat;
            layout.BackColor = FormBg;
            layout.OptionsView.HighlightFocusedItem = false;
            // 避免 LayoutControl 作为 StyleController 冲掉输入框自定义底色/边框
            layout.OptionsView.ShareLookAndFeelWithChildren = false;

            _lblEyebrow = new LabelControl { Text = "PRINT TEMPLATE" };
            _lblTitle = new LabelControl { Text = _editing == null ? "新建模板" : "编辑模板" };
            _lblSubtitle = new LabelControl
            {
                Text = _editing == null
                    ? "起个好认的名字，选好数据源，后面就能去设计版式。"
                    : "改一下基础信息就行，版式设计在列表里点「设计」。",
            };
            StyleHeaderLabels();

            _txtName = new TextEdit();
            _cbxDataSource = new LookUpEdit();
            _txtMemo = new TextEdit();
            var btnOk = new SimpleButton { Text = "保存" };
            var btnCancel = new SimpleButton { Text = "取消", DialogResult = DialogResult.Cancel };

            _cbxDataSource.Properties.NullText = string.Empty;
            _cbxDataSource.Properties.ShowHeader = false;
            _cbxDataSource.Properties.ShowFooter = false;
            _cbxDataSource.Properties.Buttons.Clear();
            _cbxDataSource.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Combo));

            layout.Controls.Add(_lblEyebrow);
            layout.Controls.Add(_lblTitle);
            layout.Controls.Add(_lblSubtitle);
            layout.Controls.Add(_txtName);
            layout.Controls.Add(_cbxDataSource);
            layout.Controls.Add(_txtMemo);
            layout.Controls.Add(btnOk);
            layout.Controls.Add(btnCancel);

            // 脱离 StyleController 后再设样式，保证底色/边框生效
            _txtName.StyleController = null;
            _cbxDataSource.StyleController = null;
            _txtMemo.StyleController = null;
            btnOk.StyleController = null;
            btnCancel.StyleController = null;

            StyleTextEdit(_txtName);
            StyleLookUpEdit(_cbxDataSource);
            StyleTextEdit(_txtMemo);
            StylePrimaryButton(btnOk);
            StyleSecondaryButton(btnCancel);

            var root = new LayoutControlGroup { EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True };
            root.GroupBordersVisible = false;
            root.Padding = new DevExpress.XtraLayout.Utils.Padding(24, 24, 20, 20);
            layout.Root = root;

            var itemEyebrow = root.AddItem(string.Empty, _lblEyebrow);
            itemEyebrow.TextVisible = false;
            itemEyebrow.SizeConstraintsType = SizeConstraintsType.Custom;
            itemEyebrow.MinSize = new Size(10, 22);
            itemEyebrow.MaxSize = new Size(0, 22);

            var itemTitle = root.AddItem(string.Empty, _lblTitle);
            itemTitle.TextVisible = false;
            itemTitle.SizeConstraintsType = SizeConstraintsType.Custom;
            itemTitle.MinSize = new Size(10, 34);
            itemTitle.MaxSize = new Size(0, 34);

            var itemSubtitle = root.AddItem(string.Empty, _lblSubtitle);
            itemSubtitle.TextVisible = false;
            itemSubtitle.SizeConstraintsType = SizeConstraintsType.Custom;
            itemSubtitle.MinSize = new Size(10, 28);
            itemSubtitle.MaxSize = new Size(0, 28);

            var itemName = root.AddItem("模板名称", _txtName);
            itemName.TextAlignMode = TextAlignModeItem.CustomSize;
            itemName.TextSize = new Size(72, 21);
            itemName.SizeConstraintsType = SizeConstraintsType.Custom;
            itemName.MinSize = new Size(120, 36);
            itemName.MaxSize = new Size(0, 36);
            itemName.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            StyleLayoutItem(itemName);

            var itemDs = root.AddItem("数据源", _cbxDataSource);
            itemDs.TextAlignMode = TextAlignModeItem.CustomSize;
            itemDs.TextSize = new Size(72, 21);
            itemDs.SizeConstraintsType = SizeConstraintsType.Custom;
            itemDs.MinSize = new Size(120, 36);
            itemDs.MaxSize = new Size(0, 36);
            itemDs.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            StyleLayoutItem(itemDs);

            var itemMemo = root.AddItem("备注", _txtMemo);
            itemMemo.TextAlignMode = TextAlignModeItem.CustomSize;
            itemMemo.TextSize = new Size(72, 21);
            itemMemo.SizeConstraintsType = SizeConstraintsType.Custom;
            itemMemo.MinSize = new Size(120, 36);
            itemMemo.MaxSize = new Size(0, 36);
            itemMemo.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            StyleLayoutItem(itemMemo);

            // 底部右对齐：取消在左、保存在右；保存右缘与上方输入框右缘对齐
            var emptyButtons = new EmptySpaceItem();
            emptyButtons.SizeConstraintsType = SizeConstraintsType.Custom;
            emptyButtons.MinSize = new Size(10, 38);
            emptyButtons.MaxSize = new Size(0, 38);
            emptyButtons.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 0, 8, 2);
            root.Add(emptyButtons);

            var itemCancel = root.AddItem(string.Empty, btnCancel);
            itemCancel.TextVisible = false;
            itemCancel.SizeConstraintsType = SizeConstraintsType.Custom;
            itemCancel.MaxSize = new Size(108, 38);
            itemCancel.MinSize = new Size(108, 38);
            itemCancel.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 8, 8, 2);
            itemCancel.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);

            var itemOk = root.AddItem(string.Empty, btnOk);
            itemOk.TextVisible = false;
            itemOk.SizeConstraintsType = SizeConstraintsType.Custom;
            itemOk.MaxSize = new Size(108, 38);
            itemOk.MinSize = new Size(108, 38);
            // 右侧 Padding 与上方字段一致，保证与输入框右对齐
            itemOk.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 2, 8, 2);
            itemOk.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);

            itemCancel.Move(emptyButtons, DevExpress.XtraLayout.Utils.InsertType.Right);
            itemOk.Move(itemCancel, DevExpress.XtraLayout.Utils.InsertType.Right);

            Controls.Add(layout);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            btnOk.Click += BtnOk_Click;
        }

        private void StyleHeaderLabels()
        {
            _lblEyebrow.Appearance.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _lblEyebrow.Appearance.ForeColor = Accent;
            _lblEyebrow.Appearance.Options.UseFont = true;
            _lblEyebrow.Appearance.Options.UseForeColor = true;

            _lblTitle.Appearance.Font = new Font("微软雅黑", 18F, FontStyle.Bold);
            _lblTitle.Appearance.ForeColor = TextMain;
            _lblTitle.Appearance.Options.UseFont = true;
            _lblTitle.Appearance.Options.UseForeColor = true;

            _lblSubtitle.Appearance.Font = new Font("微软雅黑", 9.5F);
            _lblSubtitle.Appearance.ForeColor = TextLabel;
            _lblSubtitle.Appearance.Options.UseFont = true;
            _lblSubtitle.Appearance.Options.UseForeColor = true;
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
            var list = new System.Collections.Generic.List<DataSourceOption>();
            foreach (var kv in options)
            {
                list.Add(new DataSourceOption
                {
                    DisplayName = kv.Key,
                    Value = kv.Value,
                });
            }

            _cbxDataSource.Properties.DataSource = list;
            _cbxDataSource.Properties.DisplayMember = nameof(DataSourceOption.DisplayName);
            _cbxDataSource.Properties.ValueMember = nameof(DataSourceOption.Value);
            _cbxDataSource.Properties.Columns.Clear();
            _cbxDataSource.Properties.Columns.Add(
                new LookUpColumnInfo(nameof(DataSourceOption.DisplayName), "数据源"));

            if (_editing != null)
            {
                _txtName.Text = _editing.PrintTemplateName;
                _cbxDataSource.EditValue = _editing.DataSourceName;
                _txtMemo.Text = _editing.Memo;
            }
            else if (list.Count > 0)
            {
                _cbxDataSource.EditValue = list[0].Value;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var name = (_txtName.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                FormYouthfulMsg.Warn(this, "先给模板起个名字吧。", "还差一点");
                return;
            }

            var dataSource = _cbxDataSource.EditValue as string;
            if (string.IsNullOrWhiteSpace(dataSource))
            {
                FormYouthfulMsg.Warn(this, "选一个数据源，打印时才会有字段可用。", "还差一点");
                return;
            }

            try
            {
                if (_editing == null)
                {
                    PrintTemplateService.Create(new PrintTemplateDto
                    {
                        PrintTemplateName = name,
                        DataSourceName = dataSource,
                        Memo = _txtMemo.Text?.Trim() ?? string.Empty,
                    });
                }
                else
                {
                    // 保留已有附件路径，避免 UpdatePrintTemplate 覆盖为空
                    PrintTemplateService.Update(new PrintTemplateDto
                    {
                        PrintTemplateId = _editing.PrintTemplateId,
                        PrintTemplateName = name,
                        DataSourceName = dataSource,
                        Memo = _txtMemo.Text?.Trim() ?? string.Empty,
                        ServerPath = _editing.ServerPath,
                        FileName = _editing.FileName,
                        FileType = _editing.FileType,
                        ServerFileName = _editing.ServerFileName,
                    });
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                FormYouthfulMsg.Warn(this, ex.Message, "保存失败");
            }
        }

        private class DataSourceOption
        {
            public string DisplayName { get; set; }
            public string Value { get; set; }
        }
    }
}
