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

namespace Patient1
{
    public partial class RequestDonor : Form
    {
        int patientId, donorId;
        string bloodGroup;
        public RequestDonor()
        {
            InitializeComponent();
        }

        private void lbldonor_Click(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        private void btnreq_Click(object sender, EventArgs e)
        {
           

            //patientId = Convert.ToInt32(txtid.Text);
            donorId = Convert.ToInt32(txtdid.Text);

            bloodGroup = comboBox1.Text;

            patientId = UserSas.ID;

            SqlConnection conn = new SqlConnection(
              @"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=PatientDB;Integrated Security=True;"
            );

            conn.Open();


            string check = "SELECT * FROM Donor WHERE DonorID = '" + donorId + "'";

            SqlCommand checkcmd = new SqlCommand(check, conn);

            SqlDataReader dr = checkcmd.ExecuteReader();

            if (!dr.Read())
            {
                MessageBox.Show("Nothing Found");
                conn.Close();
                return;
            }

            dr.Close();


            string query = "INSERT INTO BloodReq " +
                           "(PatientID, DonorID, BloodGroup, RequestDate, Status) " +
                           "VALUES ('" + patientId + "','" + donorId + "','" +
                           bloodGroup + "','" + DateTime.Now.ToString("yyyy-MM-dd") +
                           "','Pending')";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Request Sent Successfully");
        }
    }
}
