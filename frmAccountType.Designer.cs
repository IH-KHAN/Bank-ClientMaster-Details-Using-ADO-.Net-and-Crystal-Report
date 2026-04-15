namespace BankClientMasterDetails
{
    partial class frmAccountType
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAccountClass = new System.Windows.Forms.TextBox();
            this.txtAccountType = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvAccountTypes = new System.Windows.Forms.DataGridView();
            this.TypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccountTypes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Account Class";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Account Type";
            // 
            // txtAccountClass
            // 
            this.txtAccountClass.Location = new System.Drawing.Point(160, 32);
            this.txtAccountClass.Name = "txtAccountClass";
            this.txtAccountClass.Size = new System.Drawing.Size(269, 20);
            this.txtAccountClass.TabIndex = 2;
            // 
            // txtAccountType
            // 
            this.txtAccountType.Location = new System.Drawing.Point(160, 63);
            this.txtAccountType.Name = "txtAccountType";
            this.txtAccountType.Size = new System.Drawing.Size(269, 20);
            this.txtAccountType.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnSave.Location = new System.Drawing.Point(160, 119);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.ForeColor = System.Drawing.Color.OrangeRed;
            this.btnDelete.Location = new System.Drawing.Point(312, 119);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvAccountTypes
            // 
            this.dgvAccountTypes.AllowUserToAddRows = false;
            this.dgvAccountTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccountTypes.BackgroundColor = System.Drawing.Color.SeaShell;
            this.dgvAccountTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccountTypes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TypeID,
            this.accountClass,
            this.accountType});
            this.dgvAccountTypes.Location = new System.Drawing.Point(12, 201);
            this.dgvAccountTypes.Name = "dgvAccountTypes";
            this.dgvAccountTypes.Size = new System.Drawing.Size(775, 214);
            this.dgvAccountTypes.TabIndex = 6;
            this.dgvAccountTypes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAccountTypes_CellClick);
            // 
            // TypeID
            // 
            this.TypeID.DataPropertyName = "TypeID";
            this.TypeID.HeaderText = "Type ID";
            this.TypeID.Name = "TypeID";
            // 
            // accountClass
            // 
            this.accountClass.DataPropertyName = "accountClass";
            this.accountClass.HeaderText = "AccountClass";
            this.accountClass.Name = "accountClass";
            // 
            // accountType
            // 
            this.accountType.DataPropertyName = "accountType";
            this.accountType.HeaderText = "Account Type";
            this.accountType.Name = "accountType";
            // 
            // frmAccountType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvAccountTypes);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtAccountType);
            this.Controls.Add(this.txtAccountClass);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmAccountType";
            this.Text = "frmAccountType";
            this.Load += new System.EventHandler(this.frmAccountType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccountTypes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAccountClass;
        private System.Windows.Forms.TextBox txtAccountType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvAccountTypes;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountType;
    }
}