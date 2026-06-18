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
    public partial class adddonor : Form
    {
        function fn = new function();
        public adddonor()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void adddonor_Load(object sender, EventArgs e)
        {
            string query = "select max(Did) from newdonor";

            DataSet ds = fn.getData(query);

            if (ds.Tables[0].Rows[0][0] != DBNull.Value)
            {
                int count = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                labelNewID.Text = (count + 1).ToString();
            }
            else
            {
                labelNewID.Text = "1";
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (txtname.Text != "" &&
               txtemail.Text != "" &&
               txtdob.Text != "" &&
               txtgender.Text != "" &&
               txtmobile.Text != "" &&
               txtbloodgroup.Text != "" &&
               txtaddress.Text != "")
            {
                string dname = txtname.Text;

                string dob = txtdob.Value.ToString("yyyy-MM-dd"); string gender = txtgender.Text;


                string mail = txtemail.Text;
                string bloodgroup = txtbloodgroup.Text;
                string address = txtaddress.Text;

                Int64 mobile;

                if (!Int64.TryParse(txtmobile.Text, out mobile))
                {
                    MessageBox.Show(
                        "Please enter a valid mobile number.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                string query =
                    "insert into newdonor(Dname,Demali,Dgender,Dbloodgroup,Daddress,Dmobile,Ddob) " +
                    "values('" + dname + "','" + mail + "','" + gender + "','" +
                    bloodgroup + "','" + address + "','" + mobile + "','" + dob + "')";

                fn.setData(query);

                MessageBox.Show(
                    "Data Saved Successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtname.Clear();
                txtemail.Clear();
                txtdob.Value = DateTime.Now;
                txtgender.Text = "";
                txtmobile.Clear();
                txtbloodgroup.Text = "";
                txtaddress.Clear();
            }
            else
            {
                MessageBox.Show(
                    "Please fill all the fields.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtname.Clear();
            txtaddress.Clear();
            txtmobile.Clear();
            txtemail.Clear();

            txtgender.SelectedIndex = -1;
            txtbloodgroup.SelectedIndex = -1;

            txtdob.Value = DateTime.Now;
        }
    }
}
