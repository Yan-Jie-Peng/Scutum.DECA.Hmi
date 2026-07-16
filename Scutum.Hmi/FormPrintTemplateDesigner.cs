using System;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.UserDesigner;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    /// <summary>
    /// 单模板设计器：保存到 Attachment（SourceType=PrintTemplate）。
    /// 使用 Ribbon 版 End-User Designer（XRDesignRibbonForm），而非经典工具栏版 XRDesignForm。
    /// </summary>
    public class FormPrintTemplateDesigner : XRDesignRibbonForm
    {
        private readonly int _printTemplateId;
        private readonly string _templateName;
        private readonly string _dataSourceName;
        private bool _hasUnsavedChanges;

        public FormPrintTemplateDesigner(PrintTemplateDto template)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));
            if (template.PrintTemplateId <= 0)
                throw new ArgumentException("无效的打印模板。", nameof(template));

            _printTemplateId = template.PrintTemplateId;
            _templateName = template.PrintTemplateName;
            _dataSourceName = template.DataSourceName;

            Text = "设计模板 - " + _templateName;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            DesignMdiController.AddCommandHandler(new SaveToAttachmentCommandHandler(this));
            DesignMdiController.DesignPanelLoaded += DesignMdiController_DesignPanelLoaded;
            Load += FormPrintTemplateDesigner_Load;
        }

        private void FormPrintTemplateDesigner_Load(object sender, EventArgs e)
        {
            try
            {
                var report = LoadOrCreateReport();
                OpenReport(report);
            }
            catch (Exception ex)
            {
                FormYouthfulMsg.Warn(this, ex.Message, "打开设计器失败");
                Close();
            }
        }

        private XtraReport LoadOrCreateReport()
        {
            var detail = PrintTemplateService.GetById(_printTemplateId);
            if (detail?.TemplateFile != null && detail.TemplateFile.Length > 0)
            {
                using (var ms = new MemoryStream(detail.TemplateFile))
                {
                    var report = new XtraReport();
                    report.LoadLayout(ms);
                    LabelReportHelper.BindDesignTimeDataSource(report, _dataSourceName);
                    return report;
                }
            }

            return LabelReportHelper.CreateNewReport(_dataSourceName);
        }

        private void DesignMdiController_DesignPanelLoaded(object sender, EventArgs e)
        {
            var panel = DesignMdiController.ActiveDesignPanel;
            if (panel?.Report == null)
                return;

            LabelReportHelper.BindDesignTimeDataSource(panel.Report, _dataSourceName);
            panel.ReportStateChanged -= Panel_ReportStateChanged;
            panel.ReportStateChanged += Panel_ReportStateChanged;
            _hasUnsavedChanges = false;
        }

        private void Panel_ReportStateChanged(object sender, EventArgs e)
        {
            _hasUnsavedChanges = true;
        }

        public bool TrySaveToAttachment()
        {
            var panel = DesignMdiController.ActiveDesignPanel;
            var report = panel?.Report;
            if (report == null)
            {
                FormYouthfulMsg.Info(this, "当前没有可保存的报表。", "设计模板");
                return false;
            }

            try
            {
                byte[] bytes;
                using (var ms = new MemoryStream())
                {
                    report.SaveLayout(ms);
                    bytes = ms.ToArray();
                }

                PrintTemplateService.SaveTemplateFile(_printTemplateId, bytes);

                // 同步本地缓存，供打印页使用
                var path = LabelTemplateStorage.GetCloudTemplatePath(_printTemplateId, _templateName);
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? LabelTemplateStorage.CloudTemplatesDirectory);
                File.WriteAllBytes(path, bytes);

                _hasUnsavedChanges = false;
                if (panel != null)
                    panel.ReportState = ReportState.Saved;

                FormYouthfulMsg.Success(this, "模板已保存，打印页马上就能用了。", "保存成功");
                return true;
            }
            catch (Exception ex)
            {
                FormYouthfulMsg.Warn(this, ex.Message, "保存失败");
                return false;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_hasUnsavedChanges)
            {
                var result = FormYouthfulMsg.ConfirmYesNoCancel(
                    this,
                    "当前模板还有未保存的修改，要先存一下吗？",
                    "先别走");

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }

                if (result == DialogResult.Yes && !TrySaveToAttachment())
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
        }

        private sealed class SaveToAttachmentCommandHandler : ICommandHandler
        {
            private readonly FormPrintTemplateDesigner _owner;

            public SaveToAttachmentCommandHandler(FormPrintTemplateDesigner owner)
            {
                _owner = owner;
            }

            public void HandleCommand(ReportCommand command, object[] args)
            {
                _owner.TrySaveToAttachment();
            }

            public bool CanHandleCommand(ReportCommand command, ref bool useNextHandler)
            {
                if (command == ReportCommand.SaveFile || command == ReportCommand.SaveFileAs)
                {
                    useNextHandler = false;
                    return true;
                }

                return false;
            }
        }
    }
}
