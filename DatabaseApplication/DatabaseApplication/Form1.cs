using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace DatabaseApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void connectbtn_Click(object sender, EventArgs e)
        {
            
            string CS = "Data Source=ECCBCA25\\SQLEXPRESS ; Database= Test; user Id= sa; password= tiger";
            //string query = "create table Sign_in(usr_id varchar(10) primary key, usr_pass varchar(15))";
            //string query = "insert into Sign_in values('abcd','12345')";
            string query = "select * from Sign_in";
            using (SqlConnection con = new SqlConnection(CS))
            {
                try
                {
                    con.Open();
                    if (con.State == ConnectionState.Open)
                    {
                        MessageBox.Show("Connected ");
                    }
                    SqlCommand cmd = new SqlCommand(query, con);
                    //SqlDataReader sdr = cmd.ExecuteReader();

                    SqlDataReader sdr = cmd.ExecuteReader();      //select / create
                    if (sdr.HasRows)
                    {
                        while (sdr.Read())
                        {
                            string userid = sdr["usr_id"].ToString();
                            string userpass = sdr["usr_pass"].ToString();
                            MessageBox.Show("User ID and Password " + userid + userpass);
                        }
                    }
                    //int row = cmd.ExecuteNonQuery();
                    //MessageBox.Show("Table created.....");
                    //MessageBox.Show(row + "data inserted into table");
                }
                catch (SqlException w)
                {
                    MessageBox.Show("Connection fail" + w.Message);
                }
                //catch (Exception)
                //{
                //    MessageBox.Show("Hm nhi shudharenge");
                //}
                finally
                {
                    con.Close();
                }
            }
        }
    }
}
