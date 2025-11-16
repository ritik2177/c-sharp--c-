using System;
using System.Windows.Forms;

namespace Form1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void addBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(txtnum1.Text);
                int num2 = Convert.ToInt32(txtnum2.Text);
                int c = num1 + num2;
                resultLb.Visible = true;
                resultLb.Text = "Result : " + c;
            }
            catch
            {
                MessageBox.Show("Enter wrong value");
            }
        }

        private void subBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(txtnum1.Text);
                int num2 = Convert.ToInt32(txtnum2.Text);
                int c = num1 - num2;
                resultLb.Visible = true;
                resultLb.Text = "Result : " + c;
            }
            catch
            {
                MessageBox.Show("Enter wrong value");
            }
        }

        private void mulBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(txtnum1.Text);
                int num2 = Convert.ToInt32(txtnum2.Text);
                int c = num1 * num2;
                resultLb.Visible = true;
                resultLb.Text = "Result : " + c;
            }
            catch
            {
                MessageBox.Show("Enter wrong value");
            }
        }

        private void divBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(txtnum1.Text);
                int num2 = Convert.ToInt32(txtnum2.Text);
                int c = num1 / num2;
                resultLb.Visible = true;
                resultLb.Text = "Result : " + c;
            }
            catch
            {
                MessageBox.Show("Enter wrong value");
            }
        }
    }
}
