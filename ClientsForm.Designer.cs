using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class ClientsForm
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
            this.dgvClients = new DataGridView();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Клиенты";

            // panelSearch
            this.panelSearch.BackColor = UiTheme.FieldBack;
            this.panelSearch.Location = new Point(40, 162);
            this.panelSearch.Size = new Size(400, 44);
            this.panelSearch.Controls.Add(this.txtSearch);

            // txtSearch
            this.txtSearch.BackColor = UiTheme.FieldBack;
            this.txtSearch.BorderStyle = BorderStyle.None;
            this.txtSearch.Font = new Font(UiTheme.FontFamily, 13F);
            this.txtSearch.ForeColor = UiTheme.InkFaint;
            this.txtSearch.Location = new Point(12, 10);
            this.txtSearch.Size = new Size(376, 24);
            this.txtSearch.Text = "Поиск: ФИО, телефон или e-mail";

            // btnAdd
            this.btnAdd.Location = new Point(920, 162);
            this.btnAdd.Size = new Size(200, 44);
            this.btnAdd.Text = "+ Добавить клиента";

            // dgvClients
            this.dgvClients.BackgroundColor = Color.White;
            this.dgvClients.BorderStyle = BorderStyle.None;
            this.dgvClients.GridColor = Color.FromArgb(233, 236, 239);
            this.dgvClients.RowHeadersVisible = false;
            this.dgvClients.AllowUserToAddRows = false;
            this.dgvClients.AllowUserToResizeRows = false;
            this.dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClients.ColumnHeadersHeight = 44;
            this.dgvClients.RowTemplate.Height = 50;
            this.dgvClients.Location = new Point(40, 240);
            this.dgvClients.Size = new Size(1100, 400);
            this.dgvClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvClients.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { HeaderText = "ФИО", Name = "colFio" },
                new DataGridViewTextBoxColumn { HeaderText = "Телефон", Name = "colPhone" },
                new DataGridViewTextBoxColumn { HeaderText = "E-mail", Name = "colEmail" },
                new DataGridViewTextBoxColumn { HeaderText = "Авто", Name = "colCars" },
                new DataGridViewTextBoxColumn { HeaderText = "Заказов", Name = "colOrders" }
            });

            // ClientsForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvClients);
            this.Name = "ClientsForm";
            this.Text = "WashFlow - Клиенты";
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle;
        private Panel panelSearch;
        private TextBox txtSearch;
        private Button btnAdd;
        private DataGridView dgvClients;
    }
}