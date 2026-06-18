using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace stuff_blood_donation_management_system_
{
	public partial class DonorManagement : Form
	{
		int id;

		SqlConnection conn = new SqlConnection(
        @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

		public DonorManagement()
		{
			InitializeComponent();
		}

		private void DonorManagement_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "DONOR MANAGEMENT";

			cmbGender.Items.Add("Male");
			cmbGender.Items.Add("Female");

			loadblood();

			show();
		}

		public void loadblood()
		{
			conn.Open();

			string query = "select * from BloodGroup2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataTable dt = new DataTable();

			adp.Fill(dt);

			cmbBlood.DataSource = dt;

			cmbBlood.DisplayMember = "GroupName";

			cmbBlood.ValueMember = "BloodGroupID";

			conn.Close();
		}

		public void show()
		{
			conn.Open();

			string query = "select * from Donor2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataTable dt = new DataTable();

			adp.Fill(dt);

			dgvDonor.DataSource = dt;

			conn.Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (txtName.Text == "")
			{
				MessageBox.Show("Enter Name");

				return;
			}

			conn.Open();

			string query =
				"INSERT INTO Donor2 " +
				"(Name,Gender,Phone,Status,DOB,Email,Address,BloodGroupID,LastDonationDate) " +
				"VALUES('" +
				txtName.Text + "','" +
				cmbGender.Text + "','" +
				
				dtDOB.Value.Date + "','" +
			
				rtxtAddress.Text + "','" +
				cmbBlood.SelectedValue + "','" +
				DateTime.Now.Date + "')";

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Donor Added");

			show();

			clear();
		}

		private void dgvDonor_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			id = Convert.ToInt32(
				dgvDonor.Rows[e.RowIndex].Cells[0].Value);

			txtName.Text =
				dgvDonor.Rows[e.RowIndex].Cells[1].Value.ToString();

			cmbGender.Text =
				dgvDonor.Rows[e.RowIndex].Cells[2].Value.ToString();

		

			dtDOB.Text =
				dgvDonor.Rows[e.RowIndex].Cells[5].Value.ToString();


			rtxtAddress.Text =
				dgvDonor.Rows[e.RowIndex].Cells[7].Value.ToString();

			cmbBlood.SelectedValue =
				dgvDonor.Rows[e.RowIndex].Cells[8].Value;
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			conn.Open();

			string query =
				"Update Donor2 set " +
				"Name='" + txtName.Text +
				"',Gender='" + cmbGender.Text +
				
				"',DOB='" + dtDOB.Value.Date +
				
				"',Address='" + rtxtAddress.Text +
				"',BloodGroupID='" + cmbBlood.SelectedValue +
				"' where DonorID=" + id;

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Updated");

			show();

			clear();
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			conn.Open();

			string query1 =
				"Delete from Donation2 where DonorID=" + id;

			SqlCommand cmd1 =
				new SqlCommand(query1, conn);

			cmd1.ExecuteNonQuery();

			string query2 =
				"Delete from Donor2 where DonorID=" + id;

			SqlCommand cmd2 =
				new SqlCommand(query2, conn);

			cmd2.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Deleted");

			show();

			clear();
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			conn.Open();

			string query =
				"select * from Donor2 where Name like '%" +
				txtSearch.Text + "%'";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataTable dt = new DataTable();

			adp.Fill(dt);

			dgvDonor.DataSource = dt;

			conn.Close();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			clear();
		}

		public void clear()
		{
			txtName.Text = "";

			cmbGender.Text = "";

		

	

			rtxtAddress.Text = "";

			txtSearch.Text = "";

			cmbBlood.Text = "";
		}
	}
}