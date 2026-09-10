/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Drawing;

namespace Klocman.Theming
{
    /// <summary>
    ///     A complete set of colours used to paint the interface. Two instances exist,
    ///     <see cref="Light" /> and <see cref="Dark" />, and <see cref="ThemeManager" />
    ///     exposes whichever one is currently active.
    /// </summary>
    public sealed class ThemePalette
    {
        /// <summary>
        ///     Colours matching the stock WinForms appearance. Values come from SystemColors where
        ///     possible so that a control the walker misses still blends in with a themed one.
        /// </summary>
        public static readonly ThemePalette Light = new()
        {
            IsDark = false,

            Window = SystemColors.Window,
            WindowText = SystemColors.WindowText,
            Control = SystemColors.Control,
            ControlText = SystemColors.ControlText,
            ControlDark = SystemColors.ControlDark,
            DisabledText = SystemColors.GrayText,
            Border = SystemColors.ControlDark,
            BorderLight = SystemColors.ControlLight,

            Input = SystemColors.Window,
            InputText = SystemColors.WindowText,
            InputDisabled = SystemColors.Control,

            Accent = SystemColors.Highlight,
            AccentText = SystemColors.HighlightText,
            Link = Color.FromArgb(0, 102, 204),
            Warning = Color.OrangeRed,

            Menu = SystemColors.MenuBar,
            MenuText = SystemColors.MenuText,
            MenuHighlight = SystemColors.MenuHighlight,
            MenuHighlightText = SystemColors.HighlightText,
            MenuBorder = SystemColors.ControlDark,

            ListHeader = SystemColors.Control,
            ListHeaderText = SystemColors.ControlText,
            ListAlternateRow = Color.FromArgb(247, 247, 247),
            ListSelection = SystemColors.Highlight,
            ListSelectionText = SystemColors.HighlightText,
            ListSelectionInactive = SystemColors.Control,
            ListSelectionInactiveText = SystemColors.ControlText,
            ListHotItem = Color.FromArgb(229, 243, 255),

            LegendBackground = SystemColors.ControlLightLight,
            TreemapBackground = Color.White
        };

        /// <summary>
        ///     Dark palette. The greys are deliberately not pure black - a very dark grey reads
        ///     better on LCD panels and keeps borders visible against the window background.
        /// </summary>
        public static readonly ThemePalette Dark = new()
        {
            IsDark = true,

            Window = Color.FromArgb(32, 32, 32),
            WindowText = Color.FromArgb(240, 240, 240),
            Control = Color.FromArgb(43, 43, 43),
            ControlText = Color.FromArgb(240, 240, 240),
            ControlDark = Color.FromArgb(24, 24, 24),
            DisabledText = Color.FromArgb(130, 130, 130),
            Border = Color.FromArgb(70, 70, 70),
            BorderLight = Color.FromArgb(58, 58, 58),

            Input = Color.FromArgb(24, 24, 24),
            InputText = Color.FromArgb(240, 240, 240),
            InputDisabled = Color.FromArgb(38, 38, 38),

            Accent = Color.FromArgb(0, 120, 212),
            AccentText = Color.White,
            Link = Color.FromArgb(89, 168, 245),
            Warning = Color.FromArgb(255, 138, 92),

            Menu = Color.FromArgb(43, 43, 43),
            MenuText = Color.FromArgb(240, 240, 240),
            MenuHighlight = Color.FromArgb(62, 62, 62),
            MenuHighlightText = Color.FromArgb(255, 255, 255),
            MenuBorder = Color.FromArgb(70, 70, 70),

            ListHeader = Color.FromArgb(38, 38, 38),
            ListHeaderText = Color.FromArgb(225, 225, 225),
            ListAlternateRow = Color.FromArgb(30, 30, 30),
            ListSelection = Color.FromArgb(0, 90, 158),
            ListSelectionText = Color.White,
            ListSelectionInactive = Color.FromArgb(60, 60, 60),
            ListSelectionInactiveText = Color.FromArgb(240, 240, 240),
            ListHotItem = Color.FromArgb(48, 48, 48),

            LegendBackground = Color.FromArgb(38, 38, 38),
            TreemapBackground = Color.FromArgb(24, 24, 24)
        };

        private ThemePalette() { }

        /// <summary>Whether this is the dark palette. Handy for branching on tone.</summary>
        public bool IsDark { get; private init; }

        /// <summary>Background of document-like surfaces - text boxes, lists, content panels.</summary>
        public Color Window { get; private init; }

        /// <summary>Text drawn on <see cref="Window" />.</summary>
        public Color WindowText { get; private init; }

        /// <summary>Background of forms, panels, buttons and other chrome.</summary>
        public Color Control { get; private init; }

        /// <summary>Text drawn on <see cref="Control" />.</summary>
        public Color ControlText { get; private init; }

        /// <summary>A shade darker than <see cref="Control" />, for wells and pressed states.</summary>
        public Color ControlDark { get; private init; }

        /// <summary>Text colour for disabled controls.</summary>
        public Color DisabledText { get; private init; }

        /// <summary>Colour for control borders and separators.</summary>
        public Color Border { get; private init; }

        /// <summary>A subtler border, for internal dividers.</summary>
        public Color BorderLight { get; private init; }

        /// <summary>Background of editable fields.</summary>
        public Color Input { get; private init; }

        /// <summary>Text inside editable fields.</summary>
        public Color InputText { get; private init; }

        /// <summary>Background of read-only or disabled editable fields.</summary>
        public Color InputDisabled { get; private init; }

        /// <summary>Primary accent, used for focus and selection.</summary>
        public Color Accent { get; private init; }

        /// <summary>Text drawn on <see cref="Accent" />.</summary>
        public Color AccentText { get; private init; }

        /// <summary>Hyperlink colour.</summary>
        public Color Link { get; private init; }

        /// <summary>Colour used to call out destructive or unusual states.</summary>
        public Color Warning { get; private init; }

        /// <summary>Menu and toolbar background.</summary>
        public Color Menu { get; private init; }

        /// <summary>Menu and toolbar text.</summary>
        public Color MenuText { get; private init; }

        /// <summary>Background of the menu item under the cursor.</summary>
        public Color MenuHighlight { get; private init; }

        /// <summary>Text of the menu item under the cursor.</summary>
        public Color MenuHighlightText { get; private init; }

        /// <summary>Border drawn around dropped-down menus.</summary>
        public Color MenuBorder { get; private init; }

        /// <summary>Column header background in list views.</summary>
        public Color ListHeader { get; private init; }

        /// <summary>Column header text in list views.</summary>
        public Color ListHeaderText { get; private init; }

        /// <summary>Background of every other row when banding is enabled.</summary>
        public Color ListAlternateRow { get; private init; }

        /// <summary>Background of selected rows while the list has focus.</summary>
        public Color ListSelection { get; private init; }

        /// <summary>Text of selected rows while the list has focus.</summary>
        public Color ListSelectionText { get; private init; }

        /// <summary>Background of selected rows once the list loses focus.</summary>
        public Color ListSelectionInactive { get; private init; }

        /// <summary>Text of selected rows once the list loses focus.</summary>
        public Color ListSelectionInactiveText { get; private init; }

        /// <summary>Background of the row under the cursor.</summary>
        public Color ListHotItem { get; private init; }

        /// <summary>Background of the colour legend panel.</summary>
        public Color LegendBackground { get; private init; }

        /// <summary>Background painted behind the treemap.</summary>
        public Color TreemapBackground { get; private init; }
    }
}
