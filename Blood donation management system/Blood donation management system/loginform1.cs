using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blood_donation_management_system
{
    public partial class loginform1 : Form
    {
        string username = "Tanvir";
        string pass = "112233";
        public loginform1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {

            lblerroruname.Text = "";
            lblerrorpass.Text = "";

            if (txtuname.Text == "")
            {
                lblerroruname.Text = "Enter username";
            }

            if (txtpass.Text == "")
            {
                lblerrorpass.Text = "Enter password";
            }

            if (txtuname.Text == "" || txtpass.Text == "")
            {
                return;
            }
            if (txtuname.Text == username && txtpass.Text == pass)
            {
                MessageBox.Show("Login Successful!", "Success");

              dashboard f2 = new dashboard();
                f2.Show();
                this.Hide();
            }
            else if (txtuname.Text != username && txtpass.Text == pass)
            {
                lblerroruname.Text = "Wrong username";
            }

            else if (txtuname.Text == username && txtpass.Text != pass)
            {
                lblerrorpass.Text = "Wrong password";
            }

            else
            {
                lblerroruname.Text = "Wrong username";
                lblerrorpass.Text = "Wrong password";
            }

        }

        private void btnhideshow_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (btnhideshow.Text == "show")
            {
                btnhideshow.Text = "hide";
                txtpass.PasswordChar = '\0';

            }
            else
            {
                btnhideshow.Text = "show";
                txtpass.PasswordChar = '*';
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form.Name == "Home")
                {
                    form.Show();


                }
            }
            this.Close();
        }
    }
}
