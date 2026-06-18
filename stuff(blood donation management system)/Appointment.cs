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
	public partial class Appointment : Form
	{
		int id;

		public Appointment()
		{
			InitializeComponent();

			this.Load += Appointment_Load;
		}

		private void Appointment_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "APPOINTMENT MANAGEMENT";

			cmbBlood.Items.Add("A+");
			cmbBlood.Items.Add("A-");
			cmbBlood.Items.Add("B+");
			cmbBlood.Items.Add("B-");
			cmbBlood.Items.Add("AB+");
			cmbBlood.Items.Add("AB-");
			cmbBlood.Items.Add("O+");
			cmbBlood.Items.Add("O-");

			cmbStatus.Items.Add("Pending");
			cmbStatus.Items.Add("Approved");
			cmbStatus.Items.Add("Completed");
			cmbStatus.Items.Add("Scheduled");
			cmbStatus.Items.Add("ok");

			show();
		}

		public void show()
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query = "select * from Appointment2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			dgvAppointment.DataSource = dt;

			dgvAppointment.AutoGenerateColumns = true;

			dgvAppointment.BackgroundColor = Color.White;

			dgvAppointment.DefaultCellStyle.BackColor = Color.White;

			dgvAppointment.DefaultCellStyle.ForeColor = Color.Black;

			dgvAppointment.ColumnHeadersDefaultCellStyle.BackColor =
				Color.Gainsboro;

			dgvAppointment.ColumnHeadersDefaultCellStyle.ForeColor =
				Color.Black;

			dgvAppointment.EnableHeadersVisualStyles = false;

			dgvAppointment.RowHeadersVisible = false;

			dgvAppointment.GridColor = Color.LightGray;

			dgvAppointment.BorderStyle = BorderStyle.FixedSingle;

			dgvAppointment.AutoSizeColumnsMode =
				DataGridViewAutoSizeColumnsMode.Fill;

			conn.Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (txtDonor.Text == "")
			{
				MessageBox.Show("Enter Donor Name");

				return;
			}

			SqlConnection conn = new SqlConnection(
				@"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");
			conn.Open();

			string query =
				"INSERT INTO Appointment " +
				"(DonorName,Phone,BloodGroup,AppointmentDate,Status) VALUES('" +
				txtDonor.Text + "','" +
				txtPhone.Text + "','" +
				cmbBlood.Text + "','" +
				dtAppointment.Value.Date + "','" +
				cmbStatus.Text + "')";

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Appointment Added");

			show();

			clear();
		}

		private void dgvAppointment_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			id = Convert.ToInt32(
				dgvAppointment.Rows[e.RowIndex].Cells[0].Value);

			dtAppointment.Text =
				dgvAppointment.Rows[e.RowIndex].Cells[2].Value.ToString();

			cmbStatus.Text =
				dgvAppointment.Rows[e.RowIndex].Cells[3].Value.ToString();

			txtDonor.Text =
				dgvAppointment.Rows[e.RowIndex].Cells[5].Value.ToString();

			txtPhone.Text =
				dgvAppointment.Rows[e.RowIndex].Cells[6].Value.ToString();

			cmbBlood.Text =
				dgvAppointment.Rows[e.RowIndex].Cells[7].Value.ToString();
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"Update Appointment set " +
				"DonorName='" + txtDonor.Text +
				"',Phone='" + txtPhone.Text +
				"',BloodGroup='" + cmbBlood.Text +
				"',AppointmentDate='" + dtAppointment.Value.Date +
				"',Status='" + cmbStatus.Text +
				"' where AppointmentID=" + id;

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
				"Delete from Appointment where AppointmentID=" + id;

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
				"select * from Appointment where DonorName like '%" +
				txtSearch.Text + "%'";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			dgvAppointment.DataSource = dt;

			conn.Close();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			clear();
		}

		public void clear()
		{
			txtDonor.Text = "";

			txtPhone.Text = "";

			cmbBlood.Text = "";

			cmbStatus.Text = "";

			txtSearch.Text = "";
		}

		private void lblDate_Click(object sender, EventArgs e)
		{

		}

		private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
		{

		}
	}
}