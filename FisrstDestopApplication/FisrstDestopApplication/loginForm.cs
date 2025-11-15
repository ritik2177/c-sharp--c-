using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FisrstDestopApplication
{
    public partial class loginForm : Form
    {
        public static string uname;
        public static string pass;

        public loginForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string CS = "Data Source=ECCBCA25\\SQLEXPRESS ; Database= Test; user Id= sa; password= tiger";
            SqlConnection con = new SqlConnection(CS);
            string sql = "select * from Sign_in where usr_id=@uname and usr_pass=@pwd";
            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@uname", txtUser.Text);
            cmd.Parameters.AddWithValue("@pwd", txtPassword.Text);

            try
            {
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.HasRows)
                {
                    MessageBox.Show("Login Successfull..");
                }
                else
                {
                    MessageBox.Show("username or password incorrect..");
                }
            }
            catch (SqlException e1)
            {
                MessageBox.Show(e1.Message);
            }
            finally
            {
                con.Close();
            }




            //if (string.IsNullOrEmpty(txtUser.Text))
            //{
            //    txtUser.Focus();
            //    errorProvider1.SetError(this, "please provide user name");
            //}
            //if (string.IsNullOrEmpty(txtPassword.Text))
            //{
            //    txtUser.Focus();
            //    errorProvider2.SetError(this, "please provide user name");
            //}
            //else
            //{
            //    errorProvider1.Clear();
            //    errorProvider2.Clear();
            //    MessageBox.Show("login successfully");

            //}




            //uname = txtUser.Text;
            //pass = txtPassword.Text;

            //if(uname == "admin" && pass == "1234")
            //{
            //    MessageBox.Show("login successfully");
            //    WelcomForm wf = new WelcomForm();
            //    wf.Show();
            //    this.Hide();
            //}
            //else
            //{
            //    MessageBox.Show("Incorrect username or password");
            //}
        }

        private void txtUser_Leave(object sender, EventArgs e)
        {
            
            if(string.IsNullOrEmpty(txtUser.Text))
            {
                txtUser.Focus();
                errorProvider1.SetError(this.txtUser, "plese provide user name");
            }
            else
            {
                errorProvider1.Clear();                
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                txtUser.Focus();
                errorProvider2.SetError(this.txtPassword, "plese provide user name");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            txtPassword.Text = "";
            txtUser.Text = "";
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void loginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
