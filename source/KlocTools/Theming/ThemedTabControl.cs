/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Drawing;
using System.Windows.Forms;

namespace Klocman.Theming
{
    /// <summary>
    ///     A TabControl that paints its own tab strip. The stock control lets Windows draw the
    ///     tabs, which ignores BackColor entirely and leaves a bright strip above a dark page, so
    ///     the strip has to be drawn by hand for dark mode to look right.
    ///     In light mode painting is handed straight back to the OS so nothing changes.
    /// </summary>
    public class ThemedTabControl : TabControl
    {
        public ThemedTabControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        /// <summary>
        ///     Whether to take over painting. Only true once a dark theme is active, so the
        ///     control keeps its native look under the light theme.
        /// </summary>
        private bool CustomPaint => !DesignMode && ThemeManager.IsDark;

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            UpdatePaintStyle();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!CustomPaint)
            {
                base.OnPaint(e);
                return;
            }

            var palette = ThemeManager.Current;
            var g = e.Graphics;

            using (var back = new SolidBrush(palette.Control))
                g.FillRectangle(back, ClientRectangle);

            // Body of the selected page, so the seam between strip and page is not visible.
            if (TabCount > 0)
            {
                var page = GetTabRect(SelectedIndex < 0 ? 0 : SelectedIndex);
                var body = new Rectangle(0, page.Bottom, Width - 1, Height - page.Bottom - 1);
                using (var pageBack = new SolidBrush(palette.Control))
                    g.FillRectangle(pageBack, body);
                using (var pen = new Pen(palette.Border))
                    g.DrawRectangle(pen, body);
            }

            for (var i = 0; i < TabCount; i++)
                DrawTab(g, i, palette);
        }

        private void DrawTab(Graphics g, int index, ThemePalette palette)
        {
            var bounds = GetTabRect(index);
            var selected = index == SelectedIndex;

            var fill = selected ? palette.Control : palette.ControlDark;
            using (var brush = new SolidBrush(fill))
                g.FillRectangle(brush, bounds);

            using (var pen = new Pen(palette.Border))
                g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);

            if (selected)
            {
                // Accent stripe marks the active tab without relying on the OS tab shape.
                using var accent = new SolidBrush(palette.Accent);
                g.FillRectangle(accent, bounds.X + 1, bounds.Y, bounds.Width - 1, 2);
            }

            var page = TabPages[index];
            var textColor = Enabled ? palette.ControlText : palette.DisabledText;
            TextRenderer.DrawText(g, page.Text, Font, bounds, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        /// <summary>
        ///     Re-evaluates whether custom painting should be on. Called when the theme changes.
        /// </summary>
        internal void UpdatePaintStyle()
        {
            SetStyle(ControlStyles.UserPaint, CustomPaint);
            if (IsHandleCreated) Invalidate(true);
        }
    }
}
