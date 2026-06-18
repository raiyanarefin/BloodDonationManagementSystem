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

namespace stuff_blood_donation_management_system_
{
	public partial class Register : Form
	{
		public Register()
		{
			InitializeComponent();

			this.Load += Register_Load;
		}

		private void Register_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "REGISTER STAFF";

			cmbRole.Items.Add("Admin");
			cmbRole.Items.Add("Staff");
			cmbRole.Items.Add("Manager");

			txtPassword.UseSystemPasswordChar = true;
		}

		private void btnRegister_Click(object sender, EventArgs e)
		{
			if (txtName.Text == "")
			{
				MessageBox.Show("Enter Name");

				return;
			}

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

			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string check =
				"select * from stuff where Username='" +
				txtUsername.Text + "'";

			SqlCommand checkcmd =
				new SqlCommand(check, conn);

			SqlDataReader dr =
				checkcmd.ExecuteReader();

			if (dr.Read())
			{
				MessageBox.Show("Username Already Exists");

				conn.Close();

				return;
			}

			dr.Close();

			string query =
				"INSERT INTO staff " +
				"(Name,Username,[Password],Phone,Role) VALUES('" +
				txtName.Text + "','" +
				txtUsername.Text + "','" +
				txtPassword.Text + "','" +
				txtPhone.Text + "','" +
				cmbRole.Text + "')";

			SqlCommand cmd =
				new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Registration Successful");

			Login l = new Login();

			l.Show();

			this.Hide();
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			Login l = new Login();

			l.Show();

			this.Hide();
		}
	}
}