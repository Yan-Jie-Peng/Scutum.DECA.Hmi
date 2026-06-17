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
            this.accordionControl1 = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.accordionControlElement1 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnDuplexContainer = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnSimpleContainer = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnSimpleOldPack = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnSimple2Pack = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.accordionControlElement5 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnStandardPack = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnMwPack = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.accordionControlElementDesign = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnLabelDesigner = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.fluentDesignFormControl1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.fluentFormDefaultManager1 = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.accordionControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentFormDefaultManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // ucContainer
            // 
            this.ucContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucContainer.Location = new System.Drawing.Point(260, 31);
            this.ucContainer.Name = "ucContainer";
            this.ucContainer.Size = new System.Drawing.Size(895, 724);
            this.ucContainer.TabIndex = 0;
            // 
            // accordionControl1
            // 
            this.accordionControl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.accordionControl1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.accordionControlElement1,
            this.accordionControlElement5,
            this.accordionControlElementDesign});
            this.accordionControl1.Location = new System.Drawing.Point(0, 31);
            this.accordionControl1.Name = "accordionControl1";
            this.accordionControl1.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.accordionControl1.Size = new System.Drawing.Size(260, 724);
            this.accordionControl1.TabIndex = 1;
            this.accordionControl1.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            // 
            // accordionControlElement1
            // 
            this.accordionControlElement1.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.accordionControlElement1.Appearance.Default.Options.UseFont = true;
            this.accordionControlElement1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.btnDuplexContainer,
            this.btnSimpleContainer,
            this.btnSimpleOldPack,
            this.btnSimple2Pack});
            this.accordionControlElement1.Expanded = true;
            this.accordionControlElement1.HeaderTemplate.AddRange(new DevExpress.XtraBars.Navigation.HeaderElementInfo[] {
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.Text),
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.Image),
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.HeaderControl),
            new DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.ContextButtons)});
            this.accordionControlElement1.Name = "accordionControlElement1";
            this.accordionControlElement1.Text = "周转箱";
            // 
            // btnDuplexContainer
            // 
            this.btnDuplexContainer.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnDuplexContainer.Appearance.Default.Options.UseFont = true;
            this.btnDuplexContainer.Name = "btnDuplexContainer";
            this.btnDuplexContainer.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnDuplexContainer.Text = "双联周转箱";
            this.btnDuplexContainer.Click += new System.EventHandler(this.btnDuplexContainer_Click);
            // 
            // btnSimpleContainer
            // 
            this.btnSimpleContainer.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnSimpleContainer.Appearance.Default.Options.UseFont = true;
            this.btnSimpleContainer.Name = "btnSimpleContainer";
            this.btnSimpleContainer.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnSimpleContainer.Text = "单联周转箱";
            this.btnSimpleContainer.Click += new System.EventHandler(this.btnSimpleContainer_Click);
            // 
            // btnSimpleOldPack
            // 
            this.btnSimpleOldPack.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnSimpleOldPack.Appearance.Default.Options.UseFont = true;
            this.btnSimpleOldPack.Name = "btnSimpleOldPack";
            this.btnSimpleOldPack.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnSimpleOldPack.Text = "单联周转箱-旧版";
            this.btnSimpleOldPack.Click += new System.EventHandler(this.btnSimpleOldPack_Click);
            // 
            // btnSimple2Pack
            // 
            this.btnSimple2Pack.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnSimple2Pack.Appearance.Default.Options.UseFont = true;
            this.btnSimple2Pack.Name = "btnSimple2Pack";
            this.btnSimple2Pack.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnSimple2Pack.Text = "单联周转箱-2";
            this.btnSimple2Pack.Click += new System.EventHandler(this.btnSimple2Pack_Click);
            // 
            // accordionControlElement5
            // 
            this.accordionControlElement5.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.accordionControlElement5.Appearance.Default.Options.UseFont = true;
            this.accordionControlElement5.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.btnStandardPack,
            this.btnMwPack});
            this.accordionControlElement5.Expanded = true;
            this.accordionControlElement5.Name = "accordionControlElement5";
            this.accordionControlElement5.Text = "包装箱";
            // 
            // btnStandardPack
            // 
            this.btnStandardPack.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnStandardPack.Appearance.Default.Options.UseFont = true;
            this.btnStandardPack.Name = "btnStandardPack";
            this.btnStandardPack.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnStandardPack.Text = "标准产品包装箱";
            this.btnStandardPack.Click += new System.EventHandler(this.btnStandardPack_Click);
            // 
            // btnMwPack
            // 
            this.btnMwPack.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnMwPack.Appearance.Default.Options.UseFont = true;
            this.btnMwPack.Name = "btnMwPack";
            this.btnMwPack.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnMwPack.Text = "明纬产品包装箱";
            this.btnMwPack.Click += new System.EventHandler(this.btnMwPack_Click);
            // 
            // accordionControlElementDesign
            // 
            this.accordionControlElementDesign.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.accordionControlElementDesign.Appearance.Default.Options.UseFont = true;
            this.accordionControlElementDesign.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.btnLabelDesigner});
            this.accordionControlElementDesign.Expanded = true;
            this.accordionControlElementDesign.Name = "accordionControlElementDesign";
            this.accordionControlElementDesign.Text = "标签";
            // 
            // btnLabelDesigner
            // 
            this.btnLabelDesigner.Appearance.Default.Font = new System.Drawing.Font("微软雅黑", 13F);
            this.btnLabelDesigner.Appearance.Default.Options.UseFont = true;
            this.btnLabelDesigner.Name = "btnLabelDesigner";
            this.btnLabelDesigner.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.btnLabelDesigner.Text = "标签设计";
            this.btnLabelDesigner.Click += new System.EventHandler(this.btnLabelDesigner_Click);
            // 
            // fluentDesignFormControl1
            // 
            this.fluentDesignFormControl1.FluentDesignForm = this;
            this.fluentDesignFormControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonItem1});
            this.fluentDesignFormControl1.Location = new System.Drawing.Point(0, 0);
            this.fluentDesignFormControl1.Manager = this.fluentFormDefaultManager1;
            this.fluentDesignFormControl1.Name = "fluentDesignFormControl1";
            this.fluentDesignFormControl1.Size = new System.Drawing.Size(1155, 31);
            this.fluentDesignFormControl1.TabIndex = 2;
            this.fluentDesignFormControl1.TabStop = false;
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "barButtonItem1";
            this.barButtonItem1.Id = 0;
            this.barButtonItem1.Name = "barButtonItem1";
            // 
            // fluentFormDefaultManager1
            // 
            this.fluentFormDefaultManager1.Form = this;
            this.fluentFormDefaultManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonItem1});
            this.fluentFormDefaultManager1.MaxItemId = 1;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1155, 755);
            this.ControlContainer = this.ucContainer;
            this.Controls.Add(this.ucContainer);
            this.Controls.Add(this.accordionControl1);
            this.Controls.Add(this.fluentDesignFormControl1);
            this.FluentDesignFormControl = this.fluentDesignFormControl1;
            this.IconOptions.Image = global::Scutum.Hmi.Properties.Resources.DecaLogo;
            this.Name = "FormMain";
            this.NavigationControl = this.accordionControl1;
            this.Text = "进联电子";
            ((System.ComponentModel.ISupportInitialize)(this.accordionControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentFormDefaultManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer ucContainer;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionControl1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentFormDefaultManager1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnDuplexContainer;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnSimpleContainer;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnSimpleOldPack;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnSimple2Pack;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement5;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnStandardPack;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnMwPack;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElementDesign;
        private DevExpress.XtraBars.Navigation.AccordionControlElement btnLabelDesigner;
    }
}