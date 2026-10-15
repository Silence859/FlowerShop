using System;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace FlowerShop
{
    public partial class RegistrationForm : Form
    {

        private TextBox txtFullName, txtPhone, txtEmail, txtLogin, txtPassword, txtPasswordConfirm;
        private Button btnRegister;

        public RegistrationForm()
        {
            InitializeComponent();
            LoadCities();

        }

        private void LoadCities()
        {
            var cityDt = Db.Query("SELECT city_id, name FROM city ORDER BY name");
            cbCity.DataSource = cityDt;
            cbCity.DisplayMember = "name";
            cbCity.ValueMember = "city_id";
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            var fullName = txtFullName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var email = txtEmail.Text.Trim();
            var login = txtLogin.Text.Trim();
            var pwd = txtPassword.Text;
            var pwd2 = txtPasswordConfirm.Text;
            int cityId = Convert.ToInt32(cbCity.SelectedValue);

            if (fullName.Length < 5) { ShowError("Введите полное ФИО"); return; }
            if (phone.Length != 11 || !long.TryParse(phone, out _))
            { ShowError("Телефон — 11 цифр без пробелов"); return; }
            if (login.Length < 3) { ShowError("Логин — минимум 3 символа"); return; }
            if (login.Length > 50) { ShowError("Логин — не более 50 символов"); return; }
            if (pwd.Length < 6) { ShowError("Пароль — минимум 6 символов"); return; }
            if (pwd != pwd2) { ShowError("Пароли не совпадают"); return; }

            try
            {
                var loginExists = Convert.ToInt64(Db.Scalar(
                    "SELECT COUNT(*) FROM app_user WHERE login = @l",
                    new NpgsqlParameter("l", login))) > 0;
                if (loginExists) { ShowError("Логин уже занят"); return; }

                using var conn = Db.Open();
                using var tx = conn.BeginTransaction();

                int employeeId;
                using (var cmd = new NpgsqlCommand(@"
                    INSERT INTO employee (city_id, full_name, position, phone, email, hire_date)
                    VALUES (@city, @fn, 'seller'::employee_position, @ph, @em, CURRENT_DATE)
                    RETURNING employee_id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("city", cityId);
                    cmd.Parameters.AddWithValue("fn", fullName);
                    cmd.Parameters.AddWithValue("ph", phone);
                    cmd.Parameters.AddWithValue("em", string.IsNullOrWhiteSpace(email)
                                                        ? (object)DBNull.Value : email);
                    employeeId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string hash;
                using (var cmd = new NpgsqlCommand(
                    "SELECT crypt(@p, gen_salt('bf', 12))", conn, tx))
                {
                    cmd.Parameters.AddWithValue("p", pwd);
                    hash = cmd.ExecuteScalar().ToString();
                }

                using (var cmd = new NpgsqlCommand(@"
                    INSERT INTO app_user (employee_id, role_id, login, password_hash, is_active, created_at)
                    VALUES (@emp, (SELECT role_id FROM role WHERE code='seller'),
                            @login, @hash, FALSE, NOW())", conn, tx))
                {
                    cmd.Parameters.AddWithValue("emp", employeeId);
                    cmd.Parameters.AddWithValue("login", login);
                    cmd.Parameters.AddWithValue("hash", hash);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();

                MessageBox.Show(
                    "Заявка отправлена!\n\n" +
                    "Ваш аккаунт ожидает верификации менеджером.\n" +
                    "После активации вы сможете войти в систему.",
                    "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {

        }
    }
}
