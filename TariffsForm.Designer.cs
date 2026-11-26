using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class TariffsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblLogo = new Label();
            lblTitle = new Label();
            btnTab1 = new Button();
            btnTab2 = new Button();
            btnAdd = new Button();
            dgvTariffs = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTariffs).BeginInit();
            SuspendLayout();
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(40, 40);
            lblLogo.Text = "WashFlow";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(40, 100);
            lblTitle.Text = "Тарифы и услуги";
            // 
            // btnTab1
            // 
            btnTab1.Location = new Point(40, 150);
            btnTab1.Size = new Size(100, 36);
            btnTab1.Text = "Тарифы";
            // 
            // btnTab2
            // 
            btnTab2.Location = new Point(150, 150);
            btnTab2.Size = new Size(100, 36);
            btnTab2.Text = "Услуги";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(980, 150);
            btnAdd.Size = new Size(160, 36);
            btnAdd.Text = "+ Добавить";
            // 
            // dgvTariffs
            // 
            dgvTariffs.AllowUserToAddRows = false;
            dgvTariffs.AllowUserToResizeRows = false;
            dgvTariffs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTariffs.BackgroundColor = Color.White;
            dgvTariffs.BorderStyle = BorderStyle.None;
            dgvTariffs.ColumnHeadersHeight = 44;
            dgvTariffs.GridColor = Color.FromArgb(233, 236, 239);
            dgvTariffs.Location = new Point(40, 220);
            dgvTariffs.RowHeadersVisible = false;
            dgvTariffs.RowTemplate.Height = 50;
            dgvTariffs.Size = new Size(1100, 400);
            dgvTariffs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // TariffsForm
            // 
            BackColor = UiTheme.WindowBack;
            ClientSize = new Size(1180, 720);
            Controls.Add(lblLogo);
            Controls.Add(lblTitle);
            Controls.Add(btnTab1);
            Controls.Add(btnTab2);
            Controls.Add(btnAdd);
            Controls.Add(dgvTariffs);
            Name = "TariffsForm";
            Text = "WashFlow - Тарифы";
            ((System.ComponentModel.ISupportInitialize)dgvTariffs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblLogo, lblTitle;
        private Button btnTab1, btnTab2;
        private Button btnAdd;
        private DataGridView dgvTariffs;
    }
}