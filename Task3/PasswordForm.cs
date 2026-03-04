using System;
using System.Windows.Forms;

namespace Task3
{
    public class PasswordForm : Form
    {
        private TextBox txtPassword;
        private Button btnCheck;
        private Label lblStrength;
        private Button btnBack;

        public PasswordForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtPassword = new TextBox();
            this.btnCheck = new Button();
            this.lblStrength = new Label();
            this.btnBack = new Button();
            this.SuspendLayout();

            // label for password
            Label lblPrompt = new Label();
            lblPrompt.Text = "Пароль:";
            lblPrompt.Location = new System.Drawing.Point(30, 30);
            lblPrompt.Size = new System.Drawing.Size(60, 20);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(100, 27);
            this.txtPassword.Size = new System.Drawing.Size(200, 22);
            this.txtPassword.UseSystemPasswordChar = true;

            // btnCheck
            this.btnCheck.Location = new System.Drawing.Point(30, 70);
            this.btnCheck.Size = new System.Drawing.Size(270, 30);
            this.btnCheck.Text = "Проверить надёжность";
            this.btnCheck.Click += new EventHandler(this.btnCheck_Click);

            // lblStrength
            this.lblStrength.Location = new System.Drawing.Point(30, 120);
            this.lblStrength.Size = new System.Drawing.Size(270, 30);
            this.lblStrength.Text = "";

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(30, 160);
            this.btnBack.Size = new System.Drawing.Size(270, 30);
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // PasswordForm
            this.ClientSize = new System.Drawing.Size(334, 211);
            this.Controls.Add(lblPrompt);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.lblStrength);
            this.Controls.Add(this.btnBack);
            this.Text = "Проверка пароля";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            bool lengthOk = CheckPasswordLength(password);
            bool digitsOk = CheckPasswordDigits(password);

            string strength;
            if (lengthOk && digitsOk)
                strength = "Надёжный пароль";
            else if (lengthOk || digitsOk)
                strength = "Средний пароль";
            else
                strength = "Слабый пароль";

            lblStrength.Text = strength;
        }

        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        private bool CheckPasswordDigits(string password)
        {
            foreach (char c in password)
                if (char.IsDigit(c)) return true;
            return false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}