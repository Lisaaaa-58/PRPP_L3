using System;
using System.Windows.Forms;

namespace Task3
{
    public class TemperatureForm : Form
    {
        private TextBox txtCelsius;
        private TextBox txtFahrenheit;
        private Button btnToFahrenheit;
        private Button btnToCelsius;
        private Label lblFahrenheit;
        private Label lblCelsius;
        private Button btnBack;

        public TemperatureForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtCelsius = new TextBox();
            this.txtFahrenheit = new TextBox();
            this.btnToFahrenheit = new Button();
            this.btnToCelsius = new Button();
            this.lblFahrenheit = new Label();
            this.lblCelsius = new Label();
            this.btnBack = new Button();
            this.SuspendLayout();

            // Label for Celsius
            Label lblCelsiusPrompt = new Label();
            lblCelsiusPrompt.Text = "Градусы Цельсия:";
            lblCelsiusPrompt.Location = new System.Drawing.Point(30, 30);
            lblCelsiusPrompt.Size = new System.Drawing.Size(120, 20);

            // txtCelsius
            this.txtCelsius.Location = new System.Drawing.Point(160, 27);
            this.txtCelsius.Size = new System.Drawing.Size(100, 22);

            // btnToFahrenheit
            this.btnToFahrenheit.Location = new System.Drawing.Point(280, 25);
            this.btnToFahrenheit.Size = new System.Drawing.Size(120, 30);
            this.btnToFahrenheit.Text = "→ °F";
            this.btnToFahrenheit.Click += new EventHandler(this.btnToFahrenheit_Click);

            // lblFahrenheit (result)
            this.lblFahrenheit.Location = new System.Drawing.Point(420, 30);
            this.lblFahrenheit.Size = new System.Drawing.Size(120, 20);
            this.lblFahrenheit.Text = "";

            // Label for Fahrenheit
            Label lblFahrenheitPrompt = new Label();
            lblFahrenheitPrompt.Text = "Градусы Фаренгейта:";
            lblFahrenheitPrompt.Location = new System.Drawing.Point(30, 80);
            lblFahrenheitPrompt.Size = new System.Drawing.Size(130, 20);

            // txtFahrenheit
            this.txtFahrenheit.Location = new System.Drawing.Point(160, 77);
            this.txtFahrenheit.Size = new System.Drawing.Size(100, 22);

            // btnToCelsius
            this.btnToCelsius.Location = new System.Drawing.Point(280, 75);
            this.btnToCelsius.Size = new System.Drawing.Size(120, 30);
            this.btnToCelsius.Text = "→ °C";
            this.btnToCelsius.Click += new EventHandler(this.btnToCelsius_Click);

            // lblCelsius (result)
            this.lblCelsius.Location = new System.Drawing.Point(420, 80);
            this.lblCelsius.Size = new System.Drawing.Size(120, 20);
            this.lblCelsius.Text = "";

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(30, 130);
            this.btnBack.Size = new System.Drawing.Size(510, 30);
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // TemperatureForm
            this.ClientSize = new System.Drawing.Size(584, 181);
            this.Controls.Add(lblCelsiusPrompt);
            this.Controls.Add(this.txtCelsius);
            this.Controls.Add(this.btnToFahrenheit);
            this.Controls.Add(this.lblFahrenheit);
            this.Controls.Add(lblFahrenheitPrompt);
            this.Controls.Add(this.txtFahrenheit);
            this.Controls.Add(this.btnToCelsius);
            this.Controls.Add(this.lblCelsius);
            this.Controls.Add(this.btnBack);
            this.Text = "Конвертер температуры";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtCelsius.Text, out double celsius))
            {
                MessageBox.Show("Введите корректное число.", "Ошибка");
                return;
            }
            double fahrenheit = CelsiusToFahrenheit(celsius);
            lblFahrenheit.Text = $"{fahrenheit:F2} °F";
        }

        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtFahrenheit.Text, out double fahrenheit))
            {
                MessageBox.Show("Введите корректное число.", "Ошибка");
                return;
            }
            double celsius = FahrenheitToCelsius(fahrenheit);
            lblCelsius.Text = $"{celsius:F2} °C";
        }

        private double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}