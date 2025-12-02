using System;
using System.Data;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private string currentInput = "";
        private bool isResultDisplayed = false;

        public Form1()
        {
            InitializeComponent();
            textBox_Result.Text = "0";
        }

        // Handle number button clicks
        private void Number_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // If result was just displayed, start fresh
            if (isResultDisplayed)
            {
                currentInput = "";
                isResultDisplayed = false;
            }

            // Append the number to current input
            currentInput += button.Text;
            textBox_Result.Text = currentInput;
        }

        // Handle operator button clicks (+, -, ×, ÷)
        private void Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            isResultDisplayed = false;

            if (string.IsNullOrEmpty(currentInput))
            {
                currentInput = "0";
            }

            // Convert display operators to calculation operators
            string operatorSymbol = button.Text;
            if (operatorSymbol == "×") operatorSymbol = "*";
            if (operatorSymbol == "÷") operatorSymbol = "/";

            // Prevent consecutive operators
            if (currentInput.Length > 0)
            {
                char lastChar = currentInput[currentInput.Length - 1];
                if (lastChar == '+' || lastChar == '-' || lastChar == '*' || lastChar == '/')
                {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
                }
            }

            currentInput += operatorSymbol;
            textBox_Result.Text = currentInput.Replace("*", "×").Replace("/", "÷");
        }

        // Handle bracket button clicks
        private void Bracket_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            isResultDisplayed = false;

            currentInput += button.Text;
            textBox_Result.Text = currentInput.Replace("*", "×").Replace("/", "÷");
        }

        // Handle decimal point button click
        private void Decimal_Click(object sender, EventArgs e)
        {
            if (isResultDisplayed)
            {
                currentInput = "0";
                isResultDisplayed = false;
            }

            // Check if current number already has a decimal point
            string[] tokens = currentInput.Split(new char[] { '+', '-', '*', '/', '(', ')' });
            string lastToken = tokens[tokens.Length - 1];

            if (!lastToken.Contains("."))
            {
                if (string.IsNullOrEmpty(lastToken))
                {
                    currentInput += "0.";
                }
                else
                {
                    currentInput += ".";
                }
                textBox_Result.Text = currentInput.Replace("*", "×").Replace("/", "÷");
            }
        }

        // Handle equals button click
        private void Equals_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentInput))
                {
                    return;
                }

                // Evaluate the expression
                var result = EvaluateExpression(currentInput);

                // Format the result
                if (result % 1 == 0)
                {
                    textBox_Result.Text = result.ToString("0");
                }
                else
                {
                    textBox_Result.Text = result.ToString("G10");
                }

                currentInput = textBox_Result.Text;
                isResultDisplayed = true;
            }
            catch (Exception ex)
            {
                textBox_Result.Text = "Error";
                currentInput = "";
                isResultDisplayed = true;
            }
        }

        // Clear all (C button)
        private void Clear_Click(object sender, EventArgs e)
        {
            currentInput = "";
            textBox_Result.Text = "0";
            isResultDisplayed = false;
        }

        // Clear entry (CE button)
        private void ClearEntry_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                currentInput = currentInput.Substring(0, Math.Max(0, currentInput.Length - 1));
                textBox_Result.Text = string.IsNullOrEmpty(currentInput) ? "0" : currentInput.Replace("*", "×").Replace("/", "÷");
            }
        }

        // Expression evaluator with proper operator precedence
        private double EvaluateExpression(string expression)
        {
            try
            {
                // Use DataTable.Compute for safe expression evaluation
                DataTable dt = new DataTable();
                var result = dt.Compute(expression, "");
                return Convert.ToDouble(result);
            }
            catch
            {
                throw new InvalidOperationException("Invalid expression");
            }
        }

        // Optional: Handle keyboard input
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Number keys
            if (keyData >= Keys.D0 && keyData <= Keys.D9)
            {
                int number = (int)keyData - (int)Keys.D0;
                currentInput += number.ToString();
                textBox_Result.Text = currentInput.Replace("*", "×").Replace("/", "÷");
                return true;
            }

            // Numpad keys
            if (keyData >= Keys.NumPad0 && keyData <= Keys.NumPad9)
            {
                int number = (int)keyData - (int)Keys.NumPad0;
                currentInput += number.ToString();
                textBox_Result.Text = currentInput.Replace("*", "×").Replace("/", "÷");
                return true;
            }

            // Operators
            switch (keyData)
            {
                case Keys.Add:
                case Keys.Oemplus:
                    button_Add.PerformClick();
                    return true;
                case Keys.Subtract:
                case Keys.OemMinus:
                    button_Sub.PerformClick();
                    return true;
                case Keys.Multiply:
                    button_Mul.PerformClick();
                    return true;
                case Keys.Divide:
                    button_Div.PerformClick();
                    return true;
                case Keys.Enter:
                    button_Equal.PerformClick();
                    return true;
                case Keys.Decimal:
                case Keys.OemPeriod:
                    button_Decimal.PerformClick();
                    return true;
                case Keys.Back:
                    button_CE.PerformClick();
                    return true;
                case Keys.Escape:
                    button_Clear.PerformClick();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}