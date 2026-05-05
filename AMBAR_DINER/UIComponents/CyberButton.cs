using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AMBAR_DINER.UIComponents
{
    public class CyberButton : Button
    {
        private bool isHovered = false;

        // Палитра 2026: "Deep Sea Breeze"
        private Color colorMain = Color.FromArgb(0, 32, 63); // Глубокий морской
        private Color colorLight = Color.FromArgb(0, 78, 146); // Светлый бриз
        private Color glassReflect = Color.FromArgb(100, 255, 255, 255); // Верхнее стекло

        public CyberButton()
        {
            DoubleBuffered = true; // Чтобы не мерцало
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Size = new Size(180, 50);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { isHovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Рисуем тело-капсулу (основной объем)
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            float radius = rect.Height / 2; // Эффект капсулы
            GraphicsPath path = GetCapsulePath(rect, radius);

            // Меняем яркость при наведении (эффект "живой" кнопки)
            Color currentBase = isHovered ? colorLight : colorMain;

            // 3D Градиент (Нижний слой)
            using (LinearGradientBrush bodyBrush = new LinearGradientBrush(rect, currentBase, Color.Black, 90F))
            {
                g.FillPath(bodyBrush, path);
            }

            // 2. Эффект "Двойного стекла" (Внутреннее свечение)
            Rectangle innerGlass = new Rectangle(2, 2, rect.Width - 4, rect.Height / 2);
            GraphicsPath glassPath = GetCapsulePath(innerGlass, radius - 2);
            using (LinearGradientBrush glassBrush = new LinearGradientBrush(innerGlass, glassReflect, Color.Transparent, 90F))
            {
                g.FillPath(glassBrush, glassPath);
            }

            // 3. Контур (Тонкая светящаяся линия)
            using (Pen pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1))
            {
                g.DrawPath(pen, path);
            }

            // 4. Текст с мягкой тенью
            TextRenderer.DrawText(g, Text, Font, rect, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetCapsulePath(Rectangle rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}