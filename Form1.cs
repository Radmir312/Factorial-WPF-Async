using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxNumber.Text, out int number))
            {
                lblResult.Text = "Введите число";
                return;
            }

            if (number < 0)
            {
                lblResult.Text = "Число должно быть положительным";
                return;
            }

            btnCalculate.Enabled = false;
            lblResult.Text = "Считаем...";

            long factorial = await CalculateFactorial(number);
            lblResult.Text = $"{number}! = {factorial}";

            btnCalculate.Enabled = true;
        }

        private Task<long> CalculateFactorial(int n)
        {
            return Task.Run(() =>
            {
                if (n == 0) return 1;

                long result = 1;
                for (int i = 1; i <= n; i++)
                {
                    result *= i;
                }
                return result;
            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}