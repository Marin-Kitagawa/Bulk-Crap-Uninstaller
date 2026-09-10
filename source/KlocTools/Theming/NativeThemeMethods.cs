/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System;
using System.Runtime.InteropServices;

namespace Klocman.Theming
{
    /// <summary>
    ///     Win32 calls needed to make the non-client area and the common controls follow a dark
    ///     theme. WinForms paints its own client area but the title bar, scroll bars, list view
    ///     headers and menu shadows are drawn by Windows, so they have to be switched separately.
    ///     Every method here fails silently - these APIs are undocumented or version dependent and
    ///     a missing one must never take the application down.
    /// </summary>
    internal static class NativeThemeMethods
    {
        /// <summary>Windows 10 1809 - the build that introduced per-window dark mode.</summary>
        private const int DarkModeMinimumBuild = 17763;

        /// <summary>Attribute id used by 1809 up to (but not including) 1903.</summary>
        private const int DwmwaUseImmersiveDarkModeBefore20H1 = 19;

        /// <summary>Attribute id used from 1903 onwards.</summary>
        private const int DwmwaUseImmersiveDarkMode = 20;

        private const int DwmwaCaptionColor = 35;
        private const int DwmwaBorderColor = 34;
        private const int DwmwaTextColor = 36;

        private static bool? _dwmSupported;
        private static bool _appModeApplied;

        /// <summary>
        ///     Whether the running version of Windows understands per-window dark mode at all.
        /// </summary>
        public static bool IsDarkModeSupported
        {
            get
            {
                _dwmSupported ??= Environment.OSVersion.Platform == PlatformID.Win32NT &&
                                  Environment.OSVersion.Version.Major >= 10 &&
                                  Environment.OSVersion.Version.Build >= DarkModeMinimumBuild;
                return _dwmSupported.Value;
            }
        }

        /// <summary>
        ///     Tells Windows that this process wants dark common controls. Must run before the
        ///     first window is created for menu and scroll bar theming to take effect. Safe to
        ///     call more than once - only the first call does anything.
        /// </summary>
        public static void SetProcessDarkMode(bool dark)
        {
            if (!IsDarkModeSupported) return;

            try
            {
                // PreferredAppMode: 0 default, 1 allow dark, 2 force dark, 3 force light
                SetPreferredAppMode(dark ? 2 : 3);
                FlushMenuThemes();
                _appModeApplied = true;
            }
            catch
            {
                // Undocumented ordinal export - absent on some builds and on Wine.
            }
        }

        /// <summary>
        ///     Switches a window's title bar, border and caption text between light and dark.
        /// </summary>
        public static void SetWindowDarkTitleBar(IntPtr handle, bool dark)
        {
            if (handle == IntPtr.Zero || !IsDarkModeSupported) return;

            var flag = dark ? 1 : 0;

            try
            {
                // 1903+ uses attribute 20; 1809 used 19. Try the modern one and fall back.
                if (DwmSetWindowAttribute(handle, DwmwaUseImmersiveDarkMode, ref flag, sizeof(int)) != 0)
                    DwmSetWindowAttribute(handle, DwmwaUseImmersiveDarkModeBefore20H1, ref flag, sizeof(int));
            }
            catch
            {
                // dwmapi is present on every supported OS, but never let painting kill a window.
            }

            if (!_appModeApplied)
                AllowDarkModeForWindowSafe(handle, dark);
        }

        /// <summary>
        ///     Paints the title bar an explicit colour. Only honoured on Windows 11 22000+; older
        ///     builds ignore the attribute, leaving the standard dark caption from
        ///     <see cref="SetWindowDarkTitleBar" /> in place.
        /// </summary>
        public static void SetWindowCaptionColors(IntPtr handle, int captionBgr, int textBgr, int borderBgr)
        {
            if (handle == IntPtr.Zero || Environment.OSVersion.Version.Build < 22000) return;

            try
            {
                DwmSetWindowAttribute(handle, DwmwaCaptionColor, ref captionBgr, sizeof(int));
                DwmSetWindowAttribute(handle, DwmwaTextColor, ref textBgr, sizeof(int));
                DwmSetWindowAttribute(handle, DwmwaBorderColor, ref borderBgr, sizeof(int));
            }
            catch
            {
                // Ignore - purely cosmetic.
            }
        }

        /// <summary>
        ///     Applies a uxtheme sub-app name to a control so that Windows-drawn parts (scroll
        ///     bars, list view headers, tree view glyphs) use the dark variant.
        /// </summary>
        public static void SetControlTheme(IntPtr handle, bool dark, string lightTheme = "Explorer")
        {
            if (handle == IntPtr.Zero || !IsDarkModeSupported) return;

            try
            {
                AllowDarkModeForWindowSafe(handle, dark);
                SetWindowTheme(handle, dark ? "DarkMode_Explorer" : lightTheme, null);
            }
            catch
            {
                // Ignore - the control simply keeps its light chrome.
            }
        }

        private static void AllowDarkModeForWindowSafe(IntPtr handle, bool dark)
        {
            try
            {
                AllowDarkModeForWindow(handle, dark);
            }
            catch
            {
                // Undocumented ordinal export, missing on some builds.
            }
        }

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        // Ordinal 133 - AllowDarkModeForWindow(HWND, BOOL)
        [DllImport("uxtheme.dll", EntryPoint = "#133", SetLastError = true, ExactSpelling = true)]
        private static extern bool AllowDarkModeForWindow(IntPtr hwnd, bool allow);

        // Ordinal 135 - SetPreferredAppMode(int) on 1903+, SetAllowDarkModeForApp(bool) on 1809
        [DllImport("uxtheme.dll", EntryPoint = "#135", SetLastError = true, ExactSpelling = true)]
        private static extern int SetPreferredAppMode(int mode);

        // Ordinal 136 - FlushMenuThemes()
        [DllImport("uxtheme.dll", EntryPoint = "#136", SetLastError = true, ExactSpelling = true)]
        private static extern void FlushMenuThemes();
    }
}
