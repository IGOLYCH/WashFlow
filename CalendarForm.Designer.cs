using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class CalendarForm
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
            this.btnMonth = new Button();
            this.btnWeek = new Button();
            this.pnlGrid = new Panel();
            this.lblGrid = new Label();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Календарь обслуживания";

            // btnMonth
            this.btnMonth.Location = new Point(40, 150);
            this.btnMonth.Size = new Size(90, 36);
            this.btnMonth.Text = "Месяц";

            // btnWeek
            this.btnWeek.Location = new Point(140, 150);
            this.btnWeek.Size = new Size(90, 36);
            this.btnWeek.Text = "Неделя";

            // pnlGrid
            this.pnlGrid.BackColor = UiTheme.CardBack;
            this.pnlGrid.BorderStyle = BorderStyle.None;
            this.pnlGrid.Location = new Point(40, 210);
            this.pnlGrid.Size = new Size(1100, 460);
            this.pnlGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // lblGrid
            this.lblGrid.Font = new Font(UiTheme.FontFamily, 14F);
            this.lblGrid.ForeColor = UiTheme.InkFaint;
            this.lblGrid.Location = new Point(0, 0);
            this.lblGrid.Size = new Size(1100, 460);
            this.lblGrid.Text = "Сетка календаря (7 × 5)";
            this.lblGrid.TextAlign = ContentAlignment.MiddleCenter;
            this.pnlGrid.Controls.Add(this.lblGrid);

            // CalendarForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnMonth);
            this.Controls.Add(this.btnWeek);
            this.Controls.Add(this.pnlGrid);
            this.Name = "CalendarForm";
            this.Text = "WashFlow - Календарь";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle;
        private Button btnMonth, btnWeek;
        private Panel pnlGrid;
        private Label lblGrid;
    }
}