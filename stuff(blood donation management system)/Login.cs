using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace stuff_blood_donation_management_system_
{
	public partial class Login : Form
	{
		DBConnect db = new DBConnect();

		public Login()
		{
			InitializeComponent();

			txtPassword.UseSystemPasswordChar = true;
		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
			if (txtUsername.Text == "")
			{
				MessageBox.Show("Enter Username");

				return;
			}

			if (txtPassword.Text == "")
			{
				MessageBox.Show("Enter Password");

				return;
			}

			db.conn.Open();

			string query =
				"select * from staff where Username='" +
				txtUsername.Text +
				"' and Password='" +
				txtPassword.Text + "'";

			SqlCommand cmd =
				new SqlCommand(query, db.conn);

			SqlDataReader dr =
				cmd.ExecuteReader();

			if (dr.Read())
			{
				Session.StaffID =
					Convert.ToInt32(dr["StaffID"]);

				Session.StaffName =
					dr["Name"].ToString();

				MessageBox.Show("Login Successful");

				Dashboard d =
					new Dashboard();

				d.Show();

				this.Hide();
			}
			else
			{
				MessageBox.Show("Invalid Username or Password");
			}

			db.conn.Close();
		}

		private void btnExit_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void btnRegister_Click(object sender, EventArgs e)
		{
			Register r = new Register();

			r.Show();

			this.Hide();
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			this.Hide();

			Dashboard d = new Dashboard();

			d.Show();
		}

        private void btnback_Click_1(object sender, EventArgs e)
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