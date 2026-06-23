using System;
using System.Windows.Forms;
using IQTestApp.Utils;

namespace IQTestApp.Forms
{
    /// <summary>
    /// Base form that centralises the application's visual theme (clean structure +
    /// OOP inheritance). Derived forms get the dark background, gradient paint and
    /// double-buffering for free, and override <see cref="ApplyTheme"/> to add their
    /// own control styling. Theme is applied on Load so control sizes are final
    /// (fixes the constructor-timing layout bugs).
    /// </summary>
    public class ThemedForm : Form
    {
        public ThemedForm()
        {
            // Smooth, flicker-free gradient rendering.
            SetStyle(ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.ResizeRedraw, true);

            BackColor = UITheme.BgDark;
            ForeColor = UITheme.TextPrimary;
            Paint += (s, e) => UITheme.PaintGradientBackground(this, e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode)
                ApplyTheme();
        }

        /// <summary>Override to style the form's own controls. Runs after layout.</summary>
        protected virtual void ApplyTheme() { }
    }
}
