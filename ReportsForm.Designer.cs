using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    partial class ReportsForm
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
            this.cbPeriod = new ComboBox();
            this.btnGen = new Button();
            this.btnCsv = new Button();
            this.btnPdf = new Button();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(40, 100);
            this.lblTitle.Text = "Отчёты";

            // cbPeriod
            this.cbPeriod.Location = new Point(40, 160);
            this.cbPeriod.Size = new Size(220, 30);
            this.cbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnGen
            this.btnGen.Location = new Point(280, 160);
            this.btnGen.Size = new Size(160, 44);
            this.btnGen.Text = "Сформировать";

            // btnCsv
            this.btnCsv.Location = new Point(40, 460);
            this.btnCsv.Size = new Size(140, 44);
            this.btnCsv.Text = "Экспорт CSV";

            // btnPdf
            this.btnPdf.Location = new Point(200, 460);
            this.btnPdf.Size = new Size(140, 44);
            this.btnPdf.Text = "Экспорт PDF";

            // ReportsForm
            this.ClientSize = new Size(1180, 720);
            this.BackColor = UiTheme.WindowBack;
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cbPeriod);
            this.Controls.Add(this.btnGen);
            this.Controls.Add(this.btnCsv);
            this.Controls.Add(this.btnPdf);
            this.Name = "ReportsForm";
            this.Text = "WashFlow - Отчёты";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblLogo, lblTitle;
        private ComboBox cbPeriod;
        private Button btnGen;
        private Button btnCsv, btnPdf;
    }
}