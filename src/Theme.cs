using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Microsoft.Win32;
using System.Windows.Forms;

namespace LiquidWU
{
    // =====================================================================
    //  Windows 11 Fluent theme: follows the system light / dark app mode.
    //  Colours are properties rather than constants so a live theme switch
    //  only needs a repaint.
    // =====================================================================
    public static class Theme
    {
        private static bool dark;

        /// <summary>当前是否使用深色配色。</summary>
        public static bool Dark { get { return dark; } }

        /// <summary>读取系统的应用主题(浅色/深色), 返回配色是否发生变化。</summary>
        public static bool Detect()
        {
            bool d = false;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        object v = key.GetValue("AppsUseLightTheme");
                        if (v is int) d = ((int)v) == 0;
                    }
                }
            }
            catch { }
            bool changed = d != dark;
            dark = d;
            return changed;
        }

        // ------------------------------------------------------------ palette
        public static Color WindowBg      { get { return dark ? Color.FromArgb(32, 32, 32) : Color.FromArgb(255, 255, 255); } }
        public static Color CardBg        { get { return dark ? Color.FromArgb(43, 43, 43) : Color.FromArgb(250, 250, 250); } }
        public static Color CardBorder    { get { return dark ? Color.FromArgb(61, 61, 61) : Color.FromArgb(233, 233, 233); } }
        public static Color Divider       { get { return dark ? Color.FromArgb(56, 56, 56) : Color.FromArgb(240, 240, 240); } }
        public static Color Text          { get { return dark ? Color.FromArgb(242, 242, 242) : Color.FromArgb(26, 26, 26); } }
        public static Color TextSecond    { get { return dark ? Color.FromArgb(176, 176, 176) : Color.FromArgb(96, 96, 96); } }
        public static Color TextThird     { get { return dark ? Color.FromArgb(137, 137, 137) : Color.FromArgb(144, 144, 144); } }

        // Accent = filled controls (buttons, progress bar); Link = accent-coloured text.
        public static Color Accent        { get { return dark ? Color.FromArgb(0, 120, 212) : Color.FromArgb(0, 103, 192); } }
        public static Color AccentHover   { get { return dark ? Color.FromArgb(25, 137, 232) : Color.FromArgb(25, 117, 197); } }
        public static Color AccentPress   { get { return dark ? Color.FromArgb(0, 99, 177) : Color.FromArgb(49, 131, 202); } }
        public static Color Link          { get { return dark ? Color.FromArgb(76, 194, 255) : Color.FromArgb(0, 103, 192); } }
        public static Color LinkHover     { get { return dark ? Color.FromArgb(125, 211, 255) : Color.FromArgb(25, 117, 197); } }

        public static Color BtnBg         { get { return dark ? Color.FromArgb(45, 45, 45) : Color.FromArgb(253, 253, 253); } }
        public static Color BtnHover      { get { return dark ? Color.FromArgb(56, 56, 56) : Color.FromArgb(246, 246, 246); } }
        public static Color BtnPress      { get { return dark ? Color.FromArgb(36, 36, 36) : Color.FromArgb(240, 240, 240); } }
        public static Color BtnBorder     { get { return dark ? Color.FromArgb(74, 74, 74) : Color.FromArgb(214, 214, 214); } }

        // Status colours: usable as a fill / dot (Success, Warning, Danger) or as text (DangerText).
        public static Color Success       { get { return dark ? Color.FromArgb(108, 203, 95) : Color.FromArgb(15, 123, 15); } }
        public static Color Warning       { get { return dark ? Color.FromArgb(229, 165, 75) : Color.FromArgb(157, 93, 0); } }
        public static Color Danger        { get { return dark ? Color.FromArgb(209, 52, 56) : Color.FromArgb(196, 43, 28); } }
        public static Color DangerText    { get { return dark ? Color.FromArgb(255, 153, 164) : Color.FromArgb(196, 43, 28); } }
        public static Color DangerBarTop  { get { return dark ? Color.FromArgb(240, 130, 124) : Color.FromArgb(226, 104, 96); } }

        public static Color SuccessPillBg     { get { return dark ? Color.FromArgb(37, 61, 39) : Color.FromArgb(232, 245, 233); } }
        public static Color SuccessPillBorder { get { return dark ? Color.FromArgb(64, 105, 68) : Color.FromArgb(190, 225, 195); } }
        public static Color WarningPillBg     { get { return dark ? Color.FromArgb(63, 50, 29) : Color.FromArgb(255, 246, 229); } }
        public static Color WarningPillBorder { get { return dark ? Color.FromArgb(107, 84, 45) : Color.FromArgb(240, 220, 180); } }

        public static Color TrackBg       { get { return dark ? Color.FromArgb(58, 58, 58) : Color.FromArgb(236, 236, 236); } }
        public static Color CaptionHover  { get { return dark ? Color.FromArgb(55, 55, 55) : Color.FromArgb(240, 240, 240); } }
        public static Color DisabledBg    { get { return dark ? Color.FromArgb(38, 38, 38) : Color.FromArgb(249, 249, 249); } }
        public static Color DisabledText  { get { return dark ? Color.FromArgb(110, 110, 110) : Color.FromArgb(160, 160, 160); } }

        private static FontFamily _fam;

        public static FontFamily Family()
        {
            if (_fam != null) return _fam;
            string[] names = { "Microsoft YaHei UI", "Microsoft YaHei", "Segoe UI", "Tahoma" };
            foreach (string n in names)
            {
                try { _fam = new FontFamily(n); return _fam; }
                catch { }
            }
            _fam = FontFamily.GenericSansSerif;
            return _fam;
        }

        public static GraphicsPath Rounded(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            if (d <= 1f) { p.AddRectangle(r); return p; }
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>A very soft shadow, just enough to lift a card off the window background.</summary>
        public static void SoftShadow(Graphics g, Rectangle r, float radius)
        {
            for (int i = 3; i >= 1; i--)
            {
                Rectangle rr = new Rectangle(r.X - i, r.Y - i + 2, r.Width + i * 2, r.Height + i * 2);
                using (GraphicsPath p = Rounded(rr, radius + i))
                using (Pen pen = new Pen(Color.FromArgb(7 / i + 3, 0, 0, 0), 3f))
                    g.DrawPath(pen, p);
            }
        }

        public static void Card(Graphics g, Rectangle r, float radius, bool shadow)
        {
            if (shadow) SoftShadow(g, r, radius);
            using (GraphicsPath p = Rounded(r, radius))
            {
                using (SolidBrush b = new SolidBrush(CardBg)) g.FillPath(b, p);
                using (Pen pen = new Pen(CardBorder, 1f)) g.DrawPath(pen, p);
            }
        }

        public static void Dot(Graphics g, float x, float y, float r, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
                g.FillEllipse(b, x - r, y - r, r * 2, r * 2);
        }

        public static void HLine(Graphics g, int x1, int x2, int y, Color c)
        {
            using (Pen p = new Pen(c, 1f)) g.DrawLine(p, x1, y, x2, y);
        }
    }

    public enum WinButtonKind { Accent, Standard }

    // =====================================================================
    //  Win11 style button
    // =====================================================================
    public class WinButton : Control
    {
        public WinButtonKind Kind = WinButtonKind.Standard;
        public bool Enabled2 = true;

        private bool hover;
        private bool down;

        public WinButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font(Theme.Family(), 10.5f, FontStyle.Regular);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            float radius = 6f;

            Color fill, border, fore;
            if (!Enabled2) { fill = Theme.DisabledBg; border = Theme.CardBorder; fore = Theme.DisabledText; }
            else if (Kind == WinButtonKind.Accent)
            {
                fill = down ? Theme.AccentPress : (hover ? Theme.AccentHover : Theme.Accent);
                border = fill;
                fore = Color.White;
            }
            else
            {
                fill = down ? Theme.BtnPress : (hover ? Theme.BtnHover : Theme.BtnBg);
                border = Theme.BtnBorder;
                fore = down ? Theme.TextSecond : Theme.Text;
            }

            using (GraphicsPath p = Theme.Rounded(r, radius))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(border, 1f)) g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Text, Font, r, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
