using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class ScheduleForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLogo = new Label();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.btnDay = new Button();
            this.btnWeek = new Button();
            this.btnAuto = new Button();
            this.pnlWarn = new Panel();
            this.lblWarn = new Label();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "График смен";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(40, 130);
            this.lblSubtitle.Text = "Неделя 24–30 ноября 2026";

            // btnDay
            this.btnDay.Location = new Point(760, 100);
            this.btnDay.Size = new Size(80, 36);
            this.btnDay.Text = "День";

            // btnWeek
            this.btnWeek.Location = new Point(850, 100);
            this.btnWeek.Size = new Size(100, 36);
            this.btnWeek.Text = "Неделя";

            // btnAuto
            this.btnAuto.Location = new Point(960, 100);
            this.btnAuto.Size = new Size(180, 36);
            this.btnAuto.Text = "Автораспределение";

            // pnlWarn
            this.pnlWarn.BackColor = Color.FromArgb(254, 242, 242);
            this.pnlWarn.BorderStyle = BorderStyle.None;
            this.pnlWarn.Location = new Point(40, 160);
            this.pnlWarn.Size = new Size(1100, 40);
            this.pnlWarn.Controls.Add(this.lblWarn);

            // lblWarn
            this.lblWarn.AutoEllipsis = true;
            this.lblWarn.Dock = DockStyle.Fill;
            this.lblWarn.TextAlign = ContentAlignment.MiddleLeft;
            this.lblWarn.Padding = new Padding(16, 0, 16, 0);
            this.lblWarn.Text = "⚠ У Петрова П. перегруз — 3 заказа подряд.";

            // ScheduleForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnDay);
            this.Controls.Add(this.btnWeek);
            this.Controls.Add(this.btnAuto);
            this.Controls.Add(this.pnlWarn);
            this.Name = "ScheduleForm";
            this.Text = "WashFlow - График смен";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnDay;
        private Button btnWeek;
        private Button btnAuto;
        private Panel pnlWarn;
        private Label lblWarn;
    }
}