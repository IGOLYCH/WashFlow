using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class MainForm : ResponsiveForm
    {
        private Label _card1 = null!, _card2 = null!, _card3 = null!, _card4 = null!;
        private Button _btnLogout = null!;
        private Label? _sectionHeader;
        private Label? _footer;

        private readonly Panel[] _cards = new Panel[4];
        private readonly List<Button> _navButtons = new();
        private readonly List<(string Title, int[] Roles, Func<Form> Create)> _sections = new();

        public MainForm()
        {
            InitializeComponent();
            BackColor = UiTheme.WindowBack;
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            _cards[0] = pnlCard1;
            _cards[1] = pnlCard2;
            _cards[2] = pnlCard3;
            _cards[3] = pnlCard4;

            _card1 = MakeCard(pnlCard1, "Посты в работе");
            _card2 = MakeCard(pnlCard2, "В очереди");
            _card3 = MakeCard(pnlCard3, "Смен без оператора");
            _card4 = MakeCard(pnlCard4, "Выручка сегодня");

            ApplyTheme();

            Load += MainForm_Load;
            Resize += (_, _) => LayoutMainControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            lblGreet.Font = new Font(UiTheme.FontFamily, 13F);
            lblGreet.ForeColor = UiTheme.InkMuted;
        }

        private static Label MakeCard(Panel panel, string title)
        {
            panel.Controls.Clear();
            panel.Cursor = Cursors.Hand;
            panel.BackColor = UiTheme.CardBack;
            panel.BorderStyle = BorderStyle.None;
            UiTheme.AttachPanelBorder(panel, (int)Math.Round(UiTheme.CardRadius * panel.DeviceDpi / 96.0));

            var titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font(UiTheme.FontFamily, 10.5F),
                ForeColor = UiTheme.InkMuted,
                Location = new Point(16, 14),
                Text = title,
                Cursor = Cursors.Hand
            };
            var valueLabel = new Label
            {
                AutoEllipsis = true,
                Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold),
                ForeColor = UiTheme.Accent,
                Location = new Point(16, 43),
                Size = new Size(panel.Width - 32, panel.Height - 51),
                Text = "—",
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            panel.Controls.Add(titleLabel);
            panel.Controls.Add(valueLabel);
            return valueLabel;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            BuildNavigationOnce();
            UpdateGreeting();
            LayoutMainControls();
            RefreshCards();

            Wire(pnlCard1, () => OpenSection(() => new PostsForm(), 1, 2));
            Wire(pnlCard2, () => OpenSection(() => new QueueForm(), 1, 2));
            Wire(pnlCard3, () => OpenSection(() => new ScheduleForm(), 1, 2));
            Wire(pnlCard4, () => OpenSection(() => new ReportsForm(), 1, 3));
        }

        private void Wire(Panel p, Action a)
        {
            p.Click += (s, e) => a();
            foreach (Control c in p.Controls) c.Click += (s, e) => a();
        }

        private int ScaleLogical(int value) =>
            (int)Math.Round(value * DeviceDpi / 96.0);

        private void BuildNavigationOnce()
        {
            _sections.Add(("Посты", new[] { 1, 2 }, () => new PostsForm()));
            _sections.Add(("Очередь", new[] { 1, 2 }, () => new QueueForm()));
            _sections.Add(("Заказы", new[] { 1, 2, 3 }, () => new OrdersForm()));
            _sections.Add(("График смен", new[] { 1, 2 }, () => new ScheduleForm()));
            _sections.Add(("Календарь", new[] { 1, 2, 4 }, () => new CalendarForm()));
            _sections.Add(("Монитор", new[] { 1, 2 }, () => new MonitorForm()));
            _sections.Add(("Отчёты", new[] { 1, 3 }, () => new ReportsForm()));
            _sections.Add(("Клиенты", new[] { 1, 3 }, () => new ClientsForm()));
            _sections.Add(("Тарифы", new[] { 1, 3 }, () => new TariffsForm()));
            _sections.Add(("Пользователи", new[] { 1 }, () => new UsersForm()));

            _sectionHeader = new Label
            {
                AutoSize = true,
                Font = new Font(UiTheme.FontFamily, 15F, FontStyle.Bold),
                ForeColor = UiTheme.Ink,
                Text = "Рабочие разделы"
            };
            Controls.Add(_sectionHeader);

            int btnRadius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);

            foreach (var section in _sections)
            {
                if (!Session.InRole(section.Roles)) continue;

                var button = UiTheme.CreateSecondaryButton(section.Title + "\nОткрыть →");
                button.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
                button.TextAlign = ContentAlignment.MiddleCenter;
                button.BackColor = Color.White;
                button.ForeColor = UiTheme.Ink;

                button.MouseEnter += (_, _) =>
                {
                    button.BackColor = Color.FromArgb(247, 248, 250);
                    button.ForeColor = UiTheme.Accent;
                };
                button.MouseLeave += (_, _) =>
                {
                    button.BackColor = Color.White;
                    button.ForeColor = UiTheme.Ink;
                };

                var captured = section;
                button.Click += (_, _) => OpenSection(captured.Create, captured.Roles);
                Controls.Add(button);
                UiTheme.AttachButtonBorder(button, btnRadius, UiTheme.Ink);
                _navButtons.Add(button);
            }

            _footer = new Label
            {
                AutoSize = true,
                Font = new Font(UiTheme.FontFamily, 9F),
                ForeColor = UiTheme.FooterText,
                Text = "Показатели обновляются при открытии главной страницы."
            };
            Controls.Add(_footer);

            _btnLogout = UiTheme.CreateSecondaryButton("Выйти");
            _btnLogout.BackColor = Color.White;
            _btnLogout.ForeColor = UiTheme.Ink;
            _btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnLogout.Click += (s, e) => Close();
            Controls.Add(_btnLogout);
            UiTheme.AttachButtonBorder(_btnLogout, btnRadius, UiTheme.Ink);

            foreach (var b in _navButtons) b.BringToFront();
            _sectionHeader.BringToFront();
            _footer.BringToFront();
            _btnLogout.BringToFront();
        }

        private void LayoutMainControls()
        {
            if (_btnLogout == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);
            int innerWidth = Math.Max((int)Math.Round(280 * dpiScale), ClientSize.Width - 2 * margin);

            // Шапка
            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));

            int btnW = (int)Math.Round(100 * dpiScale);
            int btnH = (int)Math.Round(40 * dpiScale);
            _btnLogout.Size = new Size(btnW, btnH);
            _btnLogout.Location = new Point(ClientSize.Width - margin - btnW, (int)Math.Round(40 * dpiScale));
            UiTheme.RoundCorners(_btnLogout, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));

            // Карточки: 4 / 2 / 1 в ряд
            int gap = (int)Math.Round(20 * dpiScale);
            int cardH = (int)Math.Round(112 * dpiScale);
            int top = (int)Math.Round(150 * dpiScale);

            int columns = innerWidth >= (int)Math.Round(900 * dpiScale) ? 4
                        : innerWidth >= (int)Math.Round(560 * dpiScale) ? 2
                        : 1;
            int rows = (4 + columns - 1) / columns;
            int cardW = (innerWidth - (columns - 1) * gap) / columns;

            for (int i = 0; i < _cards.Length; i++)
            {
                int col = i % columns;
                int row = i / columns;
                var card = _cards[i];
                card.SetBounds(
                    margin + col * (cardW + gap),
                    top + row * (cardH + gap),
                    cardW,
                    cardH);
                UiTheme.RoundCorners(card, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            }

            int cardsBottom = top + rows * cardH + (rows - 1) * gap;

            // Заголовок секции
            if (_sectionHeader != null)
                _sectionHeader.Location = new Point(margin, cardsBottom + (int)Math.Round(20 * dpiScale));

            // Сетка разделов: простой расчёт, без TableLayoutPanel
            int gridTop = (_sectionHeader?.Bottom ?? cardsBottom) + (int)Math.Round(12 * dpiScale);
            int minTile = (int)Math.Round(205 * dpiScale);
            int tileGap = (int)Math.Round(12 * dpiScale);
            int tileCols = Math.Max(1, (innerWidth + tileGap) / (minTile + tileGap));
            tileCols = Math.Min(tileCols, Math.Max(1, _navButtons.Count));

            int tileW = (innerWidth - (tileCols - 1) * tileGap) / tileCols;
            int tileH = (int)Math.Round(100 * dpiScale);

            for (int i = 0; i < _navButtons.Count; i++)
            {
                int col = i % tileCols;
                int row = i / tileCols;
                var b = _navButtons[i];
                b.SetBounds(
                    margin + col * (tileW + tileGap),
                    gridTop + row * (tileH + tileGap),
                    tileW,
                    tileH);
                UiTheme.RoundCorners(b, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            }

            int navRows = _navButtons.Count == 0 ? 0 : (_navButtons.Count + tileCols - 1) / tileCols;
            int gridBottom = gridTop + navRows * tileH + Math.Max(0, navRows - 1) * tileGap;

            if (_footer != null)
                _footer.Location = new Point(margin, gridBottom + (int)Math.Round(14 * dpiScale));

            PositionGreeting();
        }

        private void UpdateGreeting()
        {
            var name = Session.UserName.Trim();
            var firstName = name;
            var separator = name.IndexOf(' ');
            if (separator >= 0) firstName = name.Substring(0, separator);

            var role = Session.RoleName.Trim();
            lblGreet.Text = string.IsNullOrWhiteSpace(role) ||
                            string.Equals(firstName, role, StringComparison.CurrentCultureIgnoreCase)
                ? "Добрый день, " + firstName
                : "Добрый день, " + firstName + " · " + role;

            PositionGreeting();
        }

        private void PositionGreeting()
        {
            if (lblGreet == null || _btnLogout == null) return;

            int textWidth = TextRenderer.MeasureText(lblGreet.Text, lblGreet.Font).Width;
            int gap = ScaleLogical(16);
            int left = _btnLogout.Left - gap - textWidth;
            lblGreet.Location = new Point(Math.Max(ScaleLogical(300), left), ScaleLogical(48));
        }

        private void OpenSection(Func<Form> create, params int[] roles)
        {
            if (roles.Length > 0 && !Session.InRole(roles))
            {
                Ui.Info(this, "Раздел недоступен для роли «" + Session.RoleName + "».");
                return;
            }
            try
            {
                using var f = create();
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Ui.ShowDbError(this, ex);
            }
            finally
            {
                if (!IsDisposed)
                {
                    Activate();
                    RefreshCards();
                }
            }
        }

        public void RefreshCards()
        {
            try
            {
                var busy = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM posts WHERE status='busy'"));
                var total = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM posts"));
                _card1.Text = busy + " из " + total;

                var q = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM queue WHERE status='waiting'"));
                _card2.Text = q + " авто";

                var overdue = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM shifts WHERE user_id IS NULL AND ends_at >= NOW() AND DATE(starts_at) <= CURDATE()"));
                _card3.Text = overdue.ToString();

                var revenue = Db.Scalar(
                    "SELECT COALESCE(SUM(oi.quantity * oi.unit_price), 0) FROM orders o " +
                    "JOIN order_items oi ON oi.order_id = o.order_id " +
                    "WHERE o.status = 'done' AND DATE(o.completed_at) = CURDATE()");
                _card4.Text = Ui.Money(revenue);
            }
            catch (Exception ex)
            {
                _card1.Text = "Нет связи с БД";
                Ui.ShowDbError(this, ex);
            }
        }
    }
}