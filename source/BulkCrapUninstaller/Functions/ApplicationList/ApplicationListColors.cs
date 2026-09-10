/*
    Copyright (c) 2018 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Drawing;

namespace BulkCrapUninstaller.Functions.ApplicationList
{
    internal class ApplicationListColors
    {
        public static ApplicationListColors Normal = new(
            Color.FromArgb(unchecked((int)0xffccffcc)), Color.FromArgb(unchecked((int)0xffbbddff)),
            Color.FromArgb(unchecked((int)0xffE0E0E0)), Color.FromArgb(unchecked((int) 0xffffdbcd)),
            Color.FromArgb(unchecked((int) 0xffe7cfff)), Color.FromArgb(unchecked((int)0xffa3ffff)));

        public static ApplicationListColors ColorBlind = new(
            Color.FromArgb(unchecked((int) 0xfff6382d)), Color.FromArgb(unchecked((int)0xfffc8d59)),
            Color.FromArgb(unchecked((int) 0xff5189d3)), Color.FromArgb(unchecked((int)0xff91bfdb)),
            Color.FromArgb(unchecked((int)0xfffee090)), Color.FromArgb(unchecked((int) 0xffc9dade)));

        /// <summary>
        ///     Dark theme equivalents of <see cref="Normal" />. The pastels above are meant to sit
        ///     under black text; on a dark row they wash out the white text completely, so these
        ///     are deep, desaturated versions of the same hues that keep light text readable.
        /// </summary>
        public static ApplicationListColors NormalDark = new(
            Color.FromArgb(unchecked((int)0xff1e3b22)), Color.FromArgb(unchecked((int)0xff1c3049)),
            Color.FromArgb(unchecked((int)0xff3a3a3a)), Color.FromArgb(unchecked((int)0xff4a2a1c)),
            Color.FromArgb(unchecked((int)0xff33244a)), Color.FromArgb(unchecked((int)0xff143d3d)));

        /// <summary>
        ///     Dark theme equivalents of <see cref="ColorBlind" />, keeping the hue separation of
        ///     the colourblind-safe palette while dropping the luminance to suit light text.
        /// </summary>
        public static ApplicationListColors ColorBlindDark = new(
            Color.FromArgb(unchecked((int)0xff5c1a15)), Color.FromArgb(unchecked((int)0xff6b3520)),
            Color.FromArgb(unchecked((int)0xff1f3a5c)), Color.FromArgb(unchecked((int)0xff2e4a5c)),
            Color.FromArgb(unchecked((int)0xff5c4d18)), Color.FromArgb(unchecked((int)0xff3a4448)));

        public ApplicationListColors(Color verifiedColor, Color unverifiedColor, Color invalidColor,
            Color unregisteredColor, Color windowsFeatureColor, Color windowsStoreAppColor)
        {
            VerifiedColor = verifiedColor;
            UnverifiedColor = unverifiedColor;
            InvalidColor = invalidColor;
            UnregisteredColor = unregisteredColor;
            WindowsFeatureColor = windowsFeatureColor;
            WindowsStoreAppColor = windowsStoreAppColor;
        }

        public Color VerifiedColor { get; }
        public Color UnverifiedColor { get; }
        public Color InvalidColor { get; }
        public Color UnregisteredColor { get; }
        public Color WindowsFeatureColor { get; }
        public Color WindowsStoreAppColor { get; }
    }
}