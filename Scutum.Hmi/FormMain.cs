using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Extensions;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class FormMain : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        private static readonly Color Accent = Color.FromArgb(236, 42, 58);
        private static readonly Color AccentHover = Color.FromArgb(255, 68, 84);
        private static readonly Color NavBg = Color.FromArgb(255, 248, 249);
        private static readonly Color NavItemHover = Color.FromArgb(255, 232, 235);
        private static readonly Color ContentBg = Color.FromArgb(252, 252, 254);
        private static readonly Color TextMain = Color.FromArgb(36, 40, 52);
        private static readonly Color TextMute = Color.FromArgb(128, 136, 152);
        private static readonly Color TileBg = Color.FromArgb(241, 243, 248);
        private static readonly Color TileHover = Color.FromArgb(255, 236, 238);

        private SimpleButton _activeNavButton;
        private LabelControl _lblNavVersion;

        public FormMain()
        {
            InitializeComponent();
            ApplyShellBasics();
            Load += FormMain_Load;
            FormClosed += FormMain_FormClosed;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            RefreshWindowTitle();
            LayoutNavButtons();
            ShowHome();
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            GlobalArgs.ClearSession();
            DataPermissionService.Clear();
        }

        private void ApplyShellBasics()
        {
            ForeColor = TextMain;
            fluentDesignFormControl1.ForeColor = TextMain;
            ucContainer.BackColor = ContentBg;

            StyleNavPanel();
            CreateNavVersionLabel();
            StyleNavButton(btnNavHome, "主页", CreateHomeIcon);
            StyleNavButton(btnNavContainer, "周转箱标签", CreateContainerIcon);
            StyleNavButton(btnNavPackage, "包装箱标签", CreatePackageIcon);
            StyleNavButton(btnNavFixedLabel, "固定标签", CreateFixedLabelIcon);
            StyleNavButton(btnNavHistory, "打印记录", CreateHistoryIcon);
            StyleNavButton(btnNavDesign, "标签设计", CreateDesignIcon);

            panelNav.Resize += (s, e) => LayoutNavButtons();
        }

        private void CreateNavVersionLabel()
        {
            _lblNavVersion = new LabelControl
            {
                Text = AppVersion.Display,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            _lblNavVersion.Appearance.Font = new Font("微软雅黑", 9F);
            _lblNavVersion.Appearance.ForeColor = TextMute;
            _lblNavVersion.Appearance.Options.UseFont = true;
            _lblNavVersion.Appearance.Options.UseForeColor = true;
            _lblNavVersion.Appearance.Options.UseTextOptions = true;
            _lblNavVersion.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            panelNav.Controls.Add(_lblNavVersion);
            _lblNavVersion.BringToFront();
        }

        private void StyleNavPanel()
        {
            panelNav.LookAndFeel.UseDefaultLookAndFeel = false;
            panelNav.LookAndFeel.Style = LookAndFeelStyle.Flat;
            panelNav.BorderStyle = BorderStyles.NoBorder;
            panelNav.Appearance.BackColor = NavBg;
            panelNav.Appearance.Options.UseBackColor = true;
        }

        private void StyleNavButton(SimpleButton button, string text, Func<Color, Image> iconFactory)
        {
            button.Tag = iconFactory;
            button.Text = text;
            button.Cursor = Cursors.Hand;
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.ImageOptions.Image = iconFactory(Accent);
            button.ImageOptions.ImageToTextAlignment = ImageAlignToText.TopCenter;
            button.ImageOptions.Location = ImageLocation.MiddleCenter;

            ApplyNavButtonAppearance(button, false);
        }

        private void ApplyNavButtonAppearance(SimpleButton button, bool selected)
        {
            var iconFactory = button.Tag as Func<Color, Image>;
            if (iconFactory != null)
                button.ImageOptions.Image = iconFactory(selected ? Color.White : Accent);

            if (selected)
            {
                button.Appearance.BackColor = Accent;
                button.Appearance.ForeColor = Color.White;
                button.AppearanceHovered.BackColor = AccentHover;
                button.AppearanceHovered.ForeColor = Color.White;
                button.AppearancePressed.BackColor = Accent;
                button.AppearancePressed.ForeColor = Color.White;
            }
            else
            {
                button.Appearance.BackColor = Color.Transparent;
                button.Appearance.ForeColor = TextMain;
                button.AppearanceHovered.BackColor = NavItemHover;
                button.AppearanceHovered.ForeColor = Accent;
                button.AppearancePressed.BackColor = Accent;
                button.AppearancePressed.ForeColor = Color.White;
            }

            button.Appearance.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
            button.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            button.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            button.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.Appearance.Options.UseTextOptions = true;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
        }

        private void LayoutNavButtons()
        {
            const int topGap = 28;
            const int sideGap = 24;
            const int buttonGap = 12;
            const int buttonHeight = 112;
            const int versionHeight = 28;
            const int bottomGap = 16;

            int width = Math.Max(120, panelNav.ClientSize.Width - sideGap * 2);
            int x = sideGap;
            int y = topGap;

            foreach (var button in new[] { btnNavHome, btnNavContainer, btnNavPackage, btnNavFixedLabel, btnNavHistory, btnNavDesign })
            {
                button.SetBounds(x, y, width, buttonHeight);
                y += buttonHeight + buttonGap;
            }

            if (_lblNavVersion != null)
            {
                int versionTop = Math.Max(
                    y + 8,
                    panelNav.ClientSize.Height - bottomGap - versionHeight);
                _lblNavVersion.SetBounds(x, versionTop, width, versionHeight);
            }
        }

        private void SetActiveNav(SimpleButton button)
        {
            if (_activeNavButton != null && _activeNavButton != button)
                ApplyNavButtonAppearance(_activeNavButton, false);

            _activeNavButton = button;
            if (button != null)
                ApplyNavButtonAppearance(button, true);
        }

        private static Image CreateHomeIcon(Color color)
        {
            return DrawIcon(48, g =>
            {
                using (var pen = new Pen(color, 2.4f))
                using (var brush = new SolidBrush(Color.FromArgb(40, color)))
                {
                    Point[] roof =
                    {
                        new Point(24, 10),
                        new Point(40, 22),
                        new Point(8, 22)
                    };
                    g.FillPolygon(brush, roof);
                    g.DrawPolygon(pen, roof);

                    var body = new Rectangle(14, 22, 20, 16);
                    g.FillRectangle(brush, body);
                    g.DrawRectangle(pen, body);
                    g.DrawRectangle(pen, 20, 28, 8, 10);
                }
            });
        }

        private static Image CreateContainerIcon(Color color)
        {
            return DrawIcon(48, g =>
            {
                using (var pen = new Pen(color, 2.4f))
                using (var brush = new SolidBrush(Color.FromArgb(40, color)))
                {
                    var box = new Rectangle(10, 12, 28, 24);
                    g.FillRectangle(brush, box);
                    g.DrawRectangle(pen, box);
                    g.DrawLine(pen, 10, 20, 38, 20);
                    g.DrawLine(pen, 24, 12, 24, 36);
                }
            });
        }

        private static Image CreatePackageIcon(Color color)
        {
            return DrawIcon(48, g =>
            {
                using (var pen = new Pen(color, 2.4f))
                using (var brush = new SolidBrush(Color.FromArgb(40, color)))
                {
                    Point[] lid =
                    {
                        new Point(24, 8),
                        new Point(40, 16),
                        new Point(24, 24),
                        new Point(8, 16)
                    };
                    g.FillPolygon(brush, lid);
                    g.DrawPolygon(pen, lid);

                    var body = new Rectangle(10, 16, 28, 22);
                    g.FillRectangle(brush, body);
                    g.DrawRectangle(pen, body);
                    g.DrawLine(pen, 24, 16, 24, 38);
                }
            });
        }

        private static Image CreateFixedLabelIcon(Color color)
        {
            return DrawIcon(48, g =>
            {
                using (var pen = new Pen(color, 2.4f))
                using (var brush = new SolidBrush(Color.FromArgb(40, color)))
                {
                    var body = new Rectangle(12, 14, 24, 26);
                    g.FillRectangle(brush, body);
                    g.DrawRectangle(pen, body);

                    g.FillEllipse(new SolidBrush(color), 20, 10, 8, 8);
                    g.DrawEllipse(pen, 20, 10, 8, 8);
                    g.DrawLine(pen, 24, 18, 24, 14);

                    g.DrawLine(pen, 16, 24, 32, 24);
                    g.DrawLine(pen, 16, 30, 28, 30);
                }
            });
        }

        private static Image CreateHistoryIcon(Color color)
        {
            return DrawIcon(48, g =>
            {
                using (var pen = new Pen(color, 2.4f))
                using (var brush = new SolidBrush(Color.FromArgb(40, color)))
                {
                    var page = new Rectangle(12, 10, 22, 28);
                    g.FillRectangle(brush, page);
                    g.DrawRectangle(pen, page);
                    g.DrawLine(pen, 16, 18, 30, 18);
                    g.DrawLine(pen, 16, 24, 30, 24);
                    g.DrawLine(pen, 16, 30, 26, 30);

                    g.DrawArc(pen, 26, 26, 14, 14, 220, 280);
                    g.DrawLine(pen, 33, 33, 33, 29);
                    g.DrawLine(pen, 33, 33, 36, 33);
                }
            });
        }

        private static Image CreateDesignIcon(Color color)
        {
            return DrawIcon(48, g =>
            {
                using (var pen = new Pen(color, 2.4f))
                using (var brush = new SolidBrush(Color.FromArgb(40, color)))
                {
                    Point[] tag =
                    {
                        new Point(12, 14),
                        new Point(30, 10),
                        new Point(38, 18),
                        new Point(34, 36),
                        new Point(16, 32)
                    };
                    g.FillPolygon(brush, tag);
                    g.DrawPolygon(pen, tag);
                    g.FillEllipse(new SolidBrush(color), 18, 16, 5, 5);
                    g.DrawLine(pen, 22, 28, 32, 22);
                }
            });
        }

        private static Image DrawIcon(int size, Action<Graphics> draw)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                draw(g);
            }
            return bmp;
        }

        private void RefreshWindowTitle()
        {
            var user = string.IsNullOrWhiteSpace(GlobalArgs.UserName)
                ? GlobalArgs.UserCode
                : GlobalArgs.UserName;
            var title = string.IsNullOrWhiteSpace(user)
                ? "DECA 标签打印台  ·  " + AppVersion.Display
                : "DECA 标签打印台  ·  " + user + "  ·  " + AppVersion.Display;

            HtmlText = string.Format(
                "<b><color=#{0:X2}{1:X2}{2:X2}>{3}</color></b>",
                TextMain.R, TextMain.G, TextMain.B,
                System.Security.SecurityElement.Escape(title));
            Text = title;
        }

        private void ShowHome()
        {
            SetActiveNav(btnNavHome);
            ShowUc(BuildHomePanel());
        }

        private void btnNavHome_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private Control BuildHomePanel()
        {
            var root = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder,
                Name = "pnlHome"
            };
            root.LookAndFeel.UseDefaultLookAndFeel = false;
            root.LookAndFeel.Style = LookAndFeelStyle.Flat;
            root.Appearance.BackColor = ContentBg;
            root.Appearance.Options.UseBackColor = true;
            root.Paint += HomePanel_Paint;

            var user = string.IsNullOrWhiteSpace(GlobalArgs.UserName)
                ? (GlobalArgs.UserCode ?? "操作员")
                : GlobalArgs.UserName;

            var lblEyebrow = CreateLabel("Label Print Station", 10F, FontStyle.Bold, Accent);
            var lblHello = CreateLabel("嗨，" + user, 26F, FontStyle.Bold, TextMain);
            var lblSub = CreateLabel("今天想打哪张标签？左侧菜单也可直接切换。", 11F, FontStyle.Regular, TextMute);
            var lblHint = CreateLabel("周转箱 · 包装箱 · 固定标签 · 即扫即打", 10F, FontStyle.Regular, TextMute);

            var btnContainer = CreateHomeTile("周转箱标签打印", "工单扫码 · 一键出标", btnContainerPrint_Click);
            var btnPackage = CreateHomeTile("包装箱标签打印", "包装装箱 · 快速出标", btnPackagePrint_Click);
            var btnFixedLabel = CreateHomeTile("固定标签打印", "自由字段 · 快速出标", btnFixedLabelPrint_Click);
            var btnHistory = CreateHomeTile("打印记录", "历史追溯 · 按单查询", btnPrintHistory_Click);
            var btnDesign = CreateHomeTile("标签设计", "模板设计 · 随改随用", btnLabelDesigner_Click);

            root.Controls.Add(lblEyebrow);
            root.Controls.Add(lblHello);
            root.Controls.Add(lblSub);
            root.Controls.Add(btnContainer);
            root.Controls.Add(btnPackage);
            root.Controls.Add(btnFixedLabel);
            root.Controls.Add(btnHistory);
            root.Controls.Add(btnDesign);
            root.Controls.Add(lblHint);

            root.Resize += (s, e) => LayoutHome(root, lblEyebrow, lblHello, lblSub, btnContainer, btnPackage, btnFixedLabel, btnHistory, btnDesign, lblHint);
            LayoutHome(root, lblEyebrow, lblHello, lblSub, btnContainer, btnPackage, btnFixedLabel, btnHistory, btnDesign, lblHint);

            return root;
        }

        private static LabelControl CreateLabel(string text, float size, FontStyle style, Color color)
        {
            var label = new LabelControl
            {
                Text = text,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            label.Appearance.Font = new Font("微软雅黑", size, style);
            label.Appearance.ForeColor = color;
            label.Appearance.Options.UseFont = true;
            label.Appearance.Options.UseForeColor = true;
            return label;
        }

        private SimpleButton CreateHomeTile(string title, string subtitle, EventHandler onClick)
        {
            var button = new SimpleButton
            {
                Text = title + "\n" + subtitle,
                Cursor = Cursors.Hand
            };
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.ButtonStyle = BorderStyles.NoBorder;
            button.Appearance.BackColor = TileBg;
            button.Appearance.ForeColor = TextMain;
            button.Appearance.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            button.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            button.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
            button.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.Appearance.Options.UseTextOptions = true;
            button.AppearanceHovered.BackColor = TileHover;
            button.AppearanceHovered.ForeColor = Accent;
            button.AppearanceHovered.Options.UseBackColor = true;
            button.AppearanceHovered.Options.UseForeColor = true;
            button.AppearancePressed.BackColor = Accent;
            button.AppearancePressed.ForeColor = Color.White;
            button.AppearancePressed.Options.UseBackColor = true;
            button.AppearancePressed.Options.UseForeColor = true;
            button.Padding = new Padding(20, 12, 20, 12);
            button.Click += onClick;
            return button;
        }

        private static void LayoutHome(
            Control root,
            Control eyebrow,
            Control hello,
            Control sub,
            Control tile1,
            Control tile2,
            Control tile3,
            Control tile4,
            Control tile5,
            Control hint)
        {
            const int left = 48;
            int width = Math.Max(320, root.ClientSize.Width - left * 2);

            eyebrow.SetBounds(left, 40, width, 24);
            hello.SetBounds(left, 68, width, 44);
            sub.SetBounds(left, 118, width, 28);

            int tileTop = 180;
            int tileHeight = 80;
            int gap = 14;
            tile1.SetBounds(left, tileTop, width, tileHeight);
            tile2.SetBounds(left, tileTop + tileHeight + gap, width, tileHeight);
            tile3.SetBounds(left, tileTop + (tileHeight + gap) * 2, width, tileHeight);
            tile4.SetBounds(left, tileTop + (tileHeight + gap) * 3, width, tileHeight);
            tile5.SetBounds(left, tileTop + (tileHeight + gap) * 4, width, tileHeight);

            hint.SetBounds(left, tileTop + (tileHeight + gap) * 5 + 12, width, 24);
        }

        private void HomePanel_Paint(object sender, PaintEventArgs e)
        {
            var panel = (Control)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(Color.FromArgb(28, Accent)))
            {
                e.Graphics.FillEllipse(brush, panel.Width - 220, -80, 320, 320);
                e.Graphics.FillEllipse(brush, panel.Width - 120, panel.Height - 160, 220, 220);
            }
        }

        private void btnContainerPrint_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavContainer);
            ShowUc(new UcContainer());
        }

        private void btnPackagePrint_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavPackage);
            ShowUc(new UcPackage());
        }

        private void btnFixedLabelPrint_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavFixedLabel);
            ShowUc(new UcFixedLabel());
        }

        private void btnPrintHistory_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavHistory);
            ShowUc(new UcPrintHistory());
        }

        private void btnLabelDesigner_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavDesign);
            ShowUc(new UcPrintTemplate());
        }

        private void ShowUc(Control uc)
        {
            ucContainer.Controls.Clear();
            ucContainer.AddControl(uc);
            uc.Dock = DockStyle.Fill;
            uc.Show();
        }
    }
}
