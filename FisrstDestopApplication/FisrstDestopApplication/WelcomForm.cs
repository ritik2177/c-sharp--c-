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
    public partial class WelcomForm : Form
    {
        public WelcomForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void WelcomForm_Load(object sender, EventArgs e)
        {
            lblname.Text = "Welcome " + registrationForm.name;
            lblfname.Text = "your father name is : " + registrationForm.fname;
            lblmname.Text = "your mother name is : " + registrationForm.mname;
            lbladdress.Text = "your address is : " + registrationForm.address;
            lbldob.Text = " your date of birth is" + registrationForm.dob;
            lblqual.Text = " your qualification is :" + registrationForm.qual;
            lblcity.Text = " your city is" + registrationForm.city;
            lblcountry.Text = "your country name is : " + registrationForm.country;
            lblgender.Text = " your Gender is" + registrationForm.gender;
            lblmail.Text = " your Gmail id" + registrationForm.mail;
            lblmob.Text = "your mobile no. is : " + registrationForm.mob;
            lblage.Text = " your age is " + registrationForm.age;
            lblms.Text = " your marital status : " + registrationForm.ms;
            lbllang.Text = " your known language" + registrationForm.lang;
        }
    }
}
