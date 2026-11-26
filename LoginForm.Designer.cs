using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelCard = new Panel();
            lblLogo = new Label();
            lblTitle = new Label();
            lblLogin = new Label();
            panelLogin = new Panel();
            txtLogin = new TextBox();
            lblPassword = new Label();
            panelPassword = new Panel();
            txtPassword = new TextBox();
            btnShow = new Button();
            lnkForgot = new LinkLabel();
            btnLogin = new Button();
            lblFooter1 = new Label();
            lblFooter2 = new Label();
            panelCard.SuspendLayout();
            panelLogin.SuspendLayout();
            panelPassword.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Location = new Point(233, 90);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(360, 600);
            panelCard.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(0, 85, 255);
            lblLogo.Location = new Point(0, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(360, 48);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "WashFlow";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular);
            lblTitle.ForeColor = Color.FromArgb(80, 80, 80);
            lblTitle.Location = new Point(30, 84);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "С возвращением";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLogin
            // 
            lblLogin.Font = new Font("Segoe UI", 10F);
            lblLogin.ForeColor = Color.FromArgb(102, 102, 102);
            lblLogin.Location = new Point(30, 140);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(300, 18);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "Логин";
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.FromArgb(246, 247, 249);
            panelLogin.Controls.Add(txtLogin);
            panelLogin.Location = new Point(30, 162);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(300, 38);
            panelLogin.TabIndex = 3;
            // 
            // txtLogin
            // 
            txtLogin.BackColor = Color.FromArgb(246, 247, 249);
            txtLogin.BorderStyle = BorderStyle.None;
            txtLogin.Font = new Font("Segoe UI", 12F);
            txtLogin.ForeColor = Color.FromArgb(153, 153, 153);
            txtLogin.Location = new Point(10, 8);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(280, 22);
            txtLogin.TabIndex = 0;
            txtLogin.Text = "Введите логин";
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(102, 102, 102);
            lblPassword.Location = new Point(30, 222);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(300, 18);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Пароль";
            // 
            // panelPassword
            // 
            panelPassword.BackColor = Color.FromArgb(246, 247, 249);
            panelPassword.Controls.Add(txtPassword);
            panelPassword.Location = new Point(30, 244);
            panelPassword.Name = "panelPassword";
            panelPassword.Size = new Size(210, 38);
            panelPassword.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(246, 247, 249);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.ForeColor = Color.FromArgb(153, 153, 153);
            txtPassword.Location = new Point(10, 8);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(190, 22);
            txtPassword.TabIndex = 0;
            txtPassword.Text = "Введите пароль";
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnShow
            // 
            btnShow.BackColor = Color.FromArgb(232, 240, 254);
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShow.ForeColor = Color.FromArgb(0, 85, 255);
            btnShow.Location = new Point(248, 244);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(82, 38);
            btnShow.TabIndex = 6;
            btnShow.Text = "Показать";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Cursor = Cursors.Hand;
            // 
            // lnkForgot
            // 
            lnkForgot.Font = new Font("Segoe UI", 10F);
            lnkForgot.LinkColor = Color.FromArgb(0, 85, 255);
            lnkForgot.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkForgot.Location = new Point(30, 296);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(150, 20);
            lnkForgot.TabIndex = 7;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Забыли пароль?";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 85, 255);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 100, 255);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 70, 220);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(30, 336);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 48);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Cursor = Cursors.Hand;
            // 
            // lblFooter1
            // 
            lblFooter1.Font = new Font("Segoe UI", 9F);
            lblFooter1.ForeColor = Color.FromArgb(128, 128, 128);
            lblFooter1.Location = new Point(30, 500);
            lblFooter1.Name = "lblFooter1";
            lblFooter1.Size = new Size(300, 18);
            lblFooter1.TabIndex = 9;
            lblFooter1.Text = "Нет учётной записи?";
            lblFooter1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFooter2
            // 
            lblFooter2.Font = new Font("Segoe UI", 9F);
            lblFooter2.ForeColor = Color.FromArgb(160, 160, 160);
            lblFooter2.Location = new Point(30, 520);
            lblFooter2.Name = "lblFooter2";
            lblFooter2.Size = new Size(300, 18);
            lblFooter2.TabIndex = 10;
            lblFooter2.Text = "Обратитесь к администратору вашей сети.";
            lblFooter2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            BackColor = Color.FromArgb(242, 244, 247);
            ClientSize = new Size(827, 720);
            MinimumSize = new Size(420, 620);
            panelCard.Controls.Add(lblLogo);
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblLogin);
            panelCard.Controls.Add(panelLogin);
            panelCard.Controls.Add(lblPassword);
            panelCard.Controls.Add(panelPassword);
            panelCard.Controls.Add(btnShow);
            panelCard.Controls.Add(lnkForgot);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(lblFooter1);
            panelCard.Controls.Add(lblFooter2);
            Controls.Add(panelCard);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "LoginForm";
            Text = "WashFlow - Вход";
            Load += LoginForm_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            panelPassword.ResumeLayout(false);
            panelPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelCard;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblLogin;
        private Panel panelLogin;
        private TextBox txtLogin;
        private Label lblPassword;
        private Panel panelPassword;
        private TextBox txtPassword;
        private Button btnShow;
        private LinkLabel lnkForgot;
        private Button btnLogin;
        private Label lblFooter1;
        private Label lblFooter2;
    }
}