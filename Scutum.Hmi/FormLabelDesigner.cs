using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.UserDesigner;

namespace Scutum.Hmi
{
    public partial class FormLabelDesigner : XtraForm
    {
        private string _currentTemplatePath;
        private PanelControl _toolPanel;
        private ComboBoxEdit _cmbTemplates;
        private bool _designerInitialized;
        private bool _hasUnsavedChanges;

        public FormLabelDesigner()
        {
            InitializeComponent();
            Load += FormLabelDesigner_Load;
        }

        private void FormLabelDesigner_Load(object sender, EventArgs e)
        {
            if (_designerInitialized)
                return;

            LabelTemplateStorage.EnsureDirectoryExists();
            LabelReportHelper.SeedDefaultTemplatesIfEmpty();

            reportDesigner1.Form = this;
            CreateToolStrip();
            WireFileCommands();
            RefreshTemplateList();

            var templates = LabelTemplateStorage.GetTemplateFiles();
            if (templates.Count > 0)
                OpenReportFromFile(templates[0]);
            else
                OpenNewReport();

            _designerInitialized = true;
        }

        private void CreateToolStrip()
        {
            _toolPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 44,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            };

            var btnNew = CreateToolButton("新建", BtnNew_Click);
            var btnOpen = CreateToolButton("打开…", BtnOpen_Click);
            var btnSave = CreateToolButton("保存", BtnSave_Click);
            var btnSaveAs = CreateToolButton("另存为…", BtnSaveAs_Click);

            _cmbTemplates = new ComboBoxEdit
            {
                Width = 280,
                Location = new System.Drawing.Point(340, 8),
            };
            _cmbTemplates.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            _cmbTemplates.SelectedIndexChanged += CmbTemplates_SelectedIndexChanged;

            var lblTemplate = new LabelControl
            {
                Text = "模板：",
                Location = new System.Drawing.Point(280, 12),
                AutoSizeMode = LabelAutoSizeMode.Default,
            };

            _toolPanel.Controls.Add(btnNew);
            _toolPanel.Controls.Add(btnOpen);
            _toolPanel.Controls.Add(btnSave);
            _toolPanel.Controls.Add(btnSaveAs);
            _toolPanel.Controls.Add(lblTemplate);
            _toolPanel.Controls.Add(_cmbTemplates);

            btnNew.Location = new System.Drawing.Point(8, 8);
            btnOpen.Location = new System.Drawing.Point(88, 8);
            btnSave.Location = new System.Drawing.Point(168, 8);
            btnSaveAs.Location = new System.Drawing.Point(248, 8);

            Controls.Add(_toolPanel);
            Controls.SetChildIndex(_toolPanel, Controls.Count - 1);
        }

        private static SimpleButton CreateToolButton(string caption, EventHandler click)
        {
            var button = new SimpleButton
            {
                Text = caption,
                Width = 72,
                Height = 28,
            };
            button.Click += click;
            return button;
        }

        private void WireFileCommands()
        {
            reportDesigner1.DesignPanelLoaded += ReportDesigner1_DesignPanelLoaded;
        }

        private void ReportDesigner1_DesignPanelLoaded(object sender, EventArgs e)
        {
            var panel = ActivePanel;
            if (panel?.Report == null)
                return;

            LabelReportHelper.BindDesignTimeDataSource(panel.Report);
            panel.ReportStateChanged -= DesignPanel_ReportStateChanged;
            panel.ReportStateChanged += DesignPanel_ReportStateChanged;
            _hasUnsavedChanges = false;
        }

        private void DesignPanel_ReportStateChanged(object sender, EventArgs e)
        {
            _hasUnsavedChanges = true;
        }

        private void RefreshTemplateList()
        {
            if (_cmbTemplates == null)
                return;

            _cmbTemplates.Properties.Items.Clear();
            foreach (var path in LabelTemplateStorage.GetTemplateFiles())
                _cmbTemplates.Properties.Items.Add(path);

            SelectTemplateInCombo(_currentTemplatePath);
        }

        private void SelectTemplateInCombo(string path)
        {
            if (_cmbTemplates == null || string.IsNullOrEmpty(path))
                return;

            var index = _cmbTemplates.Properties.Items
                .Cast<object>()
                .Select((item, i) => new { item, i })
                .FirstOrDefault(x => string.Equals(x.item?.ToString(), path, StringComparison.OrdinalIgnoreCase))?.i ?? -1;

            if (index >= 0)
                _cmbTemplates.SelectedIndex = index;
        }

        private XRDesignPanel ActivePanel => reportDesigner1.ActiveDesignPanel;

        private XtraReport ActiveReport => ActivePanel?.Report;

        private void OpenNewReport()
        {
            _currentTemplatePath = null;
            _hasUnsavedChanges = false;
            reportDesigner1.OpenReport(LabelReportHelper.CreateNewReport());
            UpdateCaption();
        }

        private void OpenReportFromFile(string filePath)
        {
            try
            {
                _currentTemplatePath = filePath;
                _hasUnsavedChanges = false;
                reportDesigner1.OpenReport(LabelReportHelper.LoadFromFile(filePath));
                SelectTemplateInCombo(filePath);
                UpdateCaption();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "打开模板失败：\n" + ex.Message, "标签设计", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateCaption()
        {
            var fileName = string.IsNullOrEmpty(_currentTemplatePath)
                ? "未命名"
                : Path.GetFileName(_currentTemplatePath);
            bsiHint.Caption = "当前模板：" + fileName + "  |  目录：" + LabelTemplateStorage.TemplatesDirectory;
        }

        private bool TrySaveCurrent(bool saveAs)
        {
            var report = ActiveReport;
            if (report == null)
            {
                XtraMessageBox.Show(this, "没有可保存的报表。", "标签设计", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            var targetPath = _currentTemplatePath;
            if (saveAs || string.IsNullOrEmpty(targetPath))
            {
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Title = "保存标签模板";
                    dialog.Filter = "DevExpress 报表 (*.repx)|*.repx";
                    dialog.InitialDirectory = LabelTemplateStorage.TemplatesDirectory;
                    dialog.FileName = string.IsNullOrEmpty(_currentTemplatePath)
                        ? "新标签.repx"
                        : Path.GetFileName(_currentTemplatePath);
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return false;
                    targetPath = dialog.FileName;
                }
            }

            try
            {
                LabelReportHelper.SaveToFile(report, targetPath);
                _currentTemplatePath = targetPath;
                _hasUnsavedChanges = false;
                RefreshTemplateList();
                SelectTemplateInCombo(targetPath);
                UpdateCaption();
                return true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "保存失败：\n" + ex.Message, "标签设计", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;
            OpenNewReport();
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "打开标签模板";
                dialog.Filter = "DevExpress 报表 (*.repx)|*.repx";
                dialog.InitialDirectory = LabelTemplateStorage.TemplatesDirectory;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                OpenReportFromFile(dialog.FileName);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e) => TrySaveCurrent(saveAs: false);

        private void BtnSaveAs_Click(object sender, EventArgs e) => TrySaveCurrent(saveAs: true);

        private void CmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cmbTemplates?.EditValue == null)
                return;

            var path = _cmbTemplates.EditValue.ToString();
            if (string.IsNullOrEmpty(path) || string.Equals(path, _currentTemplatePath, StringComparison.OrdinalIgnoreCase))
                return;

            if (!ConfirmDiscardChanges())
            {
                SelectTemplateInCombo(_currentTemplatePath);
                return;
            }

            OpenReportFromFile(path);
        }

        private bool ConfirmDiscardChanges()
        {
            if (!_hasUnsavedChanges)
                return true;

            var result = XtraMessageBox.Show(
                this,
                "当前模板有未保存的修改，是否继续？",
                "标签设计",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            return result == DialogResult.Yes;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_hasUnsavedChanges && !ConfirmDiscardChanges())
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }
    }
}
