using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BankClientMasterDetails
{
    public partial class frmAccountType : Form
    {
        // Track the ID of the item being edited. 0 means "New Item".
        int currentTypeID = 0;

        public frmAccountType()
        {
            InitializeComponent();
        }

        private void frmAccountType_Load(object sender, EventArgs e)
        {
            LoadGrid();
            ResetForm();
        }

        // --- 1. LOAD DATA ---
        private void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM AccountType", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);



                  
                dgvAccountTypes.DataSource = dt;
            }
        }

        // --- 2. RESET FORM ---
        private void ResetForm()
        {
            txtAccountClass.Clear();
            txtAccountType.Clear();
            currentTypeID = 0;
            btnSave.Text = "Save";
            btnDelete.Enabled = false;
        }

        // --- 3. SAVE (INSERT OR UPDATE) ---
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountClass.Text) || string.IsNullOrWhiteSpace(txtAccountType.Text))
            {
                MessageBox.Show("Please fill in both Account Class and Account Type.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                if (currentTypeID == 0)
                {
                    // --- INSERT LOGIC (Auto-generate ID) ---

                    // 1. Calculate the next ID manually
                    // We ask SQL: "What is the highest ID right now?" and add 1.
                    SqlCommand cmdID = new SqlCommand("SELECT ISNULL(MAX(TypeID), 0) + 1 FROM AccountType", con);
                    int nextID = Convert.ToInt32(cmdID.ExecuteScalar());

                    // 2. Perform the Insert
                    cmd.CommandText = "INSERT INTO AccountType (TypeID, AccountClass, AccountType) VALUES (@id, @class, @type)";
                    cmd.Parameters.AddWithValue("@id", nextID);
                    cmd.Parameters.AddWithValue("@class", txtAccountClass.Text);
                    cmd.Parameters.AddWithValue("@type", txtAccountType.Text);
                }
                else
                {
                    // --- UPDATE LOGIC ---
                    cmd.CommandText = "UPDATE AccountType SET AccountClass = @class, AccountType = @type WHERE TypeID = @id";
                    cmd.Parameters.AddWithValue("@id", currentTypeID);
                    cmd.Parameters.AddWithValue("@class", txtAccountClass.Text);
                    cmd.Parameters.AddWithValue("@type", txtAccountType.Text);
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

        // --- 4. GRID CLICK (FILL TEXTBOXES) ---
        private void dgvAccountTypes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAccountTypes.Rows[e.RowIndex];

            // Fill Textboxes
            txtAccountClass.Text = row.Cells["AccountClass"].Value.ToString();
            txtAccountType.Text = row.Cells["AccountType"].Value.ToString();

            // Store ID for editing
            currentTypeID = Convert.ToInt32(row.Cells["TypeID"].Value);

            // UI Updates
            btnSave.Text = "Update";
            btnDelete.Enabled = true;
        }

        // --- 5. DELETE ---
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentTypeID == 0) return;

            if (MessageBox.Show("Are you sure you want to delete this Account Type?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM AccountType WHERE TypeID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", currentTypeID);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Deleted Successfully.");
                            LoadGrid();
                            ResetForm();
                        }
                        catch (SqlException ex)
                        {
                            // Error 547: Constraint Violation (Foreign Key)
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("Cannot delete this Type because it is being used by existing accounts.", "Constraint Error");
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