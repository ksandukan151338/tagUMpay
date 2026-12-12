using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace tagUMpay
{
    public static class PasswordEyeHelper
    {
        /// <summary>
        /// Wraps a borderless TextBox and a custom vector Eye toggle button inside a unified TextBox-styled container.
        /// </summary>
        public static TextBox CreatePasswordBoxWithEye(
            Control parent,
            Point location,
            int width,
            Font font)
        {
            TextBox innerTextBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = font,
                UseSystemPasswordChar = true,
                Dock = DockStyle.Fill
            };

            // Measure natural single-line TextBox height for the given font
            int boxHeight = innerTextBox.PreferredHeight + 6;

            Panel container = new Panel
            {
                Location = location,
                Size = new Size(width, boxHeight),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Inner padding panel so text doesn't touch the top/left border
            Panel textPaddingPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4, 3, 2, 2),
                BackColor = Color.White
            };
            textPaddingPanel.Controls.Add(innerTextBox);

            bool isPasswordVisible = false;

            Button btnEye = new Button
            {
                Dock = DockStyle.Right,
                Width = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnEye.FlatAppearance.BorderSize = 0;
            btnEye.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 240, 240);
            btnEye.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 225, 225);

            // Draw a crisp vector eye icon (with slash when password is shown)
            btnEye.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int cx = btnEye.Width / 2;
                int cy = btnEye.Height / 2;

                Color strokeColor = Color.FromArgb(122, 28, 28); // tagUMpay maroon
                using (Pen eyePen = new Pen(strokeColor, 1.7f))
                using (Brush pupilBrush = new SolidBrush(strokeColor))
                using (GraphicsPath eyeOutline = new GraphicsPath())
                {
                    // Upper and lower eyelids (almond eye shape)
                    eyeOutline.AddBezier(
                        new Point(cx - 10, cy),
                        new Point(cx - 5, cy - 7),
                        new Point(cx + 5, cy - 7),
                        new Point(cx + 10, cy));
                    eyeOutline.AddBezier(
                        new Point(cx + 10, cy),
                        new Point(cx + 5, cy + 7),
                        new Point(cx - 5, cy + 7),
                        new Point(cx - 10, cy));

                    e.Graphics.DrawPath(eyePen, eyeOutline);

                    // Pupil circle
                    e.Graphics.FillEllipse(pupilBrush, cx - 3, cy - 3, 6, 6);

                    // Diagonal slash when password is visible (click to hide)
                    if (isPasswordVisible)
                    {
                        using (Pen whiteGap = new Pen(btnEye.BackColor, 3.2f))
                        {
                            e.Graphics.DrawLine(whiteGap, cx - 9, cy + 7, cx + 9, cy - 7);
                        }
                        e.Graphics.DrawLine(eyePen, cx - 9, cy + 7, cx + 9, cy - 7);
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

            // Clicking anywhere in the container focuses the TextBox
            container.Click += (s, e) => innerTextBox.Focus();
            textPaddingPanel.Click += (s, e) => innerTextBox.Focus();

            container.Controls.Add(textPaddingPanel);
            container.Controls.Add(btnEye);
            parent.Controls.Add(container);

            return innerTextBox;
        }
    }
}
