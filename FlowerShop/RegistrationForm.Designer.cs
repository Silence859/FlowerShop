namespace FlowerShop
{
    partial class RegistrationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            lblEmail = new Label();
            lblCity = new Label();
            lblLogin = new Label();
            lblPassword = new Label();
            lblPasswordConfirm = new Label();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            txtPasswordConfirm = new TextBox();
            cbCity = new ComboBox();
            btnCancel = new Button();
            btnRegister = new Button();
            lblError = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(188, 9);
            label1.Name = "label1";
            label1.Size = new Size(270, 32);
            label1.TabIndex = 0;
            label1.Text = " Регистрация продавца";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlDark;
            label2.Location = new Point(162, 51);
            label2.Name = "label2";
            label2.Size = new Size(395, 64);
            label2.TabIndex = 1;
            label2.Text = "После регистрации аккаунт будет \r\n      активирован менеджером";
            // 
            // lblFullName
            // 
            lblFullName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(22, 128);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(89, 32);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "ФИО *:";
            // 
            // txtFullName
            // 
            txtFullName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtFullName.Location = new Point(150, 125);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(428, 39);
            txtFullName.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(22, 170);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(115, 32);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Телефон:";
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(22, 211);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(76, 32);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email:";
            lblEmail.Click += label5_Click;
            // 
            // lblCity
            // 
            lblCity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblCity.AutoSize = true;
            lblCity.Location = new Point(22, 252);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(85, 32);
            lblCity.TabIndex = 6;
            lblCity.Text = "Город:";
            // 
            // lblLogin
            // 
            lblLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(22, 297);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(86, 32);
            lblLogin.TabIndex = 7;
            lblLogin.Text = "Логин:";
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(22, 342);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(101, 32);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Пароль:";
            // 
            // lblPasswordConfirm
            // 
            lblPasswordConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblPasswordConfirm.AutoSize = true;
            lblPasswordConfirm.Location = new Point(22, 383);
            lblPasswordConfirm.Name = "lblPasswordConfirm";
            lblPasswordConfirm.Size = new Size(103, 64);
            lblPasswordConfirm.TabIndex = 9;
            lblPasswordConfirm.Text = "Повтор \r\nпароля:";
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.Location = new Point(150, 170);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(428, 39);
            txtPhone.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(150, 211);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(428, 39);
            txtEmail.TabIndex = 11;
            // 
            // txtLogin
            // 
            txtLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLogin.Location = new Point(150, 297);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(428, 39);
            txtLogin.TabIndex = 12;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(150, 342);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(428, 39);
            txtPassword.TabIndex = 13;
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPasswordConfirm.Location = new Point(150, 383);
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PasswordChar = '●';
            txtPasswordConfirm.Size = new Size(428, 39);
            txtPasswordConfirm.TabIndex = 14;
            // 
            // cbCity
            // 
            cbCity.FormattingEnabled = true;
            cbCity.Location = new Point(150, 252);
            cbCity.Name = "cbCity";
            cbCity.Size = new Size(428, 40);
            cbCity.TabIndex = 15;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(384, 473);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Green;
            btnRegister.BackgroundImageLayout = ImageLayout.None;
            btnRegister.ForeColor = SystemColors.ButtonHighlight;
            btnRegister.Location = new Point(62, 473);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(246, 46);
            btnRegister.TabIndex = 17;
            btnRegister.Text = "Зарегестрироваться";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += BtnRegister_Click;
            // 
            // lblError
            // 
            lblError.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblError.AutoSize = true;
            lblError.Location = new Point(131, 542);
            lblError.Name = "lblError";
            lblError.Size = new Size(273, 32);
            lblError.TabIndex = 18;
            lblError.Text = "Сообщение об ошибке";
            // 
            // RegistrationForm
            // 
            AcceptButton = btnRegister;
            AutoScaleMode = AutoScaleMode.None;
            CancelButton = btnCancel;
            ClientSize = new Size(618, 619);
            Controls.Add(lblError);
            Controls.Add(btnRegister);
            Controls.Add(btnCancel);
            Controls.Add(cbCity);
            Controls.Add(txtPasswordConfirm);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPasswordConfirm);
            Controls.Add(lblPassword);
            Controls.Add(lblLogin);
            Controls.Add(lblCity);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Регистрация продавца";
            Load += RegistrationForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblFullName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblCity;
        private Label lblLogin;
        private Label lblPassword;
        private Label lblPasswordConfirm;
        private ComboBox cbCity;
        private Button btnCancel;
        private Label lblError;
    }
}