using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankClientMasterDetails
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void masterDetailsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmMasterDetails frmMasterDetails = new frmMasterDetails();
            frmMasterDetails.Show();
            frmMasterDetails.MdiParent = this;
        }

        private void vToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowData frmShowData = new frmShowData();
            frmShowData.Show();
            frmShowData.MdiParent = this;
        }

        private void enterInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployee_SP frmEmployee_SP = new frmEmployee_SP();
            frmEmployee_SP.Show();
            frmEmployee_SP.MdiParent = this;
        }

        private void createNewBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBranch frmBranch = new frmBranch();
            frmBranch.Show();
            frmBranch.MdiParent = this;
        }

        private void createNewAccountTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAccountType frmAccountType = new frmAccountType();
            frmAccountType.Show();
            frmAccountType.MdiParent = this;
        }

        private void clientReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClientReport frmClientReport = new frmClientReport();
            frmClientReport.Show();
            frmClientReport.MdiParent = this;
        }

        private void clientAccoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClientAccountSum frmClientAccountSum = new frmClientAccountSum();
            frmClientAccountSum.Show();
            frmClientAccountSum.MdiParent= this;
        }
    }
}
