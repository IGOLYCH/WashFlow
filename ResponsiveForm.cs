using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    /// <summary>Common DPI-aware behavior for the main application windows.</summary>
    public abstract class ResponsiveForm : Form
    {
        protected ResponsiveForm()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScroll = true;
            BackColor = UiTheme.WindowBack;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(820, 560);
            Shown += (_, _) => FitToWorkingArea();
        }

        private void FitToWorkingArea()
        {
            var area = Screen.FromControl(this).WorkingArea;
            var targetWidth = System.Math.Min(Width, area.Width);
            var targetHeight = System.Math.Min(Height, area.Height);

            if (targetWidth < Width || targetHeight < Height)
            {
                // Temporarily relax the minimum so the form cannot open off-screen.
                var oldMinimum = MinimumSize;
                MinimumSize = Size.Empty;
                Size = new Size(targetWidth, targetHeight);
                MinimumSize = new Size(
                    System.Math.Min(oldMinimum.Width, targetWidth),
                    System.Math.Min(oldMinimum.Height, targetHeight));
            }

            Location = new Point(
                area.Left + System.Math.Max(0, (area.Width - Width) / 2),
                area.Top + System.Math.Max(0, (area.Height - Height) / 2));
        }
    }
}
