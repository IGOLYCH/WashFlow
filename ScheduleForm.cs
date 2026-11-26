using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class ScheduleForm : ResponsiveForm
    {
        private int _weekOffset;
        private bool _dayView;
        private readonly TableLayoutPanel _grid = new();
        private readonly DataGridView _dayGrid = new();
        private Button _btnHome = null!;

        public ScheduleForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnDay, radius, UiTheme.Ink);
            UiTheme.AttachButtonBorder(btnAuto, radius, UiTheme.Ink);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            _grid.Location = new Point(40, 220);
            _grid.Size = new Size(1100, 440);
            _grid.AutoScroll = true;
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _grid.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            _grid.BackColor = UiTheme.CardBack;
            Controls.Add(_grid);

            Ui.StyleGrid(_dayGrid);
            _dayGrid.Location = new Point(40, 220);
            _dayGrid.Size = new Size(1100, 440);
            _dayGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _dayGrid.Visible = false;
            _dayGrid.Columns.Add("colOp", "Оператор");
            _dayGrid.Columns.Add("colPost", "Пост");
            _dayGrid.Columns.Add("colTime", "Время");
            _dayGrid.Columns.Add("colOrders", "Заказов за смену");
            Controls.Add(_dayGrid);

            Load += ScheduleForm_Load;
            Resize += (_, _) => LayoutScheduleControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            lblSubtitle.Font = new Font(UiTheme.FontFamily, 13F);
            lblSubtitle.ForeColor = UiTheme.InkMuted;

            lblWarn.Font = new Font(UiTheme.FontFamily, 13F);
            lblWarn.ForeColor = Color.FromArgb(185, 28, 28);

            UiTheme.StyleSecondaryButton(btnDay);
            UiTheme.StylePrimaryButton(btnWeek);
            UiTheme.StyleSecondaryButton(btnAuto);
        }

        private void LayoutScheduleControls()
        {
            if (_btnHome == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));
            lblSubtitle.Location = new Point(margin, (int)Math.Round(130 * dpiScale));

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int top = (int)Math.Round(100 * dpiScale);
            int btnH = (int)Math.Round(36 * dpiScale);
            int gap = (int)Math.Round(10 * dpiScale);

            int autoW = (int)Math.Round(180 * dpiScale);
            int weekW = (int)Math.Round(100 * dpiScale);
            int dayW = (int)Math.Round(80 * dpiScale);

            int right = ClientSize.Width - margin;
            btnAuto.SetBounds(right - autoW, top, autoW, btnH);
            btnWeek.SetBounds(btnAuto.Left - gap - weekW, top, weekW, btnH);
            btnDay.SetBounds(btnWeek.Left - gap - dayW, top, dayW, btnH);

            int warnTop = (int)Math.Round(160 * dpiScale);
            int warnH = (int)Math.Round(40 * dpiScale);
            pnlWarn.SetBounds(margin, warnTop, ClientSize.Width - 2 * margin, warnH);

            int gridTop = warnTop + warnH + (int)Math.Round(20 * dpiScale);
            int gridHeight = Math.Max((int)Math.Round(200 * dpiScale),
                ClientSize.Height - gridTop - margin);

            _grid.SetBounds(margin, gridTop, ClientSize.Width - 2 * margin, gridHeight);
            _dayGrid.SetBounds(margin, gridTop, ClientSize.Width - 2 * margin, gridHeight);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(pnlWarn, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            UiTheme.RoundCorners(_grid, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            UiTheme.RoundCorners(_dayGrid, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            UiTheme.RoundCorners(btnDay, radius);
            UiTheme.RoundCorners(btnWeek, radius);
            UiTheme.RoundCorners(btnAuto, radius);
            UiTheme.RoundCorners(_btnHome, radius);
        }

        private void ScheduleForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2)) return;

            LayoutScheduleControls();

            btnDay.Click += (s, ev) => { _dayView = true; Reload(); };
            btnWeek.Click += (s, ev) => { _dayView = false; Reload(); };
            btnAuto.Click += (s, ev) => AutoAssign();
            KeyPreview = true;
            KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.F5) Reload();
                if (ev.KeyCode == Keys.Left) { _weekOffset--; Reload(); }
                if (ev.KeyCode == Keys.Right) { _weekOffset++; Reload(); }
            };

            pnlWarn.Visible = false;
            Reload();
        }

        private static DateTime MondayOfWeek(DateTime d)
        {
            int diff = ((int)d.DayOfWeek + 6) % 7;
            return d.Date.AddDays(-diff);
        }

        private void Reload()
        {
            var monday = MondayOfWeek(DateTime.Today).AddDays(_weekOffset * 7);
            var sunday = monday.AddDays(6);
            lblSubtitle.Text = $"Неделя {monday:dd MMMM} – {sunday:dd MMMM yyyy}   ·   ← → — листать недели";
            if (_dayView) BuildDay(); else BuildWeek(monday, sunday);
            CheckOverload(monday, sunday);
        }

        private void BuildWeek(DateTime monday, DateTime sunday)
        {
            _grid.Visible = true;
            _dayGrid.Visible = false;
            _grid.Controls.Clear();
            _grid.ColumnStyles.Clear();
            _grid.RowStyles.Clear();
            _grid.ColumnCount = 8;
            _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, (int)Math.Round(160 * DeviceDpi / 96.0)));
            for (int c = 0; c < 7; c++)
                _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));

            try
            {
                var ops = Db.Query("SELECT user_id, full_name FROM users WHERE role_id = 4 AND active = 1 ORDER BY full_name");
                _grid.RowCount = ops.Rows.Count + 1;
                _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, (int)Math.Round(36 * DeviceDpi / 96.0)));

                _grid.Controls.Add(HeaderCell("ОПЕРАТОР"), 0, 0);
                string[] days = { "ПН", "ВТ", "СР", "ЧТ", "ПТ", "СБ", "ВС" };
                for (int c = 0; c < 7; c++)
                    _grid.Controls.Add(HeaderCell(days[c] + " " + monday.AddDays(c).ToString("dd.MM")), c + 1, 0);

                var shifts = Db.Query(
                    "SELECT s.shift_id, s.user_id, s.starts_at, s.ends_at, p.post_number, l.name AS loc " +
                    "FROM shifts s JOIN posts p ON p.post_id = s.post_id JOIN locations l ON l.location_id = p.location_id " +
                    "WHERE s.starts_at < @to AND s.ends_at > @from",
                    ("@from", monday), ("@to", sunday.AddDays(1)));
                var offs = Db.Query(
                    "SELECT user_id, off_date FROM days_off WHERE status = 'approved' AND off_date BETWEEN @from AND @to",
                    ("@from", monday), ("@to", sunday));

                int row = 1;
                foreach (System.Data.DataRow op in ops.Rows)
                {
                    int uid = Convert.ToInt32(op["user_id"]);
                    _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, (int)Math.Round(64 * DeviceDpi / 96.0)));
                    _grid.Controls.Add(new Label
                    {
                        Text = ShortName(Convert.ToString(op["full_name"]) ?? ""),
                        Font = new Font(UiTheme.FontFamily, 11F),
                        ForeColor = UiTheme.Ink,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(8, 0, 0, 0)
                    }, 0, row);

                    for (int c = 0; c < 7; c++)
                    {
                        var day = monday.AddDays(c);
                        var cell = new FlowLayoutPanel
                        {
                            Dock = DockStyle.Fill,
                            FlowDirection = FlowDirection.TopDown,
                            BackColor = UiTheme.CardBack,
                            Margin = new Padding(0),
                            WrapContents = false
                        };

                        foreach (System.Data.DataRow s in shifts.Rows)
                        {
                            if (s["user_id"] == DBNull.Value || Convert.ToInt32(s["user_id"]) != uid) continue;
                            var st = Convert.ToDateTime(s["starts_at"]);
                            var en = Convert.ToDateTime(s["ends_at"]);
                            if (st.Date != day) continue;
                            cell.Controls.Add(Chip($"{st:HH:mm}–{en:HH:mm} · пост №{s["post_number"]} ({s["loc"]})", false));
                        }
                        foreach (System.Data.DataRow o in offs.Rows)
                            if (Convert.ToInt32(o["user_id"]) == uid && Convert.ToDateTime(o["off_date"]).Date == day)
                                cell.Controls.Add(Chip("Отгул", true));

                        _grid.Controls.Add(cell, c + 1, row);
                    }
                    row++;
                }
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void BuildDay()
        {
            _grid.Visible = false;
            _dayGrid.Visible = true;
            _dayGrid.Rows.Clear();
            try
            {
                var dt = Db.Query(
                    "SELECT u.full_name, p.post_number, l.name AS loc, s.starts_at, s.ends_at, " +
                    "(SELECT COUNT(*) FROM orders o WHERE o.shift_id = s.shift_id) AS orders_cnt " +
                    "FROM shifts s JOIN posts p ON p.post_id = s.post_id JOIN locations l ON l.location_id = p.location_id " +
                    "LEFT JOIN users u ON u.user_id = s.user_id " +
                    "WHERE DATE(s.starts_at) = CURDATE() ORDER BY s.starts_at");
                foreach (System.Data.DataRow r in dt.Rows)
                    _dayGrid.Rows.Add(
                        r["full_name"] == DBNull.Value ? "— не назначен —" : Convert.ToString(r["full_name"]),
                        $"{r["loc"]}, пост №{r["post_number"]}",
                        Convert.ToDateTime(r["starts_at"]).ToString("HH:mm") + " – " + Convert.ToDateTime(r["ends_at"]).ToString("HH:mm"),
                        r["orders_cnt"]);
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void CheckOverload(DateTime monday, DateTime sunday)
        {
            try
            {
                var dt = Db.Query(
                    "SELECT u.full_name, DATE(s.starts_at) AS d, COUNT(*) AS cnt FROM shifts s " +
                    "JOIN users u ON u.user_id = s.user_id " +
                    "WHERE s.starts_at < @to AND s.ends_at > @from AND s.user_id IS NOT NULL " +
                    "GROUP BY u.full_name, DATE(s.starts_at) HAVING COUNT(*) > 1",
                    ("@from", monday), ("@to", sunday.AddDays(1)));

                var unstaffed = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM shifts WHERE user_id IS NULL AND starts_at < @to AND ends_at > @from",
                    ("@from", monday), ("@to", sunday.AddDays(1))));

                if (dt.Rows.Count > 0 || unstaffed > 0)
                {
                    var parts = new System.Collections.Generic.List<string>();
                    foreach (System.Data.DataRow r in dt.Rows)
                        parts.Add($"⚠ У {ShortName(Convert.ToString(r["full_name"]) ?? "")} перегруз — {r["cnt"]} смены {Convert.ToDateTime(r["d"]):dd.MM}");
                    if (unstaffed > 0) parts.Add($"⚠ Смен без оператора на неделе: {unstaffed}");
                    lblWarn.Text = string.Join("    ", parts);
                    pnlWarn.Visible = true;
                }
                else pnlWarn.Visible = false;
            }
            catch { pnlWarn.Visible = false; }
        }

        private void AutoAssign()
        {
            if (!Ui.Confirm(this, "Распределить смены без оператора между мастерами текущей недели?")) return;
            try
            {
                var monday = MondayOfWeek(DateTime.Today).AddDays(_weekOffset * 7);
                var free = Db.Query(
                    "SELECT shift_id, starts_at FROM shifts WHERE user_id IS NULL AND starts_at < @to AND ends_at > @from ORDER BY starts_at",
                    ("@from", monday), ("@to", monday.AddDays(7)));
                if (free.Rows.Count == 0) { Ui.Info(this, "Все смены этой недели уже укомплектованы."); return; }

                var ops = Db.Query("SELECT user_id FROM users WHERE role_id = 4 AND active = 1 ORDER BY user_id");
                if (ops.Rows.Count == 0) { Ui.Info(this, "Нет активных мастеров."); return; }

                int assigned = 0;
                foreach (System.Data.DataRow s in free.Rows)
                {
                    var day = Convert.ToDateTime(s["starts_at"]).Date;
                    int best = -1, bestLoad = int.MaxValue;
                    foreach (System.Data.DataRow op in ops.Rows)
                    {
                        int uid = Convert.ToInt32(op["user_id"]);
                        var sameDay = Convert.ToInt32(Db.Scalar(
                            "SELECT COUNT(*) FROM shifts WHERE user_id = @u AND DATE(starts_at) = @d",
                            ("@u", uid), ("@d", day)));
                        if (sameDay > 0) continue;
                        var weekLoad = Convert.ToInt32(Db.Scalar(
                            "SELECT COUNT(*) FROM shifts WHERE user_id = @u AND starts_at >= @m AND starts_at < @e",
                            ("@u", uid), ("@m", monday), ("@e", monday.AddDays(7))));
                        if (weekLoad < bestLoad) { bestLoad = weekLoad; best = uid; }
                    }
                    if (best < 0) continue;
                    Db.Exec("UPDATE shifts SET user_id = @u WHERE shift_id = @s", ("@u", best), ("@s", Convert.ToInt32(s["shift_id"])));
                    assigned++;
                }
                Ui.Info(this, $"Назначено смен: {assigned} из {free.Rows.Count}.");
                Reload();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private static string ShortName(string full)
        {
            var parts = full.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2 ? parts[0] + " " + parts[1][0] + "." : full;
        }

        private static Label HeaderCell(string text) => new()
        {
            Text = text,
            Font = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),
            ForeColor = UiTheme.InkMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0),
            BackColor = UiTheme.CardBack
        };

        private static Label Chip(string text, bool warning) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold),
            ForeColor = warning ? Color.FromArgb(102, 77, 3) : Color.FromArgb(55, 48, 163),
            BackColor = warning ? Color.FromArgb(255, 243, 205) : Color.FromArgb(224, 231, 255),
            Padding = new Padding(6, 4, 6, 4),
            Margin = new Padding(4, 4, 4, 0)
        };
    }
}