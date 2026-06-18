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
	public partial class Donation : Form
	{
		int id;

		public Donation()
		{
			InitializeComponent();

			this.Load += Donation_Load;
		}

		private void Donation_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "DONATION MANAGEMENT";

			show();
		}

		public void show()
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query = "select * from Donation2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			dgvDonation.DataSource = dt;

			dgvDonation.AutoGenerateColumns = true;

			conn.Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (txtDonor.Text == "")
			{
				MessageBox.Show("Enter Donor Name");

				return;
			}

			if (txtStaff.Text == "")
			{
				MessageBox.Show("Enter Staff Name");

				return;
			}

			if (txtUnit.Text == "")
			{
				MessageBox.Show("Enter Units Donated");

				return;
			}

			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"INSERT INTO Donation2 " +
				"(DonorName,StaffName,DonationDate,UnitsDonated) VALUES('" +
				txtDonor.Text + "','" +
				txtStaff.Text + "','" +
				dtDonation.Value.Date + "','" +
				txtUnit.Text + "')";

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Donation Added");

			show();

			clear();
		}

		private void dgvDonation_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			id = Convert.ToInt32(
				dgvDonation.Rows[e.RowIndex].Cells[0].Value);

			txtDonor.Text =
				dgvDonation.Rows[e.RowIndex].Cells[3].Value.ToString();

			txtStaff.Text =
				dgvDonation.Rows[e.RowIndex].Cells[4].Value.ToString();

			txtUnit.Text =
				dgvDonation.Rows[e.RowIndex].Cells[6].Value.ToString();
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"Update Donation set " +
				"DonorName='" + txtDonor.Text +
				"',StaffName='" + txtStaff.Text +
				"',DonationDate='" + dtDonation.Value.Date +
				"',UnitsDonated='" + txtUnit.Text +
				"' where DonationID=" + id;

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Updated");

			show();

			clear();
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"Delete from Donation2 where DonationID=" + id;

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Deleted");

			show();

			clear();
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"select * from Donation2 where DonorName like '%" +
				txtSearch.Text + "%'";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			dgvDonation.DataSource = dt;

			conn.Close();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			clear();
		}

		public void clear()
		{
			txtDonor.Text = "";

			txtStaff.Text = "";

			txtUnit.Text = "";

			txtSearch.Text = "";
		}
	}
}