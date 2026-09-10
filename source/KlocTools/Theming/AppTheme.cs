/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using Klocman.Localising;
using Klocman.Properties;

namespace Klocman.Theming
{
    /// <summary>
    ///     Theme preference selected by the user.
    /// </summary>
    public enum AppTheme
    {
        /// <summary>
        ///     Follow the theme configured in Windows personalisation settings.
        /// </summary>
        [LocalisedName(typeof(Localisation), nameof(Localisation.Enums_AppTheme_System))]
        System = 0,

        /// <summary>
        ///     Always use the light theme.
        /// </summary>
        [LocalisedName(typeof(Localisation), nameof(Localisation.Enums_AppTheme_Light))]
        Light = 1,

        /// <summary>
        ///     Always use the dark theme.
        /// </summary>
        [LocalisedName(typeof(Localisation), nameof(Localisation.Enums_AppTheme_Dark))]
        Dark = 2
    }
}
