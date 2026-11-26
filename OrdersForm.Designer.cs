using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class OrdersForm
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
            this.panelSearch = new Panel();
            this.txtSearch = new TextBox();
            this.cbStatus = new ComboBox();
            this.cbDate = new ComboBox();
            this.btnAdd = new Button();
            this.dgvOrders = new DataGridView();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Заказы";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(40, 130);
            this.lblSubtitle.Text = "Список заказов и обслуживаний";

            // panelSearch + txtSearch
            this.panelSearch.BackColor = UiTheme.FieldBack;
            this.panelSearch.Location = new Point(40, 180);
            this.panelSearch.Size = new Size(360, 44);
            this.panelSearch.Controls.Add(this.txtSearch);

            this.txtSearch.BackColor = UiTheme.FieldBack;
            this.txtSearch.BorderStyle = BorderStyle.None;
            this.txtSearch.Location = new Point(12, 10);
            this.txtSearch.Size = new Size(336, 24);
            this.txtSearch.Text = "Поиск: номер заказа или госномер";

            // cbStatus
            this.cbStatus.Location = new Point(420, 180);
            this.cbStatus.Size = new Size(160, 30);
            this.cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // cbDate
            this.cbDate.Location = new Point(600, 180);
            this.cbDate.Size = new Size(180, 30);
            this.cbDate.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnAdd
            this.btnAdd.Location = new Point(940, 180);
            this.btnAdd.Size = new Size(160, 44);
            this.btnAdd.Text = "+ Создать заказ";

            // dgvOrders
            this.dgvOrders.BackgroundColor = Color.White;
            this.dgvOrders.BorderStyle = BorderStyle.None;
            this.dgvOrders.GridColor = Color.FromArgb(233, 236, 239);
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.ColumnHeadersHeight = 44;
            this.dgvOrders.RowTemplate.Height = 50;
            this.dgvOrders.Location = new Point(40, 250);
            this.dgvOrders.Size = new Size(1100, 400);
            this.dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvOrders.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { HeaderText = "№", Name = "colNum" },
                new DataGridViewTextBoxColumn { HeaderText = "Авто", Name = "colCar" },
                new DataGridViewTextBoxColumn { HeaderText = "Услуга", Name = "colService" },
                new DataGridViewTextBoxColumn { HeaderText = "Пост", Name = "colPost" },
                new DataGridViewTextBoxColumn { HeaderText = "Оператор", Name = "colOp" },
                new DataGridViewTextBoxColumn { HeaderText = "Сумма", Name = "colSum" },
                new DataGridViewTextBoxColumn { HeaderText = "Статус", Name = "colStatus" }
            });

            // OrdersForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.cbDate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvOrders);
            this.Name = "OrdersForm";
            this.Text = "WashFlow - Заказы";
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle, lblSubtitle;
        private Panel panelSearch;
        private TextBox txtSearch;
        private ComboBox cbStatus, cbDate;
        private Button btnAdd;
        private DataGridView dgvOrders;
    }
}