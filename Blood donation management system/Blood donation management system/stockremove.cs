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
    public partial class stockremove : Form
    { function fn = new function();
        
        public stockremove()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void stockremove_Load(object sender, EventArgs e)
        {

            string query = "select Bloodgroup,quantity from stock";
            DataSet ds = fn.getData(query);
            dataGridView2.DataSource = ds.Tables[0];
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            string query = "update stock set quantity=quantity" + txtunits.Text + "where Bloodgroup='" + txtbloodgroup.Text + "'";
            fn.setData(query);
            stockremove_Load(this, null);
        }
    }
}
