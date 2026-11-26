using System;
using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class PostsForm : ResponsiveForm
    {
        private const string Cue = "Поиск: номер поста или точка";
        private const int PageSize = 10;
        private int _page;
        private int _total;
        private Button _btnPrev = null!, _btnNext = null!;

        public PostsForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Ui.StyleGrid(dgvPosts);
            Ui.AddHomeButton(this);

            _btnPrev = Ui.SecondaryButton("←", 1040, 672, 46, 32);
            _btnNext = Ui.SecondaryButton("→", 1094, 672, 46, 32);
            _btnPrev.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _btnPrev.Click += (s, e) => { if (_page > 0) { _page--; Reload(); } };
            _btnNext.Click += (s, e) => { if ((_page + 1) * PageSize < _total) { _page++; Reload(); } };
            Controls.Add(_btnPrev);
            Controls.Add(_btnNext);

            Load += PostsForm_Load;
        }

        private void PostsForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 2)) return;

            try
            {
                Ui.Placeholder(txtSearch, Cue);

                cbLocation.Items.Clear();
                cbLocation.Items.Add(new ComboItem(0, "Все точки"));
                foreach (System.Data.DataRow r in Db.Query("SELECT location_id, name FROM locations ORDER BY name").Rows)
                    cbLocation.Items.Add(new ComboItem(Convert.ToInt32(r["location_id"]), Convert.ToString(r["name"]) ?? ""));
                cbLocation.SelectedIndex = 0;

                cbType.Items.Clear();
                cbType.Items.Add(new ComboItem(0, "Все типы"));
                cbType.Items.Add(new ComboItem(1, "Самообслуживание"));
                cbType.Items.Add(new ComboItem(2, "Ручная"));
                cbType.Items.Add(new ComboItem(3, "Автоматическая"));
                cbType.SelectedIndex = 0;

                txtSearch.TextChanged += (s, ev) => { _page = 0; Reload(); };
                cbLocation.SelectedIndexChanged += (s, ev) => { _page = 0; Reload(); };
                cbType.SelectedIndexChanged += (s, ev) => { _page = 0; Reload(); };
                btnAdd.Click += (s, ev) => AddPost();

                dgvPosts.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) OpenCard(); };
                dgvPosts.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) { OpenCard(); ev.Handled = true; } };
                KeyPreview = true;
                KeyDown += (s, ev) => { if (ev.KeyCode == Keys.F5) Reload(); if (ev.KeyCode == Keys.F2) txtSearch.Focus(); };

                var menu = new ContextMenuStrip();
                menu.Items.Add("Открыть карточку", null, (s, ev) => OpenCard());
                menu.Items.Add("Удалить пост", null, (s, ev) => DeletePost());
                dgvPosts.ContextMenuStrip = menu;

                Reload();
            }
            catch (Exception ex)
            {
                Ui.ShowDbError(this, ex);
            }
        }

        private string TypeFilterEn() => cbType.SelectedIndex switch
        {
            1 => "self_service",
            2 => "manual",
            3 => "automatic",
            _ => ""
        };

        private void Reload()
        {
            try
            {
                var search = Ui.IsPlaceholder(txtSearch, Cue) ? "" : txtSearch.Text.Trim();
                var locId = cbLocation.SelectedItem is ComboItem li ? li.Id : 0;
                var typeEn = TypeFilterEn();

                var where = " WHERE 1=1";
                var ps = new System.Collections.Generic.List<(string, object?)>();
                if (locId > 0) { where += " AND p.location_id = @loc"; ps.Add(("@loc", locId)); }
                if (typeEn.Length > 0) { where += " AND p.type = @type"; ps.Add(("@type", typeEn)); }
                if (search.Length > 0)
                {
                    where += " AND (CAST(p.post_number AS CHAR) LIKE @q OR l.name LIKE @q)";
                    ps.Add(("@q", "%" + search + "%"));
                }

                _total = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM posts p JOIN locations l ON l.location_id = p.location_id" + where, ps.ToArray()));

                ps.Add(("@lim", PageSize));
                ps.Add(("@off", _page * PageSize));
                var dt = Db.Query(
                    "SELECT p.post_id, l.name AS loc, p.post_number, p.type, p.status, " +
                    "(SELECT u.full_name FROM shifts s JOIN users u ON u.user_id = s.user_id " +
                    " WHERE s.post_id = p.post_id AND s.starts_at <= NOW() AND s.ends_at >= NOW() LIMIT 1) AS op, " +
                    "ROUND(LEAST(100, (" +
                    "SELECT COALESCE(SUM(TIMESTAMPDIFF(MINUTE, o2.started_at, o2.completed_at)), 0) " +
                    "FROM orders o2 JOIN shifts s2 ON s2.shift_id = o2.shift_id " +
                    "WHERE s2.post_id = p.post_id AND o2.status = 'done' " +
                    "AND DATE(o2.completed_at) = CURDATE()" +
                    ") / 7.2)) AS load_pct " +
                    "FROM posts p JOIN locations l ON l.location_id = p.location_id" + where +
                    " ORDER BY l.name, p.post_number LIMIT @lim OFFSET @off", ps.ToArray());

                dgvPosts.Rows.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    var i = dgvPosts.Rows.Add(
                        Convert.ToString(r["loc"]),
                        "№" + r["post_number"],
                        Ui.PostTypeRu(Convert.ToString(r["type"]) ?? ""),
                        Ui.PostStatusRu(Convert.ToString(r["status"]) ?? ""),
                        r["op"] == DBNull.Value ? "—" : Convert.ToString(r["op"]),
                        (r["load_pct"] == DBNull.Value ? 0 : Convert.ToInt32(r["load_pct"])) + "%");
                    dgvPosts.Rows[i].Tag = Convert.ToInt32(r["post_id"]);
                    Ui.Pill(dgvPosts.Rows[i].Cells[3], Ui.PostStatusPill(Convert.ToString(r["status"]) ?? ""));
                }

                int from = _total == 0 ? 0 : _page * PageSize + 1;
                int to = Math.Min(_total, (_page + 1) * PageSize);
                lblFooter.Text = $"Показано {from}–{to} из {_total}   ·   F5 — обновить, Enter — карточка";
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void OpenCard()
        {
            if (dgvPosts.SelectedRows.Count == 0 || dgvPosts.SelectedRows[0].Tag is not int id) return;
            using var f = new PostCardForm(id);
            f.ShowDialog(this);
            Reload();
        }

        private void AddPost()
        {
            var cbLoc = Ui.ComboField(System.Linq.Enumerable.Cast<ComboItem>(cbLocation.Items.Cast<object>())
                .Where(i => i.Id > 0));
            var num = new NumericUpDown { Minimum = 1, Maximum = 99, Value = 1 };
            var cbT = Ui.ComboField(new[]
            {
                new ComboItem(1, "Самообслуживание"),
                new ComboItem(2, "Ручная"),
                new ComboItem(3, "Автоматическая")
            });
            if (!Ui.FormDialog(this, "Новый пост", ("Точка", cbLoc), ("Номер поста", num), ("Тип", cbT))) return;

            var typeEn = ((ComboItem)cbT.SelectedItem).Id switch { 1 => "self_service", 2 => "manual", _ => "automatic" };
            try
            {
                Db.Exec("INSERT INTO posts (location_id, post_number, type) VALUES (@l, @n, @t)",
                    ("@l", ((ComboItem)cbLoc.SelectedItem).Id), ("@n", (int)num.Value), ("@t", typeEn));
                Reload();
            }
            catch (Exception ex) when (ex.Message.Contains("Duplicate"))
            {
                Ui.Error(this, "Пост с таким номером уже есть на этой точке.");
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private void DeletePost()
        {
            if (dgvPosts.SelectedRows.Count == 0 || dgvPosts.SelectedRows[0].Tag is not int id) return;
            if (!Ui.Confirm(this, "Удалить выбранный пост? Действие нельзя отменить.")) return;
            try
            {
                Db.Exec("DELETE FROM posts WHERE post_id = @id", ("@id", id));
                Reload();
            }
            catch (Exception ex) when (ex.Message.Contains("foreign key") || ex.Message.Contains("1451"))
            {
                Ui.Error(this, "Нельзя удалить пост: по нему есть смены, заказы или простои.");
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }
    }
}
