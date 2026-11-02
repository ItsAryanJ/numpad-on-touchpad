using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace TouchpadNumpad.UI.Controls
{
    public partial class NumpadIllustration : UserControl
    {
        public NumpadIllustration()
        {
            InitializeComponent();

            DoubleBuffered = true;
            ResizeRedraw = true;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const float keyWidth = 25f;
            const float keyHeight = 23f;
            const float gap = 5f;

            float totalWidth = keyWidth * 5 + gap * 4;
            float totalHeight = keyHeight * 3 + gap * 2;

            float x = (ClientSize.Width - totalWidth) / 2f;
            float y = (ClientSize.Height - totalHeight) / 2f;

            // ---------- Row 1 ----------
            DrawKey(g, x, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 1, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 2, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 3, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 4, y, keyWidth, keyHeight);

            // ---------- Row 2 ----------
            y += keyHeight + gap;

            DrawKey(g, x, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 1, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 2, y, keyWidth, keyHeight);
            DrawKey(g, x + (keyWidth + gap) * 3, y, keyWidth, keyHeight);

            DrawKey(
                g,
                x + (keyWidth + gap) * 4,
                y,
                keyWidth,
                keyHeight * 2 + gap);

            // ---------- Row 3 ----------
            y += keyHeight + gap;

            DrawKey(
                g,
                x,
                y,
                keyWidth * 3 + gap * 2,
                keyHeight);

            DrawKey(
                g,
                x + (keyWidth + gap) * 3,
                y,
                keyWidth,
                keyHeight);
        }

        private const float CornerRadius = 6f;
        private const float BorderWidth = 1.6f;

        private static readonly Color BorderColor =
            Color.FromArgb(170, 170, 170);

        private void DrawKey(
            Graphics graphics,
            float x,
            float y,
            float width,
            float height)
        {
            using GraphicsPath path = CreateRoundedRectangle(
                new RectangleF(x, y, width, height),
                CornerRadius);

            using Pen pen = new(BorderColor, BorderWidth);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.DrawPath(pen, path);
        }

        private GraphicsPath CreateRoundedRectangle(
        RectangleF rectangle,
        float radius)
        {
            radius = Math.Min(
                radius,
                Math.Min(rectangle.Width, rectangle.Height) / 2f);

            GraphicsPath path = new();

            float diameter = radius * 2;

            path.AddArc(rectangle.X,
                        rectangle.Y,
                        diameter,
                        diameter,
                        180,
                        90);

            path.AddArc(rectangle.Right - diameter,
                        rectangle.Y,
                        diameter,
                        diameter,
                        270,
                        90);

            path.AddArc(rectangle.Right - diameter,
                        rectangle.Bottom - diameter,
                        diameter,
                        diameter,
                        0,
                        90);

            path.AddArc(rectangle.X,
                        rectangle.Bottom - diameter,
                        diameter,
                        diameter,
                        90,
                        90);

            path.CloseFigure();

            return path;
        }
    }
}
