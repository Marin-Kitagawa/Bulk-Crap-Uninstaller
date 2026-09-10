/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Windows.Forms;
using BrightIdeasSoftware;
using BulkCrapUninstaller.Controls;
using BulkCrapUninstaller.Properties;
using Klocman.Theming;
using SimpleTreeMap;

namespace BulkCrapUninstaller.Functions
{
    /// <summary>
    ///     Teaches <see cref="ThemeManager" /> about the control types that are specific to this
    ///     application, then starts it with the theme saved in settings.
    /// </summary>
    internal static class ThemeSetup
    {
        /// <summary>
        ///     Call once during startup, before the first window is created.
        /// </summary>
        public static void Initialize()
        {
            ThemeManager.AddCustomHandler(HandleObjectListView);
            ThemeManager.AddCustomHandler(HandleTreeMap);
            ThemeManager.AddCustomHandler(HandleListLegend);

            ThemeManager.Initialize(Settings.Default.WindowTheme);

            // Catches the shared dialogs in KlocTools and UninstallTools, which have no reason
            // to know about theming, as well as anything opened by a component we do not own.
            ThemeManager.EnableAutomaticFormTheming();
        }

        /// <summary>
        ///     ObjectListView is owner drawn and exposes its own colour properties, so the
        ///     generic ListView styling does not reach most of it.
        /// </summary>
        private static bool HandleObjectListView(Control control, ThemePalette palette)
        {
            if (control is not ObjectListView olv) return false;

            olv.BackColor = palette.Input;
            olv.ForeColor = palette.InputText;

            olv.AlternateRowBackColor = palette.ListAlternateRow;
            olv.SelectedBackColor = palette.ListSelection;
            olv.SelectedForeColor = palette.ListSelectionText;
            olv.UnfocusedSelectedBackColor = palette.ListSelectionInactive;
            olv.UnfocusedSelectedForeColor = palette.ListSelectionInactiveText;

            // A themed header ignores the colours below, so themes are turned off in dark mode
            // and left on in light mode where the native header is what we want anyway.
            olv.HeaderUsesThemes = !palette.IsDark;

            var header = new HeaderFormatStyle();
            header.SetBackColor(palette.ListHeader);
            header.SetForeColor(palette.ListHeaderText);
            header.Hot.BackColor = palette.MenuHighlight;
            header.Pressed.BackColor = palette.ControlDark;
            olv.HeaderFormatStyle = header;

            // The translucent hot item draws a white wash that turns dark rows grey-white.
            olv.UseTranslucentHotItem = false;
            olv.HotItemStyle = new HotItemStyle
            {
                BackColor = palette.ListHotItem,
                ForeColor = palette.InputText
            };

            if (olv.EmptyListMsgOverlay is TextAdornment emptyMsg)
            {
                emptyMsg.TextColor = palette.DisabledText;
                emptyMsg.BackColor = palette.Input;
                emptyMsg.BorderColor = palette.Border;
            }

            // Column and group headers plus the scroll bars are drawn by Windows.
            if (olv.IsHandleCreated)
                ThemeManager.ApplyNativeControlTheme(olv.Handle);

            olv.Invalidate();
            return true;
        }

        /// <summary>
        ///     The treemap paints element colours itself; only the backdrop and the fallback
        ///     colour for elements without one come from the control.
        /// </summary>
        private static bool HandleTreeMap(Control control, ThemePalette palette)
        {
            if (control is not TreeMap treeMap) return false;

            treeMap.BackColor = palette.TreemapBackground;
            treeMap.ForeColor = palette.WindowText;
            treeMap.Invalidate();
            return true;
        }

        /// <summary>
        ///     The legend sets its own background to signal enabled state, so it needs the
        ///     theme colour rather than the generic panel colour.
        /// </summary>
        private static bool HandleListLegend(Control control, ThemePalette palette)
        {
            if (control is not ListLegend legend) return false;

            legend.ForeColor = palette.ControlText;
            legend.RefreshThemeColors();
            return true;
        }
    }
}
