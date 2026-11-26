using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class OrdersForm : ResponsiveForm
    {
        private const string Cue = "Поиск: номер заказа или госномер";
        private const int PageSize = 10;
        private int _page;
        private int _total;
        private Label _lblFooter = null!;
        private Button _btnPrev = null!, _btnNext = null!, _btnHome = null!;

        public OrdersForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            Ui.StyleGrid(dgvOrders);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnAdd, radius);

            _lblFooter = new Label
            {
                Font = new Font(UiTheme.FontFamily, 9F),
                ForeColor = UiTheme.FooterText,
                Location = new Point(40, 676),
                Size = new Size(700, 20)
            };

            _btnPrev = UiTheme.CreateSecondaryButton("←");
            _btnNext = UiTheme.CreateSecondaryButton("→");
            _btnPrev.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _btnPrev.Click += (s, e) => { if (_page > 0) { _page--; Reload(); } };
            _btnNext.Click += (s, e) => { if ((_page + 1) * PageSize < _total) { _page++; Reload(); } };
            UiTheme.AttachButtonBorder(_btnPrev, radius, UiTheme.Ink);
            UiTheme.AttachButtonBorder(_btnNext, radius, UiTheme.Ink);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);

            Controls.Add(_lblFooter);
            Controls.Add(_btnPrev);
            Controls.Add(_btnNext);
            Controls.Add(_btnHome);

            Load += OrdersForm_Load;
            Resize += (_, _) => LayoutOrdersControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            lblSubtitle.Font = new Font(UiTheme.FontFamily, 13F);
            lblSubtitle.ForeColor = UiTheme.InkMuted;

            UiTheme.StyleField(panelSearch, txtSearch);

            cbStatus.Font = new Font(UiTheme.FontFamily, 13F);
            cbStatus.BackColor = Color.White;
            cbStatus.ForeColor = UiTheme.Ink;
            cbStatus.FlatStyle = FlatStyle.Flat;

            cbDate.Font = new Font(UiTheme.FontFamily, 13F);
            cbDate.BackColor = Color.White;
            cbDate.ForeColor = UiTheme.Ink;
            cbDate.FlatStyle = FlatStyle.Flat;

            btnAdd.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.BackColor = UiTheme.Accent;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = UiTheme.AccentHover;
            btnAdd.FlatAppearance.MouseDownBackColor = UiTheme.AccentDown;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.UseVisualStyleBackColor = false;

            dgvOrders.Font = new Font(UiTheme.FontFamily, 13F);
        }

        private void LayoutOrdersControls()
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

            int top = (int)Math.Round(180 * dpiScale);
            int fieldH = (int)Math.Round(44 * dpiScale);
            int gap = (int)Math.Round(20 * dpiScale);
            int innerPad = (int)Math.Round(12 * dpiScale);

            int addW = (int)Math.Round(160 * dpiScale);
            int addLeft = ClientSize.Width - margin - addW;

            int cbStatusW = (int)Math.Round(160 * dpiScale);
            int cbDateW = (int)Math.Round(180 * dpiScale);

            int searchW = Math.Max((int)Math.Round(200 * dpiScale),
                addLeft - margin - (cbStatusW + cbDateW + 2 * gap + (int)Math.Round(16 * dpiScale)));

            panelSearch.SetBounds(margin, top, searchW, fieldH);
            txtSearch.SetBounds(innerPad, (fieldH - txtSearch.Height) / 2, searchW - 2 * innerPad, txtSearch.Height);

            cbStatus.SetBounds(panelSearch.Right + gap, top + (fieldH - cbStatus.Height) / 2, cbStatusW, cbStatus.Height);
            cbDate.SetBounds(cbStatus.Right + gap, top + (fieldH - cbDate.Height) / 2, cbDateW, cbDate.Height);

            btnAdd.SetBounds(addLeft, top, addW, fieldH);

            int footerH = (int)Math.Round(40 * dpiScale);
            int gridTop = top + fieldH + (int)Math.Round(20 * dpiScale);
            int gridHeight = Math.Max((int)Math.Round(200 * dpiScale),
                ClientSize.Height - gridTop - margin - footerH);

            dgvOrders.SetBounds(margin, gridTop, ClientSize.Width - 2 * margin, gridHeight);

            int navBtnW = (int)Math.Round(46 * dpiScale);
            int navBtnH = (int)Math.Round(32 * dpiScale);
            int navGap = (int)Math.Round(8 * dpiScale);
            int navY = dgvOrders.Bottom + (int)Math.Round(8 * dpiScale);

            _btnNext.SetBounds(ClientSize.Width - margin - navBtnW, navY, navBtnW, navBtnH);
            _btnPrev.SetBounds(_btnNext.Left - navGap - navBtnW, navY, navBtnW, navBtnH);

            _lblFooter.SetBounds(margin, navY + (navBtnH - _lblFooter.Height) / 2,
                Math.Max((int)Math.Round(200 * dpiScale), _btnPrev.Left - margin - (int)Math.Round(16 * dpiScale)),
                _lblFooter.Height);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(panelSearch, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(cbStatus, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(cbDate, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnAdd, radius);
            UiTheme.RoundCorners(_btnPrev, radius);
            UiTheme.RoundCorners(_btnNext, radius);
            UiTheme.RoundCorners(_btnHome, radius);
            UiTheme.RoundCorners(dgvOrders, (int)Math.Round(UiTheme.CardRadius * dpiScale));
        }

        private void OrdersForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2, 3)) return;

            LayoutOrdersControls();

            Ui.Placeholder(txtSearch, Cue);

            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new object[] { "Статус: Все", "Создан", "В очереди", "В работе", "Завершён", "Отменён" });
            cbStatus.SelectedIndex = 0;

            cbDate.Items.Clear();
            cbDate.Items.AddRange(new object[] { "Дата: Сегодня", "Дата: Вчера", "Дата: Неделя", "Дата: Месяц", "Дата: Всё время" });
            cbDate.SelectedIndex = 0;

            txtSearch.TextChanged += (s, ev) => { _page = 0; Reload(); };
            cbStatus.SelectedIndexChanged += (s, ev) => { _page = 0; Reload(); };
            cbDate.SelectedIndexChanged += (s, ev) => { _page = 0; Reload(); };
            btnAdd.Click += (s, ev) => CreateOrder();

            dgvOrders.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) OpenCard(); };
            dgvOrders.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { OpenCard(); ev.Handled = true; } };
            KeyPreview = true;
            KeyDown += (s, ev) => { if (ev.KeyCode == Keys.F5) Reload(); if (ev.KeyCode == Keys.F2) txtSearch.Focus(); };

            Reload();
        }

        private void Reload()
        {
            try
            {
                var search = Ui.IsPlaceholder(txtSearch, Cue) ? "" : txtSearch.Text.Trim();
                var where = " WHERE 1=1";
                var ps = new System.Collections.Generic.List<(string, object?)>();

                if (cbStatus.SelectedIndex > 0)
                {
                    where += " AND o.status = @st";
                    ps.Add(("@st", Ui.OrderStatusEn(cbStatus.SelectedItem?.ToString() ?? "")));
                }
                switch (cbDate.SelectedIndex)
                {
                    case 0: where += " AND DATE(o.created_at) = CURDATE()"; break;
                    case 1: where += " AND DATE(o.created_at) = CURDATE() - INTERVAL 1 DAY"; break;
                    case 2: where += " AND o.created_at >= CURDATE() - INTERVAL 7 DAY"; break;
                    case 3: where += " AND o.created_at >= CURDATE() - INTERVAL 30 DAY"; break;
                }
                if (search.Length > 0)
                {
                    where += " AND (CAST(o.order_id AS CHAR) LIKE @q OR v.registration_number LIKE @q)";
                    ps.Add(("@q", "%" + search + "%"));
                }

                const string from =
                    " FROM orders o JOIN vehicles v ON v.vehicle_id = o.vehicle_id " +
                    " LEFT JOIN shifts sh ON sh.shift_id = o.shift_id " +
                    " LEFT JOIN posts p ON p.post_id = sh.post_id " +
                    " LEFT JOIN users u ON u.user_id = sh.user_id";

                _total = Convert.ToInt32(Db.Scalar("SELECT COUNT(*)" + from + where, ps.ToArray()));

                ps.Add(("@lim", PageSize));
                ps.Add(("@off", _page * PageSize));
                var dt = Db.Query(
                    "SELECT o.order_id, v.make, v.model, v.registration_number, p.post_number, u.full_name AS op, " +
                    "o.status, fn_order_total(o.order_id) AS total, " +
                    "(SELECT GROUP_CONCAT(s2.name SEPARATOR ' + ') FROM order_items oi " +
                    " JOIN tariffs t ON t.tariff_id = oi.tariff_id JOIN services s2 ON s2.service_id = t.service_id " +
                    " WHERE oi.order_id = o.order_id) AS services" + from + where +
                    " ORDER BY o.order_id DESC LIMIT @lim OFFSET @off", ps.ToArray());

                dgvOrders.Rows.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var i = dgvOrders.Rows.Add(
                        "№" + r["order_id"],
                        r["make"] + " " + r["model"] + " · " + r["registration_number"],
                        r["services"] == DBNull.Value ? "—" : Convert.ToString(r["services"]),
                        r["post_number"] == DBNull.Value ? "—" : "№" + r["post_number"],
                        r["op"] == DBNull.Value ? "—" : Convert.ToString(r["op"]),
                        Ui.Money(r["total"]),
                        Ui.OrderStatusRu(Convert.ToString(r["status"]) ?? ""));
                    dgvOrders.Rows[i].Tag = Convert.ToInt32(r["order_id"]);
                    Ui.Pill(dgvOrders.Rows[i].Cells[6], Ui.OrderStatusPill(Convert.ToString(r["status"]) ?? ""));
                }

                int fromN = _total == 0 ? 0 : _page * PageSize + 1;
                int toN = Math.Min(_total, (_page + 1) * PageSize);
                _lblFooter.Text = $"Показано {fromN}–{toN} из {_total}   ·   F5 — обновить, Enter — карточка";
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void OpenCard()
        {
            if (dgvOrders.SelectedRows.Count == 0 || dgvOrders.SelectedRows[0].Tag is not int id) return;
            using var f = new OrderCardForm(id);
            f.ShowDialog(this);
            Reload();
        }

        private void CreateOrder()
        {
            using var f = new NewOrderForm();
            if (f.ShowDialog(this) == DialogResult.OK) Reload();
        }
    }
}