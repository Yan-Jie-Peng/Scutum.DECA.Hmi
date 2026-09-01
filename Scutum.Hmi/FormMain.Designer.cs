namespace Scutum.Hmi
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ucContainer = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.panelNav = new DevExpress.XtraEditors.PanelControl();
            this.btnNavDesign = new DevExpress.XtraEditors.SimpleButton();
            this.btnNavHistory = new DevExpress.XtraEditors.SimpleButton();
            this.btnNavFixedLabel = new DevExpress.XtraEditors.SimpleButton();
            this.btnNavPackage = new DevExpress.XtraEditors.SimpleButton();
            this.btnNavContainer = new DevExpress.XtraEditors.SimpleButton();
            this.btnNavHome = new DevExpress.XtraEditors.SimpleButton();
            this.fluentDesignFormControl1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.fluentFormDefaultManager1 = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.panelNav)).BeginInit();
            this.panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentFormDefaultManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // ucContainer
            // 
            this.ucContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucContainer.Location = new System.Drawing.Point(240, 31);
            this.ucContainer.Name = "ucContainer";
            this.ucContainer.Size = new System.Drawing.Size(915, 724);
            this.ucContainer.TabIndex = 0;
            // 
            // panelNav
            // 
            this.panelNav.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelNav.Controls.Add(this.btnNavDesign);
            this.panelNav.Controls.Add(this.btnNavHistory);
            this.panelNav.Controls.Add(this.btnNavFixedLabel);
            this.panelNav.Controls.Add(this.btnNavPackage);
            this.panelNav.Controls.Add(this.btnNavContainer);
            this.panelNav.Controls.Add(this.btnNavHome);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelNav.Location = new System.Drawing.Point(0, 31);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(240, 724);
            this.panelNav.TabIndex = 1;
            // 
            // btnNavFixedLabel
            // 
            this.btnNavFixedLabel.Location = new System.Drawing.Point(24, 420);
            this.btnNavFixedLabel.Name = "btnNavFixedLabel";
            this.btnNavFixedLabel.Size = new System.Drawing.Size(192, 112);
            this.btnNavFixedLabel.TabIndex = 5;
            this.btnNavFixedLabel.Text = "固定标签";
            this.btnNavFixedLabel.Click += new System.EventHandler(this.btnFixedLabelPrint_Click);
            // 
            // btnNavHistory
            // 
            this.btnNavHistory.Location = new System.Drawing.Point(24, 544);
            this.btnNavHistory.Name = "btnNavHistory";
            this.btnNavHistory.Size = new System.Drawing.Size(192, 112);
            this.btnNavHistory.TabIndex = 3;
            this.btnNavHistory.Text = "打印记录";
            this.btnNavHistory.Click += new System.EventHandler(this.btnPrintHistory_Click);
            // 
            // btnNavPackage
            // 
            this.btnNavPackage.Location = new System.Drawing.Point(24, 296);
            this.btnNavPackage.Name = "btnNavPackage";
            this.btnNavPackage.Size = new System.Drawing.Size(192, 112);
            this.btnNavPackage.TabIndex = 2;
            this.btnNavPackage.Text = "包装箱标签";
            this.btnNavPackage.Click += new System.EventHandler(this.btnPackagePrint_Click);
            // 
            // btnNavContainer
            // 
            this.btnNavContainer.Location = new System.Drawing.Point(24, 172);
            this.btnNavContainer.Name = "btnNavContainer";
            this.btnNavContainer.Size = new System.Drawing.Size(192, 112);
            this.btnNavContainer.TabIndex = 1;
            this.btnNavContainer.Text = "周转箱标签";
            this.btnNavContainer.Click += new System.EventHandler(this.btnContainerPrint_Click);
            // 
            // btnNavHome
            // 
            this.btnNavHome.Location = new System.Drawing.Point(24, 28);
            this.btnNavHome.Name = "btnNavHome";
            this.btnNavHome.Size = new System.Drawing.Size(192, 112);
            this.btnNavHome.TabIndex = 0;
            this.btnNavHome.Text = "主页";
            this.btnNavHome.Click += new System.EventHandler(this.btnNavHome_Click);
            // 
            // btnNavDesign
            // 
            this.btnNavDesign.Location = new System.Drawing.Point(24, 668);
            this.btnNavDesign.Name = "btnNavDesign";
            this.btnNavDesign.Size = new System.Drawing.Size(192, 112);
            this.btnNavDesign.TabIndex = 4;
            this.btnNavDesign.Text = "标签设计";
            this.btnNavDesign.Click += new System.EventHandler(this.btnLabelDesigner_Click);
            // 
            // fluentDesignFormControl1
            // 
            this.fluentDesignFormControl1.FluentDesignForm = this;
            this.fluentDesignFormControl1.Location = new System.Drawing.Point(0, 0);
            this.fluentDesignFormControl1.Manager = this.fluentFormDefaultManager1;
            this.fluentDesignFormControl1.Name = "fluentDesignFormControl1";
            this.fluentDesignFormControl1.Size = new System.Drawing.Size(1155, 31);
            this.fluentDesignFormControl1.TabIndex = 2;
            this.fluentDesignFormControl1.TabStop = false;
            // 
            // fluentFormDefaultManager1
            // 
            this.fluentFormDefaultManager1.Form = this;
            this.fluentFormDefaultManager1.MaxItemId = 1;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1155, 755);
            this.ControlContainer = this.ucContainer;
            this.Controls.Add(this.ucContainer);
            this.Controls.Add(this.panelNav);
            this.Controls.Add(this.fluentDesignFormControl1);
            this.FluentDesignFormControl = this.fluentDesignFormControl1;
            this.IconOptions.Image = global::Scutum.Hmi.Properties.Resources.DecaLogo;
            this.Name = "FormMain";
            this.Text = "DECA 标签打印台";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.panelNav)).EndInit();
            this.panelNav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentFormDefaultManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer ucContainer;
        private DevExpress.XtraEditors.PanelControl panelNav;
        private DevExpress.XtraEditors.SimpleButton btnNavHome;
        private DevExpress.XtraEditors.SimpleButton btnNavContainer;
        private DevExpress.XtraEditors.SimpleButton btnNavPackage;
        private DevExpress.XtraEditors.SimpleButton btnNavFixedLabel;
        private DevExpress.XtraEditors.SimpleButton btnNavHistory;
        private DevExpress.XtraEditors.SimpleButton btnNavDesign;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentFormDefaultManager1;
    }
}
