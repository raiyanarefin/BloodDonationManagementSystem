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
    public partial class DeleteProfile : Form
    {
        public DeleteProfile()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
           

            SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-LOHKJJT\sqlexpress;Initial Catalog=PatientDB;Integrated Security=True;");

            conn.Open();
            int enteredID;

            if (!int.TryParse(txtid.Text, out enteredID))
            {
                MessageBox.Show("Patient ID must be numeric");
                conn.Close();
                return;
            }

            
            if (enteredID != UserSas.ID)
            {
                MessageBox.Show("Incorrect ID",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                conn.Close();
                return;
            }

            string query = "DELETE FROM Patient WHERE PatientID=@id";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", enteredID);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Data Deleted Successfully");

            conn.Close();
        }

        private void lblid_Click(object sender, EventArgs e)
        {

        }
    }
}
