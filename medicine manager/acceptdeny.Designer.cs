namespace Medicinemanager
{
    partial class acceptdeny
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Requesthandeling = new DataGridView();
            label1 = new Label();
            refreshrequestbtn = new Button();
            Exit = new Button();
            MedicineName = new DataGridViewTextBoxColumn();
            DoctorName = new DataGridViewTextBoxColumn();
            PatientID = new DataGridViewTextBoxColumn();
            Acceptstate = new DataGridViewComboBoxColumn();
            ((System.ComponentModel.ISupportInitialize)Requesthandeling).BeginInit();
            SuspendLayout();
            // 
            // Requesthandeling
            // 
            Requesthandeling.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Requesthandeling.Columns.AddRange(new DataGridViewColumn[] { MedicineName, DoctorName, PatientID, Acceptstate });
            Requesthandeling.Location = new Point(18, 102);
            Requesthandeling.Name = "Requesthandeling";
            Requesthandeling.Size = new Size(443, 227);
            Requesthandeling.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(42, 43);
            label1.Name = "label1";
            label1.Size = new Size(216, 32);
            label1.TabIndex = 1;
            label1.Text = "Request Handeling";
            // 
            // refreshrequestbtn
            // 
            refreshrequestbtn.BackColor = Color.FromArgb(92, 124, 250);
            refreshrequestbtn.FlatStyle = FlatStyle.Flat;
            refreshrequestbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            refreshrequestbtn.ForeColor = Color.White;
            refreshrequestbtn.Location = new Point(354, 47);
            refreshrequestbtn.Name = "refreshrequestbtn";
            refreshrequestbtn.Size = new Size(64, 33);
            refreshrequestbtn.TabIndex = 12;
            refreshrequestbtn.Text = "Refresh";
            refreshrequestbtn.UseVisualStyleBackColor = false;
            refreshrequestbtn.Click += refreshrequestbtn_Click;
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(445, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 13;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // MedicineName
            // 
            MedicineName.DataPropertyName = "MedicineName";
            MedicineName.HeaderText = "Medicine Name";
            MedicineName.Name = "MedicineName";
            MedicineName.ReadOnly = true;
            // 
            // DoctorName
            // 
            DoctorName.DataPropertyName = "DoctorName";
            DoctorName.HeaderText = "Doctor Name";
            DoctorName.Name = "DoctorName";
            DoctorName.ReadOnly = true;
            // 
            // PatientID
            // 
            PatientID.DataPropertyName = "PatientID";
            PatientID.HeaderText = "Patient ID";
            PatientID.Name = "PatientID";
            PatientID.ReadOnly = true;
            // 
            // Acceptstate
            // 
            Acceptstate.DataPropertyName = "DecisonStatus";
            Acceptstate.HeaderText = "Accept or Deny";
            Acceptstate.Items.AddRange(new object[] { "Accept", "Deny" });
            Acceptstate.Name = "Acceptstate";
            // 
            // acceptdeny
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Exit);
            Controls.Add(refreshrequestbtn);
            Controls.Add(label1);
            Controls.Add(Requesthandeling);
            Name = "acceptdeny";
            Size = new Size(480, 366);
            Load += acceptdeny_Load;
            ((System.ComponentModel.ISupportInitialize)Requesthandeling).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Requesthandeling;
        private Label label1;
        private Button refreshrequestbtn;
        private Button Exit;
        private DataGridViewTextBoxColumn MedicineName;
        private DataGridViewTextBoxColumn DoctorName;
        private DataGridViewTextBoxColumn PatientID;
        private DataGridViewComboBoxColumn Acceptstate;
    }
}
