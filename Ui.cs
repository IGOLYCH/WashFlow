using System.Drawing;
using System.Windows.Forms;

namespace WashFlow
{
    /// <summary>Элемент выпадающего списка с числовым Id.</summary>
    public sealed class ComboItem
    {
        public int Id { get; }
        public string Text { get; }
        public ComboItem(int id, string text) { Id = id; Text = text; }
        public override string ToString() => Text;
    }

    /// <summary>Общие элементы оформления по макетам drawio.</summary>
    public static class Ui
    {
        public static readonly Color Primary = Color.FromArgb(0, 85, 255);
        public static readonly Color Ink = Color.FromArgb(26, 26, 26);
        public static readonly Color Gray = Color.FromArgb(102, 102, 102);
        public static readonly Color PlaceholderGray = Color.FromArgb(153, 153, 153);
        public static readonly Color CardBg = Color.FromArgb(248, 249, 250);
        public static readonly Color Canvas = Color.FromArgb(246, 248, 252);
        public static readonly Color Border = Color.FromArgb(209, 213, 219);
        public static readonly Color GridLine = Color.FromArgb(233, 236, 239);

        public static Font H1 => new("Segoe UI", 20F, FontStyle.Bold);
        public static Font Body => new("Segoe UI", 13F);
        public static Font BodyBold => new("Segoe UI", 13F, FontStyle.Bold);
        public static Font Small => new("Segoe UI", 12F);

        public static string Money(object? value)
        {
            var d = value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
            return d.ToString("#,0.##") + " ₽";
        }

        public static void Placeholder(TextBox tb, string cue)
        {
            tb.Text = cue;
            tb.ForeColor = PlaceholderGray;
            tb.GotFocus += (s, e) => { if (tb.Text == cue) { tb.Text = ""; tb.ForeColor = Ink; } };
            tb.LostFocus += (s, e) => { if (tb.Text.Length == 0) { tb.Text = cue; tb.ForeColor = PlaceholderGray; } };
        }

        public static bool IsPlaceholder(TextBox tb, string cue) => tb.Text == cue || tb.Text.Trim().Length == 0;

        public static void StyleGrid(DataGridView g)
        {
            g.Font = Body;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = GridLine;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.ColumnHeadersHeight = 44;
            g.RowTemplate.Height = 50;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Gray;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 238, 255);
            g.DefaultCellStyle.SelectionForeColor = Ink;
        }

        public static Button PrimaryButton(string text, int x, int y, int w, int h = 44)
        {
            return new Button
            {
                Text = text,
                Font = BodyBold,
                ForeColor = Color.White,
                BackColor = Primary,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
        }

        public static Button SecondaryButton(string text, int x, int y, int w, int h = 44)
        {
            var b = new Button
            {
                Text = text,
                Font = BodyBold,
                ForeColor = Ink,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = Border;
            return b;
        }

        public static void Pill(DataGridViewCell cell, string kind)
        {
            Color bg, fg;
            switch (kind)
            {
                case "green": bg = Color.FromArgb(209, 231, 221); fg = Color.FromArgb(15, 81, 50); break;
                case "amber": bg = Color.FromArgb(255, 243, 205); fg = Color.FromArgb(102, 77, 3); break;
                case "red": bg = Color.FromArgb(248, 215, 218); fg = Color.FromArgb(132, 32, 41); break;
                case "gray": bg = Color.FromArgb(233, 236, 239); fg = Color.FromArgb(73, 80, 87); break;
                default: bg = Color.FromArgb(224, 231, 255); fg = Color.FromArgb(55, 48, 163); break;
            }
            cell.Style.BackColor = bg;
            cell.Style.ForeColor = fg;
            cell.Style.SelectionBackColor = bg;
            cell.Style.SelectionForeColor = fg;
            cell.Style.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>Кнопка «← Главная» в правом верхнем углу раздела.</summary>
        public static void AddHomeButton(Form form)
        {
            var b = SecondaryButton("← Главная", 1010, 40, 130, 40);
            b.Click += (s, e) => form.Close();
            b.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            form.Controls.Add(b);
            b.BringToFront();
            form.AcceptButton = null;
            form.KeyPreview = true;
            form.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) form.Close(); };
        }

        /// <summary>Проверка роли; при отказе показывает сообщение и закрывает форму.</summary>
        public static bool Guard(Form form, params int[] allowedRoles)
        {
            if (Session.InRole(allowedRoles)) return true;
            MessageBox.Show(form, "Недостаточно прав: раздел недоступен для роли «" + Session.RoleName + "».",
                "WashFlow", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            form.BeginInvoke(new Action(form.Close));
            return false;
        }

        public static void Info(IWin32Window? owner, string text) =>
            MessageBox.Show(owner, text, "WashFlow", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Error(IWin32Window? owner, string text) =>
            MessageBox.Show(owner, text, "WashFlow", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(IWin32Window? owner, string text) =>
            MessageBox.Show(owner, text, "WashFlow", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static void ShowDbError(IWin32Window? owner, Exception ex) =>
            Error(owner, "Ошибка базы данных:\n" + ex.Message);

        // ---------- Маппинги статусов БД ↔ русские подписи ----------

        public static string PostTypeRu(string t) => t switch
        {
            "self_service" => "Самообслуживание",
            "manual" => "Ручная",
            "automatic" => "Автоматическая",
            _ => t
        };

        public static string PostStatusRu(string s) => s switch
        {
            "available" => "Свободен",
            "busy" => "В работе",
            "maintenance" => "Ремонт",
            "offline" => "Офлайн",
            _ => s
        };

        public static string PostStatusEn(string ru) => ru switch
        {
            "Свободен" => "available",
            "В работе" => "busy",
            "Ремонт" => "maintenance",
            "Офлайн" => "offline",
            _ => ru
        };

        public static string PostStatusPill(string en) => en switch
        {
            "available" => "green",
            "busy" => "blue",
            "maintenance" => "amber",
            _ => "red"
        };

        public static string OrderStatusRu(string s) => s switch
        {
            "created" => "Создан",
            "queued" => "В очереди",
            "in_progress" => "В работе",
            "done" => "Завершён",
            "cancelled" => "Отменён",
            _ => s
        };

        public static string OrderStatusEn(string ru) => ru switch
        {
            "Создан" => "created",
            "В очереди" => "queued",
            "В работе" => "in_progress",
            "Завершён" => "done",
            "Отменён" => "cancelled",
            _ => ru
        };

        public static string OrderStatusPill(string en) => en switch
        {
            "done" => "green",
            "in_progress" => "blue",
            "queued" => "amber",
            "cancelled" => "red",
            _ => "gray"
        };

        // ---------- Диалоги ----------

        /// <summary>Модальный диалог с произвольными полями. Возвращает true при OK.</summary>
        public static bool FormDialog(IWin32Window? owner, string title, params (string Label, Control Field)[] fields)
        {
            using var f = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(420, 60 + fields.Length * 64 + 70),
                AutoScaleMode = AutoScaleMode.Dpi,
                AutoScaleDimensions = new SizeF(96F, 96F),
                AutoScroll = true,
                BackColor = Color.White,
                MaximizeBox = false,
                MinimizeBox = false
            };
            int y = 24;
            foreach (var (label, field) in fields)
            {
                f.Controls.Add(new Label { Text = label, Location = new Point(24, y), Size = new Size(372, 20), Font = Body, ForeColor = Gray });
                field.Location = new Point(24, y + 24);
                field.Size = new Size(372, 32);
                field.Font = Body;
                f.Controls.Add(field);
                y += 64;
            }
            var ok = PrimaryButton("Сохранить", 24, y + 8, 180, 44);
            ok.DialogResult = DialogResult.OK;
            var cancel = SecondaryButton("Отмена", 216, y + 8, 180, 44);
            cancel.DialogResult = DialogResult.Cancel;
            f.Controls.Add(ok);
            f.Controls.Add(cancel);
            f.AcceptButton = ok;
            f.CancelButton = cancel;
            FitDialogToWorkingArea(f);
            return f.ShowDialog(owner) == DialogResult.OK;
        }

        private static void FitDialogToWorkingArea(Form form)
        {
            form.Shown += (_, _) =>
            {
                var area = Screen.FromControl(form).WorkingArea;
                if (form.Width > area.Width || form.Height > area.Height)
                {
                    form.Size = new Size(
                        System.Math.Min(form.Width, area.Width),
                        System.Math.Min(form.Height, area.Height));
                }
                form.Location = new Point(
                    area.Left + System.Math.Max(0, (area.Width - form.Width) / 2),
                    area.Top + System.Math.Max(0, (area.Height - form.Height) / 2));
            };
        }

        public static TextBox TextField(string value = "") => new() { Text = value, BorderStyle = BorderStyle.FixedSingle, BackColor = CardBg };

        public static ComboBox ComboField(IEnumerable<ComboItem> items, int selectedId = -1)
        {
            var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            foreach (var i in items) cb.Items.Add(i);
            var idx = 0;
            for (int k = 0; k < cb.Items.Count; k++)
                if (((ComboItem)cb.Items[k]).Id == selectedId) idx = k;
            if (cb.Items.Count > 0) cb.SelectedIndex = idx;
            return cb;
        }

        /// <summary>Выбор одного значения из списка. null — отмена.</summary>
        public static ComboItem? Pick(IWin32Window? owner, string title, string label, IEnumerable<ComboItem> items)
        {
            var cb = ComboField(items);
            if (cb.Items.Count == 0) { Info(owner, "Нет доступных вариантов."); return null; }
            if (!FormDialog(owner, title, (label, cb))) return null;
            return (ComboItem)cb.SelectedItem;
        }

        public static string? AskText(IWin32Window? owner, string title, string label, string def = "", bool required = true)
        {
            var tb = TextField(def);
            if (!FormDialog(owner, title, (label, tb))) return null;
            var v = tb.Text.Trim();
            if (required && v.Length == 0) { Info(owner, "Поле не может быть пустым."); return null; }
            return v;
        }
    }
}
