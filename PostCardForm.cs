using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class PostCardForm : ResponsiveForm
    {
        private readonly int _postId;
        private int? _openShiftId;
        private Button _btnHome = null!;

        public PostCardForm(int postId)
        {
            _postId = postId;
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnEnd, radius, UiTheme.Ink);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Load += PostCardForm_Load;
            Resize += (_, _) => LayoutPostCardControls();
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

            lblHistTitle.Font = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            lblHistTitle.ForeColor = UiTheme.Ink;

            lblHist1.Font = new Font(UiTheme.FontFamily, 14F);
            lblHist1.ForeColor = UiTheme.InkMuted;
            lblHist2.Font = new Font(UiTheme.FontFamily, 14F);
            lblHist2.ForeColor = UiTheme.InkMuted;

            UiTheme.StyleField(panelType, txtType);
            UiTheme.StyleField(panelOperator, txtOperator);
            UiTheme.StyleField(panelShift, txtShift);

            cbStatus.Font = new Font(UiTheme.FontFamily, 13F);
            cbStatus.BackColor = Color.White;
            cbStatus.ForeColor = UiTheme.Ink;
            cbStatus.FlatStyle = FlatStyle.Flat;

            UiTheme.StylePrimaryButton(btnSave);
            UiTheme.StyleSecondaryButton(btnEnd);
        }

        private void LayoutPostCardControls()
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
            int labelH = (int)Math.Round(20 * dpiScale);
            int colGap = (int)Math.Round(20 * dpiScale);
            int fieldW = (int)Math.Round(400 * dpiScale);
            int fieldW2 = (int)Math.Round(300 * dpiScale);
            int innerPad = (int)Math.Round(12 * dpiScale);

            int y = (int)Math.Round(190 * dpiScale);

            // Строка 1: Тип | Статус
            lblL1.Location = new Point(margin, y);
            lblL2.Location = new Point(margin + fieldW + colGap, y);

            panelType.SetBounds(margin, y + labelH + (int)Math.Round(5 * dpiScale), fieldW, fieldH);
            txtType.SetBounds(innerPad, (fieldH - txtType.Height) / 2, fieldW - 2 * innerPad, txtType.Height);

            cbStatus.SetBounds(margin + fieldW + colGap, y + labelH + (int)Math.Round(5 * dpiScale) + (fieldH - cbStatus.Height) / 2,
                fieldW2, cbStatus.Height);

            y += labelH + fieldH + (int)Math.Round(50 * dpiScale);

            // Строка 2: Оператор | Смена
            lblL3.Location = new Point(margin, y);
            lblL4.Location = new Point(margin + fieldW + colGap, y);

            panelOperator.SetBounds(margin, y + labelH + (int)Math.Round(5 * dpiScale), fieldW, fieldH);
            txtOperator.SetBounds(innerPad, (fieldH - txtOperator.Height) / 2, fieldW - 2 * innerPad, txtOperator.Height);

            panelShift.SetBounds(margin + fieldW + colGap, y + labelH + (int)Math.Round(5 * dpiScale), fieldW2, fieldH);
            txtShift.SetBounds(innerPad, (fieldH - txtShift.Height) / 2, fieldW2 - 2 * innerPad, txtShift.Height);

            y += labelH + fieldH + (int)Math.Round(45 * dpiScale);

            // Кнопки
            btnSave.SetBounds(margin, y, (int)Math.Round(160 * dpiScale), fieldH);
            btnEnd.SetBounds(btnSave.Right + (int)Math.Round(20 * dpiScale), y, (int)Math.Round(180 * dpiScale), fieldH);

            y += fieldH + (int)Math.Round(45 * dpiScale);

            // История
            lblHistTitle.Location = new Point(margin, y);
            y += labelH + (int)Math.Round(15 * dpiScale);

            lblHist1.Location = new Point(margin, y);
            y += (int)Math.Round(30 * dpiScale);
            lblHist2.Location = new Point(margin, y);

            // Динамические строки истории (Tag = "hist") двигаем вместе с формой
            foreach (Control c in Controls)
            {
                if (c.Tag as string == "hist")
                {
                    c.Location = new Point(margin, y + (int)Math.Round(30 * dpiScale));
                    y += (int)Math.Round(30 * dpiScale);
                }
            }

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(panelType, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(panelOperator, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(panelShift, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(cbStatus, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnSave, radius);
            UiTheme.RoundCorners(btnEnd, radius);
            UiTheme.RoundCorners(_btnHome, radius);
        }

        private void PostCardForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2)) return;

            LayoutPostCardControls();

            txtType.ReadOnly = true;
            txtOperator.ReadOnly = true;
            txtShift.ReadOnly = true;

            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new object[] { "Свободен", "В работе", "Ремонт", "Офлайн" });

            btnSave.Click += (s, ev) => Save();
            btnEnd.Click += (s, ev) => EndShift();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var dt = Db.Query(
                    "SELECT p.*, l.name AS loc FROM posts p JOIN locations l ON l.location_id = p.location_id WHERE p.post_id = @id",
                    ("@id", _postId));
                if (dt.Rows.Count == 0) { Ui.Error(this, "Пост не найден."); Close(); return; }
                var r = dt.Rows[0];

                lblTitle.Text = "Пост";
                lblSubtitle.Text = $"Точка «{r["loc"]}», пост №{r["post_number"]}";
                txtType.Text = Ui.PostTypeRu(Convert.ToString(r["type"]) ?? "");

                var statusRu = Ui.PostStatusRu(Convert.ToString(r["status"]) ?? "");
                var idx = cbStatus.Items.IndexOf(statusRu);
                cbStatus.SelectedIndex = idx >= 0 ? idx : 0;

                var sh = Db.Query(
                    "SELECT s.shift_id, s.starts_at, s.ends_at, u.full_name FROM shifts s " +
                    "LEFT JOIN users u ON u.user_id = s.user_id " +
                    "WHERE s.post_id = @id AND s.starts_at <= NOW() AND s.ends_at >= NOW() LIMIT 1",
                    ("@id", _postId));
                if (sh.Rows.Count > 0)
                {
                    _openShiftId = Convert.ToInt32(sh.Rows[0]["shift_id"]);
                    txtOperator.Text = sh.Rows[0]["full_name"] == DBNull.Value ? "—" : Convert.ToString(sh.Rows[0]["full_name"]);
                    txtShift.Text = Convert.ToDateTime(sh.Rows[0]["starts_at"]).ToString("HH:mm") + " – " +
                                    Convert.ToDateTime(sh.Rows[0]["ends_at"]).ToString("HH:mm");
                }
                else
                {
                    _openShiftId = null;
                    txtOperator.Text = "—";
                    txtShift.Text = "нет открытой смены";
                }

                var hist = Db.Query(
                    "SELECT o.order_id, o.completed_at, o.started_at, fn_order_total(o.order_id) AS total " +
                    "FROM orders o JOIN shifts s ON s.shift_id = o.shift_id " +
                    "WHERE s.post_id = @id ORDER BY o.completed_at DESC, o.started_at DESC LIMIT 10",
                    ("@id", _postId));

                lblHist1.Visible = lblHist2.Visible = false;
                for (int i = Controls.Count - 1; i >= 0; i--)
                    if (Controls[i].Tag as string == "hist") Controls.RemoveAt(i);

                int y = lblHist1.Top;
                int rowH = (int)Math.Round(30 * DeviceDpi / 96.0);

                if (hist.Rows.Count == 0)
                {
                    lblHist1.Text = "Заказов пока не было.";
                    lblHist1.Visible = true;
                }
                else
                {
                    int n = 0;
                    foreach (System.Data.DataRow h in hist.Rows)
                    {
                        var date = h["completed_at"] != DBNull.Value ? Convert.ToDateTime(h["completed_at"])
                                 : h["started_at"] != DBNull.Value ? Convert.ToDateTime(h["started_at"])
                                 : (DateTime?)null;
                        var text = (date?.ToString("dd.MM.yyyy") ?? "…") + " · Заказ №" + h["order_id"] + " · " + Ui.Money(h["total"]);
                        if (n == 0) { lblHist1.Text = text; lblHist1.Visible = true; }
                        else if (n == 1) { lblHist2.Text = text; lblHist2.Visible = true; }
                        else
                        {
                            Controls.Add(new Label
                            {
                                Text = text,
                                Font = new Font(UiTheme.FontFamily, 9F),
                                ForeColor = UiTheme.FooterText,
                                Location = new Point(lblHist1.Left, y),
                                Size = new Size(500, 20),
                                Tag = "hist"
                            });
                        }
                        y += rowH;
                        n++;
                    }
                }

                LayoutPostCardControls();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void Save()
        {
            try
            {
                Db.Exec("UPDATE posts SET status = @s WHERE post_id = @id",
                    ("@s", Ui.PostStatusEn(cbStatus.SelectedItem?.ToString() ?? "available")), ("@id", _postId));
                Ui.Info(this, "Сохранено.");
                LoadData();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void EndShift()
        {
            if (_openShiftId == null) { Ui.Info(this, "Сейчас нет открытой смены на этом посту."); return; }
            if (!Ui.Confirm(this, "Завершить текущую смену и освободить пост?")) return;
            try
            {
                Db.Exec("UPDATE shifts SET ends_at = NOW() WHERE shift_id = @id", ("@id", _openShiftId.Value));
                Db.Exec("UPDATE posts SET status = 'available' WHERE post_id = @id", ("@id", _postId));
                LoadData();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}