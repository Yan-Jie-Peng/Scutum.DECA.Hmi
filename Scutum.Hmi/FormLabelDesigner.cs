using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.UserDesigner;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class FormLabelDesigner : XtraForm
    {
        private string _currentTemplatePath;
        private PanelControl _toolPanel;
        private ComboBoxEdit _cmbTemplates;
        private ComboBoxEdit _cmbTemplateCategory;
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

            rptDesigner.Form = this;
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
            var btnSync = CreateToolButton("云端同步", BtnSync_Click);
            var btnUpload = CreateToolButton("上传云端", BtnUpload_Click);

            _cmbTemplates = new ComboBoxEdit
            {
                Width = 280,
                Location = new System.Drawing.Point(340, 8),
            };
            _cmbTemplates.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            _cmbTemplates.SelectedIndexChanged += CmbTemplates_SelectedIndexChanged;

            _cmbTemplateCategory = new ComboBoxEdit
            {
                Width = 120,
                Location = new System.Drawing.Point(630, 8),
            };
            _cmbTemplateCategory.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            _cmbTemplateCategory.Properties.Items.AddRange(new object[] { "全部模板", "周转箱", "包装箱" });
            _cmbTemplateCategory.SelectedIndex = 0;
            _cmbTemplateCategory.SelectedIndexChanged += CmbTemplateCategory_SelectedIndexChanged;

            var lblTemplate = new LabelControl
            {
                Text = "模板：",
                Location = new System.Drawing.Point(280, 12),
                AutoSizeMode = LabelAutoSizeMode.Default,
            };

            var lblCategory = new LabelControl
            {
                Text = "分类：",
                Location = new System.Drawing.Point(580, 12),
                AutoSizeMode = LabelAutoSizeMode.Default,
            };

            _toolPanel.Controls.Add(btnNew);
            _toolPanel.Controls.Add(btnOpen);
            _toolPanel.Controls.Add(btnSave);
            _toolPanel.Controls.Add(btnSaveAs);
            _toolPanel.Controls.Add(btnSync);
            _toolPanel.Controls.Add(btnUpload);
            _toolPanel.Controls.Add(lblTemplate);
            _toolPanel.Controls.Add(_cmbTemplates);
            _toolPanel.Controls.Add(lblCategory);
            _toolPanel.Controls.Add(_cmbTemplateCategory);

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
            rptDesigner.DesignPanelLoaded += ReportDesigner1_DesignPanelLoaded;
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
            {
                if (!MatchesTemplateCategory(path))
                    continue;
                _cmbTemplates.Properties.Items.Add(path);
            }

            SelectTemplateInCombo(_currentTemplatePath);
        }

        private bool MatchesTemplateCategory(string path)
        {
            if (_cmbTemplateCategory == null || _cmbTemplateCategory.SelectedIndex <= 0)
                return true;

            var name = Path.GetFileNameWithoutExtension(path) ?? string.Empty;
            var category = _cmbTemplateCategory.SelectedIndex;
            if (category == 1)
                return PrintTemplateCatalog.ContainerTemplateNames
                    .Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
            if (category == 2)
                return PrintTemplateCatalog.PackageTemplateNames
                    .Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
            return true;
        }

        private void CmbTemplateCategory_SelectedIndexChanged(object sender, EventArgs e) =>
            RefreshTemplateList();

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

        private XRDesignPanel ActivePanel => rptDesigner.ActiveDesignPanel;

        private XtraReport ActiveReport => ActivePanel?.Report;

        private void OpenNewReport()
        {
            _currentTemplatePath = null;
            _hasUnsavedChanges = false;
            rptDesigner.OpenReport(LabelReportHelper.CreateNewReport());
            UpdateCaption();
        }

        private void OpenReportFromFile(string filePath)
        {
            try
            {
                _currentTemplatePath = filePath;
                _hasUnsavedChanges = false;
                rptDesigner.OpenReport(LabelReportHelper.LoadFromFile(filePath));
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

        private void BtnSync_Click(object sender, EventArgs e)
        {
            try
            {
                PrintTemplateSyncService.SyncAll(msg => bsiHint.Caption = msg);
                RefreshTemplateList();
                XtraMessageBox.Show(this, "模板已从云端同步。", "标签设计", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "同步失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            if (!TrySaveCurrent(saveAs: false))
                return;

            var name = Path.GetFileNameWithoutExtension(_currentTemplatePath ?? "");
            foreach (var tplName in PrintTemplateCatalog.AllTemplateNames)
            {
                if (name.Contains(tplName) || string.Equals(name, tplName, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        var bytes = File.ReadAllBytes(_currentTemplatePath);
                        PrintTemplateSyncService.UploadTemplate(tplName, bytes);
                        XtraMessageBox.Show(this, "已上传到云端：" + tplName, "标签设计", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show(this, ex.Message, "上传失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }
            }

            XtraMessageBox.Show(this, "无法识别模板名称，请使用标准模板文件名。", "标签设计", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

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
