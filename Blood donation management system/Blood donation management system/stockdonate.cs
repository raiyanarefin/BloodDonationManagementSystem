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
    public partial class stockdonate : Form
    { function fn=new function();
         
         public static string setvalueforstockdonate;
        public stockdonate()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void stockdonate_Load(object sender, EventArgs e)
        {
            string query = "select Bloodgroup,quantity from stock";
            DataSet ds = fn.getData(query);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btndonate_Click(object sender, EventArgs e)
        {
            string query = "update stock set quantity=quantity+"+txtunits.Text+"where Bloodgroup='"+txtbloodgroup.Text+ "'";
            fn.setData(query);
            stockdonate_Load(this, null);

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
