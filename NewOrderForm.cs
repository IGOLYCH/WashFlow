using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    /// <summary>Диалог создания заказа: клиент, авто, точка, услуги.</summary>
    public class NewOrderForm : Form
    {
        private readonly ComboBox _cbCustomer = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cbVehicle = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cbLocation = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckedListBox _lstTariffs = new() { CheckOnClick = true };
        private readonly Label _lblSum = new();

        private Button _btnOk = null!;
        private Button _btnCancel = null!;

        public NewOrderForm()
        {
            Text = "Новый заказ";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 600);
            MinimumSize = new Size(420, 560);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScroll = true;
            BackColor = UiTheme.WindowBack;
            MaximizeBox = true;
            MinimizeBox = false;

            BuildUi();
            ApplyTheme();

            _cbCustomer.SelectedIndexChanged += (s, e) => LoadVehicles();
            _lstTariffs.ItemCheck += (s, e) => BeginInvoke(new Action(UpdateSum));

            Load += (s, e) => LoadData();
            Resize += (_, _) => LayoutDialog();
        }

        private void BuildUi()
        {
            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);

            _btnOk = UiTheme.CreatePrimaryButton("Создать и в очередь");
            _btnOk.Click += OkClick;

            _btnCancel = UiTheme.CreateSecondaryButton("Отмена");
            _btnCancel.DialogResult = DialogResult.Cancel;
            UiTheme.AttachButtonBorder(_btnCancel, radius, UiTheme.Ink);

            _lblSum.Font = new Font(UiTheme.FontFamily, 13F, FontStyle.Bold);
            _lblSum.ForeColor = UiTheme.Ink;

            _cbCustomer.Font = new Font(UiTheme.FontFamily, 11F);
            _cbVehicle.Font = new Font(UiTheme.FontFamily, 11F);
            _cbLocation.Font = new Font(UiTheme.FontFamily, 11F);
            _lstTariffs.Font = new Font(UiTheme.FontFamily, 11F);
            _lstTariffs.BorderStyle = BorderStyle.None;
            _lstTariffs.BackColor = Color.White;

            Controls.AddRange(new Control[]
            {
                _cbCustomer, _cbVehicle, _cbLocation, _lstTariffs, _lblSum, _btnOk, _btnCancel
            });

            AcceptButton = _btnOk;
            CancelButton = _btnCancel;
        }

        private void ApplyTheme()
        {
            foreach (Control c in Controls)
            {
                if (c is Label lbl)
                {
                    lbl.Font = new Font(UiTheme.FontFamily, 10F);
                    lbl.ForeColor = UiTheme.InkMuted;
                }
            }
        }

        private void LayoutDialog()
        {
            if (_btnOk == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(24 * dpiScale);
            int innerWidth = Math.Max((int)Math.Round(260 * dpiScale), ClientSize.Width - 2 * margin);

            // Заголовки полей создаём/пересоздаём только при первом проходе,
            // дальше двигаем существующие.
            EnsureFieldLabels();

            int y = margin;
            int labelH = (int)Math.Round(20 * dpiScale);
            int fieldH = (int)Math.Round(30 * dpiScale);

            void PlaceField(Label label, Control field)
            {
                label.SetBounds(margin, y, innerWidth, labelH);
                y += labelH + (int)Math.Round(2 * dpiScale);
                field.SetBounds(margin, y, innerWidth, field.Height > 0 ? field.Height : fieldH);
                y += field.Height + (int)Math.Round(12 * dpiScale);
            }

            PlaceField(_lblCustomer, _cbCustomer);
            PlaceField(_lblVehicle, _cbVehicle);
            PlaceField(_lblLocation, _cbLocation);

            _lblServices.SetBounds(margin, y, innerWidth, labelH);
            y += labelH + (int)Math.Round(2 * dpiScale);

            int listHeight = Math.Max((int)Math.Round(160 * dpiScale), ClientSize.Height - y - (int)Math.Round(120 * dpiScale));
            _lstTariffs.SetBounds(margin, y, innerWidth, listHeight);
            y += listHeight + (int)Math.Round(12 * dpiScale);

            _lblSum.SetBounds(margin, y, innerWidth, (int)Math.Round(24 * dpiScale));
            y += (int)Math.Round(36 * dpiScale);

            int okW = (int)Math.Round(innerWidth * 0.6);
            int cancelW = innerWidth - okW - (int)Math.Round(12 * dpiScale);
            _btnOk.SetBounds(margin, y, okW, (int)Math.Round(44 * dpiScale));
            _btnCancel.SetBounds(margin + okW + (int)Math.Round(12 * dpiScale), y, cancelW, (int)Math.Round(44 * dpiScale));

            // Скругления
            UiTheme.RoundCorners(_btnOk, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(_btnCancel, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
        }

        private Label _lblCustomer = null!, _lblVehicle = null!, _lblLocation = null!, _lblServices = null!;
        private bool _labelsCreated;

        private void EnsureFieldLabels()
        {
            if (_labelsCreated) return;
            _labelsCreated = true;

            _lblCustomer = AddFieldLabel("Клиент");
            _lblVehicle = AddFieldLabel("Автомобиль");
            _lblLocation = AddFieldLabel("Точка");
            _lblServices = AddFieldLabel("Услуги (по действующим тарифам)");
        }

        private Label AddFieldLabel(string text)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font(UiTheme.FontFamily, 10F),
                ForeColor = UiTheme.InkMuted,
                AutoSize = false
            };
            Controls.Add(lbl);
            lbl.BringToFront();
            return lbl;
        }

        private void LoadData()
        {
            try
            {
                foreach (System.Data.DataRow r in Db.Query("SELECT customer_id, full_name, phone FROM customers ORDER BY full_name").Rows)
                    _cbCustomer.Items.Add(new ComboItem(Convert.ToInt32(r["customer_id"]),
                        r["full_name"] + " · " + r["phone"]));
                if (_cbCustomer.Items.Count > 0) _cbCustomer.SelectedIndex = 0;

                foreach (System.Data.DataRow r in Db.Query("SELECT location_id, name FROM locations ORDER BY name").Rows)
                    _cbLocation.Items.Add(new ComboItem(Convert.ToInt32(r["location_id"]), Convert.ToString(r["name"]) ?? ""));
                if (_cbLocation.Items.Count > 0) _cbLocation.SelectedIndex = 0;

                foreach (System.Data.DataRow r in Db.Query(
                    "SELECT t.tariff_id, t.name, t.price FROM tariffs t " +
                    "JOIN services s ON s.service_id = t.service_id " +
                    "WHERE s.active = 1 AND t.valid_from <= CURDATE() AND (t.valid_to IS NULL OR t.valid_to >= CURDATE()) " +
                    "ORDER BY t.name").Rows)
                    _lstTariffs.Items.Add(new ComboItem(Convert.ToInt32(r["tariff_id"]),
                        r["name"] + " — " + Ui.Money(r["price"])));

                LoadVehicles();
                UpdateSum();
                LayoutDialog();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void LoadVehicles()
        {
            _cbVehicle.Items.Clear();
            if (_cbCustomer.SelectedItem is not ComboItem c) return;
            try
            {
                foreach (System.Data.DataRow r in Db.Query(
                    "SELECT vehicle_id, registration_number, make, model FROM vehicles WHERE customer_id = @c ORDER BY registration_number",
                    ("@c", c.Id)).Rows)
                    _cbVehicle.Items.Add(new ComboItem(Convert.ToInt32(r["vehicle_id"]),
                        r["registration_number"] + " · " + r["make"] + " " + r["model"]));
                if (_cbVehicle.Items.Count > 0) _cbVehicle.SelectedIndex = 0;
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void UpdateSum()
        {
            decimal sum = 0;
            foreach (var item in _lstTariffs.CheckedItems)
                if (item is ComboItem ci)
                {
                    var price = Db.Scalar("SELECT price FROM tariffs WHERE tariff_id = @t", ("@t", ci.Id));
                    if (price != null) sum += Convert.ToDecimal(price);
                }
            _lblSum.Text = "Итого: " + Ui.Money(sum);
        }

        private void OkClick(object? sender, EventArgs e)
        {
            if (_cbCustomer.SelectedItem is not ComboItem customer) { Ui.Info(this, "Выберите клиента."); return; }
            if (_cbVehicle.SelectedItem is not ComboItem vehicle) { Ui.Info(this, "У клиента нет автомобиля. Добавьте авто в разделе «Клиенты»."); return; }
            if (_cbLocation.SelectedItem is not ComboItem location) { Ui.Info(this, "Выберите точку."); return; }
            if (_lstTariffs.CheckedItems.Count == 0) { Ui.Info(this, "Выберите хотя бы одну услугу."); return; }

            try
            {
                var orderId = Db.Insert(
                    "INSERT INTO orders (customer_id, vehicle_id, location_id, status) VALUES (@c, @v, @l, 'queued')",
                    ("@c", customer.Id), ("@v", vehicle.Id), ("@l", location.Id));

                foreach (var item in _lstTariffs.CheckedItems)
                    if (item is ComboItem ci)
                        Db.Exec(
                            "INSERT INTO order_items (order_id, tariff_id, quantity, unit_price) " +
                            "SELECT @o, t.tariff_id, 1, t.price FROM tariffs t WHERE t.tariff_id = @t",
                            ("@o", orderId), ("@t", ci.Id));

                Db.Exec("INSERT INTO queue (order_id, status) VALUES (@o, 'waiting')", ("@o", orderId));

                Ui.Info(this, "Заказ №" + orderId + " создан и поставлен в очередь.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}