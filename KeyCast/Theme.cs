using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Win32;

namespace KeyCast
{
    internal sealed class KeyGroupStyle
    {
        public readonly Color Normal, Hover, Press, Border, Text;
        public readonly Color ActiveFill, ActiveHover, ActivePress, ActiveText;

        public KeyGroupStyle(int normal, int hover, int press, int border, int text,
                             int activeFill, int activeHover, int activePress, int activeText)
        {
            Normal = ThemePalette.Hex(normal);
            Hover = ThemePalette.Hex(hover);
            Press = ThemePalette.Hex(press);
            Border = ThemePalette.Hex(border);
            Text = ThemePalette.Hex(text);
            ActiveFill = ThemePalette.Hex(activeFill);
            ActiveHover = ThemePalette.Hex(activeHover);
            ActivePress = ThemePalette.Hex(activePress);
            ActiveText = ThemePalette.Hex(activeText);
        }
    }

    internal sealed class ThemePalette
    {
        public bool IsDark { get; private set; }
        public Color Background { get; private set; }
        public Color Card { get; private set; }
        public Color CardBorder { get; private set; }
        public Color Surface { get; private set; }
        public Color SurfaceHover { get; private set; }
        public Color SurfacePress { get; private set; }
        public Color SurfaceBorder { get; private set; }
        public Color Text { get; private set; }
        public Color MutedText { get; private set; }
        public Color Accent { get; private set; }
        public Color AccentHover { get; private set; }
        public Color AccentPress { get; private set; }
        public Color AccentText { get; private set; }
        public Color InputBack { get; private set; }
        public Color StatusSuccess { get; private set; }
        public Color StatusWarn { get; private set; }
        public KeyGroupStyle[] Groups { get; private set; }

        public static Color Hex(int rgb)
        {
            return Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
        }

        public static ThemePalette DetectSystemTheme()
        {
            bool isDark = false;
            try
            {
                object value = Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                    "AppsUseLightTheme", 1);
                isDark = (value is int) && ((int)value == 0);
            }
            catch { }

            return isDark ? CreateDark() : CreateLight();
        }

        private static ThemePalette CreateLight()
        {
            return new ThemePalette
            {
                IsDark = false,
                Background = Hex(0xF3F3F3), Card = Hex(0xFFFFFF), CardBorder = Hex(0xE0E0E0),
                Surface = Hex(0xF8F8F8), SurfaceHover = Hex(0xEAEEF5), SurfacePress = Hex(0xDCE3EE), SurfaceBorder = Hex(0xD2D2D2),
                Text = Hex(0x1A1A1A), MutedText = Hex(0x5F6368),
                Accent = Hex(0x0067C0), AccentHover = Hex(0x1876CC), AccentPress = Hex(0x0056A3), AccentText = Color.White,
                InputBack = Hex(0xFAFBFE), StatusSuccess = Hex(0x107C10), StatusWarn = Hex(0xC55911),
                Groups = new[]
                {
                    // Distinct pastel key group palette (1..6)
                    new KeyGroupStyle(0xFDE2E4, 0xFBC7CB, 0xF79AA0, 0xF79AA0, 0x7F1D1D, 0xF79AA0, 0xFAB5B9, 0xE57A81, 0x1E293B), // 1: Common (Watermelon Red)
                    new KeyGroupStyle(0xE0F0FE, 0xC2E1FD, 0x8CC4F8, 0x8CC4F8, 0x1E3A8A, 0x8CC4F8, 0xA8D3FA, 0x6AAEEF, 0x1E293B), // 2: Combos (Sky Blue)
                    new KeyGroupStyle(0xE1F9EA, 0xC2F2D5, 0x8EE5B0, 0x8EE5B0, 0x065F46, 0x8EE5B0, 0xAAEBC3, 0x6CD695, 0x1E293B), // 3: Letters (Mint Green)
                    new KeyGroupStyle(0xFEF8DD, 0xFCF0B8, 0xF9E485, 0xF9E485, 0x713F12, 0xF9E485, 0xFBEBA3, 0xECCF59, 0x1E293B), // 4: Numbers (Butter Yellow)
                    new KeyGroupStyle(0xEEE6FD, 0xDCCDFB, 0xC3A6F7, 0xC3A6F7, 0x4C1D95, 0xC3A6F7, 0xD2BCF9, 0xAB87F0, 0x1E293B), // 5: Symbols (Lavender)
                    new KeyGroupStyle(0xFDE9D9, 0xFBD2B2, 0xF8B986, 0xF8B986, 0x7C2D12, 0xF8B986, 0xFACBA5, 0xEC9F62, 0x1E293B)  // 6: Function (Apricot Orange)
                }
            };
        }

        private static ThemePalette CreateDark()
        {
            return new ThemePalette
            {
                IsDark = true,
                Background = Hex(0x0E121C), Card = Hex(0x161C2A), CardBorder = Hex(0x2C364C),
                Surface = Hex(0x2A344A), SurfaceHover = Hex(0x384460), SurfacePress = Hex(0x445272), SurfaceBorder = Hex(0x485676),
                Text = Hex(0xF3F6FC), MutedText = Hex(0x9AA7BD),
                Accent = Hex(0x60A5FA), AccentHover = Hex(0x93C5FD), AccentPress = Hex(0x3B82F6), AccentText = Hex(0x0F172A),
                InputBack = Hex(0x101520), StatusSuccess = Hex(0x34D399), StatusWarn = Hex(0xFBBF24),
                Groups = new[]
                {
                    // Distinct pastel key group palette (1..6)
                    new KeyGroupStyle(0x47282D, 0x5E343B, 0x744049, 0xF79AA0, 0xFDE2E4, 0xF79AA0, 0xFAB5B9, 0xE57A81, 0x1E293B), // 1: Common (Watermelon Red)
                    new KeyGroupStyle(0x23384D, 0x2F4A66, 0x3B5C7F, 0x8CC4F8, 0xE0F0FE, 0x8CC4F8, 0xA8D3FA, 0x6AAEEF, 0x1E293B), // 2: Combos (Sky Blue)
                    new KeyGroupStyle(0x224133, 0x2D5643, 0x386B53, 0x8EE5B0, 0xE1F9EA, 0x8EE5B0, 0xAAEBC3, 0x6CD695, 0x1E293B), // 3: Letters (Mint Green)
                    new KeyGroupStyle(0x453E21, 0x5B522C, 0x716636, 0xF9E485, 0xFEF8DD, 0xF9E485, 0xFBEBA3, 0xECCF59, 0x1E293B), // 4: Numbers (Butter Yellow)
                    new KeyGroupStyle(0x362C4E, 0x473A66, 0x58487E, 0xC3A6F7, 0xEEE6FD, 0xC3A6F7, 0xD2BCF9, 0xAB87F0, 0x1E293B), // 5: Symbols (Lavender)
                    new KeyGroupStyle(0x473222, 0x5E422D, 0x745238, 0xF8B986, 0xFDE9D9, 0xF8B986, 0xFACBA5, 0xEC9F62, 0x1E293B)  // 6: Function (Apricot Orange)
                }
            };
        }

        public static void PaintRounded(Graphics g, Control ctrl, int radius, Color fill, Color border, bool drawBorder)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color parentColor = ctrl.Parent != null ? ctrl.Parent.BackColor : SystemColors.Control;
            using (SolidBrush bg = new SolidBrush(parentColor))
            {
                g.FillRectangle(bg, ctrl.ClientRectangle);
            }

            Rectangle rect = new Rectangle(0, 0, ctrl.Width - 1, ctrl.Height - 1);
            int d = radius * 2;
            using (GraphicsPath path = new GraphicsPath())
            {
                if (radius <= 0 || d > rect.Width || d > rect.Height)
                {
                    path.AddRectangle(rect);
                }
                else
                {
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                }

                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
                if (drawBorder)
                {
                    using (Pen pen = new Pen(border, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }
    }

    internal sealed class RoundedCard : Panel
    {
        public Color FillColor { get; set; }
        public Color BorderColor { get; set; }
        public int CornerRadius { get; set; }

        public RoundedCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            FillColor = Color.White;
            BorderColor = Color.LightGray;
            CornerRadius = 8;
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            ThemePalette.PaintRounded(e.Graphics, this, CornerRadius, FillColor, BorderColor, true);
        }
    }

    internal sealed class RoundedButton : Button
    {
        private bool _hovering, _pressing;

        public Color NormalColor { get; set; }
        public Color HoverColor { get; set; }
        public Color PressColor { get; set; }
        public Color BorderColor { get; set; }
        public int CornerRadius { get; set; }
        public bool ShowBorder { get; set; }

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            CornerRadius = 6;
            ShowBorder = true;
            NormalColor = Color.WhiteSmoke;
            HoverColor = Color.Gainsboro;
            PressColor = Color.Silver;
            BorderColor = Color.LightGray;
        }

        protected override void OnMouseEnter(EventArgs e) { _hovering = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hovering = _pressing = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressing = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressing = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color parentColor = Parent != null ? Parent.BackColor : SystemColors.Control;
            Color fill = !Enabled ? parentColor : _pressing ? PressColor : _hovering ? HoverColor : NormalColor;
            ThemePalette.PaintRounded(e.Graphics, this, CornerRadius, fill, BorderColor, ShowBorder);

            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Color textColor = Enabled ? ForeColor : Color.FromArgb(130, ForeColor);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class ThemedComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;
        private ThemePalette _theme;

        public ThemedComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = 22;
            SetTheme(ThemePalette.DetectSystemTheme());
        }

        public void SetTheme(ThemePalette theme)
        {
            _theme = theme;
            BackColor = theme.InputBack;
            ForeColor = theme.Text;
            Invalidate();
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (SolidBrush bg = new SolidBrush(selected ? _theme.SurfaceHover : _theme.InputBack))
            {
                e.Graphics.FillRectangle(bg, e.Bounds);
            }

            int textLeft = e.Bounds.X + 8;
            WindowEntry entry = Items[e.Index] as WindowEntry;
            if (entry != null)
            {
                if (entry.IconBitmap != null)
                {
                    e.Graphics.DrawImage(entry.IconBitmap, e.Bounds.X + 6, e.Bounds.Y + (e.Bounds.Height - 16) / 2, 16, 16);
                }
                textLeft = e.Bounds.X + 28;
            }

            Rectangle textBounds = new Rectangle(textLeft, e.Bounds.Y, Math.Max(0, e.Bounds.Right - textLeft - 24), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, Items[e.Index].ToString(), Font, textBounds, _theme.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != WM_PAINT || IsDisposed || !IsHandleCreated || Width <= 28 || Height <= 2) return;

            using (Graphics g = Graphics.FromHwnd(Handle))
            using (SolidBrush arrowBg = new SolidBrush(_theme.InputBack))
            using (Pen borderPen = new Pen(_theme.CardBorder, 1f))
            using (Pen chevronPen = new Pen(_theme.MutedText, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                Rectangle arrowBox = new Rectangle(Width - 26, 1, 25, Height - 2);
                g.FillRectangle(arrowBg, arrowBox);
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                int cx = arrowBox.X + arrowBox.Width / 2;
                int cy = arrowBox.Y + arrowBox.Height / 2;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawLines(chevronPen, new[] { new Point(cx - 4, cy - 2), new Point(cx, cy + 2), new Point(cx + 4, cy - 2) });
            }
        }
    }
}
