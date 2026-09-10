/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Drawing;
using System.Windows.Forms;

namespace Klocman.Theming
{
    /// <summary>
    ///     Draws menus and toolbars using the active palette. The colour table handles the fills,
    ///     but text, arrows, check marks and dropdown borders are drawn from SystemColors by the
    ///     base renderer, so those are overridden here.
    /// </summary>
    public class ThemedToolStripRenderer : ToolStripProfessionalRenderer
    {
        private readonly ThemePalette _palette;

        public ThemedToolStripRenderer(ThemePalette palette) : base(new ThemedColorTable(palette))
        {
            _palette = palette;
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            // Only take over when the item has not been given an explicit colour, so callers
            // that deliberately colour an item (e.g. a warning) keep their choice.
            if (e.TextColor == SystemColors.ControlText || e.TextColor == SystemColors.MenuText ||
                e.TextColor == SystemColors.WindowText || e.TextColor == SystemColors.GrayText)
            {
                e.TextColor = e.Item.Enabled
                    ? e.Item.Selected ? _palette.MenuHighlightText : _palette.MenuText
                    : _palette.DisabledText;
            }

            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item is { Enabled: true } ? _palette.MenuText : _palette.DisabledText;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            // The base implementation draws a themed check box that stays light. Draw a simple
            // tick in the accent colour instead so it stays legible on a dark strip.
            var bounds = e.ImageRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                base.OnRenderItemCheck(e);
                return;
            }

            using (var back = new SolidBrush(_palette.MenuHighlight))
                e.Graphics.FillRectangle(back, bounds);

            using var pen = new Pen(e.Item.Enabled ? _palette.WindowText : _palette.DisabledText, 2f);
            var left = bounds.Left + bounds.Width / 4;
            var middle = bounds.Left + bounds.Width / 2 - 1;
            var right = bounds.Right - bounds.Width / 4;
            var top = bounds.Top + bounds.Height / 3;
            var bottom = bounds.Bottom - bounds.Height / 3;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.DrawLines(pen, new[]
            {
                new Point(left, middle - bounds.Height / 12),
                new Point(middle, bottom),
                new Point(right, top)
            });
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                using var pen = new Pen(_palette.MenuBorder);
                var bounds = new Rectangle(Point.Empty, e.ToolStrip.Size);
                bounds.Width -= 1;
                bounds.Height -= 1;
                e.Graphics.DrawRectangle(pen, bounds);
                return;
            }

            base.OnRenderToolStripBorder(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            var bounds = new Rectangle(Point.Empty, e.Item.Size);
            using var pen = new Pen(_palette.Border);

            if (e.Vertical)
            {
                var x = bounds.Width / 2;
                e.Graphics.DrawLine(pen, x, bounds.Top + 2, x, bounds.Bottom - 2);
            }
            else
            {
                var y = bounds.Height / 2;
                e.Graphics.DrawLine(pen, bounds.Left + 2, y, bounds.Right - 2, y);
            }
        }

        protected override void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs e)
        {
            // The stock grip is drawn with hardcoded light dots. Skip it in dark mode.
            if (!_palette.IsDark)
                base.OnRenderStatusStripSizingGrip(e);
        }
    }
}
