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
	public partial class Dashboard : Form
	{
		DBConnect db = new DBConnect();

		public Dashboard()
		{
			InitializeComponent();

			this.Load += Dashboard_Load;

			btnNewLogout.Click += btnNewLogout_Click;
		}

		private void Dashboard_Load(object sender, EventArgs e)
		{
			lblWelcome.Text =
				"Welcome " + Session.StaffName;

			LoadTotalDonor();
			LoadTotalDonation();
			LoadTotalAppointment();
			LoadTotalStaff();
			LoadRecentDonation();
		}

		private void LoadTotalDonor()
		{
			db.conn.Open();

			SqlCommand cmd =
				new SqlCommand(
				"SELECT COUNT(*) FROM Donor2",
				db.conn);

			lblTotalDonor.Text =
				cmd.ExecuteScalar().ToString();

			db.conn.Close();
		}

		private void LoadTotalDonation()
		{
			db.conn.Open();

			SqlCommand cmd =
				new SqlCommand(
				"SELECT COUNT(*) FROM Donation2",
				db.conn);

			lblTotalDonation.Text =
				cmd.ExecuteScalar().ToString();

			db.conn.Close();
		}

		private void LoadTotalAppointment()
		{
			db.conn.Open();

			SqlCommand cmd =
				new SqlCommand(
				"SELECT COUNT(*) FROM Appointment2",
				db.conn);

			lblTotalAppointment.Text =
				cmd.ExecuteScalar().ToString();

			db.conn.Close();
		}

		private void LoadTotalStaff()
		{
			db.conn.Open();

			SqlCommand cmd =
				new SqlCommand(
				"SELECT COUNT(*) FROM staff",
				db.conn);

			lblTotalStaff.Text =
				cmd.ExecuteScalar().ToString();

			db.conn.Close();
		}

		private void LoadRecentDonation()
		{
			SqlDataAdapter da =
				new SqlDataAdapter(
				@"SELECT
                DonationID,
                DonorID,
                DonationDate,
                UnitsDonated
                FROM Donation",
				db.conn);

			DataTable dt = new DataTable();

			da.Fill(dt);

			dgvRecentDonation.DataSource = dt;
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			Login l = new Login();

			l.Show();

			this.Hide();
		}

		private void btnNewLogout_Click(object sender, EventArgs e)
		{
			Login l = new Login();

			l.Show();

			this.Hide();
		}

		private void btnDonor_Click(object sender, EventArgs e)
		{
			DonorManagement d = new DonorManagement();

			d.Show();
		}

		private void panelMain_Paint(object sender, PaintEventArgs e)
		{

		}

		private void panelAppointment_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btnBloodStock_Click(object sender, EventArgs e)
		{
			BloodStock b = new BloodStock();

			b.Show();
		}

		private void btnDonation_Click(object sender, EventArgs e)
		{
			Donation d = new Donation();

			d.Show();
		}

		private void btnAppointment_Click(object sender, EventArgs e)
		{
			Appointment a = new Appointment();

			a.Show();
		}

		private void panelSidebar_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btnBloodRequest_Click(object sender, EventArgs e)
		{
			BloodRequest b = new BloodRequest();

			b.Show();
		}

		private void btnReports_Click(object sender, EventArgs e)
		{
			Reports r = new Reports();

			r.Show();
		}
	}
}