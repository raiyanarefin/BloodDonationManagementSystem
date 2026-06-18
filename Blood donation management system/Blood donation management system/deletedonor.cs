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
    public partial class deletedonor : Form
    {
        function fn = new function();

        public deletedonor()
        {
            InitializeComponent();
        }

        private void deletedonor_Load(object sender, EventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            int id;

            if (txtdonorid.Text.Trim() != "")
            {
                if (!int.TryParse(txtdonorid.Text.Trim(), out id))
                {
                    MessageBox.Show("Please enter valid donor id");
                    return;
                }


                string query = "SELECT * FROM newdonor WHERE Did = " + textBox1.Text+"";

                DataSet ds = fn.getData(query);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                    txtname.Text = row[1].ToString();
                    txtmobile.Text = row[3].ToString();
                    txtgender.Text = row[4].ToString();
                    txtbloodgroup.Text = row[6].ToString();
                    txtmail.Text = row[5].ToString();
                    txtaddress.Text = row[7].ToString();
                }
                else
                {
                    MessageBox.Show("Invalid donor id");
                }
            }
            else
            {
                MessageBox.Show("Please enter donor id");
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete this donor?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string query = "DELETE FROM newdonor WHERE Did = " + textBox1.Text + "";
                fn.setData(query);
             
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                txtname.Clear();
                txtmobile.Clear();

                txtgender.Text = "";
                txtbloodgroup.Text = "";

                txtmail.Clear();
                txtaddress.Clear();
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
    }
}