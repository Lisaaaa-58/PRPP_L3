using System;
using System.Windows.Forms;

namespace Task3
{
    public class DiscountForm : Form
    {
        private TextBox txtAmount;
        private Button btnCalculate;
        private Label lblResult;
        private Button btnBack;

        public DiscountForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtAmount = new TextBox();
            this.btnCalculate = new Button();
            this.lblResult = new Label();
            this.btnBack = new Button();
            this.SuspendLayout();

            // label for amount
            Label lblAmount = new Label();
            lblAmount.Text = "Сумма покупки:";
            lblAmount.Location = new System.Drawing.Point(30, 30);
            lblAmount.Size = new System.Drawing.Size(100, 20);

            // txtAmount
            this.txtAmount.Location = new System.Drawing.Point(140, 27);
            this.txtAmount.Size = new System.Drawing.Size(150, 22);

            // btnCalculate
            this.btnCalculate.Location = new System.Drawing.Point(30, 70);
            this.btnCalculate.Size = new System.Drawing.Size(270, 30);
            this.btnCalculate.Text = "Рассчитать скидку";
            this.btnCalculate.Click += new EventHandler(this.btnCalculate_Click);

            // lblResult
            this.lblResult.Location = new System.Drawing.Point(30, 120);
            this.lblResult.Size = new System.Drawing.Size(270, 30);
            this.lblResult.Text = "";

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(30, 160);
            this.btnBack.Size = new System.Drawing.Size(270, 30);
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // DiscountForm
            this.ClientSize = new System.Drawing.Size(334, 211);
            this.Controls.Add(lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnBack);
            this.Text = "Калькулятор скидок";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtAmount.Text, out double amount))
            {
                MessageBox.Show("Введите корректное число.", "Ошибка");
                return;
            }

            double result = CalculateDiscount(amount);
            lblResult.Text = $"Сумма со скидкой: {result:F2} руб.";
        }

        private double CalculateDiscount(double amount)
        {
            if (amount < 1000)
                return amount;
            else if (amount <= 5000)
                return amount * 0.95;
            else
                return amount * 0.90;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}