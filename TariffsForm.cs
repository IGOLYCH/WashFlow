using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class TariffsForm : ResponsiveForm
    {
        private bool _servicesMode;
        private Button _btnHome = null!;

        public TariffsForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnAdd, radius);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Ui.StyleGrid(dgvTariffs);

            Load += TariffsForm_Load;
            Resize += (_, _) => LayoutTariffsControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            btnTab1.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
            btnTab2.Font = new Font(UiTheme.FontFamily, 13F);
            btnAdd.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.BackColor = UiTheme.Accent;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = UiTheme.AccentHover;
            btnAdd.FlatAppearance.MouseDownBackColor = UiTheme.AccentDown;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.UseVisualStyleBackColor = false;

            dgvTariffs.Font = new Font(UiTheme.FontFamily, 13F);
        }

        private void LayoutTariffsControls()
        {
            if (_btnHome == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int top = (int)Math.Round(150 * dpiScale);
            int btnH = (int)Math.Round(36 * dpiScale);

            btnTab1.SetBounds(margin, top, (int)Math.Round(100 * dpiScale), btnH);
            btnTab2.SetBounds(btnTab1.Right + (int)Math.Round(10 * dpiScale), top, (int)Math.Round(100 * dpiScale), btnH);

            int addW = (int)Math.Round(160 * dpiScale);
            btnAdd.SetBounds(ClientSize.Width - margin - addW, top, addW, btnH);

            int gridTop = top + btnH + (int)Math.Round(34 * dpiScale);
            dgvTariffs.SetBounds(
                margin,
                gridTop,
                ClientSize.Width - 2 * margin,
                Math.Max((int)Math.Round(200 * dpiScale), ClientSize.Height - gridTop - margin));

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(btnTab1, radius);
            UiTheme.RoundCorners(btnTab2, radius);
            UiTheme.RoundCorners(btnAdd, radius);
            UiTheme.RoundCorners(_btnHome, radius);
            UiTheme.RoundCorners(dgvTariffs, (int)Math.Round(UiTheme.CardRadius * dpiScale));
        }

        private void TariffsForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 3)) return;

            LayoutTariffsControls();

            btnTab1.Click += (s, ev) => { _servicesMode = false; Reload(); };
            btnTab2.Click += (s, ev) => { _servicesMode = true; Reload(); };
            btnAdd.Click += (s, ev) => { if (_servicesMode) AddService(); else AddTariff(); };
            dgvTariffs.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) Edit(); };
            dgvTariffs.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { Edit(); ev.Handled = true; } };
            KeyPreview = true;
            KeyDown += (s, ev) => { if (ev.KeyCode == Keys.F5) Reload(); };

            Reload();
        }

        private void Reload()
        {
            StyleTabs();

            try
            {
                if (_servicesMode) LoadServices(); else LoadTariffs();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void StyleTabs()
        {
            if (_servicesMode)
            {
                UiTheme.StyleSecondaryButton(btnTab1);
                btnTab1.ForeColor = UiTheme.Ink;

                btnTab2.BackColor = UiTheme.Accent;
                btnTab2.ForeColor = Color.White;
                btnTab2.FlatStyle = FlatStyle.Flat;
                btnTab2.FlatAppearance.BorderSize = 0;
                btnTab2.FlatAppearance.MouseOverBackColor = UiTheme.AccentHover;
                btnTab2.FlatAppearance.MouseDownBackColor = UiTheme.AccentDown;
                btnTab2.Cursor = Cursors.Hand;
                btnTab2.UseVisualStyleBackColor = false;
            }
            else
            {
                btnTab1.BackColor = UiTheme.Accent;
                btnTab1.ForeColor = Color.White;
                btnTab1.FlatStyle = FlatStyle.Flat;
                btnTab1.FlatAppearance.BorderSize = 0;
                btnTab1.FlatAppearance.MouseOverBackColor = UiTheme.AccentHover;
                btnTab1.FlatAppearance.MouseDownBackColor = UiTheme.AccentDown;
                btnTab1.Cursor = Cursors.Hand;
                btnTab1.UseVisualStyleBackColor = false;

                UiTheme.StyleSecondaryButton(btnTab2);
                btnTab2.ForeColor = UiTheme.Ink;
            }

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.RoundCorners(btnTab1, radius);
            UiTheme.RoundCorners(btnTab2, radius);
        }

        private void LoadTariffs()
        {
            dgvTariffs.Columns.Clear();
            dgvTariffs.Columns.Add("colName", "Название");
            dgvTariffs.Columns.Add("colService", "Услуга");
            dgvTariffs.Columns.Add("colPrice", "Цена");
            dgvTariffs.Columns.Add("colFrom", "Действует с");
            dgvTariffs.Columns.Add("colTo", "Действует по");
            dgvTariffs.Columns.Add("colStatus", "Статус");

            var dt = Db.Query(
                "SELECT t.tariff_id, t.name, t.price, t.valid_from, t.valid_to, s.name AS service " +
                "FROM tariffs t JOIN services s ON s.service_id = t.service_id ORDER BY s.name, t.name");
            dgvTariffs.Rows.Clear();
            foreach (System.Data.DataRow r in dt.Rows)
            {
                bool active = r["valid_to"] == DBNull.Value || Convert.ToDateTime(r["valid_to"]) >= DateTime.Today;
                var i = dgvTariffs.Rows.Add(
                    r["name"], r["service"], Ui.Money(r["price"]),
                    Convert.ToDateTime(r["valid_from"]).ToString("dd.MM.yyyy"),
                    r["valid_to"] == DBNull.Value ? "бессрочно" : Convert.ToDateTime(r["valid_to"]).ToString("dd.MM.yyyy"),
                    active ? "Активен" : "Архив");
                dgvTariffs.Rows[i].Tag = Convert.ToInt32(r["tariff_id"]);
                Ui.Pill(dgvTariffs.Rows[i].Cells[5], active ? "green" : "gray");
            }
        }

        private void LoadServices()
        {
            dgvTariffs.Columns.Clear();
            dgvTariffs.Columns.Add("colName", "Название");
            dgvTariffs.Columns.Add("colKind", "Тип");
            dgvTariffs.Columns.Add("colTariffs", "Тарифов");
            dgvTariffs.Columns.Add("colStatus", "Статус");

            var dt = Db.Query(
                "SELECT s.service_id, s.name, s.kind, s.active, " +
                "(SELECT COUNT(*) FROM tariffs t WHERE t.service_id = s.service_id) AS tc " +
                "FROM services s ORDER BY s.name");
            dgvTariffs.Rows.Clear();
            foreach (System.Data.DataRow r in dt.Rows)
            {
                bool active = Convert.ToInt32(r["active"]) == 1;
                var kindRu = Convert.ToString(r["kind"]) switch
                {
                    "wash" => "Мойка",
                    "dry_cleaning" => "Химчистка",
                    "polish" => "Полировка",
                    "extra" => "Доп. услуга",
                    _ => "—"
                };
                var i = dgvTariffs.Rows.Add(r["name"], kindRu, r["tc"], active ? "Активна" : "Отключена");
                dgvTariffs.Rows[i].Tag = Convert.ToInt32(r["service_id"]);
                Ui.Pill(dgvTariffs.Rows[i].Cells[3], active ? "green" : "gray");
            }
        }

        private void AddTariff()
        {
            var services = new System.Collections.Generic.List<ComboItem>();
            foreach (System.Data.DataRow r in Db.Query("SELECT service_id, name FROM services WHERE active = 1 ORDER BY name").Rows)
                services.Add(new ComboItem(Convert.ToInt32(r["service_id"]), Convert.ToString(r["name"]) ?? ""));

            var cbService = Ui.ComboField(services);
            var txtName = Ui.TextField();
            var numPrice = new NumericUpDown { Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Value = 500 };
            var dtFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            var chkTo = new CheckBox { Text = "Есть дата окончания", AutoSize = true, Font = Ui.Body };
            var dtTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(1), Enabled = false };
            chkTo.CheckedChanged += (s, e) => dtTo.Enabled = chkTo.Checked;

            if (!Ui.FormDialog(this, "Новый тариф",
                ("Услуга", cbService), ("Название тарифа", txtName), ("Цена, ₽", numPrice),
                ("Действует с", dtFrom), ("Окончание", chkTo), ("Действует по", dtTo))) return;

            if (txtName.Text.Trim().Length == 0) { Ui.Error(this, "Укажите название тарифа."); return; }
            try
            {
                Db.Exec("INSERT INTO tariffs (service_id, name, price, valid_from, valid_to) VALUES (@s, @n, @p, @f, @t)",
                    ("@s", ((ComboItem)cbService.SelectedItem).Id),
                    ("@n", txtName.Text.Trim()),
                    ("@p", numPrice.Value),
                    ("@f", dtFrom.Value.Date),
                    ("@t", chkTo.Checked ? dtTo.Value.Date : (object?)null));
                Reload();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void AddService()
        {
            var txtName = Ui.TextField();
            var cbKind = Ui.ComboField(new[]
            {
                new ComboItem(1, "Мойка"),
                new ComboItem(2, "Химчистка"),
                new ComboItem(3, "Полировка"),
                new ComboItem(4, "Доп. услуга")
            });

            if (!Ui.FormDialog(this, "Новая услуга", ("Название", txtName), ("Тип", cbKind))) return;
            if (txtName.Text.Trim().Length == 0) { Ui.Error(this, "Укажите название услуги."); return; }

            var kindEn = ((ComboItem)cbKind.SelectedItem).Id switch
            {
                1 => "wash",
                2 => "dry_cleaning",
                3 => "polish",
                _ => "extra"
            };
            try
            {
                Db.Exec("INSERT INTO services (name, kind) VALUES (@n, @k)",
                    ("@n", txtName.Text.Trim()), ("@k", kindEn));
                Reload();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void Edit()
        {
            if (dgvTariffs.SelectedRows.Count == 0 || dgvTariffs.SelectedRows[0].Tag is not int id) return;

            if (_servicesMode)
            {
                var active = Convert.ToInt32(Db.Scalar("SELECT active FROM services WHERE service_id = @id", ("@id", id))) == 1;
                if (Ui.Confirm(this, active ? "Отключить услугу? Она пропадёт из новых заказов." : "Включить услугу?"))
                {
                    Db.Exec("UPDATE services SET active = @a WHERE service_id = @id", ("@a", active ? 0 : 1), ("@id", id));
                    Reload();
                }
            }
            else
            {
                var dt = Db.Query("SELECT * FROM tariffs WHERE tariff_id = @id", ("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];

                var numPrice = new NumericUpDown { Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Value = Convert.ToDecimal(r["price"]) };
                var chkTo = new CheckBox { Text = "Закрыть тариф (архив)", Checked = r["valid_to"] != DBNull.Value, AutoSize = true, Font = Ui.Body };

                if (!Ui.FormDialog(this, "Тариф: " + r["name"], ("Цена, ₽", numPrice), ("Статус", chkTo))) return;

                Db.Exec("UPDATE tariffs SET price = @p, valid_to = @t WHERE tariff_id = @id",
                    ("@p", numPrice.Value),
                    ("@t", chkTo.Checked ? (r["valid_to"] == DBNull.Value ? DateTime.Today.AddDays(-1) : Convert.ToDateTime(r["valid_to"])) : (object?)null),
                    ("@id", id));
                Reload();
            }
        }
    }
}