using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BankClientMasterDetails
{
    public partial class frmEmployee_SP : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
        int currentEmployeeID = 0;

        public frmEmployee_SP()
        {
            InitializeComponent();
        }



        private void LoadBranches()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
     
                SqlDataAdapter sda = new SqlDataAdapter("SELECT BranchID, BranchName FROM Branch", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                cmbBranch.DataSource = dt;
                cmbBranch.DisplayMember = "BranchName";
                cmbBranch.ValueMember = "BranchID";
                cmbBranch.SelectedIndex = -1; 
            }
        }

        private void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "SELECT");

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    
                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.DataSource = dt;

          
                    if (dataGridView1.Columns["EmployeeID"] != null) dataGridView1.Columns["EmployeeID"].Visible = false;
                    if (dataGridView1.Columns["BranchID"] != null) dataGridView1.Columns["BranchID"].Visible = false;
                }
            }
        }


      
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1 && dataGridView1.CurrentRow != null)
            {
                
                if (dataGridView1.CurrentRow.Cells["EmployeeID"].Value != DBNull.Value)
                {
                    currentEmployeeID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EmployeeID"].Value);
                   
                }

              
                txtName.Text = dataGridView1.CurrentRow.Cells["EmployeeName"].Value.ToString();
                cmbDesignation.Text = dataGridView1.CurrentRow.Cells["Designation"].Value.ToString();

               
                var branchValue = dataGridView1.CurrentRow.Cells["BranchID"].Value;

                
                if (branchValue != null && branchValue != DBNull.Value)
                {
                    cmbBranch.SelectedValue = branchValue;
                }
                else
                {
                    cmbBranch.SelectedIndex = -1; 
                }

                btnSave.Text = "Update";
            }
        }

        private void frmEmployee_SP_Load_1(object sender, EventArgs e)
        {
            LoadBranches();
            LoadGrid();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (cmbBranch.SelectedValue == null || string.IsNullOrWhiteSpace(txN.Text))
            {
                MessageBox.Show("Please fill Name and Branch.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    if (currentEmployeeID == 0)
                    {
                        cmd.Parameters.AddWithValue("@Action", "INSERT");
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Action", "UPDATE");
                        cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);
                    }

                    // Add common parameters
                    cmd.Parameters.AddWithValue("@EmployeeName", txtName.Text);
                    cmd.Parameters.AddWithValue("@Designation", cmbDesignation.Text);
                    cmd.Parameters.AddWithValue("@BranchID", Convert.ToInt32(cmbBranch.SelectedValue));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Saved Successfully.");

                    ResetForm();
                    LoadGrid();
                }
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (currentEmployeeID == 0)
            {
                MessageBox.Show("Please select an employee from the grid to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "DELETE");
                        cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Deleted Successfully.");

                        ResetForm();
                        LoadGrid();
                    }
                }
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ResetForm()
        {
            currentEmployeeID = 0;
            txtName.Clear();

            cmbBranch.SelectedIndex = -1;
            btnSave.Text = "Save";
        }
    }
}