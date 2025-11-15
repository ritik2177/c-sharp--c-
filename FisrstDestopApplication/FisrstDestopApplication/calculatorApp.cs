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
    public partial class calculatorApp : Form
    {
        public calculatorApp()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "" && textBox2.Text != "") {
                int num1 = Convert.ToInt32(textBox1.Text);
                int num2 = Convert.ToInt32(textBox2.Text);

                int result = num1 + num2;
                label3.Visible = true;
                label3.Text = "Result is " + result;
                }
                else
                {
                    label3.Visible = true;
                    label3.Text = "Please Enter Fist and Second Number";
                }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            int result = num1 - num2;
            label3.Visible = true;
            label3.Text = "Result is " + result;
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(textBox1.Text);
                int num2 = Convert.ToInt32(textBox2.Text);

                int result = num1 * num2;
                label3.Visible = true;
                label3.Text = "Result is " + result;
            }
            catch (FormatException)
            {
                label3.Visible = true;
                label3.Text = "we can only enter integer value";
            }
            catch (Exception)
            {
                label3.Visible = true;
                label3.Text = "please inter valid input";
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(textBox1.Text);
                int num2 = Convert.ToInt32(textBox2.Text);

                int result = num1 / num2;
                label3.Visible = true;
                label3.Text = "Result is " + result;
            }
            catch (FormatException)
            {
                label3.Visible = true;
                label3.Text = "we can only enter integer value";
            }
            catch (DivideByZeroException)
            {
                label3.Visible = true;
                label3.Text = "we can not divide by zero";
            }
            catch (Exception) {
                label3.Visible = true;
                label3.Text = "please inter valid input";
            }
            

        }
    }
}
