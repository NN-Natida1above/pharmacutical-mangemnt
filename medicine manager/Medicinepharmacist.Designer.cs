namespace Medicinemanager
{
    partial class Medicinepharmacist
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
            Medicinelistdatagrid = new DataGridView();
            MedicineID = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            Lifespan = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Updatequantiybtn = new Button();
            Exit = new Button();
            ((System.ComponentModel.ISupportInitialize)Medicinelistdatagrid).BeginInit();
            SuspendLayout();
            // 
            // Medicinelistdatagrid
            // 
            Medicinelistdatagrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Medicinelistdatagrid.Columns.AddRange(new DataGridViewColumn[] { MedicineID, name, Lifespan, Price, Quantity });
            Medicinelistdatagrid.Location = new Point(16, 132);
            Medicinelistdatagrid.Name = "Medicinelistdatagrid";
            Medicinelistdatagrid.Size = new Size(544, 150);
            Medicinelistdatagrid.TabIndex = 1;
            Medicinelistdatagrid.CellContentClick += Medicinelistdatagrid_CellContentClick;
            Medicinelistdatagrid.CellValueChanged += Medicinelistdatagrid_CellContentClick;
            // 
            // MedicineID
            // 
            MedicineID.DataPropertyName = "MedicineID";
            MedicineID.HeaderText = "MedicineID";
            MedicineID.Name = "MedicineID";
            MedicineID.ReadOnly = true;
            // 
            // name
            // 
            name.DataPropertyName = "Name";
            name.HeaderText = "Name";
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // Lifespan
            // 
            Lifespan.DataPropertyName = "LifeSpan";
            Lifespan.HeaderText = "Life Span (Months)";
            Lifespan.Name = "Lifespan";
            Lifespan.ReadOnly = true;
            // 
            // Price
            // 
            Price.DataPropertyName = "PricePer100UI";
            Price.HeaderText = "Price (ETB)";
            Price.Name = "Price";
            Price.ReadOnly = true;
            // 
            // Quantity
            // 
            Quantity.DataPropertyName = "Quantity";
            Quantity.HeaderText = "Quantity";
            Quantity.Name = "Quantity";
            // 
            // Updatequantiybtn
            // 
            Updatequantiybtn.BackColor = Color.FromArgb(92, 124, 250);
            Updatequantiybtn.BackgroundImageLayout = ImageLayout.Center;
            Updatequantiybtn.Cursor = Cursors.Hand;
            Updatequantiybtn.FlatStyle = FlatStyle.Flat;
            Updatequantiybtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Updatequantiybtn.ForeColor = Color.White;
            Updatequantiybtn.Location = new Point(76, 60);
            Updatequantiybtn.Name = "Updatequantiybtn";
            Updatequantiybtn.Size = new Size(167, 32);
            Updatequantiybtn.TabIndex = 6;
            Updatequantiybtn.Text = "Update Quantity";
            Updatequantiybtn.UseVisualStyleBackColor = false;
            Updatequantiybtn.Click += Updatequantiybtn_Click;
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(543, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 14;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Medicinepharmacist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Exit);
            Controls.Add(Updatequantiybtn);
            Controls.Add(Medicinelistdatagrid);
            Name = "Medicinepharmacist";
            Size = new Size(578, 308);
            Load += Medicinepharmacist_Load;
            ((System.ComponentModel.ISupportInitialize)Medicinelistdatagrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Medicinelistdatagrid;
        private Button Updatequantiybtn;
        private Button Exit;
        private DataGridViewTextBoxColumn MedicineID;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn Lifespan;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Quantity;
    }
}
