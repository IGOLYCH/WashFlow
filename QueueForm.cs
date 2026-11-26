using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class QueueForm : ResponsiveForm
    {
        private Panel _list = null!;
        private int _selectedEntryId;
        private int _selectedOrderId;
        private Panel? _selectedPanel;
        private Button _btnHome = null!;

        public QueueForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnRemove, radius, UiTheme.Ink);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            _list = new Panel
            {
                Location = new Point(40, 240),
                Size = new Size(1100, 400),
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = UiTheme.CardBack
            };
            Controls.Add(_list);
            UiTheme.RoundCorners(_list, (int)Math.Round(UiTheme.CardRadius * DeviceDpi / 96.0));

            Load += QueueForm_Load;
            Resize += (_, _) => LayoutQueueControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            lblSubtitle.Font = new Font(UiTheme.FontFamily, 13F);
            lblSubtitle.ForeColor = UiTheme.InkMuted;

            cbLocation.Font = new Font(UiTheme.FontFamily, 13F);
            cbLocation.BackColor = Color.White;
            cbLocation.ForeColor = UiTheme.Ink;
            cbLocation.FlatStyle = FlatStyle.Flat;

            UiTheme.StylePrimaryButton(btnServe);
            UiTheme.StyleSecondaryButton(btnRemove);
        }

        private void LayoutQueueControls()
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

            cbLocation.SetBounds(margin, top + (fieldH - cbLocation.Height) / 2,
                (int)Math.Round(220 * dpiScale), cbLocation.Height);

            int btnY = (int)Math.Round(410 * dpiScale);
            btnServe.SetBounds(margin, btnY, (int)Math.Round(180 * dpiScale), fieldH);
            btnRemove.SetBounds(btnServe.Right + (int)Math.Round(20 * dpiScale), btnY,
                (int)Math.Round(200 * dpiScale), fieldH);

            int listTop = (int)Math.Round(240 * dpiScale);
            int listHeight = Math.Max((int)Math.Round(200 * dpiScale),
                btnY - listTop - (int)Math.Round(20 * dpiScale));
            _list.SetBounds(margin, listTop, ClientSize.Width - 2 * margin, listHeight);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(cbLocation, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnServe, radius);
            UiTheme.RoundCorners(btnRemove, radius);
            UiTheme.RoundCorners(_btnHome, radius);
            UiTheme.RoundCorners(_list, (int)Math.Round(UiTheme.CardRadius * dpiScale));

            // Перестроить строки списка под новую ширину
            if (Visible && _selectedEntryId > 0)
                Reload();
            else if (Visible)
                Reload();
        }

        private void QueueForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2)) return;

            LayoutQueueControls();

            cbLocation.Items.Clear();
            foreach (System.Data.DataRow r in Db.Query("SELECT location_id, name FROM locations ORDER BY name").Rows)
                cbLocation.Items.Add(new ComboItem(Convert.ToInt32(r["location_id"]), "Точка: " + r["name"]));
            if (cbLocation.Items.Count > 0) cbLocation.SelectedIndex = 0;

            cbLocation.SelectedIndexChanged += (s, ev) => Reload();
            btnServe.Click += (s, ev) => Serve();
            btnRemove.Click += (s, ev) => RemoveFromQueue();
            KeyPreview = true;
            KeyDown += (s, ev) => { if (ev.KeyCode == Keys.F5) Reload(); };

            Reload();
        }

        private int LocationId => cbLocation.SelectedItem is ComboItem i ? i.Id : 0;

        private void Reload()
        {
            try
            {
                _selectedEntryId = 0;
                _selectedOrderId = 0;
                _selectedPanel = null;
                _list.Controls.Clear();

                var dt = Db.Query(
                    "SELECT q.queue_entry_id, q.order_id, TIMESTAMPDIFF(MINUTE, q.entered_at, NOW()) AS wait_min, " +
                    "v.registration_number, v.make, v.model " +
                    "FROM queue q JOIN orders o ON o.order_id = q.order_id " +
                    "JOIN vehicles v ON v.vehicle_id = o.vehicle_id " +
                    "WHERE q.status = 'waiting' AND o.location_id = @loc ORDER BY q.entered_at",
                    ("@loc", LocationId));

                float dpiScale = DeviceDpi / 96f;
                int rowH = (int)Math.Round(60 * dpiScale);
                int rowGap = (int)Math.Round(10 * dpiScale);
                int innerW = Math.Max((int)Math.Round(200 * dpiScale), _list.ClientSize.Width - (int)Math.Round(20 * dpiScale));
                int pad = (int)Math.Round(16 * dpiScale);

                int y = rowGap, n = 1;
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var p = new Panel
                    {
                        BackColor = UiTheme.CardBack,
                        BorderStyle = BorderStyle.None,
                        Location = new Point(rowGap, y),
                        Size = new Size(innerW, rowH),
                        Tag = (Convert.ToInt32(r["queue_entry_id"]), Convert.ToInt32(r["order_id"])),
                        Cursor = Cursors.Hand
                    };
                    UiTheme.AttachPanelBorder(p, (int)Math.Round(8 * dpiScale));

                    var l = new Label
                    {
                        Font = new Font(UiTheme.FontFamily, 12F),
                        ForeColor = UiTheme.Ink,
                        Location = new Point(pad, (rowH - 20) / 2),
                        Size = new Size(innerW - 2 * pad, 20),
                        Text = $"{n}. {r["registration_number"]} · {r["make"]} {r["model"]} · ожидает {r["wait_min"]} мин",
                        AutoEllipsis = true
                    };
                    p.Controls.Add(l);
                    p.Click += RowClick;
                    l.Click += (s, e) => RowClick(p, e);
                    _list.Controls.Add(p);
                    y += rowH + rowGap;
                    n++;
                }

                if (n == 1)
                    _list.Controls.Add(new Label
                    {
                        Text = "Очередь пуста.",
                        Font = new Font(UiTheme.FontFamily, 12F),
                        ForeColor = UiTheme.InkFaint,
                        Location = new Point(rowGap, (int)Math.Round(20 * dpiScale)),
                        AutoSize = true
                    });
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void RowClick(object? sender, EventArgs e)
        {
            if (sender is not Panel p || p.Tag is not (int entryId, int orderId)) return;
            if (_selectedPanel != null) _selectedPanel.BackColor = UiTheme.CardBack;
            _selectedPanel = p;
            p.BackColor = Color.FromArgb(237, 244, 255);
            _selectedEntryId = entryId;
            _selectedOrderId = orderId;
        }

        private void Serve()
        {
            if (_selectedEntryId == 0) { Ui.Info(this, "Сначала выберите автомобиль в очереди."); return; }

            var posts = Db.Query(
                "SELECT post_id, post_number, type FROM posts WHERE location_id = @loc AND status = 'available' ORDER BY post_number",
                ("@loc", LocationId));
            var items = new System.Collections.Generic.List<ComboItem>();
            foreach (System.Data.DataRow r in posts.Rows)
                items.Add(new ComboItem(Convert.ToInt32(r["post_id"]),
                    "Пост №" + r["post_number"] + " · " + Ui.PostTypeRu(Convert.ToString(r["type"]) ?? "")));

            var pick = Ui.Pick(this, "Выдать на пост", "Свободный пост", items);
            if (pick == null) return;

            try
            {
                var shiftId = Db.Scalar(
                    "SELECT shift_id FROM shifts WHERE post_id = @p AND starts_at <= NOW() AND ends_at >= NOW() LIMIT 1",
                    ("@p", pick.Id));
                if (shiftId == null)
                    shiftId = Db.Insert(
                        "INSERT INTO shifts (post_id, user_id, starts_at, ends_at) VALUES (@p, NULL, NOW(), DATE_ADD(NOW(), INTERVAL 12 HOUR))",
                        ("@p", pick.Id));

                Db.Exec("UPDATE orders SET shift_id = @s, status = 'in_progress', started_at = NOW() WHERE order_id = @o",
                    ("@s", Convert.ToInt64(shiftId)), ("@o", _selectedOrderId));
                Db.Exec("UPDATE queue SET status = 'serving', called_at = NOW() WHERE queue_entry_id = @q",
                    ("@q", _selectedEntryId));
                Db.Exec("UPDATE posts SET status = 'busy' WHERE post_id = @p", ("@p", pick.Id));

                Reload();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void RemoveFromQueue()
        {
            if (_selectedEntryId == 0) { Ui.Info(this, "Сначала выберите автомобиль в очереди."); return; }
            if (!Ui.Confirm(this, "Убрать автомобиль из очереди? Заказ будет отменён.")) return;
            try
            {
                Db.Exec("UPDATE queue SET status = 'cancelled' WHERE queue_entry_id = @q", ("@q", _selectedEntryId));
                Db.Exec("UPDATE orders SET status = 'cancelled' WHERE order_id = @o", ("@o", _selectedOrderId));
                Reload();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}