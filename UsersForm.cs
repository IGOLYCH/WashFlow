using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class UsersForm : ResponsiveForm
    {
        private const string Cue = "Поиск: имя или e-mail";
        private Button _btnHome = null!;

        public UsersForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            Ui.StyleGrid(dgvUsers);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnAdd, radius);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Load += UsersForm_Load;
            Resize += (_, _) => LayoutUsersControls();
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

            dgvUsers.Font = new Font(UiTheme.FontFamily, 13F);
        }

        private void LayoutUsersControls()
        {
            if (_btnHome == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int top = (int)Math.Round(170 * dpiScale);
            int fieldH = (int)Math.Round(44 * dpiScale);
            int innerPad = (int)Math.Round(12 * dpiScale);

            int addW = (int)Math.Round(160 * dpiScale);
            int addLeft = ClientSize.Width - margin - addW;

            int searchW = Math.Max((int)Math.Round(200 * dpiScale), addLeft - margin - (int)Math.Round(16 * dpiScale));
            panelSearch.SetBounds(margin, top, searchW, fieldH);
            txtSearch.SetBounds(innerPad, (fieldH - txtSearch.Height) / 2, searchW - 2 * innerPad, txtSearch.Height);

            btnAdd.SetBounds(addLeft, top, addW, fieldH);

            int gridTop = top + fieldH + (int)Math.Round(34 * dpiScale);
            dgvUsers.SetBounds(
                margin,
                gridTop,
                ClientSize.Width - 2 * margin,
                Math.Max((int)Math.Round(200 * dpiScale), ClientSize.Height - gridTop - margin));

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(panelSearch, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnAdd, radius);
            UiTheme.RoundCorners(_btnHome, radius);
            UiTheme.RoundCorners(dgvUsers, (int)Math.Round(UiTheme.CardRadius * dpiScale));
        }

        private void UsersForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1)) return;

            LayoutUsersControls();

            Ui.Placeholder(txtSearch, Cue);
            txtSearch.TextChanged += (s, ev) => Reload();
            btnAdd.Click += (s, ev) => AddUser();
            dgvUsers.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) EditUser(); };
            dgvUsers.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { EditUser(); ev.Handled = true; } };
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
                    "SELECT u.user_id, u.full_name, u.email, r.name AS role, u.active " +
                    "FROM users u JOIN roles r ON r.role_id = u.role_id " +
                    "WHERE (@q = '' OR u.full_name LIKE @like OR u.email LIKE @like) " +
                    "ORDER BY u.role_id, u.full_name",
                    ("@q", search), ("@like", "%" + search + "%"));

                dgvUsers.Rows.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    bool active = Convert.ToInt32(r["active"]) == 1;
                    var i = dgvUsers.Rows.Add(r["full_name"], r["email"], r["role"], active ? "Активен" : "Отключён", "—");
                    dgvUsers.Rows[i].Tag = Convert.ToInt32(r["user_id"]);
                    Ui.Pill(dgvUsers.Rows[i].Cells[3], active ? "green" : "gray");
                }
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void AddUser()
        {
            var cbRole = Ui.ComboField(RolesItems());
            var txtName = Ui.TextField();
            var txtEmail = Ui.TextField();
            var txtPass = Ui.TextField();

            if (!Ui.FormDialog(this, "Новый пользователь",
                ("ФИО", txtName), ("E-mail", txtEmail), ("Пароль", txtPass), ("Роль", cbRole))) return;

            if (txtName.Text.Trim().Length == 0 || txtEmail.Text.Trim().Length == 0 || txtPass.Text.Length < 6)
            {
                Ui.Error(this, "Заполните ФИО и e-mail; пароль — не короче 6 символов.");
                return;
            }
            try
            {
                Db.Exec("INSERT INTO users (role_id, full_name, email, password_hash) VALUES (@r, @n, @e, @h)",
                    ("@r", ((ComboItem)cbRole.SelectedItem).Id),
                    ("@n", txtName.Text.Trim()),
                    ("@e", txtEmail.Text.Trim()),
                    ("@h", BCrypt.Net.BCrypt.HashPassword(txtPass.Text)));
                Reload();
            }
            catch (Exception ex) when (ex.Message.Contains("Duplicate"))
            {
                Ui.Error(this, "Пользователь с таким e-mail уже существует.");
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private System.Collections.Generic.List<ComboItem> RolesItems()
        {
            var list = new System.Collections.Generic.List<ComboItem>();
            foreach (System.Data.DataRow r in Db.Query("SELECT role_id, name FROM roles ORDER BY role_id").Rows)
                list.Add(new ComboItem(Convert.ToInt32(r["role_id"]), Convert.ToString(r["name"]) ?? ""));
            return list;
        }

        private void EditUser()
        {
            if (dgvUsers.SelectedRows.Count == 0 || dgvUsers.SelectedRows[0].Tag is not int id) return;

            var dt = Db.Query("SELECT u.*, r.name AS role_name FROM users u JOIN roles r ON r.role_id = u.role_id WHERE u.user_id = @id", ("@id", id));
            if (dt.Rows.Count == 0) return;
            var u = dt.Rows[0];
            bool active = Convert.ToInt32(u["active"]) == 1;

            var cbRole = Ui.ComboField(RolesItems(), Convert.ToInt32(u["role_id"]));
            var chkActive = new CheckBox { Text = "Активен", Checked = active, Font = Ui.Body, AutoSize = true };
            var txtPass = Ui.TextField();
            var txtName = Ui.TextField(Convert.ToString(u["full_name"]) ?? "");

            if (!Ui.FormDialog(this, "Пользователь: " + u["email"],
                ("ФИО", txtName), ("Роль", cbRole), ("Новый пароль (пусто — не менять)", txtPass), ("Статус", chkActive))) return;

            try
            {
                Db.Exec("UPDATE users SET full_name = @n, role_id = @r, active = @a WHERE user_id = @id",
                    ("@n", txtName.Text.Trim()), ("@r", ((ComboItem)cbRole.SelectedItem).Id),
                    ("@a", chkActive.Checked ? 1 : 0), ("@id", id));
                if (txtPass.Text.Length > 0)
                {
                    if (txtPass.Text.Length < 6) { Ui.Error(this, "Пароль должен быть не короче 6 символов."); return; }
                    Db.Exec("UPDATE users SET password_hash = @h WHERE user_id = @id",
                        ("@h", BCrypt.Net.BCrypt.HashPassword(txtPass.Text)), ("@id", id));
                }
                Reload();
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}