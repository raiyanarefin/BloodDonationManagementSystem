using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blood_donation_management_system
{
    public partial class updatedonor : Form
    {
        function fn = new function();
        public updatedonor()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void updatedonor_Load(object sender, EventArgs e)
        {
            txtdonorid.Clear();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtdonorid.Text, out id))
            {
                MessageBox.Show("Please enter a valid Donor ID", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "SELECT * FROM newdonor WHERE Did = " + id;

            DataSet ds = fn.getData(query);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];

                txtname.Text = row[1].ToString();
                txtmobile.Text = row[3].ToString();


                txtdob.Value = Convert.ToDateTime(row[2]);

                txtgender.Text = row[4].ToString();
                txtbloodgroup.Text = row[6].ToString();
                txtmail.Text = row[5].ToString();
                txtaddress.Text = row[7].ToString();
            }
            else
            {
                MessageBox.Show("No donor found with this ID", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtdonorid_TextChanged(object sender, EventArgs e)
        {
            if (txtdonorid.Text == "")
            {
                txtname.Clear();
                txtmobile.Clear();
                txtdob.ResetText();
                txtgender.SelectedIndex = -1;
                txtbloodgroup.ResetText();
                txtmail.Clear();
                txtgender.ResetText();
                txtaddress.Clear();

            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtdonorid.Clear();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE newdonor SET Dname = '" + txtname.Text + "', Ddob = '" + txtdob.Text + "', Dmobile = '" + txtmobile.Text + "', Dgender = '" + txtgender.Text + "', Demali = '" + txtmail.Text + "', Dbloodgroup = '" + txtbloodgroup.Text + "', Daddress = '" + txtaddress.Text + "' WHERE Did = " + txtdonorid.Text + "";
            fn.setData(query);
            updatedonor_Load(this, null);
        }
    }
}
