using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class OrderCardForm : ResponsiveForm
    {
        private readonly int _orderId;
        private string _statusEn = "created";
        private Button _btnHome = null!;

        public OrderCardForm(int orderId)
        {
            _orderId = orderId;
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnChange, radius, UiTheme.Ink);
            UiTheme.AttachButtonBorder(btnProtocol, radius, UiTheme.Ink);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Load += OrderCardForm_Load;
            Resize += (_, _) => LayoutOrderCardControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            lblSubtitle.Font = new Font(UiTheme.FontFamily, 14F);
            lblSubtitle.ForeColor = UiTheme.InkMuted;

            foreach (var l in new[] { lblL1, lblL2, lblL3, lblL4 })
            {
                l.Font = new Font(UiTheme.FontFamily, 13F);
                l.ForeColor = UiTheme.InkMuted;
            }

            UiTheme.StyleField(panelLoc, txtLoc);
            UiTheme.StyleField(panelPost, txtPost);
            UiTheme.StyleField(panelSum, txtSum);

            cbStatus.Font = new Font(UiTheme.FontFamily, 13F);
            cbStatus.BackColor = Color.White;
            cbStatus.ForeColor = UiTheme.Ink;
            cbStatus.FlatStyle = FlatStyle.Flat;

            UiTheme.StylePrimaryButton(btnAssign);
            UiTheme.StyleSecondaryButton(btnChange);
            UiTheme.StyleSecondaryButton(btnProtocol);
        }

        private void LayoutOrderCardControls()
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

            int fieldH = (int)Math.Round(44 * dpiScale);
            int colGap = (int)Math.Round(20 * dpiScale);
            int labelH = (int)Math.Round(20 * dpiScale);
            int fieldW = (int)Math.Round(260 * dpiScale);

            int y = (int)Math.Round(180 * dpiScale);

            lblL1.Location = new Point(margin, y);
            lblL2.Location = new Point(margin + fieldW + colGap, y);
            panelLoc.SetBounds(margin, y + labelH + (int)Math.Round(5 * dpiScale), fieldW, fieldH);
            panelPost.SetBounds(margin + fieldW + colGap, y + labelH + (int)Math.Round(5 * dpiScale), fieldW, fieldH);

            y += labelH + fieldH + (int)Math.Round(45 * dpiScale);

            lblL3.Location = new Point(margin, y);
            lblL4.Location = new Point(margin + fieldW + colGap, y);
            panelSum.SetBounds(margin, y + labelH + (int)Math.Round(5 * dpiScale), fieldW, fieldH);
            cbStatus.SetBounds(margin + fieldW + colGap, y + labelH + (int)Math.Round(5 * dpiScale), fieldW, fieldH);

            y += labelH + fieldH + (int)Math.Round(45 * dpiScale);

            int assignW = (int)Math.Round(220 * dpiScale);
            int changeW = (int)Math.Round(180 * dpiScale);
            int protocolW = (int)Math.Round(180 * dpiScale);
            int gap = (int)Math.Round(12 * dpiScale);

            btnAssign.SetBounds(margin, y, assignW, fieldH);
            btnChange.SetBounds(btnAssign.Right + gap, y, changeW, fieldH);
            btnProtocol.SetBounds(btnChange.Right + gap, y, protocolW, fieldH);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(panelLoc, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(panelPost, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(panelSum, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnAssign, radius);
            UiTheme.RoundCorners(btnChange, radius);
            UiTheme.RoundCorners(btnProtocol, radius);
            UiTheme.RoundCorners(_btnHome, radius);
            UiTheme.RoundCorners(cbStatus, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
        }

        private void OrderCardForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2, 3)) return;

            LayoutOrderCardControls();

            txtLoc.ReadOnly = true;
            txtPost.ReadOnly = true;
            txtSum.ReadOnly = true;

            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new object[] { "Создан", "В очереди", "В работе", "Завершён", "Отменён" });

            btnAssign.Click += (s, ev) => AssignOperator();
            btnChange.Click += (s, ev) => ChangeStatus();
            btnProtocol.Click += (s, ev) => ShowProtocol();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var dt = Db.Query(
                    "SELECT o.*, l.name AS loc, v.make, v.model, v.registration_number, p.post_number, " +
                    "fn_order_total(o.order_id) AS total " +
                    "FROM orders o JOIN locations l ON l.location_id = o.location_id " +
                    "JOIN vehicles v ON v.vehicle_id = o.vehicle_id " +
                    "LEFT JOIN shifts sh ON sh.shift_id = o.shift_id " +
                    "LEFT JOIN posts p ON p.post_id = sh.post_id " +
                    "WHERE o.order_id = @id", ("@id", _orderId));
                if (dt.Rows.Count == 0) { Ui.Error(this, "Заказ не найден."); Close(); return; }
                var r = dt.Rows[0];

                lblTitle.Text = "Заказ №" + _orderId;
                lblSubtitle.Text = r["make"] + " " + r["model"] + " · " + r["registration_number"];
                txtLoc.Text = Convert.ToString(r["loc"]);
                txtPost.Text = r["post_number"] == DBNull.Value ? "—" : "№" + r["post_number"];
                txtSum.Text = Ui.Money(r["total"]);

                _statusEn = Convert.ToString(r["status"]) ?? "created";
                var idx = cbStatus.Items.IndexOf(Ui.OrderStatusRu(_statusEn));
                cbStatus.SelectedIndex = idx >= 0 ? idx : 0;
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void AssignOperator()
        {
            try
            {
                var shiftId = Db.Scalar("SELECT shift_id FROM orders WHERE order_id = @id", ("@id", _orderId));
                if (shiftId == null || shiftId == DBNull.Value)
                {
                    Ui.Info(this, "Заказ ещё не выдан на пост. Сначала выдайте его через раздел «Очередь».");
                    return;
                }
                var users = Db.Query(
                    "SELECT user_id, full_name FROM users WHERE role_id = 4 AND active = 1 ORDER BY full_name");
                var items = new System.Collections.Generic.List<ComboItem>();
                foreach (System.Data.DataRow r in users.Rows)
                    items.Add(new ComboItem(Convert.ToInt32(r["user_id"]), Convert.ToString(r["full_name"]) ?? ""));

                var pick = Ui.Pick(this, "Назначить оператора", "Оператор", items);
                if (pick == null) return;

                Db.Exec("UPDATE shifts SET user_id = @u WHERE shift_id = @s", ("@u", pick.Id), ("@s", Convert.ToInt64(shiftId)));
                Ui.Info(this, "Оператор назначен: " + pick.Text);
                LoadData();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void ChangeStatus()
        {
            var target = Ui.OrderStatusEn(cbStatus.SelectedItem?.ToString() ?? "");
            if (target == _statusEn) { Ui.Info(this, "Статус не изменился."); return; }

            var ok = (_statusEn, target) switch
            {
                ("created", "queued") => true,
                ("created", "cancelled") => true,
                ("queued", "in_progress") => true,
                ("queued", "cancelled") => true,
                ("in_progress", "done") => true,
                ("in_progress", "cancelled") => true,
                _ => false
            };
            if (!ok)
            {
                Ui.Error(this, $"Переход «{Ui.OrderStatusRu(_statusEn)}» → «{cbStatus.SelectedItem}» недопустим.");
                return;
            }

            string? reason = null;
            if (target == "cancelled")
            {
                reason = Ui.AskText(this, "Отмена заказа", "Причина отмены");
                if (reason == null) return;
            }

            try
            {
                if (target == "queued")
                {
                    Db.Exec("UPDATE orders SET status = 'queued' WHERE order_id = @id", ("@id", _orderId));
                    var q = Db.Scalar("SELECT COUNT(*) FROM queue WHERE order_id = @id AND status = 'waiting'", ("@id", _orderId));
                    if (Convert.ToInt32(q) == 0)
                        Db.Exec("INSERT INTO queue (order_id, status) VALUES (@id, 'waiting')", ("@id", _orderId));
                }
                else if (target == "in_progress")
                {
                    var shiftId = Db.Scalar("SELECT shift_id FROM orders WHERE order_id = @id", ("@id", _orderId));
                    if (shiftId == null || shiftId == DBNull.Value)
                    {
                        Ui.Info(this, "Заказ ещё не выдан на пост. Сначала выдайте его через раздел «Очередь».");
                        return;
                    }
                    Db.Exec("UPDATE orders SET status = 'in_progress', started_at = NOW() WHERE order_id = @id", ("@id", _orderId));
                    Db.Exec("UPDATE queue SET status = 'serving', called_at = COALESCE(called_at, NOW()) WHERE order_id = @id AND status IN ('waiting','called')", ("@id", _orderId));
                }
                else if (target == "done")
                {
                    Db.Exec("UPDATE orders SET status = 'done', completed_at = NOW() WHERE order_id = @id", ("@id", _orderId));
                    Db.Exec("UPDATE queue SET status = 'done' WHERE order_id = @id AND status IN ('waiting','called','serving')", ("@id", _orderId));
                    var postId = Db.Scalar(
                        "SELECT sh.post_id FROM orders o JOIN shifts sh ON sh.shift_id = o.shift_id WHERE o.order_id = @id",
                        ("@id", _orderId));
                    if (postId != null && postId != DBNull.Value)
                        Db.Exec("UPDATE posts SET status = 'available' WHERE post_id = @p", ("@p", Convert.ToInt64(postId)));
                }
                else if (target == "cancelled")
                {
                    Db.Exec("UPDATE orders SET status = 'cancelled' WHERE order_id = @id", ("@id", _orderId));
                    Db.Exec("UPDATE queue SET status = 'cancelled' WHERE order_id = @id AND status IN ('waiting','called','serving')", ("@id", _orderId));
                    var postId = Db.Scalar(
                        "SELECT sh.post_id FROM orders o JOIN shifts sh ON sh.shift_id = o.shift_id WHERE o.order_id = @id",
                        ("@id", _orderId));
                    if (postId != null && postId != DBNull.Value)
                        Db.Exec("UPDATE posts SET status = 'available' WHERE post_id = @p AND status = 'busy'", ("@p", Convert.ToInt64(postId)));
                }

                Ui.Info(this, "Статус изменён: " + cbStatus.SelectedItem + (reason != null ? "\nПричина: " + reason : ""));
                LoadData();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void ShowProtocol()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("ПРОТОКОЛ ОБСЛУЖИВАНИЯ · Заказ №" + _orderId);
                sb.AppendLine(new string('—', 40));

                var items = Db.Query(
                    "SELECT s.name, oi.quantity, oi.unit_price FROM order_items oi " +
                    "JOIN tariffs t ON t.tariff_id = oi.tariff_id JOIN services s ON s.service_id = t.service_id " +
                    "WHERE oi.order_id = @id", ("@id", _orderId));
                foreach (System.Data.DataRow r in items.Rows)
                    sb.AppendLine($"• {r["name"]} × {r["quantity"]} — {Ui.Money(r["unit_price"])}");

                var total = Db.Scalar("SELECT fn_order_total(@id)", ("@id", _orderId));
                sb.AppendLine(new string('—', 40));
                sb.AppendLine("Итого: " + Ui.Money(total));

                var times = Db.Query("SELECT created_at, started_at, completed_at FROM orders WHERE order_id = @id", ("@id", _orderId));
                var t0 = times.Rows[0];
                sb.AppendLine();
                sb.AppendLine("Создан:    " + Convert.ToDateTime(t0["created_at"]).ToString("dd.MM.yyyy HH:mm"));
                sb.AppendLine("Начат:     " + (t0["started_at"] == DBNull.Value ? "—" : Convert.ToDateTime(t0["started_at"]).ToString("dd.MM.yyyy HH:mm")));
                sb.AppendLine("Завершён:  " + (t0["completed_at"] == DBNull.Value ? "—" : Convert.ToDateTime(t0["completed_at"]).ToString("dd.MM.yyyy HH:mm")));
                sb.AppendLine("Статус:    " + Ui.OrderStatusRu(_statusEn));

                Ui.Info(this, sb.ToString());
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}