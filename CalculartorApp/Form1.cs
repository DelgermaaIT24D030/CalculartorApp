using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculartorApp
{
    public partial class Form1 : Form
    {
        private double firstNum = 0;
        private double secondNum = 0;
        private double memoryValue = 0;
        private string operation = "";
        private bool isNewEntry = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string value = btn.Text.Trim();

            if (value == ".")
            {
                if (isNewEntry)
                {
                    textBox1.Text = "0.";
                    isNewEntry = false;
                }
                else if (!textBox1.Text.Contains("."))
                {
                    textBox1.Text += ".";
                }
                return;
            }

            if (isNewEntry || textBox1.Text == "0")
            {
                textBox1.Text = value;
                isNewEntry = false;
            }
            else
            {
                textBox1.Text += value;
            }
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            double currentInput = GetDisplayValue();

            if (!string.IsNullOrEmpty(operation) && !isNewEntry)
            {
                firstNum = Calculate(firstNum, currentInput, operation);
                SetDisplayValue(firstNum);
            }
            else
            {
                firstNum = currentInput;
            }

            operation = btn.Text.Trim();
            isNewEntry = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operation)) return;

            secondNum = GetDisplayValue();
            double result = Calculate(firstNum, secondNum, operation);

            SetDisplayValue(result);
            firstNum = result;
            operation = "";
            isNewEntry = true;
        }

        private double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+":
                    return a + b;
                case "-":
                    return a - b;
                case "*":
                    return a * b;
                case "/":
                    if (b == 0)
                    {
                        MessageBox.Show("Тэгд хувааж болохгүй!", "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return 0;
                    }
                    return a / b;
                default:
                    return b;
            }
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (isNewEntry) return;

            if (textBox1.Text.Length > 1)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
            else
            {
                textBox1.Text = "0";
                isNewEntry = true;
            }
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            isNewEntry = true;
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            firstNum = 0;
            secondNum = 0;
            operation = "";
            isNewEntry = true;
        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            double val = GetDisplayValue();
            double result = Math.Pow(val, 2);
            SetDisplayValue(result);
            isNewEntry = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double val = GetDisplayValue();
            if (val < 0)
            {
                MessageBox.Show("Сөрөг тооны язгуур бодох боломжгүй!", "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double result = Math.Sqrt(val);
            SetDisplayValue(result);
            isNewEntry = true;
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            double val = GetDisplayValue();
            double result = string.IsNullOrEmpty(operation) ? val / 100.0 : firstNum * (val / 100.0);
            SetDisplayValue(result);
            isNewEntry = true;
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memoryValue = 0;
        }

        private void btnMA_Click(object sender, EventArgs e)
        {
            SetDisplayValue(memoryValue);
            isNewEntry = true;
        }

        private void btnMS_Click(object sender, EventArgs e)
        {
            memoryValue = GetDisplayValue();
            isNewEntry = true;
        }

        private void btnMPlus_Click(object sender, EventArgs e)
        {
            memoryValue += GetDisplayValue();
            isNewEntry = true;
        }

        private double GetDisplayValue()
        {
            double.TryParse(textBox1.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double val);
            return val;
        }

        private void SetDisplayValue(double val)
        {
            textBox1.Text = val.ToString(CultureInfo.InvariantCulture);
        }
    }
}