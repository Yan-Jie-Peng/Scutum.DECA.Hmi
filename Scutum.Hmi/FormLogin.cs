using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class FormLogin : XtraForm
    {
        // 年轻化配色：清爽浅色 + 活力珊瑚红（贴合 DECA Logo）
        private static readonly Color BrandTop = Color.FromArgb(255, 72, 88);
        private static readonly Color BrandBottom = Color.FromArgb(220, 28, 48);
        private static readonly Color FormBg = Color.FromArgb(252, 252, 254);
        private static readonly Color InputBg = Color.FromArgb(241, 243, 248);
        private static readonly Color InputFocus = Color.FromArgb(255, 236, 238);
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextMute = Color.FromArgb(128, 136, 152);
        private static readonly Color TextHint = Color.FromArgb(168, 174, 188);

        private Point _dragOffset;
        private bool _dragging;

        public FormLogin()
        {
            InitializeComponent();
            ApplyYouthfulStyle();
            EnableFormDrag();
        }

        private void ApplyYouthfulStyle()
        {
            LookAndFeel.UseDefaultLookAndFeel = false;
            LookAndFeel.Style = LookAndFeelStyle.Flat;
            Appearance.BackColor = FormBg;
            Appearance.Options.UseBackColor = true;

            StyleBrandPanel();
            StyleFormPanel();
            StyleLogo();
            StyleTypography();
            StyleVersionLabel();
            StyleInput(txtUserCode);
            StyleInput(txtPassword);
            StylePrimaryButton(btnLogin);
            StyleGhostButton(btnQuit);
            StyleCpuIdLabel();

            // 用户名回车 → 密码；密码回车 → 登录（AcceptButton）
            txtUserCode.EnterMoveNextControl = true;
            txtPassword.EnterMoveNextControl = false;
            AcceptButton = btnLogin;

            lblVersion.Text = AppVersion.Display;
            ApplyRoundedCorners(16);
        }

        private void StyleVersionLabel()
        {
            lblVersion.Appearance.Font = new Font("微软雅黑", 9F);
            lblVersion.Appearance.ForeColor = Color.FromArgb(200, 255, 255, 255);
            lblVersion.Appearance.Options.UseFont = true;
            lblVersion.Appearance.Options.UseForeColor = true;
            lblVersion.Appearance.Options.UseTextOptions = true;
            lblVersion.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        }

        private void StyleCpuIdLabel()
        {
            lblCpuId.Appearance.Font = new Font("微软雅黑", 8.5F);
            lblCpuId.Appearance.ForeColor = TextHint;
            lblCpuId.Appearance.Options.UseFont = true;
            lblCpuId.Appearance.Options.UseForeColor = true;
            lblCpuId.Appearance.Options.UseTextOptions = true;
            lblCpuId.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblCpuId.ToolTip = "点击复制本机 CPUID，用于模板白名单";
        }

        private void StyleBrandPanel()
        {
            panelBrand.LookAndFeel.UseDefaultLookAndFeel = false;
            panelBrand.LookAndFeel.Style = LookAndFeelStyle.Flat;
            panelBrand.BorderStyle = BorderStyles.NoBorder;
            panelBrand.Appearance.Options.UseBackColor = true;
            panelBrand.Appearance.BackColor = BrandBottom;
            panelBrand.Paint += PanelBrand_Paint;
        }

        private void StyleFormPanel()
        {
            panelForm.LookAndFeel.UseDefaultLookAndFeel = false;
            panelForm.LookAndFeel.Style = LookAndFeelStyle.Flat;
            panelForm.BorderStyle = BorderStyles.NoBorder;
            panelForm.Appearance.BackColor = FormBg;
            panelForm.Appearance.Options.UseBackColor = true;
        }

        private void StyleLogo()
        {
            imgLogo.Properties.Appearance.BackColor = Color.Transparent;
            imgLogo.Properties.Appearance.Options.UseBackColor = true;
            imgLogo.Properties.SizeMode = PictureSizeMode.Zoom;
            imgLogo.Properties.BorderStyle = BorderStyles.NoBorder;
            imgLogo.BackColor = Color.Transparent;
            imgLogo.Cursor = Cursors.SizeAll;
        }

        private void StyleTypography()
        {
            lblBrandHint.Appearance.Font = new Font("微软雅黑", 11F);
            lblBrandHint.Appearance.ForeColor = Color.FromArgb(255, 230, 232);
            lblBrandHint.Appearance.Options.UseFont = true;
            lblBrandHint.Appearance.Options.UseForeColor = true;
            lblBrandHint.Appearance.Options.UseTextOptions = true;
            lblBrandHint.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            lblGreeting.Appearance.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            lblGreeting.Appearance.ForeColor = Accent;
            lblGreeting.Appearance.Options.UseFont = true;
            lblGreeting.Appearance.Options.UseForeColor = true;

            lblTitle.Appearance.Font = new Font("微软雅黑", 26F, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = TextMain;
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseForeColor = true;

            lblSubtitle.Appearance.Font = new Font("微软雅黑", 10F);
            lblSubtitle.Appearance.ForeColor = TextMute;
            lblSubtitle.Appearance.Options.UseFont = true;
            lblSubtitle.Appearance.Options.UseForeColor = true;

            StyleFieldLabel(lblFieldUser);
            StyleFieldLabel(lblFieldPassword);
        }

        private void StyleFieldLabel(LabelControl label)
        {
            label.Appearance.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            label.Appearance.ForeColor = TextMute;
            label.Appearance.Options.UseFont = true;
            label.Appearance.Options.UseForeColor = true;
        }

        private void StyleInput(TextEdit edit)
        {
            edit.Properties.Appearance.BackColor = InputBg;
            edit.Properties.Appearance.ForeColor = TextMain;
            edit.Properties.Appearance.Font = new Font("微软雅黑", 11F);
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
            edit.Properties.Padding = new Padding(14, 0, 14, 0);
            edit.LookAndFeel.UseDefaultLookAndFeel = false;
            edit.LookAndFeel.Style = LookAndFeelStyle.Flat;
        }

        private void StylePrimaryButton(SimpleButton button)
        {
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
            button.AppearancePressed.BackColor = Color.FromArgb(200, 28, 42);
            button.AppearancePressed.ForeColor = Color.White;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
            button.Cursor = Cursors.Hand;
        }

        private void StyleGhostButton(SimpleButton button)
        {
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = Color.Transparent;
            button.Appearance.ForeColor = TextHint;
            button.Appearance.Font = new Font("微软雅黑", 10F);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.AppearanceHovered.BackColor = Color.Transparent;
            button.AppearanceHovered.ForeColor = Accent;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.Cursor = Cursors.Hand;
        }

        private void PanelBrand_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var brush = new LinearGradientBrush(
                panelBrand.ClientRectangle,
                BrandTop,
                BrandBottom,
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, panelBrand.ClientRectangle);
            }

            // 柔和光斑，增加年轻人气
            using (var blob = new SolidBrush(Color.FromArgb(48, 255, 255, 255)))
            {
                g.FillEllipse(blob, -60, -40, 220, 220);
                g.FillEllipse(blob, 140, 300, 240, 240);
            }

            using (var ring = new Pen(Color.FromArgb(55, 255, 255, 255), 2f))
            {
                g.DrawEllipse(ring, 40, 340, 90, 90);
                g.DrawEllipse(ring, 180, 40, 140, 140);
            }
        }

        private void ApplyRoundedCorners(int radius)
        {
            using (var path = new GraphicsPath())
            {
                var r = ClientRectangle;
                int d = radius * 2;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d - 1, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d - 1, r.Bottom - d - 1, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d - 1, d, d, 90, 90);
                path.CloseFigure();
                Region = new Region(path);
            }
        }

        private void EnableFormDrag()
        {
            AttachDragHandlers(this);
            AttachDragHandlers(panelBrand);
            AttachDragHandlers(panelForm);
            AttachDragHandlers(imgLogo);
            AttachDragHandlers(lblBrandHint);
            AttachDragHandlers(lblVersion);
            AttachDragHandlers(lblGreeting);
            AttachDragHandlers(lblTitle);
            AttachDragHandlers(lblSubtitle);
            AttachDragHandlers(lblFieldUser);
            AttachDragHandlers(lblFieldPassword);
            // lblCpuId 可点击复制，不挂拖拽
        }

        private void AttachDragHandlers(Control control)
        {
            control.MouseDown += Drag_MouseDown;
            control.MouseMove += Drag_MouseMove;
            control.MouseUp += Drag_MouseUp;
        }

        private void Drag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _dragging = true;
            _dragOffset = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
        }

        private void Drag_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging)
                return;

            Location = new Point(Cursor.Position.X - _dragOffset.X, Cursor.Position.Y - _dragOffset.Y);
        }

        private void Drag_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            string userCode = txtUserCode.Text.Trim();
            if (string.IsNullOrEmpty(userCode))
            {
                MessageBox.Show("先填一下用户名，才能进入打印台哦~", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserCode.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("密码还没填呢~", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string password = Md5Helper.GetMD5Hash(txtPassword.Text);
            btnLogin.Enabled = false;
            btnLogin.Text = "登录中...";
            Cursor = Cursors.WaitCursor;

            try
            {
                var apiPath = "api/SystemMgmt/Login?userCode=" + System.Uri.EscapeDataString(userCode) +
                    "&password=" + System.Uri.EscapeDataString(password);
                var execResult = ApiClient.Get<UserLoginDto>(apiPath);

                if (execResult != null && execResult.IsSuccess && execResult.Data != null)
                {
                    var user = execResult.Data;
                    GlobalArgs.Token = user.token;
                    GlobalArgs.UserId = user.UserId.ToString();
                    GlobalArgs.UserCode = user.UserCode;
                    GlobalArgs.UserName = user.UserName;
                    GlobalArgs.LoginDateTime = System.DateTime.Now;
                    TokenValidator.IsTokenValid(user.token);
                    try
                    {
                        DataPermissionService.LoadForCurrentUser(user.UserId);
                    }
                    catch (System.Exception ex)
                    {
                        GlobalArgs.Token = "";
                        DataPermissionService.Clear();
                        MessageBox.Show("登录成功，但加载车间权限失败：" + ex.Message, "提醒",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("登录失败：" + (execResult?.ExMsg ?? "未知错误"), "提醒", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("登录异常：" + ex.Message, "提醒", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "进入打印台  →";
                Cursor = Cursors.Default;
            }
        }

        private void btnQuit_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void FormLogin_Load(object sender, System.EventArgs e)
        {
            ApplyRoundedCorners(16);
            BindCpuId();

            if (!string.IsNullOrEmpty(GlobalArgs.UserCode))
            {
                txtUserCode.Text = GlobalArgs.UserCode;
                txtPassword.Focus();
            }
            else
            {
                txtUserCode.Focus();
            }
        }

        private void BindCpuId()
        {
            var cpuId = ClientIdentityHelper.GetCpuId();
            lblCpuId.Text = string.IsNullOrEmpty(cpuId)
                ? "本机 CPUID：无法读取"
                : "本机 CPUID：" + cpuId;
            lblCpuId.Tag = cpuId;
        }

        private void lblCpuId_Click(object sender, System.EventArgs e)
        {
            var cpuId = lblCpuId.Tag as string;
            if (string.IsNullOrEmpty(cpuId))
                return;

            try
            {
                Clipboard.SetText(cpuId);
                lblCpuId.Text = "已复制 CPUID：" + cpuId;
            }
            catch
            {
                // 剪贴板偶发占用，忽略
            }
        }
    }
}
