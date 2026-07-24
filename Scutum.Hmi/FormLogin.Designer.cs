namespace Scutum.Hmi
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            this.panelBrand = new DevExpress.XtraEditors.PanelControl();
            this.lblVersion = new DevExpress.XtraEditors.LabelControl();
            this.lblBrandHint = new DevExpress.XtraEditors.LabelControl();
            this.imgLogo = new DevExpress.XtraEditors.PictureEdit();
            this.panelForm = new DevExpress.XtraEditors.PanelControl();
            this.lblCpuId = new DevExpress.XtraEditors.LabelControl();
            this.btnQuit = new DevExpress.XtraEditors.SimpleButton();
            this.btnLogin = new DevExpress.XtraEditors.SimpleButton();
            this.txtPassword = new DevExpress.XtraEditors.TextEdit();
            this.txtUserCode = new DevExpress.XtraEditors.TextEdit();
            this.lblFieldPassword = new DevExpress.XtraEditors.LabelControl();
            this.lblFieldUser = new DevExpress.XtraEditors.LabelControl();
            this.lblSubtitle = new DevExpress.XtraEditors.LabelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblGreeting = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelBrand)).BeginInit();
            this.panelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgLogo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelForm)).BeginInit();
            this.panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserCode.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBrand
            // 
            this.panelBrand.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelBrand.Controls.Add(this.lblVersion);
            this.panelBrand.Controls.Add(this.lblBrandHint);
            this.panelBrand.Controls.Add(this.imgLogo);
            this.panelBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelBrand.Location = new System.Drawing.Point(0, 0);
            this.panelBrand.Name = "panelBrand";
            this.panelBrand.Size = new System.Drawing.Size(300, 460);
            this.panelBrand.TabIndex = 0;
            // 
            // lblVersion
            // 
            this.lblVersion.Appearance.Options.UseTextOptions = true;
            this.lblVersion.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblVersion.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblVersion.Location = new System.Drawing.Point(28, 420);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(244, 24);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "v0.0.0.0";
            // 
            // lblBrandHint
            // 
            this.lblBrandHint.Appearance.Options.UseTextOptions = true;
            this.lblBrandHint.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBrandHint.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBrandHint.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBrandHint.Location = new System.Drawing.Point(28, 230);
            this.lblBrandHint.Name = "lblBrandHint";
            this.lblBrandHint.Size = new System.Drawing.Size(244, 48);
            this.lblBrandHint.TabIndex = 1;
            this.lblBrandHint.Text = "周转箱 · 包装箱 · 即扫即打";
            // 
            // imgLogo
            // 
            this.imgLogo.EditValue = global::Scutum.Hmi.Properties.Resources.DecaLogo;
            this.imgLogo.Location = new System.Drawing.Point(36, 120);
            this.imgLogo.Name = "imgLogo";
            this.imgLogo.Properties.AllowFocused = false;
            this.imgLogo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.imgLogo.Properties.ReadOnly = true;
            this.imgLogo.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.imgLogo.Properties.ShowMenu = false;
            this.imgLogo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.imgLogo.Size = new System.Drawing.Size(228, 90);
            this.imgLogo.TabIndex = 0;
            this.imgLogo.TabStop = false;
            // 
            // panelForm
            // 
            this.panelForm.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelForm.Controls.Add(this.lblCpuId);
            this.panelForm.Controls.Add(this.btnQuit);
            this.panelForm.Controls.Add(this.btnLogin);
            this.panelForm.Controls.Add(this.txtPassword);
            this.panelForm.Controls.Add(this.txtUserCode);
            this.panelForm.Controls.Add(this.lblFieldPassword);
            this.panelForm.Controls.Add(this.lblFieldUser);
            this.panelForm.Controls.Add(this.lblSubtitle);
            this.panelForm.Controls.Add(this.lblTitle);
            this.panelForm.Controls.Add(this.lblGreeting);
            this.panelForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelForm.Location = new System.Drawing.Point(300, 0);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(440, 460);
            this.panelForm.TabIndex = 1;
            // 
            // lblCpuId
            // 
            this.lblCpuId.Appearance.Options.UseTextOptions = true;
            this.lblCpuId.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblCpuId.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblCpuId.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCpuId.Location = new System.Drawing.Point(48, 430);
            this.lblCpuId.Name = "lblCpuId";
            this.lblCpuId.Size = new System.Drawing.Size(344, 20);
            this.lblCpuId.TabIndex = 9;
            this.lblCpuId.Text = "本机 CPUID：读取中…";
            this.lblCpuId.Click += new System.EventHandler(this.lblCpuId_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Location = new System.Drawing.Point(48, 392);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(344, 36);
            this.btnQuit.TabIndex = 4;
            this.btnQuit.Text = "暂时离开";
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(48, 336);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(344, 48);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "进入打印台  →";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.EnterMoveNextControl = false;
            this.txtPassword.Location = new System.Drawing.Point(48, 272);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Properties.AutoHeight = false;
            this.txtPassword.Properties.NullValuePrompt = "输入密码";
            this.txtPassword.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtPassword.Properties.UseSystemPasswordChar = true;
            this.txtPassword.Size = new System.Drawing.Size(344, 44);
            this.txtPassword.TabIndex = 2;
            // 
            // txtUserCode
            // 
            this.txtUserCode.EnterMoveNextControl = true;
            this.txtUserCode.Location = new System.Drawing.Point(48, 192);
            this.txtUserCode.Name = "txtUserCode";
            this.txtUserCode.Properties.AutoHeight = false;
            this.txtUserCode.Properties.NullValuePrompt = "输入用户名";
            this.txtUserCode.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtUserCode.Size = new System.Drawing.Size(344, 44);
            this.txtUserCode.TabIndex = 1;
            // 
            // lblFieldPassword
            // 
            this.lblFieldPassword.Location = new System.Drawing.Point(48, 250);
            this.lblFieldPassword.Name = "lblFieldPassword";
            this.lblFieldPassword.Size = new System.Drawing.Size(24, 14);
            this.lblFieldPassword.TabIndex = 8;
            this.lblFieldPassword.Text = "密码";
            // 
            // lblFieldUser
            // 
            this.lblFieldUser.Location = new System.Drawing.Point(48, 170);
            this.lblFieldUser.Name = "lblFieldUser";
            this.lblFieldUser.Size = new System.Drawing.Size(36, 14);
            this.lblFieldUser.TabIndex = 7;
            this.lblFieldUser.Text = "用户名";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Appearance.Options.UseTextOptions = true;
            this.lblSubtitle.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblSubtitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSubtitle.Location = new System.Drawing.Point(48, 118);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(344, 36);
            this.lblSubtitle.TabIndex = 6;
            this.lblSubtitle.Text = "登录后即可设计模板、打印周转箱与包装箱标签";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitle.Location = new System.Drawing.Point(48, 72);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(344, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "欢迎回来";
            // 
            // lblGreeting
            // 
            this.lblGreeting.Location = new System.Drawing.Point(48, 48);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(40, 14);
            this.lblGreeting.TabIndex = 4;
            this.lblGreeting.Text = "Label Print Station";
            // 
            // FormLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 460);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("FormLogin.IconOptions.Image")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "登录";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelBrand)).EndInit();
            this.panelBrand.ResumeLayout(false);
            this.panelBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgLogo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelForm)).EndInit();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserCode.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelBrand;
        private DevExpress.XtraEditors.PanelControl panelForm;
        private DevExpress.XtraEditors.PictureEdit imgLogo;
        private DevExpress.XtraEditors.LabelControl lblVersion;
        private DevExpress.XtraEditors.LabelControl lblBrandHint;
        private DevExpress.XtraEditors.LabelControl lblGreeting;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblSubtitle;
        private DevExpress.XtraEditors.LabelControl lblFieldUser;
        private DevExpress.XtraEditors.LabelControl lblFieldPassword;
        private DevExpress.XtraEditors.TextEdit txtUserCode;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.SimpleButton btnLogin;
        private DevExpress.XtraEditors.SimpleButton btnQuit;
        private DevExpress.XtraEditors.LabelControl lblCpuId;
    }
}
