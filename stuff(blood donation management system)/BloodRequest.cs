using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace stuff_blood_donation_management_system_
{
	public partial class BloodRequest : Form
	{
		int id;

		SqlConnection conn = new SqlConnection(
        @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

		public BloodRequest()
		{
			InitializeComponent();

			this.Load += BloodRequest_Load;
		}

		private void BloodRequest_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "BLOOD REQUEST MANAGEMENT";

			cmbGender.Items.Add("Male");
			cmbGender.Items.Add("Female");

			cmbBlood.Items.Add("A+");
			cmbBlood.Items.Add("A-");
			cmbBlood.Items.Add("B+");
			cmbBlood.Items.Add("B-");
			cmbBlood.Items.Add("AB+");
			cmbBlood.Items.Add("AB-");
			cmbBlood.Items.Add("O+");
			cmbBlood.Items.Add("O-");

			show();
		}

		public void show()
		{
			conn.Open();

			string query = "select * from Patient2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataTable dt = new DataTable();

			adp.Fill(dt);

			dgvRequest.DataSource = dt;

			dgvRequest.AutoGenerateColumns = true;

			dgvRequest.BackgroundColor = Color.White;

			dgvRequest.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			conn.Close();
		}

		private void dgvRequest_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				id = Convert.ToInt32(
					dgvRequest.Rows[e.RowIndex].Cells[0].Value);

				txtPatientName.Text =
					dgvRequest.Rows[e.RowIndex].Cells[1].Value.ToString();

				cmbGender.Text =
					dgvRequest.Rows[e.RowIndex].Cells[2].Value.ToString();

				dtDOB.Text =
					dgvRequest.Rows[e.RowIndex].Cells[3].Value.ToString();

				cmbBlood.Text =
					dgvRequest.Rows[e.RowIndex].Cells[4].Value.ToString();

				rtxtAddress.Text =
					dgvRequest.Rows[e.RowIndex].Cells[5].Value.ToString();
			}
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			conn.Open();

			string query =
				"Update Paitent set " +
				"Name='" + txtPatientName.Text +
				"',Gender='" + cmbGender.Text +
				"',DOB='" + dtDOB.Value.Date +
				"',BloodGroup='" + cmbBlood.Text +
				"',Address='" + rtxtAddress.Text +
				"' where PatientID=" + id;

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Updated Successfully");

			show();

			clear();
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			conn.Open();

			string query =
				"Delete from Paitent2 where PatientID=" + id;

			SqlCommand cmd =
				new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Deleted Successfully");

			show();

			clear();
		}

		private void txtSearchPatient_TextChanged(object sender, EventArgs e)
		{
			conn.Open();

			string query =
				"select * from Paitent2 where Name like '%" +
				txtSearchPatient.Text + "%'";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataTable dt = new DataTable();

			adp.Fill(dt);

			dgvRequest.DataSource = dt;

			conn.Close();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			clear();
		}

		public void clear()
		{
			txtPatientName.Text = "";

			cmbGender.Text = "";

			cmbBlood.Text = "";

			rtxtAddress.Text = "";

			txtSearchPatient.Text = "";
		}
	}
}