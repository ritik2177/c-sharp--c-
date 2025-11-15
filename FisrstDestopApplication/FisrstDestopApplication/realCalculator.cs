using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FisrstDestopApplication
{
    public partial class realCalculator : Form
    {
        public realCalculator()
        {
            InitializeComponent();
        }

        string str = "";
        double num1, num2, res = 0;
        string op = "";
        private void button7_Click(object sender, EventArgs e)
        {
            str = str + nineBtn.Text;
            resultText.Text = str;
        }

        

        private void button9_Click(object sender, EventArgs e)
        {
            str = str + fourBtn.Text;
            resultText.Text = str;
        }

        private void sevenBtn_Click(object sender, EventArgs e)
        {
            str = str + sevenBtn.Text;
            resultText.Text = str;
        }

        private void eightBtn_Click(object sender, EventArgs e)
        {
            
            str = str + eightBtn.Text;
            resultText.Text = str;
        }

        private void fiveBtn_Click(object sender, EventArgs e)
        {
            str = str + fiveBtn.Text;
            resultText.Text = str;
        }

        private void sixBtn_Click(object sender, EventArgs e)
        {
            str = str + sixBtn.Text;
            resultText.Text = str;
        }

        private void oneBtn_Click(object sender, EventArgs e)
        {
            str = str + oneBtn.Text;
            resultText.Text = str;
        }

        private void twoBtn_Click(object sender, EventArgs e)
        {
            str = str + twoBtn.Text;
            resultText.Text = str;
        }

        private void threeBtn_Click(object sender, EventArgs e)
        {
            str = str + threeBtn.Text;
            resultText.Text = str;
        }

        private void zeroBtn_Click(object sender, EventArgs e)
        {
            str = str + zeroBtn.Text;
            resultText.Text = str;
        }

        private void addAdd_Click(object sender, EventArgs e)
        {
            num1 = Double.Parse(resultText.Text);
            label1.Text = label1.Text + " " + resultText.Text;
            resultText.Clear();
            op = addAdd.Text;
            resultText.Text = op;
            label1.Text = label1.Text + " " + resultText.Text;
            str = "";
        }

        private void subBtn_Click(object sender, EventArgs e)
        {
            num1 = Double.Parse(resultText.Text);
            label1.Text = label1.Text + " " + resultText.Text;
            resultText.Clear();
            op = subBtn.Text;
            resultText.Text = op;
            label1.Text = label1.Text + " " + resultText.Text;
            str = "";
        }

        private void modulBtn_Click(object sender, EventArgs e)
        {
            num1 = Double.Parse(resultText.Text);
            label1.Text = label1.Text + " " + resultText.Text;
            resultText.Clear();
            op = modulBtn.Text;
            resultText.Text = op;
            label1.Text = label1.Text + " " + resultText.Text;
            str = "";
        }

        private void clsBtn_Click(object sender, EventArgs e)
        {

        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            resultText.Clear();
            label1.Text = "";
            num1 = 0;
            num2 = 0;
        }

        private void resultText_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void equalBtn_Click(object sender, EventArgs e)
        {
            try {
            num2 = Double.Parse(resultText.Text);
            label1.Text = label1.Text + " " + resultText.Text;

            switch (op)
            {
                case "/":
                    res = num1 / num2;
                    break;
                case "%":
                    res = num1 % num2;
                    break;
                case "*":
                    res = num1 * num2;
                    break;
                case "+":
                    res = num1 + num2;
                    break;
                case "-":
                    res = num1 - num2;
                    break;
            }
            str = "";        
                resultText.Text = "" + res;
                label1.Text = label1.Text + " = " + resultText.Text;
            }
            catch (Exception)
            {
                label1.Text = "Enter valid input";
            }
        }

        private void divBtn_Click(object sender, EventArgs e)
        {
            try { 
            num1 = Double.Parse(resultText.Text);
            label1.Text = label1.Text + " " + resultText.Text;
            resultText.Clear();
            op = divBtn.Text;
            resultText.Text = op;
            label1.Text = label1.Text + " " + resultText.Text;
            str = "";
        }
            catch (Exception)
            {
                label1.Text = "Enter valid input";
            }

}
        private void button8_Click(object sender, EventArgs e)
        {
            num1 = Double.Parse(resultText.Text);
            label1.Text = label1.Text + " " + resultText.Text;
            resultText.Clear();
            op = mulBtn.Text;
            resultText.Text = op;
            label1.Text = label1.Text + " " + resultText.Text;
            str = "";
        }
    }
}
