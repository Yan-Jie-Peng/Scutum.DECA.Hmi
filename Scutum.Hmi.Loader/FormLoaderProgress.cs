using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace Scutum.Hmi.Loader
{
    public partial class FormLoaderProgress : Form, ILoaderProgress
    {
        // 与主 HMI 年轻化配色一致：清爽浅色 + 活力珊瑚红
        private static readonly Color BrandTop = Color.FromArgb(255, 72, 88);
        private static readonly Color BrandBottom = Color.FromArgb(220, 28, 48);
        private static readonly Color FormBg = Color.FromArgb(252, 252, 254);
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color TrackBg = Color.FromArgb(241, 243, 248);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextMute = Color.FromArgb(128, 136, 152);
        private static readonly Color Border = Color.FromArgb(232, 234, 240);
        private static readonly Color WarnTone = Color.FromArgb(230, 150, 40);

        private int _percent;
        private Color _progressTone = Accent;
        private Point _dragOffset;
        private bool _dragging;
        private Image _logo;

        public FormLoaderProgress()
        {
            InitializeComponent();
            ApplyYouthfulStyle();
            EnableFormDrag();
        }

        public void SetStatus(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(SetStatus), message);
                return;
            }
            lblStatus.ForeColor = TextMute;
            lblStatus.Text = message ?? string.Empty;
        }

        public void SetProgress(int percent)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<int>(SetProgress), percent);
                return;
            }
            _percent = Math.Max(0, Math.Min(100, percent));
            lblPercent.Text = _percent + "%";
            panelProgress.Invalidate();
        }

        public void ShowError(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(ShowError), message);
                return;
            }
            _progressTone = WarnTone;
            lblEyebrow.ForeColor = WarnTone;
            lblEyebrow.Text = "UPDATE FAILED";
            lblStatus.ForeColor = WarnTone;
            lblStatus.Text = message ?? string.Empty;
            panelProgress.Invalidate();
            Invalidate();
        }

        private void ApplyYouthfulStyle()
        {
            BackColor = FormBg;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = true;
            DoubleBuffered = true;
            TryApplyAppIcon();

            lblEyebrow.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            lblEyebrow.ForeColor = Accent;
            lblEyebrow.BackColor = Color.Transparent;

            lblTitle.Font = new Font("微软雅黑", 16F, FontStyle.Bold);
            lblTitle.ForeColor = TextMain;
            lblTitle.BackColor = Color.Transparent;

            lblStatus.Font = new Font("微软雅黑", 10F);
            lblStatus.ForeColor = TextMute;
            lblStatus.BackColor = Color.Transparent;

            lblPercent.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            lblPercent.ForeColor = Accent;
            lblPercent.BackColor = Color.Transparent;

            panelBrand.BackColor = BrandBottom;
            panelBrand.Paint += PanelBrand_Paint;

            panelProgress.BackColor = Color.Transparent;
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(panelProgress, true, null);
            panelProgress.Paint += PanelProgress_Paint;

            _logo = LoadEmbeddedLogo();
            if (_logo != null)
            {
                picLogo.Image = _logo;
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                picLogo.BackColor = Color.Transparent;
            }

            Paint += Form_Paint;
        }

        private void TryApplyAppIcon()
        {
            try
            {
                var exe = Application.ExecutablePath;
                if (!string.IsNullOrEmpty(exe) && System.IO.File.Exists(exe))
                    Icon = Icon.ExtractAssociatedIcon(exe);
            }
            catch
            {
                // 图标非关键路径，忽略
            }
        }

        private static Image LoadEmbeddedLogo()
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                const string name = "Scutum.Hmi.Loader.Resources.DecaLogo.png";
                using (var stream = asm.GetManifestResourceStream(name))
                {
                    if (stream == null)
                        return null;
                    using (var img = Image.FromStream(stream))
                        return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        private void PanelBrand_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = panelBrand.ClientRectangle;
            using (var brush = new LinearGradientBrush(rect, BrandTop, BrandBottom, LinearGradientMode.Vertical))
                g.FillRectangle(brush, rect);

            using (var blob = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
            {
                g.FillEllipse(blob, -30, -20, 120, 100);
                g.FillEllipse(blob, 20, 120, 90, 90);
            }

            using (var ring = new Pen(Color.FromArgb(55, 255, 255, 255), 1.5f))
                g.DrawEllipse(ring, 28, 40, 48, 48);
        }

        private void PanelProgress_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = panelProgress.ClientRectangle;
            int radius = bounds.Height / 2;

            using (var path = CreateRoundRect(bounds, radius))
            using (var track = new SolidBrush(TrackBg))
                g.FillPath(track, path);

            if (_percent <= 0)
                return;

            int fillWidth = Math.Max(radius * 2, (int)(bounds.Width * (_percent / 100.0)));
            fillWidth = Math.Min(fillWidth, bounds.Width);
            var fillRect = new Rectangle(bounds.X, bounds.Y, fillWidth, bounds.Height);
            using (var path = CreateRoundRect(fillRect, radius))
            using (var fill = new SolidBrush(_progressTone))
                g.FillPath(fill, path);
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Border))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            using (var accent = new SolidBrush(_progressTone))
                e.Graphics.FillRectangle(accent, panelBrand.Width, 0, Width - panelBrand.Width, 3);
        }

        private static GraphicsPath CreateRoundRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void EnableFormDrag()
        {
            AttachDragHandlers(this);
            AttachDragHandlers(panelBrand);
            AttachDragHandlers(picLogo);
            AttachDragHandlers(lblEyebrow);
            AttachDragHandlers(lblTitle);
            AttachDragHandlers(lblStatus);
            AttachDragHandlers(lblPercent);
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
            var screen = ((Control)sender).PointToScreen(e.Location);
            _dragOffset = new Point(screen.X - Left, screen.Y - Top);
        }

        private void Drag_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging)
                return;
            var screen = ((Control)sender).PointToScreen(e.Location);
            Location = new Point(screen.X - _dragOffset.X, screen.Y - _dragOffset.Y);
        }

        private void Drag_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picLogo != null)
                picLogo.Image = null;
            if (_logo != null)
            {
                _logo.Dispose();
                _logo = null;
            }
            base.OnFormClosed(e);
        }
    }
}
