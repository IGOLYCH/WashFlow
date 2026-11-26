using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class CalendarForm : ResponsiveForm
    {
        private DateTime _month;
        private bool _weekMode;
        private Button _btnPrev = null!, _btnNext = null!;
        private Button _btnHome = null!;

        public CalendarForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            _month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            int btnRadius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);

            _btnPrev = UiTheme.CreateSecondaryButton("←");
            _btnNext = UiTheme.CreateSecondaryButton("→");
            _btnPrev.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnPrev.Click += (s, e) => { _month = _weekMode ? _month.AddDays(-7) : _month.AddMonths(-1); Reload(); };
            _btnNext.Click += (s, e) => { _month = _weekMode ? _month.AddDays(7) : _month.AddMonths(1); Reload(); };
            UiTheme.AttachButtonBorder(_btnPrev, btnRadius, UiTheme.Ink);
            UiTheme.AttachButtonBorder(_btnNext, btnRadius, UiTheme.Ink);
            Controls.Add(_btnPrev);
            Controls.Add(_btnNext);

            // Кнопка «Домой» — в том же нейтральном стиле
            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, btnRadius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Load += CalendarForm_Load;
            Resize += (_, _) => { LayoutCalendarControls(); if (Visible && IsHandleCreated) Reload(); };
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            btnMonth.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
            btnMonth.ForeColor = Color.White;
            btnMonth.BackColor = UiTheme.Accent;
            btnMonth.FlatStyle = FlatStyle.Flat;
            btnMonth.FlatAppearance.BorderSize = 0;
            btnMonth.FlatAppearance.MouseOverBackColor = UiTheme.AccentHover;
            btnMonth.FlatAppearance.MouseDownBackColor = UiTheme.AccentDown;
            btnMonth.Cursor = Cursors.Hand;
            btnMonth.UseVisualStyleBackColor = false;

            btnWeek.Font = new Font(UiTheme.FontFamily, 13F);
            btnWeek.ForeColor = UiTheme.Ink;
            btnWeek.BackColor = Color.White;
            btnWeek.FlatStyle = FlatStyle.Flat;
            btnWeek.FlatAppearance.BorderSize = 0;
            btnWeek.Cursor = Cursors.Hand;
            btnWeek.UseVisualStyleBackColor = false;

            UiTheme.AttachButtonBorder(btnWeek, (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0), UiTheme.Ink);
        }

        private int ScaleLogical(int value) =>
            (int)Math.Round(value * DeviceDpi / 96.0);

        private void LayoutCalendarControls()
        {
            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));

            int top = (int)Math.Round(150 * dpiScale);
            int btnH = (int)Math.Round(36 * dpiScale);

            btnMonth.SetBounds(margin, top, (int)Math.Round(90 * dpiScale), btnH);
            btnWeek.SetBounds(margin + (int)Math.Round(100 * dpiScale), top, (int)Math.Round(90 * dpiScale), btnH);

            int navW = (int)Math.Round(46 * dpiScale);
            int navGap = (int)Math.Round(8 * dpiScale);
            int navY = top;
            _btnNext.SetBounds(ClientSize.Width - margin - navW, navY, navW, btnH);
            _btnPrev.SetBounds(_btnNext.Left - navGap - navW, navY, navW, btnH);

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int gridTop = (int)Math.Round(210 * dpiScale);
            int gridBottomMargin = margin;
            pnlGrid.SetBounds(
                margin,
                gridTop,
                ClientSize.Width - 2 * margin,
                Math.Max((int)Math.Round(200 * dpiScale), ClientSize.Height - gridTop - gridBottomMargin));

            UiTheme.RoundCorners(pnlGrid, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            UiTheme.RoundCorners(btnMonth, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(btnWeek, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(_btnPrev, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(_btnNext, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(_btnHome, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
        }

        private void CalendarForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2, 4)) return;

            LayoutCalendarControls();

            btnMonth.Click += (s, ev) => { _weekMode = false; _month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); Reload(); };
            btnWeek.Click += (s, ev) => { _weekMode = true; _month = DateTime.Today; Reload(); };

            KeyPreview = true;
            KeyDown += (s, ev) => { if (ev.KeyCode == Keys.F5) Reload(); };

            Reload();
        }

        private void Reload()
        {
            lblGrid.Visible = false;
            pnlGrid.Controls.Clear();
            pnlGrid.BackColor = UiTheme.CardBack;

            try
            {
                if (_weekMode) BuildWeek(); else BuildMonth();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private System.Data.DataTable LoadEvents(DateTime from, DateTime to) => Db.Query(
            "SELECT d.reason, d.started_at, d.ended_at, p.post_number, l.name AS loc " +
            "FROM downtimes d JOIN posts p ON p.post_id = d.post_id JOIN locations l ON l.location_id = p.location_id " +
            "WHERE d.started_at < @to AND (d.ended_at IS NULL OR d.ended_at >= @from)",
            ("@from", from), ("@to", to));

        private void BuildMonth()
        {
            lblTitle.Text = "Календарь обслуживания — " + _month.ToString("MMMM yyyy");

            int daysInMonth = DateTime.DaysInMonth(_month.Year, _month.Month);
            int firstCol = ((int)_month.DayOfWeek + 6) % 7; // ПН = 0
            var ev = LoadEvents(_month, _month.AddMonths(1));

            const int cols = 7, rows = 6;
            int pad = ScaleLogical(6);
            int cw = (pnlGrid.Width - 2 * pad) / cols;
            int ch = (pnlGrid.Height - 2 * pad) / rows;

            string[] names = { "ПН", "ВТ", "СР", "ЧТ", "ПТ", "СБ", "ВС" };
            for (int c = 0; c < cols; c++)
                pnlGrid.Controls.Add(new Label
                {
                    Text = names[c],
                    Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                    ForeColor = UiTheme.InkMuted,
                    Location = new Point(pad + c * cw + 6, pad),
                    Size = new Size(cw - 8, 20)
                });

            int headerH = ScaleLogical(24);
            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(_month.Year, _month.Month, day);
                int idx = firstCol + day - 1;
                int col = idx % cols, row = idx / cols;
                pnlGrid.Controls.Add(DayCell(
                    date,
                    pad + col * cw,
                    pad + headerH + row * (ch - ScaleLogical(4)),
                    cw - ScaleLogical(6),
                    ch - ScaleLogical(8),
                    ev));
            }
        }

        private void BuildWeek()
        {
            int diff = ((int)_month.DayOfWeek + 6) % 7;
            var monday = _month.Date.AddDays(-diff);
            lblTitle.Text = "Календарь обслуживания — неделя с " + monday.ToString("dd.MM.yyyy");

            var ev = LoadEvents(monday, monday.AddDays(7));
            int pad = ScaleLogical(6);
            int cw = (pnlGrid.Width - 2 * pad) / 7;
            for (int c = 0; c < 7; c++)
                pnlGrid.Controls.Add(DayCell(
                    monday.AddDays(c),
                    pad + c * cw,
                    pad,
                    cw - ScaleLogical(6),
                    pnlGrid.Height - 2 * pad - ScaleLogical(8),
                    ev));
        }

        private Panel DayCell(DateTime date, int x, int y, int w, int h, System.Data.DataTable ev)
        {
            bool today = date.Date == DateTime.Today;
            var cell = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = today ? Color.FromArgb(237, 244, 255) : Color.White,
                BorderStyle = BorderStyle.None,
                Tag = date
            };
            UiTheme.AttachPanelBorder(cell, (int)Math.Round(6 * DeviceDpi / 96.0));

            cell.Controls.Add(new Label
            {
                Text = date.ToString("d MMM"),
                Font = new Font(UiTheme.FontFamily, 10F, today ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = today ? UiTheme.Accent : UiTheme.Ink,
                Location = new Point(6, 4),
                Size = new Size(w - 12, 18)
            });

            int ey = 26;
            int shown = 0;
            foreach (System.Data.DataRow r in ev.Rows)
            {
                var st = Convert.ToDateTime(r["started_at"]);
                var en = r["ended_at"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ended_at"]);
                if (st.Date > date.Date || (en.HasValue && en.Value.Date < date.Date)) continue;
                if (shown >= 3) { break; }
                bool open = en == null;
                cell.Controls.Add(new Label
                {
                    Text = (open ? "⛔ " : "🔧 ") + $"пост №{r["post_number"]} ({r["loc"]})",
                    Font = new Font(UiTheme.FontFamily, 8.5F, FontStyle.Bold),
                    ForeColor = open ? Color.FromArgb(132, 32, 41) : Color.FromArgb(102, 77, 3),
                    BackColor = open ? Color.FromArgb(248, 215, 218) : Color.FromArgb(255, 243, 205),
                    Location = new Point(4, ey),
                    Size = new Size(w - 8, 18),
                    Tag = r
                });
                ey += 22;
                shown++;
            }

            cell.Cursor = Cursors.Hand;
            cell.Click += (s, e) => ShowDay(date);
            foreach (Control c in cell.Controls) c.Click += (s, e) => ShowDay(date);
            return cell;
        }

        private void ShowDay(DateTime date)
        {
            var dt = Db.Query(
                "SELECT d.reason, d.started_at, d.ended_at, p.post_number, l.name AS loc " +
                "FROM downtimes d JOIN posts p ON p.post_id = d.post_id JOIN locations l ON l.location_id = p.location_id " +
                "WHERE DATE(d.started_at) <= @d AND (d.ended_at IS NULL OR DATE(d.ended_at) >= @d) " +
                "ORDER BY d.started_at", ("@d", date.Date));

            if (dt.Rows.Count == 0) { Ui.Info(this, date.ToString("dd.MM.yyyy") + ": простоев и обслуживаний нет."); return; }

            var sb = new System.Text.StringBuilder(date.ToString("dd.MM.yyyy") + ":\n\n");
            foreach (System.Data.DataRow r in dt.Rows)
            {
                sb.AppendLine($"Пост №{r["post_number"]} ({r["loc"]}) — {r["reason"]}");
                sb.AppendLine("   с " + Convert.ToDateTime(r["started_at"]).ToString("dd.MM HH:mm") +
                    (r["ended_at"] == DBNull.Value ? " · до сих пор" : " по " + Convert.ToDateTime(r["ended_at"]).ToString("dd.MM HH:mm")));
            }
            Ui.Info(this, sb.ToString());
        }
    }
}