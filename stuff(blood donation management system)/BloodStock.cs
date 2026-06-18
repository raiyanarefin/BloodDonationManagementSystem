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
	public partial class BloodStock : Form
	{
		int id;

		public BloodStock()
		{
			InitializeComponent();

			this.Load += BloodStock_Load;
		}

		private void BloodStock_Load(object sender, EventArgs e)
		{
			lblTitle.Text = "BLOOD STOCK";

			loadblood();

			show();
		}

		public void loadblood()
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query = "select * from Bloodstock2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			cmbBlood.DataSource = dt;

			cmbBlood.DisplayMember = "GroupName";

			cmbBlood.ValueMember = "BloodGroupID";

			conn.Close();
		}

		public void show()
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query = "select * from Bloodstock2";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			dgvStock.DataSource = dt;

			dgvStock.AutoGenerateColumns = true;

			conn.Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (txtQuantity.Text == "")
			{
				MessageBox.Show("Enter Quantity");

				return;
			}

			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"INSERT INTO Bloodstock2 " +
				"(BloodGroupID,Quantity,LastUpdated) VALUES('" +
				cmbBlood.SelectedValue + "','" +
				txtQuantity.Text + "','" +
				dtUpdate.Value.Date + "')";

			SqlCommand cmd = new SqlCommand(query, conn);

			cmd.ExecuteNonQuery();

			conn.Close();

			MessageBox.Show("Blood Stock Added");

			show();

			clear();
		}

		private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			id = Convert.ToInt32(
				dgvStock.Rows[e.RowIndex].Cells[0].Value);

			cmbBlood.SelectedValue =
				dgvStock.Rows[e.RowIndex].Cells[1].Value;

			txtQuantity.Text =
				dgvStock.Rows[e.RowIndex].Cells[2].Value.ToString();
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=bloodbank_copy;Integrated Security=True;");

			conn.Open();

			string query =
				"Update Bloodstock2 set " +
				"BloodGroupID='" + cmbBlood.SelectedValue +
				"',Quantity='" + txtQuantity.Text +
				"',LastUpdated='" + dtUpdate.Value.Date +
				"' where StockID=" + id;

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
				"Delete from Bloodstock2 where StockID=" + id;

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
				"select * from Bloodstock2 where Quantity like '%" +
				txtSearch.Text + "%'";

			SqlCommand cmd = new SqlCommand(query, conn);

			SqlDataAdapter adp = new SqlDataAdapter(cmd);

			DataSet ds = new DataSet();

			adp.Fill(ds);

			DataTable dt = ds.Tables[0];

			dgvStock.DataSource = dt;

			conn.Close();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			clear();
		}

		public void clear()
		{
			txtQuantity.Text = "";

			txtSearch.Text = "";
		}
	}
}