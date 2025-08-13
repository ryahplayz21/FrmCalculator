using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FrmCalculator.FrmCalcu;

namespace FrmCalculator
{
    public partial class Form1 : Form
    {
        CalculatorClass cal;
        double num1, num2;
        
        public Form1()
        {

            InitializeComponent();
            cal = new CalculatorClass();
            cbOperator.Items.Add("+");
            cbOperator.Items.Add("-");
            cbOperator.Items.Add("*");
            cbOperator.Items.Add("/");

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNum1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxNum2_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBoxAns_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDisplayTotal_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LabelAnswer_Click(object sender, EventArgs e)
        {

        }

        private void button1Cal_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(textBoxNum1.Text);
            num2 = Convert.ToDouble(textBoxNum2.Text);
            String op = cbOperator.SelectedItem.ToString();
            double result = 0;
            switch (op)
            {
                case "+":
                    result = cal.GetSum(num1, num2);
                    break;

                case "-":
                    result = cal.GetDifference(num2, num1);

                    break;
                case "*":
                    result = cal.GetProduct(num1, num2);
                    break;
                case "/":
                    result = cal.GetQuotient(num1, num2);
                    break;
            }
            lblDisplayTotal.Text = result.ToString();
        }
    }
}
