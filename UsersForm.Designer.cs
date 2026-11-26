using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class UsersForm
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
            this.panelSearch = new Panel();
            this.txtSearch = new TextBox();
            this.btnAdd = new Button();
            this.dgvUsers = new DataGridView();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Пользователи";

            // panelSearch + txtSearch
            this.panelSearch.BackColor = UiTheme.FieldBack;
            this.panelSearch.Location = new Point(40, 170);
            this.panelSearch.Size = new Size(360, 44);
            this.panelSearch.Controls.Add(this.txtSearch);

            this.txtSearch.BackColor = UiTheme.FieldBack;
            this.txtSearch.BorderStyle = BorderStyle.None;
            this.txtSearch.Location = new Point(12, 10);
            this.txtSearch.Size = new Size(336, 24);
            this.txtSearch.Text = "Поиск: имя или e-mail";

            // btnAdd
            this.btnAdd.Location = new Point(960, 170);
            this.btnAdd.Size = new Size(160, 44);
            this.btnAdd.Text = "+ Добавить";

            // dgvUsers
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.BorderStyle = BorderStyle.None;
            this.dgvUsers.GridColor = Color.FromArgb(233, 236, 239);
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.ColumnHeadersHeight = 44;
            this.dgvUsers.RowTemplate.Height = 50;
            this.dgvUsers.Location = new Point(40, 240);
            this.dgvUsers.Size = new Size(1100, 400);
            this.dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvUsers.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { HeaderText = "ФИО", Name = "colFio" },
                new DataGridViewTextBoxColumn { HeaderText = "E-mail", Name = "colEmail" },
                new DataGridViewTextBoxColumn { HeaderText = "Роль", Name = "colRole" },
                new DataGridViewTextBoxColumn { HeaderText = "Статус", Name = "colStatus" },
                new DataGridViewTextBoxColumn { HeaderText = "Вход", Name = "colLast" }
            });

            // UsersForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvUsers);
            this.Name = "UsersForm";
            this.Text = "WashFlow - Пользователи";
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle;
        private Panel panelSearch;
        private TextBox txtSearch;
        private Button btnAdd;
        private DataGridView dgvUsers;
    }
}