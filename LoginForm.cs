using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WashFlow
{
    public partial class LoginForm : ResponsiveForm
    {
        private const string CueLogin = "Введите логин";
        private const string CuePass = "Введите пароль";
        private static string SessionFile => Path.Combine(AppContext.BaseDirectory, "session.txt");

        public LoginForm()
        {
            InitializeComponent();
            Resize += (_, _) => LayoutLoginControls();
            LayoutLoginControls();
        }

        private void LayoutLoginControls()
        {
            if (panelCard == null) return;

            float dpiScale = DeviceDpi / 96f;

            int maxCardWidth = (int)Math.Round(UiTheme.CardMaxWidth * dpiScale);
            int minCardWidth = (int)Math.Round(UiTheme.CardMinWidth * dpiScale);
            int margin = (int)Math.Round(UiTheme.PageMargin * dpiScale);

            int cardWidth = Math.Min(maxCardWidth, Math.Max(minCardWidth, ClientSize.Width - 2 * margin));
            int cardHeight = (int)Math.Round(UiTheme.CardHeight * dpiScale);

            int availableHeight = ClientSize.Height - 2 * margin;
            if (cardHeight > availableHeight)
                cardHeight = Math.Max((int)Math.Round(UiTheme.CardHeightMin * dpiScale), availableHeight);

            panelCard.Size = new Size(cardWidth, cardHeight);
            panelCard.Left = (ClientSize.Width - cardWidth) / 2;
            panelCard.Top = Math.Max(margin, (ClientSize.Height - cardHeight) / 2);

            int pad = (int)Math.Round(UiTheme.CardPadding * dpiScale);
            int inner = panelCard.Width - 2 * pad;
            int y = (int)Math.Round(30 * dpiScale);

            lblLogo.SetBounds(0, y, panelCard.Width, (int)Math.Round(48 * dpiScale));
            y += lblLogo.Height + (int)Math.Round(6 * dpiScale);

            lblTitle.SetBounds(pad, y, inner, (int)Math.Round(28 * dpiScale));
            y = lblTitle.Bottom + (int)Math.Round(28 * dpiScale);

            lblLogin.SetBounds(pad, y, inner, (int)Math.Round(18 * dpiScale));
            y += lblLogin.Height + (int)Math.Round(4 * dpiScale);

            int fieldHeight = (int)Math.Round(UiTheme.FieldHeight * dpiScale);
            int innerPad = (int)Math.Round(UiTheme.FieldInnerPad * dpiScale);

            panelLogin.SetBounds(pad, y, inner, fieldHeight);
            txtLogin.SetBounds(innerPad, (fieldHeight - txtLogin.Height) / 2, inner - 2 * innerPad, txtLogin.Height);
            y = panelLogin.Bottom + (int)Math.Round(18 * dpiScale);

            lblPassword.SetBounds(pad, y, inner, (int)Math.Round(18 * dpiScale));
            y += lblPassword.Height + (int)Math.Round(4 * dpiScale);

            int showWidth = (int)Math.Round(82 * dpiScale);
            int gap = (int)Math.Round(8 * dpiScale);
            int passwordWidth = Math.Max((int)Math.Round(150 * dpiScale), inner - showWidth - gap);
            panelPassword.SetBounds(pad, y, passwordWidth, fieldHeight);
            txtPassword.SetBounds(innerPad, (fieldHeight - txtPassword.Height) / 2, passwordWidth - 2 * innerPad, txtPassword.Height);
            btnShow.SetBounds(pad + passwordWidth + gap, y, showWidth, fieldHeight);
            y = panelPassword.Bottom + (int)Math.Round(14 * dpiScale);

            lnkForgot.SetBounds(pad, y, inner, (int)Math.Round(20 * dpiScale));
            y = lnkForgot.Bottom + (int)Math.Round(22 * dpiScale);

            int footerTop = panelCard.Height - (int)Math.Round(60 * dpiScale);
            int btnTop = Math.Min(y, footerTop - (int)Math.Round(UiTheme.ButtonHeight * dpiScale) - (int)Math.Round(10 * dpiScale));
            btnLogin.SetBounds(pad, btnTop, inner, (int)Math.Round(UiTheme.ButtonHeight * dpiScale));

            lblFooter1.SetBounds(pad, footerTop, inner, (int)Math.Round(18 * dpiScale));
            lblFooter2.SetBounds(pad, footerTop + (int)Math.Round(20 * dpiScale), inner, (int)Math.Round(18 * dpiScale));

            UiTheme.RoundCorners(panelCard, (int)Math.Round(UiTheme.CardRadius * dpiScale));
            UiTheme.RoundCorners(btnLogin, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(btnShow, (int)Math.Round(UiTheme.ButtonRadius * dpiScale));
            UiTheme.RoundCorners(panelLogin, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
            UiTheme.RoundCorners(panelPassword, (int)Math.Round(UiTheme.FieldRadius * dpiScale));
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            BackColor = UiTheme.WindowBack;
            panelCard.BackColor = UiTheme.CardBack;

            lblLogo.Font = UiTheme.LogoFont;
            lblLogo.ForeColor = UiTheme.Accent;

            lblTitle.Font = UiTheme.TitleFont;
            lblTitle.ForeColor = UiTheme.InkSoft;

            lblLogin.Font = UiTheme.LabelFont;
            lblLogin.ForeColor = UiTheme.InkMuted;
            lblPassword.Font = UiTheme.LabelFont;
            lblPassword.ForeColor = UiTheme.InkMuted;

            UiTheme.StyleField(panelLogin, txtLogin);
            UiTheme.StyleField(panelPassword, txtPassword);
            UiTheme.StylePrimaryButton(btnLogin);
            UiTheme.StyleSecondaryButton(btnShow);

            lnkForgot.Font = UiTheme.LabelFont;
            lnkForgot.LinkColor = UiTheme.Accent;

            lblFooter1.Font = UiTheme.FooterFont;
            lblFooter1.ForeColor = UiTheme.FooterText;
            lblFooter2.Font = UiTheme.FooterFont;
            lblFooter2.ForeColor = UiTheme.FooterText;

            UiTheme.AttachFieldBorder(panelLogin, txtLogin);
            UiTheme.AttachFieldBorder(panelPassword, txtPassword);

            Ui.Placeholder(txtLogin, CueLogin);

            txtPassword.Clear();
            txtPassword.PlaceholderText = CuePass;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.ForeColor = UiTheme.Ink;
            btnShow.Text = "Показать";
            LayoutLoginControls();

            btnShow.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(txtPassword.Text)) return;

                txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
                btnShow.Text = txtPassword.UseSystemPasswordChar ? "Показать" : "Скрыть";
            };

            lnkForgot.LinkClicked += (s, ev) =>
                Ui.Info(this, "Для сброса пароля обратитесь к администратору вашей сети.");

            btnLogin.Click += (s, ev) => DoLogin();
            AcceptButton = btnLogin;

            try
            {
                if (File.Exists(SessionFile))
                {
                    var saved = File.ReadAllText(SessionFile).Trim();
                    if (saved.Length > 0)
                    {
                        txtLogin.Text = saved;
                        txtLogin.ForeColor = UiTheme.Ink;
                        txtPassword.Focus();
                    }
                }
            }
            catch
            {
            }

            if (!Db.TestConnection(out var err))
            {
                Ui.Error(this,
                    "Нет подключения к базе данных MySQL.\n" +
                    "Проверьте сервер и файл washflow.config.\n\n" + err);
            }
        }

        private void DoLogin()
        {
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Text;

            if (login == CueLogin || login.Length == 0)
            {
                Ui.Info(this, "Введите логин (e-mail).");
                return;
            }

            if (password.Length == 0)
            {
                Ui.Info(this, "Введите пароль.");
                return;
            }

            try
            {
                var dt = Db.Query(
                    "SELECT u.user_id, u.full_name, u.password_hash, u.active, u.role_id, r.name AS role_name " +
                    "FROM users u JOIN roles r ON r.role_id = u.role_id WHERE u.email = @e",
                    ("@e", login));

                if (dt.Rows.Count == 0)
                {
                    Ui.Error(this,
                        "Пользователь не найден в подключённой базе. Проверьте e-mail, " +
                        "файл washflow.config и выбранную базу данных.");
                    return;
                }

                var passwordHash = Convert.ToString(dt.Rows[0]["password_hash"]);
                if (string.IsNullOrWhiteSpace(passwordHash) ||
                    !BCrypt.Net.BCrypt.Verify(password, passwordHash))
                {
                    Ui.Error(this,
                        "Пароль не совпадает с хешем в подключённой базе. " +
                        "Для демо-базы из комплекта проекта пароль: password.");
                    return;
                }

                if (Convert.ToInt32(dt.Rows[0]["active"]) == 0)
                {
                    Ui.Error(this, "Учётная запись отключена. Обратитесь к администратору.");
                    return;
                }

                Session.UserId = Convert.ToInt32(dt.Rows[0]["user_id"]);
                Session.UserName = Convert.ToString(dt.Rows[0]["full_name"]) ?? "";
                Session.RoleId = Convert.ToInt32(dt.Rows[0]["role_id"]);
                Session.RoleName = Convert.ToString(dt.Rows[0]["role_name"]) ?? "";

                try { File.WriteAllText(SessionFile, login); }
                catch { }

                Hide();
                using (var main = new MainForm())
                    main.ShowDialog(this);

                Session.Reset();
                txtPassword.Clear();
                txtPassword.UseSystemPasswordChar = true;
                btnShow.Text = "Показать";
                Show();
            }
            catch (Exception ex)
            {
                Ui.ShowDbError(this, ex);
            }
        }
    }
}