using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class PostsForm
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
            this.txtSearch = new TextBox();
            this.cbLocation = new ComboBox();
            this.cbType = new ComboBox();
            this.btnAdd = new Button();
            this.dgvPosts = new DataGridView();
            this.lblFooter = new Label();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.FromArgb(26, 26, 26);
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Size = new Size(200, 30);
            this.lblLogo.Text = "WashFlow";
            this.lblLogo.AutoSize = true;

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(26, 26, 26);
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Size = new Size(300, 30);
            this.lblTitle.Text = "Посты";

            // lblSubtitle
            this.lblSubtitle.Font = new Font("Segoe UI", 13F);
            this.lblSubtitle.ForeColor = Color.FromArgb(102, 102, 102);
            this.lblSubtitle.Location = new Point(40, 130);
            this.lblSubtitle.Size = new Size(300, 20);
            this.lblSubtitle.Text = "Все посты сети";

            // txtSearch
            this.txtSearch.Font = new Font("Segoe UI", 13F);
            this.txtSearch.ForeColor = Color.FromArgb(153, 153, 153);
            this.txtSearch.BackColor = Color.FromArgb(248, 249, 250);
            this.txtSearch.BorderStyle = BorderStyle.FixedSingle;
            this.txtSearch.Location = new Point(40, 180);
            this.txtSearch.Size = new Size(300, 44);
            this.txtSearch.Text = "Поиск: номер поста или точка";

            // cbLocation
            this.cbLocation.Font = new Font("Segoe UI", 13F);
            this.cbLocation.ForeColor = Color.FromArgb(26, 26, 26);
            this.cbLocation.BackColor = Color.White;
            this.cbLocation.FlatStyle = FlatStyle.Flat;
            this.cbLocation.Location = new Point(360, 180);
            this.cbLocation.Size = new Size(160, 44);
            this.cbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbLocation.Items.AddRange(new object[] { "Все точки ▾" });
            this.cbLocation.SelectedIndex = 0;

            // cbType
            this.cbType.Font = new Font("Segoe UI", 13F);
            this.cbType.ForeColor = Color.FromArgb(26, 26, 26);
            this.cbType.BackColor = Color.White;
            this.cbType.FlatStyle = FlatStyle.Flat;
            this.cbType.Location = new Point(540, 180);
            this.cbType.Size = new Size(160, 44);
            this.cbType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbType.Items.AddRange(new object[] { "Все типы ▾" });
            this.cbType.SelectedIndex = 0;

            // btnAdd
            this.btnAdd.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.BackColor = Color.FromArgb(0, 85, 255);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Location = new Point(920, 180);
            this.btnAdd.Size = new Size(180, 44);
            this.btnAdd.Text = "+ Добавить пост";

            // dgvPosts
            this.dgvPosts.Font = new Font("Segoe UI", 13F);
            this.dgvPosts.BackgroundColor = Color.White;
            this.dgvPosts.BorderStyle = BorderStyle.None;
            this.dgvPosts.GridColor = Color.FromArgb(233, 236, 239);
            this.dgvPosts.RowHeadersVisible = false;
            this.dgvPosts.AllowUserToAddRows = false;
            this.dgvPosts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPosts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPosts.ColumnHeadersHeight = 44;
            this.dgvPosts.RowTemplate.Height = 50;
            this.dgvPosts.Location = new Point(40, 250);
            this.dgvPosts.Size = new Size(1100, 400);
            dgvPosts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvPosts.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { HeaderText = "ТОЧКА", Name = "colLocation" },
                new DataGridViewTextBoxColumn { HeaderText = "ПОСТ", Name = "colPost" },
                new DataGridViewTextBoxColumn { HeaderText = "ТИП", Name = "colType" },
                new DataGridViewTextBoxColumn { HeaderText = "СТАТУС", Name = "colStatus" },
                new DataGridViewTextBoxColumn { HeaderText = "ОПЕРАТОР", Name = "colOperator" },
                new DataGridViewTextBoxColumn { HeaderText = "ЗАГРУЗКА", Name = "colLoad" }
            });
            this.dgvPosts.Rows.Add("Северная", "№1", "Автоматическая", "Свободен", "—", "0%");
            this.dgvPosts.Rows.Add("Северная", "№2", "Ручная", "В работе", "Петров П.", "60%");

            // lblFooter
            this.lblFooter.Font = new Font("Segoe UI", 12F);
            this.lblFooter.ForeColor = Color.FromArgb(102, 102, 102);
            this.lblFooter.Location = new Point(40, 680);
            this.lblFooter.Size = new Size(300, 20);
            this.lblFooter.Text = "Показано 1–10 из 10";

            // PostsForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = Color.White;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cbLocation);
            this.Controls.Add(this.cbType);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvPosts);
            this.Controls.Add(this.lblFooter);
            this.Name = "PostsForm";
            this.Text = "WashFlow - Посты";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtSearch;
        private ComboBox cbLocation;
        private ComboBox cbType;
        private Button btnAdd;
        private DataGridView dgvPosts;
        private Label lblFooter;
    }
}
