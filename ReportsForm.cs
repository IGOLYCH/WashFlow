using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class ReportsForm : ResponsiveForm
    {
        private readonly DateTimePicker _dtFrom = new() { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker _dtTo = new() { Format = DateTimePickerFormat.Short };
        private readonly DataGridView _grid = new();
        private readonly Label _lblTotal = new();
        private Button _btnHome = null!;

        public ReportsForm()
        {
            InitializeComponent();
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            ApplyTheme();

            int radius = (int)Math.Round(UiTheme.ButtonRadius * DeviceDpi / 96.0);
            UiTheme.AttachButtonBorder(btnCsv, radius, UiTheme.Ink);
            UiTheme.AttachButtonBorder(btnPdf, radius, UiTheme.Ink);

            Ui.StyleGrid(_grid);
            _grid.Location = new Point(40, 230);
            _grid.Size = new Size(1100, 340);
            _grid.Columns.Add("colLoc", "Точка");
            _grid.Columns.Add("colOrders", "Заказов");
            _grid.Columns.Add("colRev", "Выручка");
            _grid.Columns.Add("colMat", "Расход материалов");
            _grid.Columns.Add("colBonus", "Премии");
            _grid.Columns.Add("colNet", "Чистая прибыль");
            Controls.Add(_grid);

            _lblTotal.Font = new Font(UiTheme.FontFamily, 12F, FontStyle.Bold);
            _lblTotal.ForeColor = UiTheme.Ink;
            _lblTotal.Location = new Point(40, 585);
            _lblTotal.Size = new Size(1100, 24);
            Controls.Add(_lblTotal);

            _dtFrom.Location = new Point(460, 166);
            _dtFrom.Size = new Size(130, 26);
            _dtTo.Location = new Point(600, 166);
            _dtTo.Size = new Size(130, 26);
            _dtFrom.Visible = _dtTo.Visible = false;
            Controls.Add(_dtFrom);
            Controls.Add(_dtTo);

            _btnHome = UiTheme.CreateSecondaryButton("⌂ Главная");
            _btnHome.Click += (s, e) => Close();
            UiTheme.AttachButtonBorder(_btnHome, radius, UiTheme.Ink);
            Controls.Add(_btnHome);

            Load += ReportsForm_Load;
            Resize += (_, _) => LayoutReportsControls();
        }

        private void ApplyTheme()
        {
            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;

            cbPeriod.Font = new Font(UiTheme.FontFamily, 13F);
            cbPeriod.BackColor = Color.White;
            cbPeriod.ForeColor = UiTheme.Ink;
            cbPeriod.FlatStyle = FlatStyle.Flat;

            UiTheme.StylePrimaryButton(btnGen);
            UiTheme.StyleSecondaryButton(btnCsv);
            UiTheme.StyleSecondaryButton(btnPdf);

            _dtFrom.Font = new Font(UiTheme.FontFamily, 10F);
            _dtTo.Font = new Font(UiTheme.FontFamily, 10F);
        }

        private void LayoutReportsControls()
        {
            if (_btnHome == null) return;

            float dpiScale = DeviceDpi / 96f;
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            lblLogo.Location = new Point(margin, (int)Math.Round(40 * dpiScale));
            lblTitle.Location = new Point(margin, (int)Math.Round(100 * dpiScale));

            int homeW = (int)Math.Round(140 * dpiScale);
            int homeH = (int)Math.Round(36 * dpiScale);
            _btnHome.SetBounds(ClientSize.Width - margin - homeW, (int)Math.Round(40 * dpiScale), homeW, homeH);

            int top = (int)Math.Round(160 * dpiScale);
            int fieldH = (int)Math.Round(44 * dpiScale);

            cbPeriod.SetBounds(margin, top + (fieldH - cbPeriod.Height) / 2,
                (int)Math.Round(220 * dpiScale), cbPeriod.Height);

            btnGen.SetBounds(cbPeriod.Right + (int)Math.Round(20 * dpiScale),
                top, (int)Math.Round(160 * dpiScale), fieldH);

            int dtTop = top + (fieldH - _dtFrom.Height) / 2;
            _dtFrom.SetBounds(btnGen.Right + (int)Math.Round(20 * dpiScale), dtTop,
                (int)Math.Round(130 * dpiScale), _dtFrom.Height);
            _dtTo.SetBounds(_dtFrom.Right + (int)Math.Round(10 * dpiScale), dtTop,
                (int)Math.Round(130 * dpiScale), _dtTo.Height);

            int gridTop = (int)Math.Round(230 * dpiScale);
            int footerH = (int)Math.Round(80 * dpiScale);
            int gridHeight = Math.Max((int)Math.Round(200 * dpiScale),
                ClientSize.Height - gridTop - margin - footerH);

            _grid.SetBounds(margin, gridTop, ClientSize.Width - 2 * margin, gridHeight);

            _lblTotal.SetBounds(margin, _grid.Bottom + (int)Math.Round(10 * dpiScale),
                ClientSize.Width - 2 * margin, (int)Math.Round(24 * dpiScale));

            int btnY = _lblTotal.Bottom + (int)Math.Round(12 * dpiScale);
            btnCsv.SetBounds(margin, btnY, (int)Math.Round(140 * dpiScale), fieldH);
            btnPdf.SetBounds(btnCsv.Right + (int)Math.Round(20 * dpiScale), btnY,
                (int)Math.Round(140 * dpiScale), fieldH);

            int radius = (int)Math.Round(UiTheme.ButtonRadius * dpiScale);
            UiTheme.RoundCorners(cbPeriod, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(btnGen, radius);
            UiTheme.RoundCorners(btnCsv, radius);
            UiTheme.RoundCorners(btnPdf, radius);
            UiTheme.RoundCorners(_btnHome, radius);
            UiTheme.RoundCorners(_grid, (int)Math.Round(UiTheme.CardRadius * dpiScale));
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            if (!Ui.Guard(this, 1, 3)) return;

            LayoutReportsControls();

            cbPeriod.Items.Clear();
            cbPeriod.Items.AddRange(new object[]
            {
                "Период: Текущий месяц",
                "Период: Прошлый месяц",
                "Период: Текущая неделя",
                "Период: Произвольный"
            });
            cbPeriod.SelectedIndex = 0;
            cbPeriod.SelectedIndexChanged += (s, ev) =>
            {
                bool custom = cbPeriod.SelectedIndex == 3;
                _dtFrom.Visible = _dtTo.Visible = custom;
            };

            btnGen.Click += (s, ev) => Generate();
            btnCsv.Click += (s, ev) => ExportCsv();
            btnPdf.Click += (s, ev) => PrintReport();

            Generate();
        }

        private (DateTime From, DateTime To) Period()
        {
            var today = DateTime.Today;
            switch (cbPeriod.SelectedIndex)
            {
                case 1:
                    var first = new DateTime(today.Year, today.Month, 1);
                    return (first.AddMonths(-1), first.AddDays(-1));
                case 2:
                    int diff = ((int)today.DayOfWeek + 6) % 7;
                    return (today.AddDays(-diff), today.AddDays(6 - diff));
                case 3:
                    return (_dtFrom.Value.Date, _dtTo.Value.Date);
                default:
                    return (new DateTime(today.Year, today.Month, 1), today);
            }
        }

        private void Generate()
        {
            try
            {
                var (from, to) = Period();
                _grid.Rows.Clear();
                decimal sumRev = 0, sumMat = 0, sumBonus = 0, sumNet = 0;
                int sumOrders = 0;

                var locs = Db.Query("SELECT location_id, name FROM locations ORDER BY name");
                foreach (System.Data.DataRow loc in locs.Rows)
                {
                    var json = Convert.ToString(Db.Scalar(
                        "SELECT fn_location_report(@l, @f, @t)",
                        ("@l", Convert.ToInt32(loc["location_id"])), ("@f", from), ("@t", to))) ?? "{}";

                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    int orders = (int)JsonNum(root, "orders_count");
                    decimal rev = JsonNum(root, "revenue");
                    decimal mat = JsonNum(root, "materials_cost");
                    decimal bonus = JsonNum(root, "bonuses_total");
                    decimal net = JsonNum(root, "net_profit");

                    _grid.Rows.Add(loc["name"], orders, Ui.Money(rev), Ui.Money(mat), Ui.Money(bonus), Ui.Money(net));
                    sumOrders += orders; sumRev += rev; sumMat += mat; sumBonus += bonus; sumNet += net;
                }

                _lblTotal.Text = $"Итого по сети за {from:dd.MM.yyyy} – {to:dd.MM.yyyy}:   заказов {sumOrders} · " +
                                 $"выручка {Ui.Money(sumRev)} · материалы {Ui.Money(sumMat)} · " +
                                 $"премии {Ui.Money(sumBonus)} · прибыль {Ui.Money(sumNet)}";
            }
            catch (Exception ex) { Ui.ShowDbError(this, ex); }
        }

        private static decimal JsonNum(JsonElement root, string name)
        {
            var e = root.GetProperty(name);
            if (e.ValueKind == JsonValueKind.Number) return e.GetDecimal();
            var s = e.GetString();
            return s != null && decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0m;
        }

        private void ExportCsv()
        {
            if (_grid.Rows.Count == 0) { Ui.Info(this, "Сначала сформируйте отчёт."); return; }
            using var dlg = new SaveFileDialog
            {
                Filter = "CSV (разделитель — точка с запятой)|*.csv",
                FileName = "washflow_report_" + DateTime.Today.ToString("yyyyMMdd") + ".csv"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Точка;Заказов;Выручка;Расход материалов;Премии;Чистая прибыль");
                foreach (DataGridViewRow r in _grid.Rows)
                    sb.AppendLine(string.Join(";",
                        r.Cells[0].Value, r.Cells[1].Value, r.Cells[2].Value, r.Cells[3].Value, r.Cells[4].Value, r.Cells[5].Value));
                sb.AppendLine();
                sb.AppendLine(_lblTotal.Text.Replace("·", ";"));
                System.IO.File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                Ui.Info(this, "Отчёт сохранён:\n" + dlg.FileName);
            }
            catch (Exception ex) { Ui.Error(this, "Не удалось сохранить файл:\n" + ex.Message); }
        }

        private void PrintReport()
        {
            if (_grid.Rows.Count == 0) { Ui.Info(this, "Сначала сформируйте отчёт."); return; }
            using var doc = new System.Drawing.Printing.PrintDocument();
            doc.PrintPage += (s, ev) =>
            {
                if (ev.Graphics == null) return;
                var fontTitle = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
                var font = new Font(UiTheme.FontFamily, 11F);
                float y = 60;
                ev.Graphics.DrawString("WashFlow — отчёт по сети", fontTitle, Brushes.Black, 60, y);
                y += 44;
                ev.Graphics.DrawString("Точка | Заказов | Выручка | Материалы | Премии | Прибыль", font, Brushes.Gray, 60, y);
                y += 28;
                foreach (DataGridViewRow r in _grid.Rows)
                {
                    ev.Graphics.DrawString(
                        $"{r.Cells[0].Value} | {r.Cells[1].Value} | {r.Cells[2].Value} | {r.Cells[3].Value} | {r.Cells[4].Value} | {r.Cells[5].Value}",
                        font, Brushes.Black, 60, y);
                    y += 26;
                }
                y += 20;
                ev.Graphics.DrawString(_lblTotal.Text, font, Brushes.Black, 60, y);
            };
            using var dlg = new PrintDialog { Document = doc };
            if (dlg.ShowDialog(this) == DialogResult.OK) doc.Print();
        }
    }
}