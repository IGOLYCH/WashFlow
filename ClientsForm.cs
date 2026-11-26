using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class ClientsForm : ResponsiveForm
    {
        private const string Cue = "Поиск: ФИО, телефон или e-mail";
        private Button _btnHome = null!;

        public ClientsForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            Ui.StyleGrid(dgvClients);

            int btnRadius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnAdd, btnRadius);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, btnRadius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Load += ClientsForm_Load;
            Resize += (_, _) => LayoutClientsControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            UiTheme.StyleField(panelSearch, txtSearch);

            btnAdd.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.BackColor = UiTheme.Accent;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = UiTheme.AccentHover;
            btnAdd.FlatAppearance.MouseDownBackColor = UiTheme.AccentDown;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.UseVisualStyleBackColor = false;

            dgvClients.Font = new Font(UiTheme.FontFamily, 13F);
        }

        private void LayoutClientsControls()
        {
            if (_btnHome == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));

            int top = (int)Math.Round(162 * dpiScale);
            int fieldH = (int)Math.Round(44 * dpiScale);
            int innerPad = (int)Math.Round(12 * dpiScale);

            int addW = (int)Math.Round(200 * dpiScale);
            int addLeft = ClientSize.Width - margin - addW;

            int searchW = Math.Max((int)Math.Round(200 * dpiScale), addLeft - margin - (int)Math.Round(16 * dpiScale));
            panelSearch.SetBounds(margin, top, searchW, fieldH);
            txtSearch.SetBounds(innerPad, (fieldH - txtSearch.Height) / 2, searchW - 2 * innerPad, txtSearch.Height);

            btnAdd.SetBounds(addLeft, top, addW, fieldH);

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int gridTop = top + fieldH + (int)Math.Round(34 * dpiScale);
            dgvClients.SetBounds(
                margin,
                gridTop,
                ClientSize.Width - 2 * margin,
                Math.Max((int)Math.Round(200 * dpiScale), ClientSize.Height - gridTop - margin));

            UiTheme.RoundCorners(panelSearch, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnAdd, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(_btnHome, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(dgvClients, (int)Math.Round(UiTheme.CardRadius * dpiScale));
        }

        private void ClientsForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 3)) return;

            LayoutClientsControls();

            Ui.Placeholder(txtSearch, Cue);
            txtSearch.TextChanged += (s, ev) => Reload();
            btnAdd.Click += (s, ev) => AddClient();
            dgvClients.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) ShowHistory(); };
            dgvClients.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { ShowHistory(); ev.Handled = true; } };
            KeyPreview = true;
            KeyDown += (s, ev) => { if (ev.KeyCode == Keys.F5) Reload(); if (ev.KeyCode == Keys.F2) txtSearch.Focus(); };

            Reload();
        }

        private void Reload()
        {
            try
            {
                var search = Ui.IsPlaceholder(txtSearch, Cue) ? "" : txtSearch.Text.Trim();
                var dt = Db.Query(
                    "SELECT c.customer_id, c.full_name, c.phone, " +
                    "(SELECT COUNT(*) FROM vehicles v WHERE v.customer_id = c.customer_id) AS cars, " +
                    "(SELECT COUNT(*) FROM orders o WHERE o.customer_id = c.customer_id) AS orders_cnt " +
                    "FROM customers c " +
                    "WHERE (@q = '' OR c.full_name LIKE @like OR c.phone LIKE @like) " +
                    "ORDER BY c.full_name",
                    ("@q", search), ("@like", "%" + search + "%"));

                dgvClients.Rows.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var i = dgvClients.Rows.Add(r["full_name"], r["phone"], "—", r["cars"], r["orders_cnt"]);
                    dgvClients.Rows[i].Tag = Convert.ToInt32(r["customer_id"]);
                }
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void AddClient()
        {
            var txtName = Ui.TextField();
            var txtPhone = Ui.TextField("+7");
            var txtReg = Ui.TextField();
            var txtMake = Ui.TextField();
            var txtModel = Ui.TextField();

            if (!Ui.FormDialog(this, "Новый клиент",
                ("ФИО", txtName), ("Телефон", txtPhone),
                ("Госномер авто (необязательно)", txtReg),
                ("Марка", txtMake), ("Модель", txtModel))) return;

            if (txtName.Text.Trim().Length == 0 || txtPhone.Text.Trim().Length < 6)
            {
                Ui.Error(this, "Укажите ФИО и корректный телефон.");
                return;
            }
            try
            {
                var id = Db.Insert("INSERT INTO customers (full_name, phone) VALUES (@n, @p)",
                    ("@n", txtName.Text.Trim()), ("@p", txtPhone.Text.Trim()));
                if (txtReg.Text.Trim().Length > 0)
                    Db.Exec("INSERT INTO vehicles (customer_id, registration_number, make, model) VALUES (@c, @r, @mk, @md)",
                        ("@c", id), ("@r", txtReg.Text.Trim()),
                        ("@mk", txtMake.Text.Trim()), ("@md", txtModel.Text.Trim()));
                Reload();
            }
            catch (Exception ex) when (ex.Message.Contains("Duplicate"))
            {
                Ui.Error(this, "Клиент с таким телефоном или авто с таким госномером уже есть.");
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void ShowHistory()
        {
            if (dgvClients.SelectedRows.Count == 0 || dgvClients.SelectedRows[0].Tag is not int id) return;
            try
            {
                var dt = Db.Query(
                    "SELECT o.order_id, o.status, o.created_at, fn_order_total(o.order_id) AS total, " +
                    "v.registration_number, v.make, v.model " +
                    "FROM orders o JOIN vehicles v ON v.vehicle_id = o.vehicle_id " +
                    "WHERE o.customer_id = @c ORDER BY o.order_id DESC LIMIT 20",
                    ("@c", id));

                var sb = new StringBuilder("История визитов клиента:\n\n");
                if (dt.Rows.Count == 0) sb.AppendLine("Заказов пока нет.");
                foreach (System.Data.DataRow r in dt.Rows)
                    sb.AppendLine($"№{r["order_id"]} · {Convert.ToDateTime(r["created_at"]):dd.MM.yyyy} · " +
                                  $"{r["make"]} {r["model"]} ({r["registration_number"]}) · " +
                                  $"{Ui.Money(r["total"])} · {Ui.OrderStatusRu(Convert.ToString(r["status"]) ?? "")}");
                Ui.Info(this, sb.ToString());
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}