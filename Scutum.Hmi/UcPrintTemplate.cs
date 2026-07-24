using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class UcPrintTemplate : XtraUserControl
    {
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color AccentPressed = Color.FromArgb(200, 28, 42);
        private static readonly Color ContentBg = Color.FromArgb(252, 252, 254);
        private static readonly Color PanelBg = Color.FromArgb(255, 255, 255);
        private static readonly Color InputBg = Color.FromArgb(241, 243, 248);
        private static readonly Color InputFocus = Color.FromArgb(255, 236, 238);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextLabel = Color.FromArgb(70, 76, 90);
        private static readonly Color GridAlt = Color.FromArgb(248, 249, 252);
        private static readonly Color GridHeader = Color.FromArgb(245, 246, 250);
        private static readonly Color SecondaryBtnBg = Color.FromArgb(241, 243, 248);
        private static readonly Color ActionEditBg = Color.FromArgb(236, 240, 247);
        private static readonly Color ActionEditFg = Color.FromArgb(58, 76, 110);
        private static readonly Color ActionEditHover = Color.FromArgb(214, 224, 240);
        private static readonly Color ActionDesignBg = Color.FromArgb(255, 232, 236);
        private static readonly Color ActionDesignHover = Color.FromArgb(255, 68, 84);
        private static readonly Color ActionDeleteBg = Color.FromArgb(255, 240, 240);
        private static readonly Color ActionDeleteFg = Color.FromArgb(214, 69, 69);
        private static readonly Color ActionDeleteHover = Color.FromArgb(255, 214, 214);
        private static readonly Color ActionExportBg = Color.FromArgb(232, 245, 240);
        private static readonly Color ActionExportFg = Color.FromArgb(34, 140, 100);
        private static readonly Color ActionExportHover = Color.FromArgb(200, 232, 218);
        private static readonly Color ActionImportBg = Color.FromArgb(236, 242, 250);
        private static readonly Color ActionImportFg = Color.FromArgb(48, 96, 160);
        private static readonly Color ActionImportHover = Color.FromArgb(210, 224, 242);

        private RepositoryItemButtonEdit _actionButtons;

        public UcPrintTemplate()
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

            StyleTextEdit(txtPrintTemplateName);
            StylePrimaryButton(btnSearch);
            StyleSecondaryButton(btnAdd);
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

            gridView1.MouseMove -= GridView1_MouseMove;
            gridView1.MouseMove += GridView1_MouseMove;
            gridView1.MouseLeave -= GridView1_MouseLeave;
            gridView1.MouseLeave += GridView1_MouseLeave;
        }

        private void GridView1_MouseMove(object sender, MouseEventArgs e)
        {
            var hit = gridView1.CalcHitInfo(e.Location);
            gridControl1.Cursor = hit.InRowCell && hit.Column?.FieldName == "Actions"
                ? Cursors.Hand
                : Cursors.Default;
        }

        private void GridView1_MouseLeave(object sender, EventArgs e)
        {
            gridControl1.Cursor = Cursors.Default;
        }

        private void UcPrintTemplate_Load(object sender, EventArgs e)
        {
            SetupGridColumns();
            SearchTemplates();
        }

        private void btnSearch_Click(object sender, EventArgs e) => SearchTemplates();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormPrintTemplateEdit())
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    SearchTemplates();
            }
        }

        private void SetupGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.OptionsBehavior.Editable = true;
            gridView1.OptionsBehavior.ReadOnly = false;

            gridView1.Columns.AddVisible(nameof(PrintTemplateDto.PrintTemplateName), "模板名称");
            gridView1.Columns.AddVisible(nameof(PrintTemplateDto.DataSourceName), "数据源");
            gridView1.Columns.AddVisible(nameof(PrintTemplateDto.FileName), "模板路径");
            gridView1.Columns.AddVisible(nameof(PrintTemplateDto.Memo), "白名单");

            _actionButtons = new RepositoryItemButtonEdit();
            _actionButtons.TextEditStyle = TextEditStyles.HideTextEditor;
            _actionButtons.ButtonsStyle = BorderStyles.NoBorder;
            _actionButtons.LookAndFeel.UseDefaultLookAndFeel = false;
            _actionButtons.LookAndFeel.Style = LookAndFeelStyle.Flat;
            _actionButtons.Buttons.Clear();
            _actionButtons.Buttons.Add(CreateActionButton("编辑", "Edit", ActionEditBg, ActionEditFg, ActionEditHover, ActionEditFg));
            _actionButtons.Buttons.Add(CreateActionButton("设计", "Design", ActionDesignBg, Accent, ActionDesignHover, Color.White));
            _actionButtons.Buttons.Add(CreateActionButton("导出", "Export", ActionExportBg, ActionExportFg, ActionExportHover, ActionExportFg));
            _actionButtons.Buttons.Add(CreateActionButton("导入", "Import", ActionImportBg, ActionImportFg, ActionImportHover, ActionImportFg));
            _actionButtons.Buttons.Add(CreateActionButton("删除", "Delete", ActionDeleteBg, ActionDeleteFg, ActionDeleteHover, ActionDeleteFg));
            _actionButtons.ButtonClick += ActionButtons_ButtonClick;
            gridControl1.RepositoryItems.Add(_actionButtons);

            var actionCol = gridView1.Columns.AddVisible("Actions", "操作");
            actionCol.UnboundType = DevExpress.Data.UnboundColumnType.Object;
            actionCol.ColumnEdit = _actionButtons;
            actionCol.Width = 340;
            actionCol.MinWidth = 340;
            actionCol.OptionsColumn.FixedWidth = true;
            actionCol.OptionsColumn.AllowEdit = true;
            actionCol.OptionsColumn.AllowFocus = true;
            actionCol.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            actionCol.AppearanceCell.Options.UseTextOptions = true;

            foreach (GridColumn col in gridView1.Columns)
            {
                col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
                col.AppearanceHeader.Options.UseTextOptions = true;
                if (col.FieldName != "Actions")
                    col.OptionsColumn.AllowEdit = false;
            }
        }

        private static EditorButton CreateActionButton(
            string caption,
            string tag,
            Color backColor,
            Color foreColor,
            Color hoverBackColor,
            Color hoverForeColor)
        {
            var button = new EditorButton(ButtonPredefines.Glyph)
            {
                Caption = caption,
                Tag = tag,
                Width = 56,
                Enabled = true,
            };

            button.Appearance.BackColor = backColor;
            button.Appearance.ForeColor = foreColor;
            button.Appearance.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;

            button.AppearanceHovered.BackColor = hoverBackColor;
            button.AppearanceHovered.ForeColor = hoverForeColor;
            button.AppearanceHovered.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearanceHovered.Options.UseFont = true;

            button.AppearancePressed.BackColor = hoverBackColor;
            button.AppearancePressed.ForeColor = hoverForeColor;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;

            return button;
        }

        private void ActionButtons_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            var row = gridView1.GetFocusedRow() as PrintTemplateDto;
            if (row == null)
                return;

            var tag = e.Button.Tag as string;
            if (tag == "Edit")
                EditTemplate(row);
            else if (tag == "Delete")
                DeleteTemplate(row);
            else if (tag == "Design")
                DesignTemplate(row);
            else if (tag == "Export")
                ExportTemplate(row);
            else if (tag == "Import")
                ImportTemplate(row);
        }

        private void EditTemplate(PrintTemplateDto row)
        {
            using (var form = new FormPrintTemplateEdit(row))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    SearchTemplates();
            }
        }

        private void DeleteTemplate(PrintTemplateDto row)
        {
            var confirm = FormYouthfulMsg.Confirm(
                this,
                "确定删除打印模板「" + row.PrintTemplateName + "」吗？\n删了之后就找不回来啦。",
                "删除模板",
                "删除",
                "再想想");
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                PrintTemplateService.Delete(row.PrintTemplateId);
                SearchTemplates();
            }
            catch (Exception ex)
            {
                FormYouthfulMsg.Warn(this, ex.Message, "删除失败");
            }
        }

        private void DesignTemplate(PrintTemplateDto row)
        {
            using (var form = new FormPrintTemplateDesigner(row))
            {
                form.ShowDialog(FindForm());
                SearchTemplates();
            }
        }

        private void ExportTemplate(PrintTemplateDto row)
        {
            try
            {
                var detail = PrintTemplateService.GetById(row.PrintTemplateId);
                if (detail?.TemplateFile == null || detail.TemplateFile.Length == 0)
                {
                    FormYouthfulMsg.Warn(this, "模板「" + row.PrintTemplateName + "」尚未设计保存，无法导出。", "导出失败");
                    return;
                }

                var safeName = string.Join("_", (row.PrintTemplateName ?? "模板").Split(Path.GetInvalidFileNameChars()));
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Title = "导出标签设计文件";
                    dialog.Filter = "DevExpress 报表 (*.repx)|*.repx";
                    dialog.FileName = safeName + LabelTemplateStorage.TemplateExtension;
                    dialog.InitialDirectory = LabelTemplateStorage.TemplatesDirectory;
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                        return;

                    File.WriteAllBytes(dialog.FileName, detail.TemplateFile);
                    FormYouthfulMsg.Success(this, "已导出到：\n" + dialog.FileName, "导出完成");
                }
            }
            catch (Exception ex)
            {
                FormYouthfulMsg.Warn(this, ex.Message, "导出失败");
            }
        }

        private void ImportTemplate(PrintTemplateDto row)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "导入标签设计文件";
                dialog.Filter = "DevExpress 报表 (*.repx)|*.repx";
                dialog.InitialDirectory = LabelTemplateStorage.TemplatesDirectory;
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;

                var confirm = FormYouthfulMsg.Confirm(
                    this,
                    "确定将「" + Path.GetFileName(dialog.FileName) + "」导入到模板「"
                    + row.PrintTemplateName + "」吗？\n导入后会覆盖该模板当前的设计文件。",
                    "导入模板",
                    "导入",
                    "再想想");
                if (confirm != DialogResult.Yes)
                    return;

                try
                {
                    var bytes = File.ReadAllBytes(dialog.FileName);
                    if (bytes.Length == 0)
                    {
                        FormYouthfulMsg.Warn(this, "所选文件为空，无法导入。", "导入失败");
                        return;
                    }

                    PrintTemplateService.SaveTemplateFile(row.PrintTemplateId, bytes);

                    // 同步覆盖本地云端缓存，避免打印仍用旧文件
                    try
                    {
                        var localPath = LabelTemplateStorage.GetCloudTemplatePath(
                            row.PrintTemplateId,
                            row.PrintTemplateName);
                        File.WriteAllBytes(localPath, bytes);
                    }
                    catch
                    {
                        // 本地缓存失败不影响云端导入结果
                    }

                    SearchTemplates();
                    FormYouthfulMsg.Success(this, "标签文件已导入到「" + row.PrintTemplateName + "」。", "导入完成");
                }
                catch (Exception ex)
                {
                    FormYouthfulMsg.Warn(this, ex.Message, "导入失败");
                }
            }
        }

        private void SearchTemplates()
        {
            try
            {
                var result = PrintTemplateService.Search(txtPrintTemplateName.Text);
                gridControl1.DataSource = result.Collection ?? new List<PrintTemplateDto>();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "查询打印模板", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
