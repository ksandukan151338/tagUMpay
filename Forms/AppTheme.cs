using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace tagUMpay
{
    public static class AppTheme
    {
        // Institutional Color Palette
        public static readonly Color MidnightBurgundy = ColorTranslator.FromHtml("#430107");
        public static readonly Color BurgundyHover = ColorTranslator.FromHtml("#5E040C");
        public static readonly Color PowderWhite = ColorTranslator.FromHtml("#FFEFEF");
        public static readonly Color BlushCanvas = ColorTranslator.FromHtml("#F7E3E3");
        public static readonly Color SoftBorder = ColorTranslator.FromHtml("#E5C7C7");
        public static readonly Color AmberYellow = ColorTranslator.FromHtml("#FECD00");
        public static readonly Color AmberHover = ColorTranslator.FromHtml("#E5B800");
        public static readonly Color InkDark = ColorTranslator.FromHtml("#260407");
        public static readonly Color MutedText = ColorTranslator.FromHtml("#6E474B");
        public static readonly Color InputSurface = Color.White;

        // Typography
        public static Font BrandDisplayFont(float size = 24f) =>
            new Font("Impact", size, FontStyle.Regular, GraphicsUnit.Point);

        public static Font HeadingFont(float size = 16f) =>
            new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Point);

        public static Font SubheadingFont(float size = 11f) =>
            new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Point);

        public static Font LabelFont(float size = 9.5f, bool bold = false) =>
            new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);

        public static Font InputFont(float size = 10f) =>
            new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Point);

        public static Font ButtonFont(float size = 9.5f) =>
            new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Point);

        /// <summary>
        /// Zero-spacing wordmark using TextRenderer.DrawText with NoPadding so "tag", "UM", and "pay"
        /// render seamlessly with zero horizontal glyph gaps.
        /// </summary>
        public static Control CreateLogoControl(float fontSize = 24f)
        {
            Font logoFont = BrandDisplayFont(fontSize);
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

            Size sTag = TextRenderer.MeasureText("tag", logoFont, new Size(int.MaxValue, int.MaxValue), flags);
            Size sUm = TextRenderer.MeasureText("UM", logoFont, new Size(int.MaxValue, int.MaxValue), flags);
            Size sPay = TextRenderer.MeasureText("pay", logoFont, new Size(int.MaxValue, int.MaxValue), flags);

            int totalWidth = sTag.Width + sUm.Width + sPay.Width + 2;
            int totalHeight = Math.Max(sTag.Height, Math.Max(sUm.Height, sPay.Height));

            Panel logoBox = new Panel
            {
                Size = new Size(totalWidth, totalHeight),
                BackColor = Color.Transparent
            };

            EnableDoubleBuffering(logoBox);

            logoBox.Paint += (s, e) =>
            {
                int x = 0;
                TextRenderer.DrawText(e.Graphics, "tag", logoFont, new Point(x, 0), PowderWhite, flags);
                x += sTag.Width;
                TextRenderer.DrawText(e.Graphics, "UM", logoFont, new Point(x, 0), AmberYellow, flags);
                x += sUm.Width;
                TextRenderer.DrawText(e.Graphics, "pay", logoFont, new Point(x, 0), PowderWhite, flags);
            };

            return logoBox;
        }

        /// <summary>
        /// Builds the Midnight Burgundy top navigation banner with a 4px Amber Yellow bottom trim bar,
        /// seamless wordmark, wide-tracked subtitle, and optional right-docked FlowLayoutPanel for badges/Log Out.
        /// </summary>
        public static Panel CreateTopBanner(
            string subtitle,
            string? portalBadgeText = null,
            Action? onLogout = null,
            bool compact = false)
        {
            int bannerHeight = compact ? 62 : 76;

            Panel banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = bannerHeight,
                BackColor = MidnightBurgundy,
                Padding = new Padding(24, 0, 24, 4)
            };

            Panel amberTrim = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 4,
                BackColor = AmberYellow
            };
            banner.Controls.Add(amberTrim);

            Control logo = CreateLogoControl(compact ? 21f : 25f);
            logo.Location = new Point(24, (bannerHeight - 4 - logo.Height) / 2);
            banner.Controls.Add(logo);

            string trackedSubtitle = string.Join(" ", subtitle.ToUpperInvariant().ToCharArray());
            Label lblSub = new Label
            {
                Text = trackedSubtitle,
                Font = new Font("Segoe UI", compact ? 8f : 8.5f, FontStyle.Bold),
                ForeColor = AmberYellow,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblSub.Location = new Point(logo.Right + 16, (bannerHeight - 4 - lblSub.PreferredHeight) / 2 + 1);
            banner.Controls.Add(lblSub);

            if (!string.IsNullOrWhiteSpace(portalBadgeText) || onLogout != null)
            {
                FlowLayoutPanel rightFlow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0, (bannerHeight - 4 - 36) / 2, 0, 0)
                };

                if (!string.IsNullOrWhiteSpace(portalBadgeText))
                {
                    Label lblBadge = new Label
                    {
                        Text = portalBadgeText.ToUpperInvariant(),
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        ForeColor = PowderWhite,
                        AutoSize = true,
                        Margin = new Padding(0, 9, 16, 0),
                        BackColor = Color.Transparent
                    };
                    rightFlow.Controls.Add(lblBadge);
                }

                if (onLogout != null)
                {
                    Button btnLogout = new Button
                    {
                        Text = "LOG OUT",
                        Size = new Size(105, 34),
                        Margin = new Padding(0, 1, 0, 0)
                    };
                    StyleAccentButton(btnLogout);
                    btnLogout.Click += (s, e) => onLogout();
                    rightFlow.Controls.Add(btnLogout);
                }

                banner.Controls.Add(rightFlow);
            }

            return banner;
        }

        /// <summary>
        /// Creates a 16px anti-aliased rounded card in Powder White with a 1.5px Soft Border.
        /// </summary>
        public static Panel CreateRoundedCard(int radius = 16, Color? fillColor = null, Color? borderColor = null)
        {
            Color fill = fillColor ?? PowderWhite;
            Color border = borderColor ?? SoftBorder;

            Panel card = new Panel
            {
                BackColor = Color.Transparent
            };

            EnableDoubleBuffering(card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF rect = new RectangleF(0.75f, 0.75f, card.Width - 1.5f, card.Height - 1.5f);
                if (rect.Width <= 0 || rect.Height <= 0) return;

                using (GraphicsPath path = CreateRoundedPath(rect, radius))
                using (SolidBrush brush = new SolidBrush(fill))
                using (Pen pen = new Pen(border, 1.5f))
                {
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(pen, path);
                }
            };

            card.Resize += (s, e) => card.Invalidate();
            return card;
        }

        /// <summary>
        /// Creates a 10px anti-aliased rounded input container wrapping a borderless TextBox.
        /// </summary>
        public static TextBox CreateRoundedInputBox(
            Control parent,
            Point location,
            int width,
            bool isPassword = false,
            Font? font = null)
        {
            Font inputFont = font ?? InputFont();

            TextBox innerTextBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = inputFont,
                BackColor = InputSurface,
                ForeColor = InkDark,
                UseSystemPasswordChar = isPassword,
                Dock = DockStyle.Fill
            };

            int boxHeight = innerTextBox.PreferredHeight + 12;

            Panel container = new Panel
            {
                Location = location,
                Size = new Size(width, boxHeight),
                BackColor = Color.Transparent
            };

            EnableDoubleBuffering(container);

            bool isFocused = false;

            container.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF rect = new RectangleF(0.75f, 0.75f, container.Width - 1.5f, container.Height - 1.5f);
                if (rect.Width <= 0 || rect.Height <= 0) return;

                Color activeBorder = isFocused ? MidnightBurgundy : SoftBorder;
                float strokeWidth = isFocused ? 1.8f : 1.3f;

                using (GraphicsPath path = CreateRoundedPath(rect, 10))
                using (SolidBrush brush = new SolidBrush(innerTextBox.ReadOnly ? BlushCanvas : InputSurface))
                using (Pen pen = new Pen(activeBorder, strokeWidth))
                {
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(pen, path);
                }
            };

            Panel paddingPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 6, isPassword ? 4 : 10, 5),
                BackColor = Color.Transparent
            };
            paddingPanel.Controls.Add(innerTextBox);

            innerTextBox.GotFocus += (s, e) =>
            {
                isFocused = true;
                container.Invalidate();
            };

            innerTextBox.LostFocus += (s, e) =>
            {
                isFocused = false;
                container.Invalidate();
            };

            innerTextBox.ReadOnlyChanged += (s, e) =>
            {
                innerTextBox.BackColor = innerTextBox.ReadOnly ? BlushCanvas : InputSurface;
                container.Invalidate();
            };

            if (isPassword)
            {
                bool isPasswordVisible = false;

                Button btnEye = new Button
                {
                    Dock = DockStyle.Right,
                    Width = 34,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                    TabStop = false
                };
                btnEye.FlatAppearance.BorderSize = 0;
                btnEye.FlatAppearance.MouseOverBackColor = Color.Transparent;
                btnEye.FlatAppearance.MouseDownBackColor = Color.Transparent;

                btnEye.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    int cx = btnEye.Width / 2;
                    int cy = btnEye.Height / 2;

                    using (Pen eyePen = new Pen(MidnightBurgundy, 1.7f))
                    using (Brush pupilBrush = new SolidBrush(MidnightBurgundy))
                    using (GraphicsPath eyeOutline = new GraphicsPath())
                    {
                        eyeOutline.AddBezier(
                            new Point(cx - 9, cy),
                            new Point(cx - 4, cy - 6),
                            new Point(cx + 4, cy - 6),
                            new Point(cx + 9, cy));
                        eyeOutline.AddBezier(
                            new Point(cx + 9, cy),
                            new Point(cx + 4, cy + 6),
                            new Point(cx - 4, cy + 6),
                            new Point(cx - 9, cy));

                        e.Graphics.DrawPath(eyePen, eyeOutline);
                        e.Graphics.FillEllipse(pupilBrush, cx - 3, cy - 3, 6, 6);

                        if (isPasswordVisible)
                        {
                            using (Pen gapPen = new Pen(InputSurface, 3.0f))
                            {
                                e.Graphics.DrawLine(gapPen, cx - 8, cy + 6, cx + 8, cy - 6);
                            }
                            e.Graphics.DrawLine(eyePen, cx - 8, cy + 6, cx + 8, cy - 6);
                        }
                    }
                };

                btnEye.Click += (s, e) =>
                {
                    isPasswordVisible = !isPasswordVisible;
                    innerTextBox.UseSystemPasswordChar = !isPasswordVisible;
                    btnEye.Invalidate();
                    innerTextBox.Focus();
                };

                container.Controls.Add(paddingPanel);
                container.Controls.Add(btnEye);
            }
            else
            {
                container.Controls.Add(paddingPanel);
            }

            container.Click += (s, e) => innerTextBox.Focus();
            paddingPanel.Click += (s, e) => innerTextBox.Focus();

            parent.Controls.Add(container);
            return innerTextBox;
        }

        /// <summary>
        /// Midnight Burgundy primary button with Powder White text and 10px rounded corners.
        /// </summary>
        public static void StylePrimaryButton(Button btn)
        {
            ApplyRoundedButtonStyle(
                btn,
                normalFill: MidnightBurgundy,
                hoverFill: BurgundyHover,
                textColor: PowderWhite,
                borderColor: MidnightBurgundy
            );
        }

        /// <summary>
        /// Powder White secondary button with Midnight Burgundy border and text (10px radius).
        /// </summary>
        public static void StyleSecondaryButton(Button btn)
        {
            ApplyRoundedButtonStyle(
                btn,
                normalFill: PowderWhite,
                hoverFill: BlushCanvas,
                textColor: MidnightBurgundy,
                borderColor: MidnightBurgundy
            );
        }

        /// <summary>
        /// Amber Yellow accent button with Midnight Burgundy text (10px radius).
        /// </summary>
        public static void StyleAccentButton(Button btn)
        {
            ApplyRoundedButtonStyle(
                btn,
                normalFill: AmberYellow,
                hoverFill: AmberHover,
                textColor: MidnightBurgundy,
                borderColor: AmberYellow
            );
        }

        private static void ApplyRoundedButtonStyle(
            Button btn,
            Color normalFill,
            Color hoverFill,
            Color textColor,
            Color borderColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = textColor;
            btn.Font = ButtonFont(btn.Font.Size);
            btn.Cursor = Cursors.Hand;

            EnableDoubleBuffering(btn);

            bool isHovered = false;

            btn.MouseEnter += (s, e) =>
            {
                isHovered = true;
                btn.Invalidate();
            };

            btn.MouseLeave += (s, e) =>
            {
                isHovered = false;
                btn.Invalidate();
            };

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Color parentBg = btn.Parent?.BackColor ?? BlushCanvas;
                if (parentBg == Color.Transparent)
                {
                    parentBg = PowderWhite;
                }
                e.Graphics.Clear(parentBg);

                RectangleF rect = new RectangleF(0.75f, 0.75f, btn.Width - 1.5f, btn.Height - 1.5f);
                if (rect.Width <= 0 || rect.Height <= 0) return;

                Color currentFill = !btn.Enabled
                    ? SoftBorder
                    : (isHovered ? hoverFill : normalFill);

                Color currentBorder = !btn.Enabled ? SoftBorder : borderColor;
                Color currentText = !btn.Enabled ? MutedText : textColor;

                using (GraphicsPath path = CreateRoundedPath(rect, 10))
                using (SolidBrush brush = new SolidBrush(currentFill))
                using (Pen pen = new Pen(currentBorder, 1.5f))
                {
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(pen, path);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    btn.Text,
                    btn.Font,
                    new Rectangle(0, 0, btn.Width, btn.Height),
                    currentText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                );
            };
        }

        /// <summary>
        /// Applies the Midnight Burgundy & Powder White palette to DataGridView tables.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = PowderWhite;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.GridColor = SoftBorder;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MidnightBurgundy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = PowderWhite;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MidnightBurgundy;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = PowderWhite;
            dgv.ColumnHeadersHeight = 36;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = InkDark;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = BlushCanvas;
            dgv.DefaultCellStyle.SelectionForeColor = MidnightBurgundy;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = PowderWhite;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = InkDark;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = BlushCanvas;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = MidnightBurgundy;

            dgv.RowTemplate.Height = 30;
        }

        public static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = radius * 2f;

            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            RectangleF arc = new RectangleF(bounds.Location, new SizeF(diameter, diameter));

            // Top-left
            path.AddArc(arc, 180, 90);

            // Top-right
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Bottom-right
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Bottom-left
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        public static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(control, true, null);
        }
    }
}