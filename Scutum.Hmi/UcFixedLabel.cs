using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class UcFixedLabel : XtraUserControl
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
        private static readonly Color SecondaryBtnBg = Color.FromArgb(241, 243, 248);

        private GridControl _gridCustomFields;
        private GridView _viewCustomFields;
        private BindingList<LabelCustomFieldPrintValue> _customFields;
        private LayoutControlItem _itemCustomFields;

        public UcFixedLabel()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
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

            StyleLayoutGroup(layoutGroupPrint);
            StyleLayoutItemLabels();

            StyleLookUp(cbxLabelTemplate);
            StyleTextEdit(txtRptQty);
            StyleSecondaryButton(btnPreview);
            StylePrimaryButton(btnPrint);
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

        private void UcFixedLabel_Load(object sender, EventArgs e)
        {
            txtRptQty.Text = "1";

            try
            {
                var templates = PrintTemplateService.GetByDataSource(PrintTemplateCatalog.DataSourceFixedLabel);
                LabelLookupHelper.BindTemplateLookUp(
                    cbxLabelTemplate,
                    templates,
                    LabelTemplatePreferenceStore.GetLastFixedLabelTemplateId());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "加载打印模板", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LabelLookupHelper.BindTemplateLookUp(cbxLabelTemplate, new System.Collections.Generic.List<PrintTemplateDto>());
            }

            SetupCustomFieldsUi();
            cbxLabelTemplate.EditValueChanged += cbxLabelTemplate_EditValueChanged;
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
            layoutControlItem6.Move(_itemCustomFields, DevExpress.XtraLayout.Utils.InsertType.Bottom);
            layoutControlItem7.Move(layoutControlItem6, DevExpress.XtraLayout.Utils.InsertType.Bottom);
            layoutControlItem8.Move(layoutControlItem7, DevExpress.XtraLayout.Utils.InsertType.Bottom);
            emptySpaceItemPrint.Move(layoutControlItem8, DevExpress.XtraLayout.Utils.InsertType.Bottom);
        }

        private void cbxLabelTemplate_EditValueChanged(object sender, EventArgs e)
        {
            if (TryGetSelectedTemplateId(out int templateId))
                LabelTemplatePreferenceStore.SetLastFixedLabelTemplateId(templateId);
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
                layoutControl1.BeginUpdate();
                layoutControl1.EndUpdate();
            }
            catch (Exception ex)
            {
                _customFields?.Clear();
                LabelCustomFieldPrintHelper.ApplyVisibility(_itemCustomFields, _customFields, _viewCustomFields);
                layoutControl1.BeginUpdate();
                layoutControl1.EndUpdate();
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

        private PrintTemplateDto GetSelectedTemplate()
        {
            if (cbxLabelTemplate.EditValue == null)
                return null;

            if (cbxLabelTemplate.GetSelectedDataRow() is PrintTemplateDto dto)
                return dto;

            if (!TryGetSelectedTemplateId(out int templateId))
                return null;

            return (cbxLabelTemplate.Properties.DataSource as System.Collections.IEnumerable)?
                .Cast<PrintTemplateDto>()
                .FirstOrDefault(t => t.PrintTemplateId == templateId);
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
                        OrderTypeCodes.None,
                        0,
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

            var template = GetSelectedTemplate();
            var customFields = LabelCustomFieldPrintHelper.CollectValues(_viewCustomFields, _customFields);

            return LabelPrintPageHelper.LoadPrintReport(
                printTemplateId,
                template?.DataSourceName ?? PrintTemplateCatalog.DataSourceFixedLabel,
                labelCount,
                customFields);
        }
    }
}
