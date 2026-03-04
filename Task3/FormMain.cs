using System;
using System.Windows.Forms;

namespace Task3
{
    public class FormMain : Form
    {
        private Button btnDiscount;
        private Button btnPassword;
        private Button btnTemperature;

        public FormMain()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnDiscount = new Button();
            this.btnPassword = new Button();
            this.btnTemperature = new Button();
            this.SuspendLayout();

            // btnDiscount
            this.btnDiscount.Location = new System.Drawing.Point(50, 30);
            this.btnDiscount.Size = new System.Drawing.Size(200, 40);
            this.btnDiscount.Text = "Калькулятор скидок";
            this.btnDiscount.Click += new EventHandler(this.btnDiscount_Click);

            // btnPassword
            this.btnPassword.Location = new System.Drawing.Point(50, 80);
            this.btnPassword.Size = new System.Drawing.Size(200, 40);
            this.btnPassword.Text = "Проверка пароля";
            this.btnPassword.Click += new EventHandler(this.btnPassword_Click);

            // btnTemperature
            this.btnTemperature.Location = new System.Drawing.Point(50, 130);
            this.btnTemperature.Size = new System.Drawing.Size(200, 40);
            this.btnTemperature.Text = "Конвертер температуры";
            this.btnTemperature.Click += new EventHandler(this.btnTemperature_Click);

            // FormMain
            this.ClientSize = new System.Drawing.Size(300, 200);
            this.Controls.Add(this.btnTemperature);
            this.Controls.Add(this.btnPassword);
            this.Controls.Add(this.btnDiscount);
            this.Text = "Главное меню";
            this.ResumeLayout(false);
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            using (var form = new DiscountForm())
                form.ShowDialog();
        }

        private void btnPassword_Click(object sender, EventArgs e)
        {
            using (var form = new PasswordForm())
                form.ShowDialog();
        }

        private void btnTemperature_Click(object sender, EventArgs e)
        {
            using (var form = new TemperatureForm())
                form.ShowDialog();
        }
    }
}