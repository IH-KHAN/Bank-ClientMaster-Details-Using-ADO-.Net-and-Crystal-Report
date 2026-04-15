using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankClientMasterDetails
{
    public partial class frmShowData : Form
    {
        BindingSource bsClients = new BindingSource();
        BindingSource bsAccounts = new BindingSource();
        DataSet ds = new DataSet();

        public frmShowData()
        {
            InitializeComponent();
        }

        private void frmShowData_Load(object sender, EventArgs e)
        {
            //dgvAccounts.AutoGenerateColumns = false;
            LoadData();
            BindControls();
        }

        private void LoadData()
        {
            // 1. Disable constraints
            ds.EnforceConstraints = false;

            // 2. Clear existing rows
            if (ds.Tables["Clients"] != null) ds.Tables["Clients"].Clear();
            if (ds.Tables["Account"] != null) ds.Tables["Account"].Clear();

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();

                // 3. Fill Clients
                SqlDataAdapter sda = new SqlDataAdapter("Select * from Clients", con);
                sda.Fill(ds, "Clients");

                // --- NEW: Add a Computed Column for the ListBox Display ---
                // Check if column exists first so we don't add it twice
                if (!ds.Tables["Clients"].Columns.Contains("FullDisplay"))
                {
                    DataColumn dc = new DataColumn("FullDisplay", typeof(string));
                    // This SQL-like syntax creates a combined string: "1001 - John Doe"
                    dc.Expression = "Convert(ClientID, 'System.String') + ' - ' + ClientName";
                    ds.Tables["Clients"].Columns.Add(dc);
                }
                // -----------------------------------------------------------

                // 4. Fill Accounts
                string accountQuery = @"
            SELECT 
                A.AccountNumber, 
                A.ClientID, 
                A.AccountBalance, 
                A.OpeningDate, 
                A.IsActive, 
                (AccT.AccountClass + '-' + AccT.AccountType) as AccountType, 
                B.BranchName 
            FROM Account A
            LEFT JOIN AccountType AccT ON A.TypeID = AccT.TypeID
            LEFT JOIN Branch B ON A.BranchID = B.BranchID";

                sda.SelectCommand.CommandText = accountQuery;
                sda.Fill(ds, "Account");

                // 5. Add Relation
                if (!ds.Relations.Contains("FK_Client_Account"))
                {
                    DataRelation relation = new DataRelation("FK_Client_Account",
                        ds.Tables["Clients"].Columns["ClientID"],
                        ds.Tables["Account"].Columns["ClientID"]);
                    ds.Relations.Add(relation);
                }

                // 6. Bind BindingSources
                bsClients.DataSource = ds;
                bsClients.DataMember = "Clients";

                bsAccounts.DataSource = bsClients;
                bsAccounts.DataMember = "FK_Client_Account";
            }

            // 7. Re-enable constraints
            ds.EnforceConstraints = true;
        }


        private void BindControls()
        {
            // --- UPDATED: Use the computed column we created ---
            lstClients.DisplayMember = "FullDisplay";
            lstClients.ValueMember = "ClientID";
            lstClients.DataSource = bsClients;

            // Existing Bindings...
            txtClientID.DataBindings.Add("Text", bsClients, "ClientID");
            TXTclientName.DataBindings.Add("Text", bsClients, "ClientName");
            TXTclientContact.DataBindings.Add("Text", bsClients, "ClientContact");
            TXTnid.DataBindings.Add("Text", bsClients, "ClientNID");
            TXTclientAddress.DataBindings.Add("Text", bsClients, "ClientAddress");
            TXTcreditRating.DataBindings.Add("Text", bsClients, "ClientCreditScore");

            pictureBox1.DataBindings.Add("Image", bsClients, "ClientPhoto", true);

            dgvAccounts.DataSource = bsAccounts;

            if (dgvAccounts.Columns["ClientID"] != null)
            {
                dgvAccounts.Columns["ClientID"].Visible = false;
            }
        }

        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (lstClients.SelectedValue == null) return;

            if (MessageBox.Show("Are you sure? This will delete the client AND all their accounts.", "Delete Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int clientID = Convert.ToInt32(lstClients.SelectedValue);

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
                {
                    con.Open();
                    SqlTransaction trx = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand cmd = new SqlCommand())
                        {
                            cmd.Connection = con;
                            cmd.Transaction = trx;

                       
                            cmd.CommandText = "DELETE FROM Account WHERE ClientID = @id";
                            cmd.Parameters.AddWithValue("@id", clientID);
                            cmd.ExecuteNonQuery();

                         
                            cmd.CommandText = "DELETE FROM Clients WHERE ClientID = @id";
                            cmd.ExecuteNonQuery();

                            trx.Commit();

                           
                            bsClients.RemoveCurrent();
                            MessageBox.Show("Client and accounts deleted successfully.");
                        }
                    }
                    catch (Exception ex)
                    {
                        trx.Rollback();
                        MessageBox.Show("Error deleting client: " + ex.Message);
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // 1. Check if a client is actually selected in the list
            if (lstClients.SelectedValue == null)
            {
                MessageBox.Show("Please select a client to update.");
                return;
            }

            // 2. Get the ClientID of the selected person
            int selectedClientID = Convert.ToInt32(lstClients.SelectedValue);

            // 3. Create the new Update form and pass that ID to it
            frmUpdate updateForm = new frmUpdate(selectedClientID);

            // 4. Show the form as a "Dialog" (This pauses the code here until the popup closes)
            // We check if the result was "OK" (meaning they clicked Save)
            if (updateForm.ShowDialog() == DialogResult.OK)
            {
                // 5. If they saved, refresh the list to show the changes
                LoadData();

                // Optional: Try to re-select the client you just edited
                lstClients.SelectedValue = selectedClientID;
            }

        }

        private void dgvAccounts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

        private void dgvAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Ignore clicks on headers or non-button columns
            if (e.RowIndex < 0) return;

            // 2. Check if the clicked column is your Delete button
            // MAKE SURE "btnDeleteAccount" matches the (Name) of your column in the designer
            if (dgvAccounts.Columns[e.ColumnIndex].Name == "btnDeleteAccount")
            {
                if (MessageBox.Show("Are you sure you want to delete this account?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        // 3. Get the Account Number from the row
                        long accNum = Convert.ToInt64(dgvAccounts.Rows[e.RowIndex].Cells["AccountNumber"].Value);

                        // 4. Delete from Database
                        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
                        {
                            con.Open();
                            using (SqlCommand cmd = new SqlCommand("DELETE FROM Account WHERE AccountNumber = @id", con))
                            {
                                cmd.Parameters.AddWithValue("@id", accNum);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 5. Remove from Grid
                        bsAccounts.RemoveCurrent();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Filter the BindingSource based on Name OR ID
            // We use 'Convert' on ClientID because it is a number and the Textbox contains text.
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                bsClients.RemoveFilter();
            }
            else
            {
                // SQL-like syntax for filtering:
                // "ClientName LIKE '%Jamal%' OR Convert(ClientID, 'System.String') LIKE '%1001%'"
                string searchValue = txtSearch.Text.Trim();
                bsClients.Filter = $"ClientName LIKE '%{searchValue}%' OR Convert(ClientID, 'System.String') LIKE '%{searchValue}%'";
            }
        }
    }
}
