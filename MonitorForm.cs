using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class MonitorForm : ResponsiveForm
    {
        private readonly DataGridView _grid = new();
        private readonly System.Windows.Forms.Timer _timer = new();
        private Button _btnHome = null!;

        public MonitorForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            Ui.StyleGrid(_grid);
            _grid.Location = new Point(40, 300);
            _grid.Size = new Size(1100, 360);
            _grid.Columns.Add("colLoc", "Точка");
            _grid.Columns.Add("colPost", "Пост");
            _grid.Columns.Add("colType", "Тип");
            _grid.Columns.Add("colStatus", "Статус");
            _grid.Columns.Add("colOp", "Оператор");
            _grid.Columns.Add("colOrder", "Заказ");
            _grid.Columns.Add("colIdle", "Простой, мин");
            Controls.Add(_grid);

            int btnRadius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, btnRadius, UiTheme.Ink);
            Controls.Add(_btnHome);

            _timer.Interval = 30_000;
            _timer.Tick += (s, e) => Reload();

            Load += MonitorForm_Load;
            Resize += (_, _) => LayoutMonitorControls();
            FormClosed += (s, e) => _timer.Stop();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            lblRefresh.Font = new Font(UiTheme.FontFamily, 13F);
            lblRefresh.LinkColor = UiTheme.Accent;
            lblRefresh.LinkBehavior = LinkBehavior.HoverUnderline;

            lblAlert.Font = new Font(UiTheme.FontFamily, 14F);
            lblAlert.ForeColor = Color.FromArgb(185, 28, 28);
        }

        private void LayoutMonitorControls()
        {
            if (_btnHome == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));
            lblRefresh.Location = new Point(margin, (int)Math.Round(150 * dpiScale));

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int alertTop = (int)Math.Round(200 * dpiScale);
            int alertH = (int)Math.Round(80 * dpiScale);
            pnlAlert.SetBounds(margin, alertTop, ClientSize.Width - 2 * margin, alertH);

            int gridTop = alertTop + alertH + (int)Math.Round(20 * dpiScale);
            _grid.SetBounds(
                margin,
                gridTop,
                ClientSize.Width - 2 * margin,
                Math.Max((int)Math.Round(200 * dpiScale), ClientSize.Height - gridTop - margin));

            UiTheme.RoundCorners(pnlAlert, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            UiTheme.RoundCorners(_btnHome, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(_grid, (int)Math.Round(UiTheme.CardRadius * dpiScale));
        }

        private void MonitorForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2)) return;
            LayoutMonitorControls();
            lblRefresh.LinkClicked += (s, ev) => Reload();
            Reload();
            _timer.Start();
        }

        private void Reload()
        {
            try
            {
                var dt = Db.Query(
                    "SELECT p.post_id, l.name AS loc, p.post_number, p.type, p.status, " +
                    "(SELECT u.full_name FROM shifts s JOIN users u ON u.user_id = s.user_id " +
                    " WHERE s.post_id = p.post_id AND s.starts_at <= NOW() AND s.ends_at >= NOW() LIMIT 1) AS op, " +
                    "(SELECT o.order_id FROM orders o JOIN shifts s2 ON s2.shift_id = o.shift_id " +
                    " WHERE s2.post_id = p.post_id AND o.status = 'in_progress' LIMIT 1) AS ord, " +
                    "(SELECT TIMESTAMPDIFF(MINUTE, d.started_at, NOW()) FROM downtimes d " +
                    " WHERE d.post_id = p.post_id AND d.ended_at IS NULL LIMIT 1) AS idle " +
                    "FROM posts p JOIN locations l ON l.location_id = p.location_id " +
                    "ORDER BY l.name, p.post_number");

                _grid.Rows.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var i = _grid.Rows.Add(
                        r["loc"],
                        "№" + r["post_number"],
                        Ui.PostTypeRu(Convert.ToString(r["type"]) ?? ""),
                        Ui.PostStatusRu(Convert.ToString(r["status"]) ?? ""),
                        r["op"] == DBNull.Value ? "—" : r["op"],
                        r["ord"] == DBNull.Value ? "—" : "№" + r["ord"],
                        r["idle"] == DBNull.Value ? "" : r["idle"]);
                    Ui.Pill(_grid.Rows[i].Cells[3], Ui.PostStatusPill(Convert.ToString(r["status"]) ?? ""));
                }

                // Критические события
                var crit = new System.Collections.Generic.List<string>();
                foreach (System.Data.DataRow r in dt.Rows)
                    if (r["idle"] != DBNull.Value)
                        crit.Add($"простой поста №{r["post_number"]} ({r["loc"]}) — {r["idle"]} мин");

                var waiting = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM queue WHERE status = 'waiting' AND entered_at < NOW() - INTERVAL 20 MINUTE"));
                if (waiting > 0) crit.Add($"в очереди ждут более 20 мин: {waiting} авто");

                var unstaffed = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM shifts WHERE user_id IS NULL AND starts_at <= NOW() AND ends_at >= NOW()"));
                if (unstaffed > 0) crit.Add($"смен без оператора прямо сейчас: {unstaffed}");

                if (crit.Count > 0)
                {
                    lblAlert.Text = "Критические события: " + string.Join("   ·   ", crit);
                    pnlAlert.BackColor = Color.FromArgb(248, 215, 218);
                    lblAlert.ForeColor = Color.FromArgb(132, 32, 41);
                }
                else
                {
                    lblAlert.Text = "Критических событий нет — сеть работает штатно.";
                    pnlAlert.BackColor = Color.FromArgb(209, 231, 221);
                    lblAlert.ForeColor = Color.FromArgb(15, 81, 50);
                }

                lblRefresh.Text = "Обновление: каждые 30 сек · Обновлено " + DateTime.Now.ToString("HH:mm:ss") + " · Обновить сейчас";
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}