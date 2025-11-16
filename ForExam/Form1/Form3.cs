using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Form1
{
    public partial class Form3 : Form
    {

        public static string name = "";
        public static int age;
        public static string gender = "";

        private void dataBind()
        {
            string CS = "Server=DESKTOP-OBNRIQJ\\SQLEXPRESS; Database=master; Integrated Security=True;";
            SqlConnection con = new SqlConnection(CS);
            string sql = "Select * from student";
            SqlDataAdapter sda = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private string getGender()
        {
            if(rbmale.Checked == true)
            {
                gender = rbmale.Text;
            }
            else if(rbfemale.Checked == true)
            {
                gender = rbfemale.Text;
            }
            else
            {
                gender = "please select gender";
            }
            return gender;
        }
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            name = txtname.Text;
            age = Convert.ToInt32(txtage.Text);
            string g = getGender();

            string CS = "Server=DESKTOP-OBNRIQJ\\SQLEXPRESS; Database=master; Integrated Security=True;";
            SqlConnection con = new SqlConnection(CS);

            //string querry = "create table student(id int IDENTITY(1,1) primary key,name varchar(50), age int, gender varchar(20))";    //2

            string querry = "INSERT INTO student (name, age, gender) VALUES (@name, @age, @gender)";
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@gender", g);
            try
            {
                con.Open();
                //MessageBox.Show("Connection successfull");    //1

                //SqlCommand cmd = new SqlCommand(querry, con);  //2
                //cmd.ExecuteNonQuery();    //2
                //MessageBox.Show("Student Table Created Successfully");    //2

                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show(row + "recode inserted successfully");
                }
                else
                {
                    MessageBox.Show("Failed to insert");
                }

            }
            catch (Exception e1)
            {
                MessageBox.Show("Connection failed" + e1.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            name = txtname.Text;
            age = Convert.ToInt32(txtage.Text);
            string g = getGender();
            int condition = Convert.ToInt32(txtcon.Text);

            string CS = "Server=DESKTOP-OBNRIQJ\\SQLEXPRESS; Database=master; Integrated Security=True;";
            SqlConnection con = new SqlConnection(CS);


            string querry = "UPDATE student SET name = @name, age = @age, gender = @gender WHERE id = @id";
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@gender", g);
            cmd.Parameters.AddWithValue("@id", condition);
            try
            {
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show(row + "recode updated successfully");
                }
                else
                {
                    MessageBox.Show("Failed to insert");
                }

            }
            catch (Exception e1)
            {
                MessageBox.Show("Connection failed" + e1.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            int condition = Convert.ToInt32(txtcon.Text);

            string CS = "Server=DESKTOP-OBNRIQJ\\SQLEXPRESS; Database=master; Integrated Security=True;";
            SqlConnection con = new SqlConnection(CS);

            string querry = "DELETE FROM student WHERE id = @id;";
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@id", condition);
            try
            {
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    MessageBox.Show(row + "recode Deleted successfully");
                }
                else
                {
                    MessageBox.Show("Failed to insert");
                }

            }
            catch (Exception e1)
            {
                MessageBox.Show("Connection failed" + e1.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void viewbtn_Click(object sender, EventArgs e)
        {
            dataBind();
        }
    }
}
