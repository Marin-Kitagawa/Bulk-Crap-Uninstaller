/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Klocman.Theming
{
    /// <summary>
    ///     Central point for the light/dark theme. Call <see cref="Initialize" /> once at startup
    ///     before any window is created, then <see cref="Register" /> each form as it loads.
    ///     <para>
    ///         WinForms has no global "form created" notification, so forms opt in by calling
    ///         <see cref="Register" />. Anything that gets missed still looks correct under the
    ///         light theme because the light palette is built from SystemColors.
    ///     </para>
    /// </summary>
    public static class ThemeManager
    {
        private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        private const string AppsUseLightThemeValue = "AppsUseLightTheme";

        /// <summary>
        ///     Handlers contributed by the application for control types this assembly does not
        ///     know about. Each returns true once it has fully handled the control, which stops
        ///     the default styling from being applied on top.
        /// </summary>
        private static readonly List<Func<Control, ThemePalette, bool>> CustomHandlers = new();

        /// <summary>
        ///     Forms already hooked up, tracked weakly so closed forms can be collected.
        /// </summary>
        private static readonly ConditionalWeakTable<Form, object> RegisteredForms = new();

        private static bool _initialized;

        /// <summary>The user's preference. Change through <see cref="SetTheme" />.</summary>
        public static AppTheme Mode { get; private set; } = AppTheme.System;

        /// <summary>The palette currently in effect.</summary>
        public static ThemePalette Current { get; private set; } = ThemePalette.Light;

        /// <summary>Shorthand for <c>Current.IsDark</c>.</summary>
        public static bool IsDark => Current.IsDark;

        /// <summary>
        ///     Whether this version of Windows can render dark title bars and dark common
        ///     controls. On older builds the client area still themes correctly but the title bar
        ///     stays light.
        /// </summary>
        public static bool IsDarkModeSupported => NativeThemeMethods.IsDarkModeSupported;

        /// <summary>Raised after the active palette changes.</summary>
        public static event EventHandler ThemeChanged;

        /// <summary>
        ///     Sets up theming for the process. Call before creating the first window - the
        ///     process-wide dark mode flag that controls menu and scroll bar rendering is only
        ///     picked up by windows created afterwards.
        /// </summary>
        public static void Initialize(AppTheme mode)
        {
            if (!_initialized)
            {
                SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
                _initialized = true;
            }

            Mode = mode;
            Current = ResolvePalette(mode);

            NativeThemeMethods.SetProcessDarkMode(Current.IsDark);
            ToolStripManager.Renderer = new ThemedToolStripRenderer(Current);
        }

        /// <summary>
        ///     Starts catching windows that never call <see cref="Register" /> themselves - the
        ///     shared dialogs in this library, and anything opened by a component we do not own.
        ///     <para>
        ///         WinForms offers no notification when a form is created, so open windows are
        ///         swept on idle instead. A form is only ever touched once, and the sweep costs a
        ///         handful of dictionary lookups, so running it on every idle is cheap.
        ///     </para>
        /// </summary>
        public static void EnableAutomaticFormTheming()
        {
            Application.Idle -= OnApplicationIdle;
            Application.Idle += OnApplicationIdle;
        }

        private static void OnApplicationIdle(object sender, EventArgs e)
        {
            try
            {
                var open = Application.OpenForms;
                for (var i = 0; i < open.Count; i++)
                {
                    var form = open[i];
                    if (form == null || form.IsDisposed) continue;
                    if (RegisteredForms.TryGetValue(form, out _)) continue;

                    Register(form);
                }
            }
            catch
            {
                // OpenForms can mutate while being walked; the next idle picks up the rest.
            }
        }

        /// <summary>
        ///     Switches theme at runtime and restyles every window that is currently open.
        /// </summary>
        public static void SetTheme(AppTheme mode)
        {
            var resolved = ResolvePalette(mode);
            var changed = !ReferenceEquals(resolved, Current) || Mode != mode;

            Mode = mode;
            Current = resolved;

            if (!changed) return;

            NativeThemeMethods.SetProcessDarkMode(Current.IsDark);
            ToolStripManager.Renderer = new ThemedToolStripRenderer(Current);

            foreach (var form in GetFormsToRestyle())
            {
                try
                {
                    ApplyToForm(form);
                }
                catch
                {
                    // A single uncooperative window must not stop the rest from restyling.
                }
            }

            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        ///     Every window that should be restyled on a theme change: the ones already shown,
        ///     plus registered windows that have not been shown yet (constructed ahead of time,
        ///     or hidden) which never appear in <see cref="Application.OpenForms" />.
        /// </summary>
        private static List<Form> GetFormsToRestyle()
        {
            var result = new List<Form>();

            foreach (var pair in RegisteredForms)
            {
                if (pair.Key is { IsDisposed: false })
                    result.Add(pair.Key);
            }

            var open = Application.OpenForms;
            for (var i = 0; i < open.Count; i++)
            {
                var form = open[i];
                if (form is { IsDisposed: false } && !result.Contains(form))
                    result.Add(form);
            }

            return result;
        }

        /// <summary>
        ///     Lets the application teach the walker about its own control types. Handlers run
        ///     before the built-in styling; returning true means the control is fully handled.
        /// </summary>
        public static void AddCustomHandler(Func<Control, ThemePalette, bool> handler)
        {
            if (handler != null && !CustomHandlers.Contains(handler))
                CustomHandlers.Add(handler);
        }

        /// <summary>
        ///     Themes a form and keeps it in sync with later theme changes. Safe to call more
        ///     than once. Call from OnLoad, after InitializeComponent has run.
        /// </summary>
        public static void Register(Form form)
        {
            if (form == null || form.IsDisposed) return;

            ApplyToForm(form);

            if (RegisteredForms.TryGetValue(form, out _)) return;
            RegisteredForms.Add(form, null);

            // Controls created after load (dynamically added panels, wizard pages) still need
            // styling, so follow the tree as it grows.
            HookControlAdded(form);
        }

        /// <summary>
        ///     Applies the current palette to a control and everything beneath it. Use for
        ///     controls added after their form was registered.
        /// </summary>
        public static void Apply(Control control)
        {
            if (control == null || control.IsDisposed) return;

            ApplyToControl(control);

            foreach (Control child in control.Controls)
                Apply(child);
        }

        /// <summary>
        ///     Switches the Windows-drawn parts of a control (scroll bars, list view column and
        ///     group headers, tree view glyphs) to the dark variant. Exposed for control types
        ///     this assembly cannot reference, such as ObjectListView.
        /// </summary>
        public static void ApplyNativeControlTheme(IntPtr handle)
        {
            NativeThemeMethods.SetControlTheme(handle, Current.IsDark);
        }

        /// <summary>
        ///     Reads the Windows "app mode" preference. Defaults to light when the value is
        ///     missing, which is how Windows itself treats it.
        /// </summary>
        public static bool IsSystemUsingDarkTheme()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
                return key?.GetValue(AppsUseLightThemeValue) is int value && value == 0;
            }
            catch
            {
                return false;
            }
        }

        private static ThemePalette ResolvePalette(AppTheme mode) => mode switch
        {
            AppTheme.Dark => ThemePalette.Dark,
            AppTheme.Light => ThemePalette.Light,
            _ => IsSystemUsingDarkTheme() ? ThemePalette.Dark : ThemePalette.Light
        };

        private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            // Only the "follow Windows" mode cares, and only about general/visual style changes.
            if (Mode != AppTheme.System) return;
            if (e.Category is not (UserPreferenceCategory.General or UserPreferenceCategory.VisualStyle or
                UserPreferenceCategory.Color)) return;

            var resolved = ResolvePalette(AppTheme.System);
            if (ReferenceEquals(resolved, Current)) return;

            SetTheme(AppTheme.System);
        }

        private static void HookControlAdded(Control parent)
        {
            parent.ControlAdded += OnControlAdded;

            foreach (Control child in parent.Controls)
                HookControlAdded(child);
        }

        private static void OnControlAdded(object sender, ControlEventArgs e)
        {
            if (e.Control == null) return;

            Apply(e.Control);
            HookControlAdded(e.Control);
        }

        private static void ApplyToForm(Form form)
        {
            Apply(form);

            var palette = Current;
            if (form.IsHandleCreated)
            {
                NativeThemeMethods.SetWindowDarkTitleBar(form.Handle, palette.IsDark);
                if (palette.IsDark)
                    NativeThemeMethods.SetWindowCaptionColors(form.Handle,
                        ToBgr(palette.Control), ToBgr(palette.ControlText), ToBgr(palette.Border));
            }
            else
            {
                // Handle is created on show; apply then so the caption is dark from the start.
                form.HandleCreated += ApplyTitleBarOnHandleCreated;
            }
        }

        private static void ApplyTitleBarOnHandleCreated(object sender, EventArgs e)
        {
            if (sender is not Form form) return;
            form.HandleCreated -= ApplyTitleBarOnHandleCreated;

            var palette = Current;
            NativeThemeMethods.SetWindowDarkTitleBar(form.Handle, palette.IsDark);
            if (palette.IsDark)
                NativeThemeMethods.SetWindowCaptionColors(form.Handle,
                    ToBgr(palette.Control), ToBgr(palette.ControlText), ToBgr(palette.Border));
        }

        /// <summary>DWM colour attributes take 0x00BBGGRR, the reverse of Color.ToArgb.</summary>
        private static int ToBgr(Color color) => color.R | (color.G << 8) | (color.B << 16);

        private static void ApplyToControl(Control control)
        {
            var palette = Current;

            foreach (var handler in CustomHandlers)
            {
                try
                {
                    if (handler(control, palette)) return;
                }
                catch
                {
                    // A broken handler should not stop the rest of the form from theming.
                }
            }

            switch (control)
            {
                case Form form:
                    form.BackColor = palette.Control;
                    form.ForeColor = palette.ControlText;
                    break;

                case ThemedTabControl themedTab:
                    themedTab.BackColor = palette.Control;
                    themedTab.ForeColor = palette.ControlText;
                    themedTab.UpdatePaintStyle();
                    break;

                case TabControl tab:
                    tab.BackColor = palette.Control;
                    tab.ForeColor = palette.ControlText;
                    break;

                case TabPage page:
                    page.BackColor = palette.Control;
                    page.ForeColor = palette.ControlText;
                    // TabPage ignores BackColor unless visual styles are turned off for it.
                    page.UseVisualStyleBackColor = !palette.IsDark;
                    break;

                case Button button:
                    StyleButton(button, palette);
                    break;

                case CheckBox checkBox:
                    checkBox.BackColor = Color.Transparent;
                    checkBox.ForeColor = palette.ControlText;
                    checkBox.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                    checkBox.UseVisualStyleBackColor = true;
                    break;

                case RadioButton radio:
                    radio.BackColor = Color.Transparent;
                    radio.ForeColor = palette.ControlText;
                    radio.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                    radio.UseVisualStyleBackColor = true;
                    break;

                case LinkLabel link:
                    link.BackColor = Color.Transparent;
                    link.ForeColor = palette.ControlText;
                    link.LinkColor = palette.Link;
                    link.ActiveLinkColor = palette.Accent;
                    link.VisitedLinkColor = palette.Link;
                    link.DisabledLinkColor = palette.DisabledText;
                    break;

                case Label label:
                    label.BackColor = Color.Transparent;
                    label.ForeColor = label.Enabled ? palette.ControlText : palette.DisabledText;
                    break;

                case GroupBox group:
                    group.BackColor = Color.Transparent;
                    group.ForeColor = palette.ControlText;
                    // Flat draws the caption and border with ForeColor instead of a themed
                    // light-grey border that would be invisible on a dark background.
                    group.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                    break;

                case TextBoxBase textBox:
                    textBox.BackColor = textBox.ReadOnly ? palette.InputDisabled : palette.Input;
                    textBox.ForeColor = palette.InputText;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ComboBox combo:
                    combo.BackColor = palette.Input;
                    combo.ForeColor = palette.InputText;
                    combo.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                    break;

                case NumericUpDown numeric:
                    numeric.BackColor = palette.Input;
                    numeric.ForeColor = palette.InputText;
                    numeric.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case CheckedListBox checkedList:
                    checkedList.BackColor = palette.Input;
                    checkedList.ForeColor = palette.InputText;
                    checkedList.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ListBox listBox:
                    listBox.BackColor = palette.Input;
                    listBox.ForeColor = palette.InputText;
                    listBox.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ListView listView:
                    listView.BackColor = palette.Input;
                    listView.ForeColor = palette.InputText;
                    if (listView.IsHandleCreated)
                        NativeThemeMethods.SetControlTheme(listView.Handle, palette.IsDark);
                    break;

                case TreeView treeView:
                    treeView.BackColor = palette.Input;
                    treeView.ForeColor = palette.InputText;
                    treeView.LineColor = palette.Border;
                    if (treeView.IsHandleCreated)
                        NativeThemeMethods.SetControlTheme(treeView.Handle, palette.IsDark);
                    break;

                case DataGridView grid:
                    StyleDataGridView(grid, palette);
                    break;

                case PropertyGrid propertyGrid:
                    propertyGrid.BackColor = palette.Control;
                    propertyGrid.ViewBackColor = palette.Input;
                    propertyGrid.ViewForeColor = palette.InputText;
                    propertyGrid.ViewBorderColor = palette.Border;
                    propertyGrid.LineColor = palette.Border;
                    propertyGrid.CategoryForeColor = palette.ControlText;
                    propertyGrid.CategorySplitterColor = palette.Border;
                    propertyGrid.HelpBackColor = palette.Control;
                    propertyGrid.HelpForeColor = palette.ControlText;
                    propertyGrid.HelpBorderColor = palette.Border;
                    break;

                case ToolStrip toolStrip:
                    toolStrip.BackColor = palette.Menu;
                    toolStrip.ForeColor = palette.MenuText;
                    toolStrip.Renderer = new ThemedToolStripRenderer(palette);
                    StyleToolStripItems(toolStrip.Items, palette);
                    break;

                case ProgressBar progressBar:
                    // A themed progress bar ignores colours; turning off visual styles is the
                    // only way to tint it, and the flat result suits the dark theme.
                    progressBar.BackColor = palette.Input;
                    progressBar.ForeColor = palette.Accent;
                    break;

                case SplitContainer split:
                    split.BackColor = palette.Border;
                    split.ForeColor = palette.ControlText;
                    split.Panel1.BackColor = palette.Control;
                    split.Panel2.BackColor = palette.Control;
                    break;

                case Panel panel:
                    panel.BackColor = palette.Control;
                    panel.ForeColor = palette.ControlText;
                    if (panel.BorderStyle == BorderStyle.Fixed3D)
                        panel.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ScrollableControl scrollable:
                    scrollable.BackColor = palette.Control;
                    scrollable.ForeColor = palette.ControlText;
                    break;

                default:
                    control.BackColor = palette.Control;
                    control.ForeColor = palette.ControlText;
                    break;
            }

            if (control.ContextMenuStrip != null)
            {
                control.ContextMenuStrip.BackColor = palette.Menu;
                control.ContextMenuStrip.ForeColor = palette.MenuText;
                control.ContextMenuStrip.Renderer = new ThemedToolStripRenderer(palette);
                StyleToolStripItems(control.ContextMenuStrip.Items, palette);
            }
        }

        private static void StyleButton(Button button, ThemePalette palette)
        {
            button.ForeColor = palette.ControlText;

            if (palette.IsDark)
            {
                button.BackColor = palette.Control;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = palette.Border;
                button.FlatAppearance.MouseOverBackColor = palette.MenuHighlight;
                button.FlatAppearance.MouseDownBackColor = palette.ControlDark;
            }
            else
            {
                button.BackColor = SystemColors.Control;
                button.FlatStyle = FlatStyle.Standard;
            }

            // Assigning BackColor clears this flag, so it has to be set afterwards or the
            // button loses its themed face when switching back to the light palette.
            button.UseVisualStyleBackColor = !palette.IsDark;
        }

        private static void StyleDataGridView(DataGridView grid, ThemePalette palette)
        {
            grid.EnableHeadersVisualStyles = !palette.IsDark;
            grid.BackgroundColor = palette.Input;
            grid.ForeColor = palette.InputText;
            grid.GridColor = palette.Border;
            grid.BorderStyle = BorderStyle.FixedSingle;

            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.ListHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.ListHeaderText;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.ListHeader;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = palette.ListHeaderText;

            grid.RowHeadersDefaultCellStyle.BackColor = palette.ListHeader;
            grid.RowHeadersDefaultCellStyle.ForeColor = palette.ListHeaderText;

            grid.DefaultCellStyle.BackColor = palette.Input;
            grid.DefaultCellStyle.ForeColor = palette.InputText;
            grid.DefaultCellStyle.SelectionBackColor = palette.ListSelection;
            grid.DefaultCellStyle.SelectionForeColor = palette.ListSelectionText;

            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.ListAlternateRow;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.InputText;
        }

        private static void StyleToolStripItems(ToolStripItemCollection items, ThemePalette palette)
        {
            foreach (ToolStripItem item in items)
            {
                switch (item)
                {
                    case ToolStripSeparator:
                        continue;

                    case ToolStripComboBox comboItem:
                        comboItem.BackColor = palette.Input;
                        comboItem.ForeColor = palette.InputText;
                        comboItem.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                        break;

                    case ToolStripTextBox textItem:
                        textItem.BackColor = palette.Input;
                        textItem.ForeColor = palette.InputText;
                        textItem.BorderStyle = BorderStyle.FixedSingle;
                        break;

                    default:
                        item.BackColor = palette.Menu;
                        item.ForeColor = palette.MenuText;
                        break;
                }

                if (item is ToolStripDropDownItem { HasDropDownItems: true } dropDown)
                {
                    dropDown.DropDown.BackColor = palette.Menu;
                    dropDown.DropDown.ForeColor = palette.MenuText;
                    dropDown.DropDown.Renderer = new ThemedToolStripRenderer(palette);
                    StyleToolStripItems(dropDown.DropDownItems, palette);
                }

                // Hosted controls carry their own styling needs.
                if (item is ToolStripControlHost { Control: not null } host)
                    Apply(host.Control);
            }
        }
    }
}
