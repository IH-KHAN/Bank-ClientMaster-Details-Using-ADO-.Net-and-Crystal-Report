using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankClientMasterDetails
{
    public partial class frmMasterDetails : Form
    {
        List<AccountDetails> details= new List<AccountDetails>();
        SqlConnection conn;
        SqlCommand sqlcmd;
        string currentFile = "";
        public frmMasterDetails()
        {
            InitializeComponent();
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(cmbType.SelectedValue == null || cmbBranch.SelectedValue == null || string.IsNullOrEmpty(txtClientID.Text))
            {
                MessageBox.Show("Please ensure Branch, Account Type, and Client ID are loaded.");
                return;
            }
            string segment1_Type=cmbType.SelectedValue.ToString();
            string segment2_Client = txtClientID.Text;
            string segment3_Branch=cmbBranch.SelectedValue.ToString();

            string finalAccountString = $"{segment1_Type}{segment2_Client}{segment3_Branch}";
            if (long.TryParse(finalAccountString,out long generatedAccountNumber))
            {
                details.Add(new AccountDetails
                {
                    accountNumber = generatedAccountNumber,
                    accountBalance = Convert.ToDecimal(txtBal.Text),
                    accountType = cmbType.Text,
                    branch = cmbBranch.Text,
                    openDate = dptOpen.Value,
                    isActive = chkActive.Checked,
                    TypeID = Convert.ToInt32(cmbType.SelectedValue),
                    BranchID=Convert.ToInt32(cmbBranch.SelectedValue)
                });
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;

            }
            else
            {
                MessageBox.Show("Error: The generated Number is Out of Bound.");
            }


            
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.pictureBox1.Image = Image.FromFile
                    (openFileDialog1.FileName);
                currentFile = openFileDialog1.FileName;
            }
        }

        private void frmMasterDetails_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            if (conn == null) conn = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString);
            LoadAccountTypeCombo();
            LoadBranchCombo();

            int nextId = GetNextClientID();
            txtClientID.Text = nextId.ToString();
            txtClientID.ReadOnly = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con= new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                using (SqlTransaction trx= con.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection= con;
                        cmd.Transaction= trx;
                     
                        string ext = Path.GetExtension(currentFile);
                        string f = Path.GetFileNameWithoutExtension(Guid.NewGuid().ToString()) + ext;

                        string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\"));

                      
                        string imagesFolder = Path.Combine(projectRoot, "Images");

                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }

                      
                        string savePath = Path.Combine(imagesFolder, f);

                       
                        MemoryStream ms = new MemoryStream(File.ReadAllBytes(currentFile));
                        byte[] bytes = ms.ToArray();

                        
                        File.WriteAllBytes(savePath, bytes);


                        cmd.CommandText = "INSERT INTO [dbo].[Clients] ([ClientName], [ClientAddress], [ClientContact], [ClientCreditScore], [ClientNID], [ClientPhoto]) VALUES (  @cn, @ca, @cc, @s, @n , @pic); select SCOPE_IDENTITY(); ";
                        cmd.Parameters.AddWithValue("@cn", TXTclientName.Text);
                        cmd.Parameters.AddWithValue("@ca", TXTclientAddress.Text);
                        cmd.Parameters.AddWithValue("@cc", TXTclientContact.Text);
                        cmd.Parameters.AddWithValue("@s", TXTcreditRating.Text);
                        cmd.Parameters.AddWithValue("@n", TXTnid.Text);
                        cmd.Parameters.AddWithValue("@pic", bytes);


                        try
                        {
                            var sId=cmd.ExecuteScalar();
                            foreach(var s in details)
                            {
                                cmd.CommandText = "Insert Into Account(AccountNumber,ClientID,AccountBalance,OpeningDate,IsActive,TypeID,BranchID) Values (@accountNumber,@clientID,@accountBalance,@openingDate,@isActive,@tid,@bid)";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@clientID",sId);
                                cmd.Parameters.AddWithValue("@accountNumber", s.accountNumber);
                                cmd.Parameters.AddWithValue("@accountBalance", s.accountBalance);
                                cmd.Parameters.AddWithValue("@openingDate", s.openDate);
                                cmd.Parameters.AddWithValue("@isActive", s.isActive);
                                cmd.Parameters.AddWithValue("@tid",s.TypeID);
                                cmd.Parameters.AddWithValue("@bid",s.BranchID);
                                cmd.ExecuteNonQuery();

                            }
                            trx.Commit();
                            MessageBox.Show("Data Insertion Successful.", "Message");
                            ResetForm();

                        }
                        catch (Exception ex)
                        {
                            trx.Rollback();
                            MessageBox.Show("Error:" + ex.Message);
                        }

                    }

                }
                con.Close();
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex<0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name=="DeleteColumnName" || e.ColumnIndex == 6)
            {
                if (MessageBox.Show("Are you sure you want to delete this row?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    details.RemoveAt(e.RowIndex);

                  
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = details;
                }
            }

            
        }


        private void LoadAccountTypeCombo()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select TypeID,AccountClass+'-'+AccountType as FullType from AccountType", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            cmbType.DataSource = dt;
            cmbType.ValueMember = "TypeID";
            cmbType.DisplayMember= "FullType";
        }

        private void LoadBranchCombo()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select BranchID,BranchName From Branch", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            cmbBranch.DataSource = dt;
            cmbBranch.ValueMember = "BranchID";
            cmbBranch.DisplayMember = "BranchName";
        }

        private int GetNextClientID()
        {
            int nextId = 10000;
            if (conn.State == ConnectionState.Closed) conn.Open();
            string query = "select isnull (Max(ClientID),9999)+1 from Clients";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    nextId = Convert.ToInt32(result);
                }
            }
            if (conn.State== ConnectionState.Open) conn.Close();
            return nextId;
        }
        private void ResetForm()
        {
            
            TXTclientName.Clear();
            TXTclientAddress.Clear();
            TXTclientContact.Clear();
            TXTnid.Clear();
            TXTcreditRating.Clear();

           
            txtBal.Clear();

           
            cmbType.SelectedIndex = -1;
            cmbBranch.SelectedIndex = -1;
            dptOpen.Value = DateTime.Now;
            chkActive.Checked = false;

          
            details.Clear();
            dataGridView1.DataSource = null;

         
            pictureBox1.Image = null;
            currentFile = ""; 

          
            int nextId = GetNextClientID();
            txtClientID.Text = nextId.ToString();
        }



    }
    public class AccountDetails
    {
        public long accountNumber { get; set; }
        public decimal accountBalance { get; set; }
        public string accountType { get; set; }
        public string branch { get; set; }
        public DateTime openDate { get; set; }
        public bool isActive { get; set; }
        public int TypeID { get; set; }
        public int BranchID { get; set; }

    }
}
