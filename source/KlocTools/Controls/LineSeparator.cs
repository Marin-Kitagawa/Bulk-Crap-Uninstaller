/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
*/

using System.Drawing;
using System.Windows.Forms;
using Klocman.Theming;

namespace Klocman.Controls
{
    public sealed partial class LineSeparator : UserControl
    {
        #region Constructors

        public LineSeparator()
        {
            InitializeComponent();

            Paint += LineSeparator_Paint;

            MaximumSize = new Size(2000, 2);

            MinimumSize = new Size(0, 2);

            Width = 350;
        }

        #endregion Constructors

        #region Methods

        private void LineSeparator_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var palette = ThemeManager.Current;

            // Two lines make an etched groove: a darker line above a lighter one. Under the dark
            // theme the pair has to be inverted or the separator looks like a bright scratch.
            using var top = new Pen(palette.IsDark ? palette.ControlDark : Color.DarkGray);
            using var bottom = new Pen(palette.IsDark ? palette.Border : Color.White);

            g.DrawLine(top, new Point(0, 0), new Point(Width, 0));
            g.DrawLine(bottom, new Point(0, 1), new Point(Width, 1));
        }

        #endregion Methods
    }
}