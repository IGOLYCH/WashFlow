namespace WashFlow
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblGreet = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.SuspendLayout();

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(40, 40);
            this.lblLogo.Text = "WashFlow";

            // lblGreet
            this.lblGreet.AutoSize = true;
            this.lblGreet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblGreet.Location = new System.Drawing.Point(800, 48);
            this.lblGreet.Text = "Добрый день, Диспетчер";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(40, 100);
            this.lblTitle.Text = "Главная";

            // pnlCard1..4 — пустые, содержимое создаётся в MakeCard
            this.pnlCard1.Location = new System.Drawing.Point(40, 150);
            this.pnlCard1.Size = new System.Drawing.Size(250, 112);
            this.pnlCard1.Name = "pnlCard1";

            this.pnlCard2.Location = new System.Drawing.Point(310, 150);
            this.pnlCard2.Size = new System.Drawing.Size(250, 112);
            this.pnlCard2.Name = "pnlCard2";

            this.pnlCard3.Location = new System.Drawing.Point(580, 150);
            this.pnlCard3.Size = new System.Drawing.Size(250, 112);
            this.pnlCard3.Name = "pnlCard3";

            this.pnlCard4.Location = new System.Drawing.Point(850, 150);
            this.pnlCard4.Size = new System.Drawing.Size(250, 112);
            this.pnlCard4.Name = "pnlCard4";

            // MainForm
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblGreet);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlCard1);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard4);
            this.Name = "MainForm";
            this.Text = "WashFlow - Главная";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblGreet;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Panel pnlCard4;
    }
}