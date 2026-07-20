namespace Medicinemanager
{
    partial class Accountstatus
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
            dataGridView1 = new DataGridView();
            Userid = new DataGridViewTextBoxColumn();
            username = new DataGridViewTextBoxColumn();
            position = new DataGridViewTextBoxColumn();
            AccountStatu = new DataGridViewComboBoxColumn();
            label1 = new Label();
            positioncombobox = new ComboBox();
            refreshbtn = new Button();
            Savebtn = new Button();
            Exit = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Userid, username, position, AccountStatu });
            dataGridView1.Location = new Point(44, 174);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(443, 253);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Userid
            // 
            Userid.DataPropertyName = "UserId";
            Userid.Frozen = true;
            Userid.HeaderText = "UserId";
            Userid.Name = "Userid";
            Userid.ReadOnly = true;
            // 
            // username
            // 
            username.DataPropertyName = "Username";
            username.HeaderText = "Username";
            username.Name = "username";
            // 
            // position
            // 
            position.DataPropertyName = "Position";
            position.HeaderText = "Position";
            position.Name = "position";
            // 
            // AccountStatu
            // 
            AccountStatu.DataPropertyName = "AccountStatus";
            AccountStatu.HeaderText = "Status";
            AccountStatu.Items.AddRange(new object[] { "Active", "Inactive" });
            AccountStatu.Name = "AccountStatu";
            AccountStatu.Resizable = DataGridViewTriState.True;
            AccountStatu.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 97);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 1;
            label1.Text = "Search for";
            // 
            // positioncombobox
            // 
            positioncombobox.FormattingEnabled = true;
            positioncombobox.Items.AddRange(new object[] { "Doctor", "Pharmacist" });
            positioncombobox.Location = new Point(110, 97);
            positioncombobox.Name = "positioncombobox";
            positioncombobox.Size = new Size(121, 23);
            positioncombobox.TabIndex = 2;
            // 
            // refreshbtn
            // 
            refreshbtn.BackColor = Color.FromArgb(92, 124, 250);
            refreshbtn.FlatStyle = FlatStyle.Flat;
            refreshbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            refreshbtn.ForeColor = Color.White;
            refreshbtn.Location = new Point(267, 91);
            refreshbtn.Name = "refreshbtn";
            refreshbtn.Size = new Size(67, 31);
            refreshbtn.TabIndex = 11;
            refreshbtn.Text = "Refresh";
            refreshbtn.UseVisualStyleBackColor = false;
            refreshbtn.Click += refreshbtn_Click;
            // 
            // Savebtn
            // 
            Savebtn.BackColor = Color.FromArgb(92, 124, 250);
            Savebtn.FlatStyle = FlatStyle.Flat;
            Savebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Savebtn.ForeColor = Color.White;
            Savebtn.Location = new Point(359, 91);
            Savebtn.Name = "Savebtn";
            Savebtn.Size = new Size(67, 31);
            Savebtn.TabIndex = 12;
            Savebtn.Text = "Save";
            Savebtn.UseVisualStyleBackColor = false;
            Savebtn.Click += Savebtn_Click;
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(517, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 14;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Accountstatus
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(Exit);
            Controls.Add(Savebtn);
            Controls.Add(refreshbtn);
            Controls.Add(positioncombobox);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Accountstatus";
            Size = new Size(630, 474);
            Load += Accountstatus_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private ComboBox positioncombobox;
        private Button refreshbtn;
        private DataGridViewTextBoxColumn Userid;
        private DataGridViewTextBoxColumn username;
        private DataGridViewTextBoxColumn position;
        private DataGridViewComboBoxColumn AccountStatu;
        private Button Savebtn;
        private Button Exit;
    }
}
