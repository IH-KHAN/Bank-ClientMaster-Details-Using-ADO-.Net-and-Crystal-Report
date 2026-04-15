using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BankClientMasterDetails
{
    public partial class frmBranch : Form
    {
      
        int currentBranchID = 0;

        public frmBranch()
        {
            InitializeComponent();
        }

        private void frmBranch_Load(object sender, EventArgs e)
        {
            LoadGrid();
            ResetForm();
        }

     
        private void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
               
                SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM Branch", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgvBranches.DataSource = dt;
            }
        }

   
        private void ResetForm()
        {
            txtBranchName.Clear();
            currentBranchID = 0;
            btnSave.Text = "Save"; 
            btnDelete.Enabled = false;
        }

       
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBranchName.Text))
            {
                MessageBox.Show("Please enter a Branch Name.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                if (currentBranchID == 0)
                {
                   
                    cmd.CommandText = "INSERT INTO Branch (BranchName) VALUES (@name)";
                    cmd.Parameters.AddWithValue("@name", txtBranchName.Text);
                }
                else
                {
                    
                    cmd.CommandText = "UPDATE Branch SET BranchName = @name WHERE BranchID = @id";
                    cmd.Parameters.AddWithValue("@name", txtBranchName.Text);
                    cmd.Parameters.AddWithValue("@id", currentBranchID);
                }

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Saved Successfully!");

                    LoadGrid();  
                    ResetForm();  
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

      
        private void dgvBranches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvBranches.Rows[e.RowIndex];

            txtBranchName.Text = row.Cells["BranchName"].Value.ToString();

            currentBranchID = Convert.ToInt32(row.Cells["BranchID"].Value);

            btnDelete.Enabled = true;
            btnSave.Text = "Update";
        }

       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentBranchID == 0) return;

            if (MessageBox.Show("Are you sure you want to delete this branch?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
                {
                    con.Open();
                    string query = "DELETE FROM Branch WHERE BranchID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", currentBranchID);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Deleted Successfully.");

                            LoadGrid();
                            ResetForm();
                        }
                        catch (SqlException ex)
                        {
                            
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("Cannot delete this branch because client accounts are currently using it.", "Constraint Error");
                            }
                            else
                            {
                                MessageBox.Show("Error: " + ex.Message);
                            }
                        }
                    }
                }
            }
        }
    }
}