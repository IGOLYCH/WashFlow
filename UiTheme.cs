using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WashFlow
{
    /// <summary>
    /// Единая палитра и геометрия интерфейса WashFlow.
    /// Меняйте значения здесь — стиль применится во всех формах.
    /// </summary>
    public static class UiTheme
    {
        // ── Цвета ──────────────────────────────────────────────
        public static readonly Color WindowBack = Color.FromArgb(242, 244, 247);
        public static readonly Color CardBack = Color.White;
        public static readonly Color FieldBack = Color.FromArgb(246, 247, 249);

        public static readonly Color Ink = Color.FromArgb(26, 26, 26);
        public static readonly Color InkSoft = Color.FromArgb(80, 80, 80);
        public static readonly Color InkMuted = Color.FromArgb(102, 102, 102);
        public static readonly Color InkFaint = Color.FromArgb(153, 153, 153);
        public static readonly Color FooterText = Color.FromArgb(160, 160, 160);

        public static readonly Color Accent = Color.FromArgb(0, 85, 255);
        public static readonly Color AccentHover = Color.FromArgb(20, 100, 255);
        public static readonly Color AccentDown = Color.FromArgb(0, 70, 220);
        public static readonly Color AccentSoft = Color.FromArgb(232, 240, 254);

        public static readonly Color Border = Color.FromArgb(200, 205, 212);
        public static readonly Color BorderFocused = Accent;

        // ── Геометрия (в логических px, умножается на DPI) ─────
        public const int CardRadius = 16;
        public const int ButtonRadius = 10;
        public const int FieldRadius = 8;

        public const float BorderWidth = 2f;
        public const float BorderWidthFocused = 3f;

        public const int CardMaxWidth = 420;
        public const int CardMinWidth = 280;
        public const int CardHeight = 600;
        public const int CardHeightMin = 520;
        public const int PageMargin = 24;
        public const int CardPadding = 30;
        public const int FieldHeight = 38;
        public const int FieldInnerPad = 10;
        public const int ButtonHeight = 48;

        // ── Шрифты ─────────────────────────────────────────────
        public const string FontFamily = "Segoe UI";

        public static Font LogoFont => new Font(FontFamily, 26F, FontStyle.Bold);
        public static Font TitleFont => new Font(FontFamily, 15F, FontStyle.Regular);
        public static Font LabelFont => new Font(FontFamily, 10F, FontStyle.Regular);
        public static Font FieldFont => new Font(FontFamily, 12F, FontStyle.Regular);
        public static Font ButtonFont => new Font(FontFamily, 13F, FontStyle.Bold);
        public static Font SmallButtonFont => new Font(FontFamily, 9F, FontStyle.Bold);
        public static Font FooterFont => new Font(FontFamily, 9F, FontStyle.Regular);

        // ── Фабрики кнопок ─────────────────────────────────────

        public static Button CreatePrimaryButton(string text) => CreateButton(text, true);
        public static Button CreateSecondaryButton(string text) => CreateButton(text, false);

        private static Button CreateButton(string text, bool primary)
        {
            var b = new Button { Text = text, AutoSize = false };
            if (primary) StylePrimaryButton(b); else StyleSecondaryButton(b);
            b.UseVisualStyleBackColor = false;
            return b;
        }

        // ── Хелперы ────────────────────────────────────────────

        /// <summary>Скругляет углы контрола (регион пересчитывается заново).</summary>
        public static void RoundCorners(Control c, int radius)
        {
            if (c == null || c.Width <= 0 || c.Height <= 0) return;
            using var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(c.Width - d, 0, d, d, 270, 90);
            path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            path.AddArc(0, c.Height - d, d, d, 90, 90);
            path.CloseFigure();
            var old = c.Region;
            c.Region = new Region(path);
            old?.Dispose();
            c.Invalidate();
        }

        /// <summary>Рисует лёгкую серую обводку панели со скруглением.</summary>
        public static void AttachPanelBorder(Panel p, int radius)
        {
            p.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                float dpiScale = p.DeviceDpi / 96f;
                float penWidth = 1f * dpiScale;
                int inset = (int)Math.Ceiling(penWidth / 2f);
                int d = radius * 2;

                using var path = new GraphicsPath();
                path.AddArc(inset, inset, d, d, 180, 90);
                path.AddArc(p.Width - d - inset, inset, d, d, 270, 90);
                path.AddArc(p.Width - d - inset, p.Height - d - inset, d, d, 0, 90);
                path.AddArc(inset, p.Height - d - inset, d, d, 90, 90);
                path.CloseFigure();

                using var pen = new Pen(Border, penWidth);
                g.DrawPath(pen, path);
            };
        }

        /// <summary>Рисует лёгкую серую обводку кнопки со скруглением.</summary>
        public static void AttachButtonBorder(Button b, int radius, Color? textColor = null)
        {
            if (textColor.HasValue) b.ForeColor = textColor.Value;

            b.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                float dpiScale = b.DeviceDpi / 96f;
                float penWidth = 1f * dpiScale;
                int inset = (int)Math.Ceiling(penWidth / 2f);

                int d = radius * 2;
                using var path = new GraphicsPath();
                path.AddArc(inset, inset, d, d, 180, 90);
                path.AddArc(b.Width - d - inset, inset, d, d, 270, 90);
                path.AddArc(b.Width - d - inset, b.Height - d - inset, d, d, 0, 90);
                path.AddArc(inset, b.Height - d - inset, d, d, 90, 90);
                path.CloseFigure();

                using var pen = new Pen(Border, penWidth);
                g.DrawPath(pen, path);
            };
        }

        /// <summary>Рисует скруглённую рамку поля ввода и подсвечивает фокус.</summary>
        public static void AttachFieldBorder(Panel panel, TextBox box)
        {
            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                bool focused = box.Focused;
                Color borderColor = focused ? BorderFocused : Border;

                float dpiScale = panel.DeviceDpi / 96f;
                float penWidth = (focused ? BorderWidthFocused : BorderWidth) * dpiScale;
                int inset = focused ? (int)Math.Ceiling(penWidth / 2f) : 0;

                int radius = (int)Math.Round(FieldRadius * dpiScale);
                int d = radius * 2;

                using var path = new GraphicsPath();
                path.AddArc(inset, inset, d, d, 180, 90);
                path.AddArc(panel.Width - d - inset, inset, d, d, 270, 90);
                path.AddArc(panel.Width - d - inset, panel.Height - d - inset, d, d, 0, 90);
                path.AddArc(inset, panel.Height - d - inset, d, d, 90, 90);
                path.CloseFigure();

                using var pen = new Pen(borderColor, penWidth);
                g.DrawPath(pen, path);
            };

            box.Enter += (s, e) => panel.Invalidate();
            box.Leave += (s, e) => panel.Invalidate();
        }

        /// <summary>Быстро применяет «стиль поля» к панели-подложке и текстбоксу.</summary>
        public static void StyleField(Panel panel, TextBox box)
        {
            panel.BackColor = FieldBack;
            box.BackColor = FieldBack;
            box.BorderStyle = BorderStyle.None;
            box.Font = FieldFont;
            box.ForeColor = InkFaint;
        }

        /// <summary>Быстро применяет «стиль основной кнопки».</summary>
        public static void StylePrimaryButton(Button b)
        {
            b.BackColor = Accent;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = AccentHover;
            b.FlatAppearance.MouseDownBackColor = AccentDown;
            b.Font = ButtonFont;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        /// <summary>Быстро применяет «стиль второстепенной кнопки».</summary>
        public static void StyleSecondaryButton(Button b)
        {
            b.BackColor = Color.White;
            b.ForeColor = Ink;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 248, 250);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(240, 242, 245);
            b.Font = SmallButtonFont;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }
    }
}