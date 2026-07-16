using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace Scutum.Hmi
{
    /// <summary>
    /// 年轻化消息弹框：信息 / 成功 / 警告 / 确认。
    /// </summary>
    public sealed class FormYouthfulMsg : XtraForm
    {
        private static readonly Color FormBg = Color.FromArgb(252, 252, 254);
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color AccentPressed = Color.FromArgb(200, 28, 42);
        private static readonly Color SuccessTone = Color.FromArgb(34, 170, 120);
        private static readonly Color SuccessHover = Color.FromArgb(42, 190, 138);
        private static readonly Color WarnTone = Color.FromArgb(230, 150, 40);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextMute = Color.FromArgb(110, 118, 136);
        private static readonly Color SecondaryBg = Color.FromArgb(241, 243, 248);
        private static readonly Color SecondaryHover = Color.FromArgb(255, 236, 238);

        private readonly LabelControl _lblTitle;
        private readonly LabelControl _lblMessage;
        private readonly PanelControl _badge;
        private readonly SimpleButton _btnPrimary;
        private readonly SimpleButton _btnSecondary;
        private readonly SimpleButton _btnTertiary;
        private MessageKind _kind = MessageKind.Info;
        private Color _tone = Accent;

        private FormYouthfulMsg()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 230);
            Font = new Font("微软雅黑", 10F);
            DoubleBuffered = true;

            LookAndFeel.UseDefaultLookAndFeel = false;
            LookAndFeel.Style = LookAndFeelStyle.Flat;
            Appearance.BackColor = FormBg;
            Appearance.Options.UseBackColor = true;

            _badge = new PanelControl
            {
                Location = new Point(28, 28),
                Size = new Size(44, 44),
                BorderStyle = BorderStyles.NoBorder,
            };
            _badge.LookAndFeel.UseDefaultLookAndFeel = false;
            _badge.LookAndFeel.Style = LookAndFeelStyle.Flat;
            _badge.Appearance.BackColor = Color.FromArgb(236, 240, 247);
            _badge.Appearance.Options.UseBackColor = true;
            _badge.Paint += Badge_Paint;

            _lblTitle = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(88, 32),
                Size = new Size(300, 28),
            };
            _lblTitle.Appearance.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
            _lblTitle.Appearance.ForeColor = TextMain;
            _lblTitle.Appearance.Options.UseFont = true;
            _lblTitle.Appearance.Options.UseForeColor = true;

            _lblMessage = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(28, 92),
                Size = new Size(364, 72),
                AllowHtmlString = true,
            };
            _lblMessage.Appearance.Font = new Font("微软雅黑", 10F);
            _lblMessage.Appearance.ForeColor = TextMute;
            _lblMessage.Appearance.Options.UseFont = true;
            _lblMessage.Appearance.Options.UseForeColor = true;
            _lblMessage.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            _lblMessage.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            _lblMessage.Appearance.Options.UseTextOptions = true;

            _btnPrimary = new SimpleButton { Size = new Size(104, 36), Cursor = Cursors.Hand };
            _btnSecondary = new SimpleButton { Size = new Size(104, 36), Cursor = Cursors.Hand, Visible = false };
            _btnTertiary = new SimpleButton { Size = new Size(104, 36), Cursor = Cursors.Hand, Visible = false };

            Controls.Add(_badge);
            Controls.Add(_lblTitle);
            Controls.Add(_lblMessage);
            Controls.Add(_btnPrimary);
            Controls.Add(_btnSecondary);
            Controls.Add(_btnTertiary);

            Paint += Form_Paint;
            Shown += (s, e) => ApplyRoundedCorners(14);
            Resize += (s, e) => ApplyRoundedCorners(14);
        }

        public static void Info(IWin32Window owner, string message, string title = "提示")
        {
            using (var form = Create(title, message, MessageKind.Info, MessageButtons.Ok))
                form.ShowDialog(owner);
        }

        public static void Success(IWin32Window owner, string message, string title = "完成")
        {
            using (var form = Create(title, message, MessageKind.Success, MessageButtons.Ok))
                form.ShowDialog(owner);
        }

        public static void Warn(IWin32Window owner, string message, string title = "提醒")
        {
            using (var form = Create(title, message, MessageKind.Warn, MessageButtons.Ok))
                form.ShowDialog(owner);
        }

        public static DialogResult Confirm(
            IWin32Window owner,
            string message,
            string title = "确认",
            string yesText = "确认",
            string noText = "再想想")
        {
            using (var form = Create(title, message, MessageKind.Confirm, MessageButtons.YesNo, yesText, noText))
                return form.ShowDialog(owner);
        }

        public static DialogResult ConfirmYesNoCancel(IWin32Window owner, string message, string title = "确认")
        {
            using (var form = Create(title, message, MessageKind.Confirm, MessageButtons.YesNoCancel, "保存", "不保存", "取消"))
                return form.ShowDialog(owner);
        }

        private static FormYouthfulMsg Create(
            string title,
            string message,
            MessageKind kind,
            MessageButtons buttons,
            string primaryText = null,
            string secondaryText = null,
            string tertiaryText = null)
        {
            var form = new FormYouthfulMsg();
            form._lblTitle.Text = title ?? string.Empty;
            form._lblMessage.Text = (message ?? string.Empty).Replace("\n", "<br>");
            form.ApplyKind(kind);
            form.ApplyButtons(buttons, kind, primaryText, secondaryText, tertiaryText);
            return form;
        }

        private void ApplyKind(MessageKind kind)
        {
            _kind = kind;
            switch (kind)
            {
                case MessageKind.Success:
                    _tone = SuccessTone;
                    _badge.Appearance.BackColor = Color.FromArgb(230, 248, 240);
                    break;
                case MessageKind.Warn:
                    _tone = WarnTone;
                    _badge.Appearance.BackColor = Color.FromArgb(255, 244, 224);
                    break;
                case MessageKind.Confirm:
                    _tone = Accent;
                    _badge.Appearance.BackColor = Color.FromArgb(255, 236, 238);
                    break;
                default:
                    _tone = Color.FromArgb(58, 76, 110);
                    _badge.Appearance.BackColor = Color.FromArgb(236, 240, 247);
                    break;
            }
        }

        private void ApplyButtons(
            MessageButtons buttons,
            MessageKind kind,
            string primaryText,
            string secondaryText,
            string tertiaryText)
        {
            _btnSecondary.Visible = false;
            _btnTertiary.Visible = false;

            var primaryTone = kind == MessageKind.Success ? SuccessTone : Accent;
            var primaryHover = kind == MessageKind.Success ? SuccessHover : AccentHover;

            if (buttons == MessageButtons.Ok)
            {
                StylePrimary(_btnPrimary, primaryText ?? "好的", primaryTone, primaryHover);
                _btnPrimary.DialogResult = DialogResult.OK;
                AcceptButton = _btnPrimary;
                LayoutButtons(1);
                return;
            }

            if (buttons == MessageButtons.YesNo)
            {
                StyleSecondary(_btnSecondary, secondaryText ?? "再想想");
                _btnSecondary.DialogResult = DialogResult.No;
                StylePrimary(_btnPrimary, primaryText ?? "确认", primaryTone, primaryHover);
                _btnPrimary.DialogResult = DialogResult.Yes;
                AcceptButton = _btnPrimary;
                CancelButton = _btnSecondary;
                LayoutButtons(2);
                return;
            }

            StyleGhost(_btnTertiary, tertiaryText ?? "取消");
            _btnTertiary.DialogResult = DialogResult.Cancel;
            StyleSecondary(_btnSecondary, secondaryText ?? "不保存");
            _btnSecondary.DialogResult = DialogResult.No;
            StylePrimary(_btnPrimary, primaryText ?? "保存", primaryTone, primaryHover);
            _btnPrimary.DialogResult = DialogResult.Yes;
            AcceptButton = _btnPrimary;
            CancelButton = _btnTertiary;
            LayoutButtons(3);
        }

        private void LayoutButtons(int count)
        {
            const int gap = 10;
            const int right = 28;
            const int bottom = 28;
            var y = ClientSize.Height - bottom - 36;

            if (count == 1)
            {
                _btnPrimary.Location = new Point(ClientSize.Width - right - _btnPrimary.Width, y);
                return;
            }

            if (count == 2)
            {
                _btnPrimary.Location = new Point(ClientSize.Width - right - _btnPrimary.Width, y);
                _btnSecondary.Visible = true;
                _btnSecondary.Location = new Point(_btnPrimary.Left - gap - _btnSecondary.Width, y);
                return;
            }

            _btnPrimary.Location = new Point(ClientSize.Width - right - _btnPrimary.Width, y);
            _btnSecondary.Visible = true;
            _btnSecondary.Location = new Point(_btnPrimary.Left - gap - _btnSecondary.Width, y);
            _btnTertiary.Visible = true;
            _btnTertiary.Location = new Point(_btnSecondary.Left - gap - _btnTertiary.Width, y);
        }

        private static void StylePrimary(SimpleButton button, string text, Color back, Color hover)
        {
            button.Text = text;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = back;
            button.Appearance.ForeColor = Color.White;
            button.Appearance.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.AppearanceHovered.BackColor = hover;
            button.AppearanceHovered.ForeColor = Color.White;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearancePressed.BackColor = AccentPressed;
            button.AppearancePressed.ForeColor = Color.White;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
        }

        private static void StyleSecondary(SimpleButton button, string text)
        {
            button.Text = text;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = SecondaryBg;
            button.Appearance.ForeColor = TextMain;
            button.Appearance.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.AppearanceHovered.BackColor = SecondaryHover;
            button.AppearanceHovered.ForeColor = Accent;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearancePressed.BackColor = Color.FromArgb(255, 220, 224);
            button.AppearancePressed.ForeColor = AccentPressed;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
        }

        private static void StyleGhost(SimpleButton button, string text)
        {
            button.Text = text;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = Color.Transparent;
            button.Appearance.ForeColor = TextMute;
            button.Appearance.Font = new Font("微软雅黑", 10F);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.AppearanceHovered.BackColor = SecondaryBg;
            button.AppearanceHovered.ForeColor = TextMain;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
        }

        private void Badge_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, _badge.Width - 1, _badge.Height - 1);
            using (var brush = new SolidBrush(_badge.Appearance.BackColor))
                g.FillEllipse(brush, rect);

            using (var pen = new Pen(_tone, 2.4f))
            using (var brush = new SolidBrush(_tone))
            using (var font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold))
            {
                var center = new PointF(_badge.Width / 2f, _badge.Height / 2f);
                switch (_kind)
                {
                    case MessageKind.Success:
                        g.DrawLines(pen, new[]
                        {
                            new PointF(center.X - 8, center.Y + 1),
                            new PointF(center.X - 2, center.Y + 7),
                            new PointF(center.X + 9, center.Y - 6),
                        });
                        break;
                    case MessageKind.Warn:
                        g.DrawString("!", font, brush, center.X - 5, center.Y - 12);
                        break;
                    case MessageKind.Confirm:
                        g.DrawString("?", font, brush, center.X - 7, center.Y - 12);
                        break;
                    default:
                        g.DrawString("i", font, brush, center.X - 4, center.Y - 12);
                        break;
                }
            }
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(232, 234, 240)))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            using (var accent = new SolidBrush(_tone))
                e.Graphics.FillRectangle(accent, 0, 0, Width, 3);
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

        private enum MessageKind
        {
            Info,
            Success,
            Warn,
            Confirm,
        }

        private enum MessageButtons
        {
            Ok,
            YesNo,
            YesNoCancel,
        }
    }
}
