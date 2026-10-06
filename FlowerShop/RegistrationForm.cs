using System;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace FlowerShop
{
    public partial class RegistrationForm : Form
    {
        private TextBox txtFullName, txtPhone, txtEmail, txtLogin, txtPassword, txtPasswordConfirm;
        private ComboBox cbCity;
        private Label lblError;
        private Button btnRegister;

        public RegistrationForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Регистрация продавца";
            Size = new Size(560, 580);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.White;

            Controls.Add(new Label
            {
                Text = "🌸 Регистрация продавца",
                Left = 0,
                Top = 15,
                Width = 560,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 84, 130)
            });

            Controls.Add(new Label
            {
                Text = "После регистрации аккаунт будет активирован менеджером",
                Left = 0,
                Top = 48,
                Width = 560,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            });

            int y = 85;
            txtFullName = AddField("ФИО *:", ref y);
            txtPhone = AddField("Телефон *:", ref y);
            Controls.Add(new Label
            {
                Text = "11 цифр, без пробелов (например, 79161234567)",
                Left = 170,
                Top = y - 15,
                Width = 350,
                Height = 15,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray
            });
            txtEmail = AddField("Email:", ref y);

            Controls.Add(new Label
            {
                Text = "Город *:",
                Left = 30,
                Top = y + 5,
                Width = 130,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            cbCity = new ComboBox
            {
                Left = 170,
                Top = y,
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            var cityDt = Db.Query("SELECT city_id, name FROM city ORDER BY name");
            cbCity.DataSource = cityDt;
            cbCity.DisplayMember = "name";
            cbCity.ValueMember = "city_id";
            Controls.Add(cbCity);
            y += 40;

            txtLogin = AddField("Логин *:", ref y);
            txtPassword = AddField("Пароль *:", ref y, isPassword: true);
            txtPasswordConfirm = AddField("Повтор пароля *:", ref y, isPassword: true);

            lblError = new Label
            {
                Left = 30,
                Top = y,
                Width = 490,
                Height = 40,
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Visible = false
            };
            Controls.Add(lblError);
            y += 45;

            btnRegister = new Button
            {
                Text = "Зарегистрироваться",
                Left = 170,
                Top = y,
                Width = 200,
                Height = 38,
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            Controls.Add(btnRegister);

            var btnCancel = new Button
            {
                Text = "Отмена",
                Left = 380,
                Top = y,
                Width = 140,
                Height = 38,
                BackColor = Color.FromArgb(220, 220, 220),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnCancel.Click += (_, _) => Close();
            Controls.Add(btnCancel);

            AcceptButton = btnRegister;
            CancelButton = btnCancel;
        }

        private TextBox AddField(string label, ref int y, bool isPassword = false)
        {
            Controls.Add(new Label
            {
                Text = label,
                Left = 30,
                Top = y + 5,
                Width = 130,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            var tb = new TextBox
            {
                Left = 170,
                Top = y,
                Width = 350,
                Font = new Font("Segoe UI", 10),
                PasswordChar = isPassword ? '●' : '\0'
            };
            Controls.Add(tb);
            y += 40;
            return tb;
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
    }
}
