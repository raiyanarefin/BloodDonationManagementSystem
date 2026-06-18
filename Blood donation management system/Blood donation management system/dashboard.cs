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
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void lblexit_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            loginform1 f1 = new loginform1();
            f1.Show();
            this.Hide();
        }

        private void addDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            adddonor and=new adddonor();
            and.Show();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updatedonor udd = new updatedonor();
            udd.Show();
        }

        private void allDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alldonordetails add = new alldonordetails();
            add.Show();
        }

        private void bloodGroupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            searchblooddonor sd= new searchblooddonor();
            sd.Show();
        }

        private void donateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stockdonate si=new stockdonate();
            si.Show();
        }

        private void addStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stockremove sr=new stockremove();
            sr.Show();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stockdetails sad=new stockdetails();
            sad.Show();
        }

        private void deleteDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deletedonor dd=new deletedonor();
            dd.Show();
        }
    }
}
