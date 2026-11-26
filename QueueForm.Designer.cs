using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class QueueForm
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
            this.cbLocation = new ComboBox();
            this.btnServe = new Button();
            this.btnRemove = new Button();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Очередь";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(40, 130);
            this.lblSubtitle.Text = "Автомобили, ожидающие обслуживания";

            // cbLocation
            this.cbLocation.Location = new Point(40, 180);
            this.cbLocation.Size = new Size(220, 30);
            this.cbLocation.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnServe
            this.btnServe.Location = new Point(40, 410);
            this.btnServe.Size = new Size(180, 44);
            this.btnServe.Text = "Выдать на пост";

            // btnRemove
            this.btnRemove.Location = new Point(240, 410);
            this.btnRemove.Size = new Size(200, 44);
            this.btnRemove.Text = "Убрать из очереди";

            // QueueForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.cbLocation);
            this.Controls.Add(this.btnServe);
            this.Controls.Add(this.btnRemove);
            this.Name = "QueueForm";
            this.Text = "WashFlow - Очередь";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle, lblSubtitle;
        private ComboBox cbLocation;
        private Button btnServe, btnRemove;
    }
}