using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankClientMasterDetails
{
    public partial class frmUpdate : Form
    {
        // Store the Client ID passed from the previous form
        private int _clientID;
        string currentFile = "";

        // Store accounts in a DataTable to track changes easily
        DataTable dtAccounts = new DataTable();

        // Store lists for your ComboBoxes so we can access IDs later
        DataTable dtBranches = new DataTable();
        DataTable dtAccountTypes = new DataTable();

        public frmUpdate(int clientID)
        {
            InitializeComponent();
            _clientID = clientID;
        }
        private void frmUpdate_Load_1(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadClientInfo();
            SetupGrid();
            LoadClientAccounts();
        }


        private void LoadComboBoxes()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                // Load Branches
                SqlDataAdapter sda = new SqlDataAdapter("SELECT BranchID, BranchName FROM Branch", con);
                sda.Fill(dtBranches);

                // Bind to ComboBox
                cmbBranch.DataSource = dtBranches;
                cmbBranch.DisplayMember = "BranchName";
                cmbBranch.ValueMember = "BranchID";

                // Load Account Types
                sda = new SqlDataAdapter("SELECT TypeID,AccountClass + '-' + AccountType As FullType FROM AccountType", con);
                sda.Fill(dtAccountTypes);

                // Bind to ComboBox
                cmbAccountType.DataSource = dtAccountTypes;
                cmbAccountType.DisplayMember = "FullType";
                cmbAccountType.ValueMember = "TypeID";
            }
        }

        private void SetupGrid()
        {
            // We define the DataTable columns manually to ensure they exist
            // even if the client has no accounts yet.
            dtAccounts.Columns.Add("AccountNumber", typeof(long));
            dtAccounts.Columns.Add("AccountType", typeof(string));
            dtAccounts.Columns.Add("AccountBalance", typeof(decimal));
            dtAccounts.Columns.Add("BranchName", typeof(string));
            dtAccounts.Columns.Add("OpeningDate", typeof(DateTime));
            dtAccounts.Columns.Add("IsActive", typeof(bool));

            // HIDDEN COLUMNS (Crucial for Saving!)
            dtAccounts.Columns.Add("TypeID", typeof(int));
            dtAccounts.Columns.Add("BranchID", typeof(int));

            // Bind grid to this table
            dgvAccounts.AutoGenerateColumns = false;
            dgvAccounts.DataSource = dtAccounts;
        }

        private void LoadClientInfo()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                string query = "SELECT * FROM Clients WHERE ClientID = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", _clientID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // --- NEW: Load the Client ID ---
                    // Ensure your textbox in the designer is named txtClientID
                    txtClientID.Text = reader["ClientID"].ToString();

                    txtClientName.Text = reader["ClientName"].ToString();
                    txtPhone.Text = reader["ClientContact"].ToString();
                    txtNID.Text = reader["ClientNID"].ToString();
                    txtAddress.Text = reader["ClientAddress"].ToString();
                    txtCreditRating.Text = reader["ClientCreditScore"].ToString();

                    // --- FIXED: Load Image ---
                    if (reader["ClientPhoto"] != DBNull.Value)
                    {
                        byte[] imgData = (byte[])reader["ClientPhoto"];
                        using (MemoryStream ms = new MemoryStream(imgData))
                        {
                            // Uncommented this line so the image actually shows!
                            pictureBox1.Image = Image.FromStream(ms);
                        }
                    }
                }
            }
        }

        private void LoadClientAccounts()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                // Query to get existing accounts with names AND IDs
                string query = @"
            SELECT 
                A.AccountNumber, 
                A.AccountBalance, 
                A.OpeningDate, 
                A.IsActive, 
                (AccT.AccountClass +'-'+ AccT.AccountType) as AccountType,
                AccT.TypeID,
                B.BranchName,
                B.BranchID
            FROM Account A
            JOIN AccountType AccT ON A.TypeID = AccT.TypeID
            JOIN Branch B ON A.BranchID = B.BranchID
            WHERE A.ClientID = @id";

                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("@id", _clientID);
                dtAccounts.Clear();

                sda.Fill(dtAccounts);
            }
        }
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            // 1. VALIDATION (Matched to frmMasterDetails)
            // We check if Dropdowns are selected and Client ID exists
            if (cmbAccountType.SelectedValue == null || cmbBranch.SelectedValue == null || string.IsNullOrEmpty(txtClientID.Text))
            {
                MessageBox.Show("Please ensure Branch, Account Type, and Client ID are loaded.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtInitialBalance.Text))
            {
                MessageBox.Show("Enter Balance");
                return;
            }

            // 2. GENERATE ACCOUNT NUMBER (Matched to frmMasterDetails Logic)
            // Formula: TypeID + ClientID + BranchID
            string segment1_Type = cmbAccountType.SelectedValue.ToString();
            string segment2_Client = txtClientID.Text;
            string segment3_Branch = cmbBranch.SelectedValue.ToString();

            string finalAccountString = $"{segment1_Type}{segment2_Client}{segment3_Branch}";

            // 3. TRY PARSE AND ADD ROW
            if (long.TryParse(finalAccountString, out long generatedAccountNumber))
            {
                // Check for duplicates in the current grid before adding
                foreach (DataRow dr in dtAccounts.Rows)
                {
                    if (dr.RowState != DataRowState.Deleted &&
                        Convert.ToInt64(dr["AccountNumber"]) == generatedAccountNumber)
                    {
                        MessageBox.Show("This account configuration already exists in the list.");
                        return;
                    }
                }

                // Create the new row for the DataTable
                DataRow row = dtAccounts.NewRow();

                // --- Fill Visual Data ---
                row["AccountNumber"] = generatedAccountNumber; // The calculated ID
                row["AccountType"] = cmbAccountType.Text;
                row["BranchName"] = cmbBranch.Text;
                row["AccountBalance"] = Convert.ToDecimal(txtInitialBalance.Text);
                row["OpeningDate"] = dtpOpeningDate.Value;
                row["IsActive"] = chkIsActive.Checked;

                // --- Fill Hidden Data (Required for btnSave) ---
                row["TypeID"] = cmbAccountType.SelectedValue;
                row["BranchID"] = cmbBranch.SelectedValue;

                // Add to the table (Grid updates automatically)
                dtAccounts.Rows.Add(row);
            }
            else
            {
                MessageBox.Show("Error: The generated Number is Out of Bound.");
            }
        }
        private void dgvAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Check if the clicked column is the Delete button
            if (dgvAccounts.Columns[e.ColumnIndex].Name == "btnDeleteAccount") // Check your column name in designer!
            {
                // Just delete the row from the DataTable.
                // It will be marked as "Deleted" in the DataTable state.
                dtAccounts.Rows[e.RowIndex].Delete();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                SqlTransaction trx = con.BeginTransaction();
                string clientQuery = "";
                try
                {
                    // --- PART 1: UPDATE CLIENT INFO (UPDATED) ---
                    // Added ClientPhoto=@photo to the query
                    if (currentFile != "")
                    {
                         clientQuery = @"UPDATE Clients SET 
                                ClientName=@name, ClientContact=@contact, 
                                ClientNID=@nid, ClientAddress=@addr, 
                                ClientCreditScore=@score,
                                ClientPhoto=@photo
                               WHERE ClientID=@id";
                    }
                    else
                    {
                        clientQuery = @"UPDATE Clients SET 
                                ClientName=@name, ClientContact=@contact, 
                                ClientNID=@nid, ClientAddress=@addr, 
                                ClientCreditScore=@score
                               WHERE ClientID=@id";
                    }
                        using (SqlCommand cmd = new SqlCommand(clientQuery, con, trx))
                        {
                            cmd.Parameters.AddWithValue("@name", txtClientName.Text);
                            cmd.Parameters.AddWithValue("@contact", txtPhone.Text);
                            cmd.Parameters.AddWithValue("@nid", txtNID.Text);
                            cmd.Parameters.AddWithValue("@addr", txtAddress.Text);
                            cmd.Parameters.AddWithValue("@score", txtCreditRating.Text);
                            cmd.Parameters.AddWithValue("@id", _clientID);

                            // --- NEW LOGIC TO SAVE IMAGE ---
                            if (currentFile != "")
                            {
                                // Convert Image back to byte array
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    // Save in PNG format (high quality)
                                    pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                    cmd.Parameters.AddWithValue("@photo", ms.ToArray());
                                }
                            }
                            //else
                            //{
                            //    // If no image is set, save NULL to database
                            //    cmd.Parameters.AddWithValue("@photo", DBNull.Value);
                            //}
                            // -------------------------------

                            cmd.ExecuteNonQuery();
                        }

                    // --- PART 2: PROCESS ACCOUNTS (Add/Delete) ---

                    // Loop through the DataTable to check for changes
                    foreach (DataRow row in dtAccounts.Rows)
                    {
                        // HANDLE DELETED ROWS
                        if (row.RowState == DataRowState.Deleted)
                        {
                            // For deleted rows, we must access the "Original" version of the data
                            long accNum = Convert.ToInt64(row["AccountNumber", DataRowVersion.Original]);

                            using (SqlCommand cmdDel = new SqlCommand("DELETE FROM Account WHERE AccountNumber = @accNum", con, trx))
                            {
                                cmdDel.Parameters.AddWithValue("@accNum", accNum);
                                cmdDel.ExecuteNonQuery();
                            }
                        }
                        // HANDLE NEW ROWS (ADDED)
                        else if (row.RowState == DataRowState.Added)
                        {
                            string insertQuery = @"INSERT INTO Account 
                        (ClientID, TypeID, AccountNumber, AccountBalance, OpeningDate, IsActive, BranchID)
                        VALUES 
                        (@cid, @tid, @accNum, @bal, @date, @active, @bid)";

                            using (SqlCommand cmdAdd = new SqlCommand(insertQuery, con, trx))
                            {
                                cmdAdd.Parameters.AddWithValue("@cid", _clientID);
                                cmdAdd.Parameters.AddWithValue("@tid", row["TypeID"]);
                                cmdAdd.Parameters.AddWithValue("@accNum", row["AccountNumber"]);
                                cmdAdd.Parameters.AddWithValue("@bal", row["AccountBalance"]);
                                cmdAdd.Parameters.AddWithValue("@date", row["OpeningDate"]);
                                cmdAdd.Parameters.AddWithValue("@active", row["IsActive"]);
                                cmdAdd.Parameters.AddWithValue("@bid", row["BranchID"]);

                                cmdAdd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Commit transaction if all went well
                    trx.Commit();
                    MessageBox.Show("All changes saved successfully!");
                    this.DialogResult = DialogResult.OK; // Closes form and notifies parent
                }
                catch (Exception ex)
                {
                    trx.Rollback();
                    MessageBox.Show("Error saving data: " + ex.Message);
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            // Create OpenFileDialog to allow users to select an image file
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Client Photo";
            // Filter to only show image files
            ofd.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Load the selected image into the PictureBox
                pictureBox1.Image = new Bitmap(ofd.FileName);
                currentFile = ofd.FileName;
            }

        }

        
    }
}
