using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FlowerShop;
using Npgsql;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FlowerShop
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
            AcceptButton = btnLogin;
            btnRegister.Click += (_, _) => new RegistrationForm().ShowDialog(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Text;

            if (login.Length == 0 || password.Length == 0)
            {
                ShowError("Введите логин и пароль");
                return;
            }

            try
            {
                using var conn = Db.Open();

                using var cmd = new NpgsqlCommand(
                    @"SELECT au.app_user_id, au.password_hash, au.is_active,
                             e.full_name, e.employee_id,
                             r.code AS role_code, r.name AS role_name
                      FROM app_user au
                      JOIN employee e ON e.employee_id = au.employee_id
                      JOIN role r     ON r.role_id     = au.role_id
                      WHERE au.login = @login", conn);
                cmd.Parameters.AddWithValue("login", login);

                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    ShowError("Пользователь не найден");
                    return;
                }

                var isActive = reader.GetBoolean(reader.GetOrdinal("is_active"));
                if (!isActive)
                {
                    ShowError("Аккаунт ожидает верификации менеджером или отключён");
                    return;
                }

                var hash = reader.GetString(reader.GetOrdinal("password_hash"));

                if (!BCrypt.Net.BCrypt.Verify(password, hash))
                {
                    ShowError("Неверный пароль");
                    return;
                }

                Session.UserId = reader.GetInt32(reader.GetOrdinal("app_user_id"));
                Session.Login = login;
                Session.FullName = reader.GetString(reader.GetOrdinal("full_name"));
                Session.RoleCode = reader.GetString(reader.GetOrdinal("role_code"));
                Session.RoleName = reader.GetString(reader.GetOrdinal("role_name"));

                reader.Close();

                if (Session.RoleCode != "admin" && Session.RoleCode != "analyst")
                {
                    using var shopCmd = new NpgsqlCommand(
                        @"SELECT es.shop_id
                          FROM employee_shop es
                          JOIN app_user au ON au.employee_id = es.employee_id
                          WHERE au.app_user_id = @id
                          ORDER BY es.start_date DESC
                          LIMIT 1", conn);
                    shopCmd.Parameters.AddWithValue("id", Session.UserId);
                    var shopResult = shopCmd.ExecuteScalar();
                    if (shopResult != null && shopResult != DBNull.Value)
                        Session.ShopId = Convert.ToInt32(shopResult);
                }

                Hide();
                var main = new MainForm();
                main.FormClosed += (_, _) =>
                {
                    txtLogin.Clear();
                    txtPassword.Clear();
                    lblError.Visible = false;
                    Show();
                    Activate();
                };
                main.Show();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка подключения к БД:\n" + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.BackgroundImageLayout = ImageLayout.Stretch;

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblError_Click(object sender, EventArgs e)
        {

        }
    }
}
