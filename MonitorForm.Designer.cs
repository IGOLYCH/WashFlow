using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class MonitorForm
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
            this.lblRefresh = new LinkLabel();
            this.pnlAlert = new Panel();
            this.lblAlert = new Label();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Монитор";

            // lblRefresh
            this.lblRefresh.AutoSize = true;
            this.lblRefresh.Location = new Point(40, 150);
            this.lblRefresh.Text = "Обновление: каждые 30 сек · Обновить сейчас";

            // pnlAlert
            this.pnlAlert.BackColor = Color.FromArgb(254, 242, 242);
            this.pnlAlert.BorderStyle = BorderStyle.None;
            this.pnlAlert.Location = new Point(40, 200);
            this.pnlAlert.Size = new Size(1100, 80);
            this.pnlAlert.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlAlert.Controls.Add(this.lblAlert);

            // lblAlert
            this.lblAlert.AutoEllipsis = true;
            this.lblAlert.Dock = DockStyle.Fill;
            this.lblAlert.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAlert.Padding = new Padding(16, 0, 16, 0);
            this.lblAlert.Text = "Критические события: простой поста №5 — 25 мин";

            // MonitorForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblRefresh);
            this.Controls.Add(this.pnlAlert);
            this.Name = "MonitorForm";
            this.Text = "WashFlow - Монитор";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle;
        private LinkLabel lblRefresh;
        private Panel pnlAlert;
        private Label lblAlert;
    }
}