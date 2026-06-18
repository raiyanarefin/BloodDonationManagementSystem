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
	public partial class Reports : Form
	{
		public Reports()
		{
			InitializeComponent();

			this.Load += Reports_Load;
		}

		private void Reports_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "SYSTEM REPORTS";
		}

		private void btnLoad_Click(object sender, EventArgs e)
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			SqlCommand cmd1 =
				new SqlCommand(
					"select count(*) from Donor",
					conn);

			lblTotalDonor.Text =
				cmd1.ExecuteScalar().ToString();

			SqlCommand cmd2 =
				new SqlCommand(
					"select count(*) from Donation2",
					conn);

			lblTotalDonation.Text =
				cmd2.ExecuteScalar().ToString();

			SqlCommand cmd3 =
				new SqlCommand(
					"select count(*) from BloodRequest2",
					conn);

			lblTotalRequest.Text =
				cmd3.ExecuteScalar().ToString();

			SqlCommand cmd4 =
				new SqlCommand(
					"select count(*) from staff",
					conn);

			lblTotalStaff.Text =
				cmd4.ExecuteScalar().ToString();

			string query =
				"select * from BloodRequest2";

			SqlCommand cmd =
				new SqlCommand(query, conn);

			SqlDataAdapter adp =
				new SqlDataAdapter(cmd);

			DataSet ds =
				new DataSet();

			adp.Fill(ds);

			DataTable dt =
				ds.Tables[0];

			dgvReport.DataSource =
				dt;

			dgvReport.AutoGenerateColumns =
				true;

			conn.Close();
		}
	}
}