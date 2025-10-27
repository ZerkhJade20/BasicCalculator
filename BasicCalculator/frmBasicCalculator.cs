using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    public partial class frmBasicCalculator : Form
    {
        public frmBasicCalculator()
        {
            InitializeComponent();
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbSymbols.Items.Add("+");
            cmbSymbols.Items.Add("-");
            cmbSymbols.Items.Add("*");
            cmbSymbols.Items.Add("/");
        }
         
        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                float num1 = float.Parse(txtNum1.Text);
                float num2 = float.Parse(txtNum2.Text);
                float result = 0;

                string symbols = cmbSymbols.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(symbols))
                {
                    MessageBox.Show("Please select an operation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                switch (symbols)
                {
                    case "+":
                        result = BasicComputation.Addition(num1, num2);
                        break;
                    case "-":
                        result = BasicComputation.Subtraction(num1, num2);
                        break;
                    case "*":
                        result = BasicComputation.Multiplication(num1, num2);
                        break;
                    case "/":
                        result = BasicComputation.Divide(num1, num2);
                        break;
                    default:
                        MessageBox.Show("Invalid operation selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }
                lblTotal.Text = result.ToString();

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }




        }
    }
}
