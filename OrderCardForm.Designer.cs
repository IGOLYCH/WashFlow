using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class OrderCardForm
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
            this.lblL1 = new Label();
            this.panelLoc = new Panel();
            this.txtLoc = new TextBox();
            this.lblL2 = new Label();
            this.panelPost = new Panel();
            this.txtPost = new TextBox();
            this.lblL3 = new Label();
            this.panelSum = new Panel();
            this.txtSum = new TextBox();
            this.lblL4 = new Label();
            this.cbStatus = new ComboBox();
            this.btnAssign = new Button();
            this.btnChange = new Button();
            this.btnProtocol = new Button();
            this.panelLoc.SuspendLayout();
            this.panelPost.SuspendLayout();
            this.panelSum.SuspendLayout();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Заказ №1042";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(40, 130);
            this.lblSubtitle.Text = "Toyota Camry · А123ВС77";

            // lblL1 + panelLoc + txtLoc
            this.lblL1.AutoSize = true;
            this.lblL1.Location = new Point(40, 180);
            this.lblL1.Text = "Точка";

            this.panelLoc.BackColor = UiTheme.FieldBack;
            this.panelLoc.Location = new Point(40, 205);
            this.panelLoc.Size = new Size(200, 44);
            this.panelLoc.Controls.Add(this.txtLoc);

            this.txtLoc.BackColor = UiTheme.FieldBack;
            this.txtLoc.BorderStyle = BorderStyle.None;
            this.txtLoc.Location = new Point(12, 10);
            this.txtLoc.Size = new Size(176, 24);
            this.txtLoc.ReadOnly = true;

            // lblL2 + panelPost + txtPost
            this.lblL2.AutoSize = true;
            this.lblL2.Location = new Point(260, 180);
            this.lblL2.Text = "Пост";

            this.panelPost.BackColor = UiTheme.FieldBack;
            this.panelPost.Location = new Point(260, 205);
            this.panelPost.Size = new Size(200, 44);
            this.panelPost.Controls.Add(this.txtPost);

            this.txtPost.BackColor = UiTheme.FieldBack;
            this.txtPost.BorderStyle = BorderStyle.None;
            this.txtPost.Location = new Point(12, 10);
            this.txtPost.Size = new Size(176, 24);
            this.txtPost.ReadOnly = true;

            // lblL3 + panelSum + txtSum
            this.lblL3.AutoSize = true;
            this.lblL3.Location = new Point(40, 270);
            this.lblL3.Text = "Сумма";

            this.panelSum.BackColor = UiTheme.FieldBack;
            this.panelSum.Location = new Point(40, 295);
            this.panelSum.Size = new Size(200, 44);
            this.panelSum.Controls.Add(this.txtSum);

            this.txtSum.BackColor = UiTheme.FieldBack;
            this.txtSum.BorderStyle = BorderStyle.None;
            this.txtSum.Location = new Point(12, 10);
            this.txtSum.Size = new Size(176, 24);
            this.txtSum.ReadOnly = true;

            // lblL4 + cbStatus
            this.lblL4.AutoSize = true;
            this.lblL4.Location = new Point(260, 270);
            this.lblL4.Text = "Статус";

            this.cbStatus.Location = new Point(260, 295);
            this.cbStatus.Size = new Size(200, 30);
            this.cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnAssign
            this.btnAssign.Location = new Point(40, 380);
            this.btnAssign.Size = new Size(200, 44);
            this.btnAssign.Text = "Назначить оператора";

            // btnChange
            this.btnChange.Location = new Point(260, 380);
            this.btnChange.Size = new Size(180, 44);
            this.btnChange.Text = "Сменить статус";

            // btnProtocol
            this.btnProtocol.Location = new Point(460, 380);
            this.btnProtocol.Size = new Size(180, 44);
            this.btnProtocol.Text = "Открыть протокол";

            // OrderCardForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblL1);
            this.Controls.Add(this.panelLoc);
            this.Controls.Add(this.lblL2);
            this.Controls.Add(this.panelPost);
            this.Controls.Add(this.lblL3);
            this.Controls.Add(this.panelSum);
            this.Controls.Add(this.lblL4);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.btnAssign);
            this.Controls.Add(this.btnChange);
            this.Controls.Add(this.btnProtocol);
            this.Name = "OrderCardForm";
            this.Text = "WashFlow - Карточка заказа";
            this.panelLoc.ResumeLayout(false);
            this.panelLoc.PerformLayout();
            this.panelPost.ResumeLayout(false);
            this.panelPost.PerformLayout();
            this.panelSum.ResumeLayout(false);
            this.panelSum.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle, lblSubtitle;
        private Label lblL1, lblL2, lblL3, lblL4;
        private Panel panelLoc, panelPost, panelSum;
        private TextBox txtLoc, txtPost, txtSum;
        private ComboBox cbStatus;
        private Button btnAssign, btnChange, btnProtocol;
    }
}