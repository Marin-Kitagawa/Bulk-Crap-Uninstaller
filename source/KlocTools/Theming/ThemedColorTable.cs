/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Drawing;
using System.Windows.Forms;

namespace Klocman.Theming
{
    /// <summary>
    ///     Feeds the active <see cref="ThemePalette" /> into the ToolStrip painting system so
    ///     menus, toolbars and status bars follow the theme.
    /// </summary>
    public class ThemedColorTable : ProfessionalColorTable
    {
        private readonly ThemePalette _palette;

        public ThemedColorTable(ThemePalette palette)
        {
            _palette = palette;
            UseSystemColors = false;
        }

        public override Color ToolStripGradientBegin => _palette.Menu;
        public override Color ToolStripGradientMiddle => _palette.Menu;
        public override Color ToolStripGradientEnd => _palette.Menu;
        public override Color ToolStripContentPanelGradientBegin => _palette.Control;
        public override Color ToolStripContentPanelGradientEnd => _palette.Control;
        public override Color ToolStripPanelGradientBegin => _palette.Menu;
        public override Color ToolStripPanelGradientEnd => _palette.Menu;
        public override Color ToolStripBorder => _palette.Border;
        public override Color ToolStripDropDownBackground => _palette.Menu;

        public override Color MenuStripGradientBegin => _palette.Menu;
        public override Color MenuStripGradientEnd => _palette.Menu;
        public override Color MenuBorder => _palette.MenuBorder;
        public override Color MenuItemBorder => _palette.MenuHighlight;
        public override Color MenuItemSelected => _palette.MenuHighlight;
        public override Color MenuItemSelectedGradientBegin => _palette.MenuHighlight;
        public override Color MenuItemSelectedGradientEnd => _palette.MenuHighlight;
        public override Color MenuItemPressedGradientBegin => _palette.Menu;
        public override Color MenuItemPressedGradientMiddle => _palette.Menu;
        public override Color MenuItemPressedGradientEnd => _palette.Menu;

        public override Color StatusStripGradientBegin => _palette.Menu;
        public override Color StatusStripGradientEnd => _palette.Menu;

        public override Color ImageMarginGradientBegin => _palette.Menu;
        public override Color ImageMarginGradientMiddle => _palette.Menu;
        public override Color ImageMarginGradientEnd => _palette.Menu;
        public override Color ImageMarginRevealedGradientBegin => _palette.Menu;
        public override Color ImageMarginRevealedGradientMiddle => _palette.Menu;
        public override Color ImageMarginRevealedGradientEnd => _palette.Menu;

        public override Color ButtonSelectedHighlight => _palette.MenuHighlight;
        public override Color ButtonSelectedHighlightBorder => _palette.Accent;
        public override Color ButtonPressedHighlight => _palette.Accent;
        public override Color ButtonPressedHighlightBorder => _palette.Accent;
        public override Color ButtonCheckedHighlight => _palette.MenuHighlight;
        public override Color ButtonCheckedHighlightBorder => _palette.Accent;
        public override Color ButtonSelectedBorder => _palette.Accent;
        public override Color ButtonCheckedGradientBegin => _palette.MenuHighlight;
        public override Color ButtonCheckedGradientMiddle => _palette.MenuHighlight;
        public override Color ButtonCheckedGradientEnd => _palette.MenuHighlight;
        public override Color ButtonSelectedGradientBegin => _palette.MenuHighlight;
        public override Color ButtonSelectedGradientMiddle => _palette.MenuHighlight;
        public override Color ButtonSelectedGradientEnd => _palette.MenuHighlight;
        public override Color ButtonPressedGradientBegin => _palette.ControlDark;
        public override Color ButtonPressedGradientMiddle => _palette.ControlDark;
        public override Color ButtonPressedGradientEnd => _palette.ControlDark;

        public override Color CheckBackground => _palette.Accent;
        public override Color CheckSelectedBackground => _palette.Accent;
        public override Color CheckPressedBackground => _palette.Accent;

        public override Color GripDark => _palette.Border;
        public override Color GripLight => _palette.BorderLight;
        public override Color SeparatorDark => _palette.Border;
        public override Color SeparatorLight => _palette.BorderLight;

        public override Color OverflowButtonGradientBegin => _palette.Menu;
        public override Color OverflowButtonGradientMiddle => _palette.Menu;
        public override Color OverflowButtonGradientEnd => _palette.Control;

        public override Color RaftingContainerGradientBegin => _palette.Menu;
        public override Color RaftingContainerGradientEnd => _palette.Menu;
    }
}
