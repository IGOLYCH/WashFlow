using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class PostCardForm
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
            this.panelType = new Panel();
            this.txtType = new TextBox();
            this.lblL2 = new Label();
            this.cbStatus = new ComboBox();
            this.lblL3 = new Label();
            this.panelOperator = new Panel();
            this.txtOperator = new TextBox();
            this.lblL4 = new Label();
            this.panelShift = new Panel();
            this.txtShift = new TextBox();
            this.btnSave = new Button();
            this.btnEnd = new Button();
            this.lblHistTitle = new Label();
            this.lblHist1 = new Label();
            this.lblHist2 = new Label();
            this.panelType.SuspendLayout();
            this.panelOperator.SuspendLayout();
            this.panelShift.SuspendLayout();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Пост";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(40, 130);
            this.lblSubtitle.Text = "Точка «Северная», пост №3";

            // lblL1 + panelType + txtType
            this.lblL1.AutoSize = true;
            this.lblL1.Location = new Point(40, 190);
            this.lblL1.Text = "Тип";

            this.panelType.BackColor = UiTheme.FieldBack;
            this.panelType.Location = new Point(40, 215);
            this.panelType.Size = new Size(400, 44);
            this.panelType.Controls.Add(this.txtType);

            this.txtType.BackColor = UiTheme.FieldBack;
            this.txtType.BorderStyle = BorderStyle.None;
            this.txtType.Location = new Point(12, 10);
            this.txtType.Size = new Size(376, 24);
            this.txtType.ReadOnly = true;

            // lblL2 + cbStatus
            this.lblL2.AutoSize = true;
            this.lblL2.Location = new Point(460, 190);
            this.lblL2.Text = "Статус";

            this.cbStatus.Location = new Point(460, 215);
            this.cbStatus.Size = new Size(300, 30);
            this.cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblL3 + panelOperator + txtOperator
            this.lblL3.AutoSize = true;
            this.lblL3.Location = new Point(40, 290);
            this.lblL3.Text = "Оператор";

            this.panelOperator.BackColor = UiTheme.FieldBack;
            this.panelOperator.Location = new Point(40, 315);
            this.panelOperator.Size = new Size(400, 44);
            this.panelOperator.Controls.Add(this.txtOperator);

            this.txtOperator.BackColor = UiTheme.FieldBack;
            this.txtOperator.BorderStyle = BorderStyle.None;
            this.txtOperator.Location = new Point(12, 10);
            this.txtOperator.Size = new Size(376, 24);
            this.txtOperator.ReadOnly = true;

            // lblL4 + panelShift + txtShift
            this.lblL4.AutoSize = true;
            this.lblL4.Location = new Point(460, 290);
            this.lblL4.Text = "Смена";

            this.panelShift.BackColor = UiTheme.FieldBack;
            this.panelShift.Location = new Point(460, 315);
            this.panelShift.Size = new Size(300, 44);
            this.panelShift.Controls.Add(this.txtShift);

            this.txtShift.BackColor = UiTheme.FieldBack;
            this.txtShift.BorderStyle = BorderStyle.None;
            this.txtShift.Location = new Point(12, 10);
            this.txtShift.Size = new Size(276, 24);
            this.txtShift.ReadOnly = true;

            // btnSave
            this.btnSave.Location = new Point(40, 400);
            this.btnSave.Size = new Size(160, 44);
            this.btnSave.Text = "Сохранить";

            // btnEnd
            this.btnEnd.Location = new Point(220, 400);
            this.btnEnd.Size = new Size(180, 44);
            this.btnEnd.Text = "Завершить смену";

            // lblHistTitle
            this.lblHistTitle.AutoSize = true;
            this.lblHistTitle.Location = new Point(40, 490);
            this.lblHistTitle.Text = "История обслуживания";

            // lblHist1
            this.lblHist1.AutoSize = true;
            this.lblHist1.Location = new Point(40, 530);
            this.lblHist1.Text = "21.11.2026 · Заказ №1042 · 850 ₽";

            // lblHist2
            this.lblHist2.AutoSize = true;
            this.lblHist2.Location = new Point(40, 560);
            this.lblHist2.Text = "20.11.2026 · Заказ №1041 · 1 200 ₽";

            // PostCardForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblL1);
            this.Controls.Add(this.panelType);
            this.Controls.Add(this.lblL2);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.lblL3);
            this.Controls.Add(this.panelOperator);
            this.Controls.Add(this.lblL4);
            this.Controls.Add(this.panelShift);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEnd);
            this.Controls.Add(this.lblHistTitle);
            this.Controls.Add(this.lblHist1);
            this.Controls.Add(this.lblHist2);
            this.Name = "PostCardForm";
            this.Text = "WashFlow - Карточка поста";
            this.panelType.ResumeLayout(false);
            this.panelType.PerformLayout();
            this.panelOperator.ResumeLayout(false);
            this.panelOperator.PerformLayout();
            this.panelShift.ResumeLayout(false);
            this.panelShift.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle, lblSubtitle;
        private Label lblL1, lblL2, lblL3, lblL4;
        private Panel panelType, panelOperator, panelShift;
        private TextBox txtType, txtOperator, txtShift;
        private ComboBox cbStatus;
        private Button btnSave, btnEnd;
        private Label lblHistTitle, lblHist1, lblHist2;
    }
}