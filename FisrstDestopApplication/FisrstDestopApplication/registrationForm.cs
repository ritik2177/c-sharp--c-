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
    public partial class registrationForm : Form
    {
        public static string name = "";
        public static string fname = "";
        public static string mname = "";
        public static string mail = "";
        public static int mob;
        public static string address = "";
        public static string gender = "";
        public static string dob = "";
        public static string lang = "";
        public static string qual = "";
        public static string city = "";
        public static string country = "";
        public static int age;
        public static string ms = "";



        private void dataBind()
        {
            string CS = "Data Source=ECCBCA25\\SQLEXPRESS ; Database= Master; user Id= sa; password= tiger";
            SqlConnection con = new SqlConnection(CS);
            string sql = "Select * from student";
            SqlDataAdapter sda = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private string getGender()
        {

            if (rbfimale.Checked == true)
            {
                gender = rbfimale.Text;
            }
            else if (rbmale.Checked == true)
            {
                gender = rbmale.Text;
            }
            else if (rbother.Checked == true)
            {
                gender = rbother.Text;
            }
            else
            {
                gender = "please select gender";
            }
            return gender;
        }

        public static string input = "";
        public registrationForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {

            name = textname.Text;
            fname = textfname.Text;
            mname = textmname.Text;
            mail = textmail.Text;
            address = textaddress.Text;
            mob = int.Parse(textmobile.Text);
            dob = dtpdob.Value.ToString();

            string g = getGender();
            qual = cmbqualification.Text;
            city = cmbcity.Text;
            country = cmbcountry.Text;
            age = int.Parse(cmbage.Text);
            ms = cmbms.Text;

            string CS = "Data Source=ECCBCA25\\SQLEXPRESS ; Database= Master; user Id= sa; password= tiger";
            SqlConnection con = new SqlConnection(CS);
            string query = "insert into student values(@sname,@fname, @mname, @dob, @address, @qual, @city, @country, @gender, @mail, @mob, @age, @marr, @lang)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@sname", name);
            cmd.Parameters.AddWithValue("@fname", fname);
            cmd.Parameters.AddWithValue("@mname", mname);
            cmd.Parameters.AddWithValue("@dob", dob);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@qual", qual);
            cmd.Parameters.AddWithValue("@city", city);
            cmd.Parameters.AddWithValue("@country", country);
            cmd.Parameters.AddWithValue("@gender", g);
            cmd.Parameters.AddWithValue("@mail", mail);
            cmd.Parameters.AddWithValue("@mob", mob);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@marr", ms);
            cmd.Parameters.AddWithValue("@lang", lang);


            try
            {
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show(row + "recode inserted successfully");
                    dataBind();
                }
                else
                {
                    MessageBox.Show("Failed to insert");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }


            MessageBox.Show(lang);
            WelcomForm wf = new WelcomForm();
            wf.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void registrationForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'masterDataSet.student' table. You can move, or remove it, as needed.
            this.studentTableAdapter.Fill(this.masterDataSet.student);

        }

        private void cbhindi_CheckedChanged(object sender, EventArgs e)
        {
            if(cbhindi.Checked == true)
            {
                lang = cbhindi.Text + " ";
            }
            else
            {
                lang = "";
            }
        }
        private void cbmarathi_CheckedChanged(object sender, EventArgs e)
        {
            if (cbmarathi.Checked == true)
            {
                lang += cbmarathi.Text;
            }
            else
            {
                lang = "";
            }
        }

        private void cbenglish_CheckedChanged(object sender, EventArgs e)
        {
            if (cbenglish.Checked == true)
            {
                lang += cbenglish.Text + " ";
            }
            else
            {
                lang = "";
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            input = txtinput.Text;
            string CS = "Data Source=ECCBCA25\\SQLEXPRESS ; Database= Master; user Id= sa; password= tiger";
            SqlConnection con = new SqlConnection(CS);
            string query = "DELETE from student where sid = @sid";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@sid", cmbid.Text);
            try
            {
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show(row + "recode deleted successfully");
                    dataBind();

                }
                else
                {
                    MessageBox.Show("deletion fail");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }





        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            string g = getGender();
            string CS = "Data Source=ECCBCA25\\SQLEXPRESS ; Database= Master; user Id= sa; password= tiger";
            SqlConnection con = new SqlConnection(CS);
            string query = "update student set name= @sname, fname =@fname, mname=@mname, dob=@dob, saddress=@saddress, squal= @qual, scity=@city, scountry=@country, sgender=@gender, semail=@email, smobile=@mob, sage=@age, smarrstatus=@marr, slangknown=@lang where sid =@sid";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@sid", cmbid.Text);
            cmd.Parameters.AddWithValue("@sname", textname.Text);
            cmd.Parameters.AddWithValue("@fname", textfname.Text);
            cmd.Parameters.AddWithValue("@mname", textmname.Text);
            cmd.Parameters.AddWithValue("@dob", Convert.ToDateTime(dtpdob.Text));
            cmd.Parameters.AddWithValue("@saddress", textaddress.Text);
            cmd.Parameters.AddWithValue("@qual", cmbqualification.Text);
            cmd.Parameters.AddWithValue("@city", cmbcity.Text);
            cmd.Parameters.AddWithValue("@country", cmbcountry.Text);
            cmd.Parameters.AddWithValue("@gender", g);
            cmd.Parameters.AddWithValue("@email", textmail.Text);
            cmd.Parameters.AddWithValue("@mob", int.Parse(textmobile.Text));
            cmd.Parameters.AddWithValue("@age", int.Parse(cmbage.Text));
            cmd.Parameters.AddWithValue("@marr", cmbms.Text);
            cmd.Parameters.AddWithValue("@lang", lang);

            try
            {
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show(row + "recode updated successfully");
                    dataBind();

                }
                else
                {
                    MessageBox.Show("Failed to update");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

        }

        private void btnview_Click(object sender, EventArgs e)
        {
            dataBind();

        }

        private void cmbid_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            textname.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textfname.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            textmname.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            dtpdob.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            textaddress.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            cmbqualification.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
            cmbcity.Text = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();
            cmbcountry.Text = dataGridView1.SelectedRows[0].Cells[8].Value.ToString();
            textmail.Text = dataGridView1.SelectedRows[0].Cells[10].Value.ToString();
            textmobile.Text = dataGridView1.SelectedRows[0].Cells[11].Value.ToString();
            cmbms.Text = dataGridView1.SelectedRows[0].Cells[13].Value.ToString();
        }

        private void textfname_Leave(object sender, EventArgs e)
        {

        }

        private void btnupdate_MouseLeave(object sender, EventArgs e)
        {
            //if (!btnupdate.Click()) ;
        }
    }
}
