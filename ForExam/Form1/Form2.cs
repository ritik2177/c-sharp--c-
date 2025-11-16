using System;
using System.Windows.Forms;

namespace Form1
{

    public partial class Form2 : Form
    {
        public static string username = "";
        public static string password = "";

        public Form2()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            username = txtUser.Text;
            password = txtPass.Text;

            if(username == "admin" && password == "1234")
            {
                MessageBox.Show("loggin successfull");
            }
            else
            {
                MessageBox.Show("loggin fail");
            }

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
