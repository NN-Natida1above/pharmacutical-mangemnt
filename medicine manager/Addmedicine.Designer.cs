namespace Medicinemanager
{
    partial class Addmedicine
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
            ProductStatus = new DataGridViewComboBoxColumn();
            label1 = new Label();
            Medicinelist = new Label();
            label2 = new Label();
            medicinename = new TextBox();
            Lifespantext = new TextBox();
            label3 = new Label();
            Pricetextbox = new TextBox();
            label4 = new Label();
            Add = new Button();
            Updatebtn = new Button();
            Exit = new Button();
            ((System.ComponentModel.ISupportInitialize)Medicinelistdatagrid).BeginInit();
            SuspendLayout();
            // 
            // Medicinelistdatagrid
            // 
            Medicinelistdatagrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Medicinelistdatagrid.Columns.AddRange(new DataGridViewColumn[] { MedicineID, name, Lifespan, Price, ProductStatus });
            Medicinelistdatagrid.Location = new Point(22, 70);
            Medicinelistdatagrid.Name = "Medicinelistdatagrid";
            Medicinelistdatagrid.Size = new Size(544, 150);
            Medicinelistdatagrid.TabIndex = 0;
            //Medicinelistdatagrid.CellContentClick += Medicinelistdatagrid_CellContentClick;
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
            // 
            // ProductStatus
            // 
            ProductStatus.DataPropertyName = "ProductStatus";
            ProductStatus.HeaderText = "Product Status";
            ProductStatus.Items.AddRange(new object[] { "Sellable(Continued)", "Unsellable(Shrikage/Discontinued)" });
            ProductStatus.Name = "ProductStatus";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 241);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 1;
            label1.Text = "Add Medicine";
            // 
            // Medicinelist
            // 
            Medicinelist.AutoSize = true;
            Medicinelist.Location = new Point(22, 36);
            Medicinelist.Name = "Medicinelist";
            Medicinelist.Size = new Size(77, 15);
            Medicinelist.TabIndex = 2;
            Medicinelist.Text = "Medicine List";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 293);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Name";
            // 
            // medicinename
            // 
            medicinename.Location = new Point(130, 290);
            medicinename.Name = "medicinename";
            medicinename.Size = new Size(100, 23);
            medicinename.TabIndex = 4;
            // 
            // Lifespantext
            // 
            Lifespantext.Location = new Point(130, 333);
            Lifespantext.Name = "Lifespantext";
            Lifespantext.Size = new Size(100, 23);
            Lifespantext.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 336);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 5;
            label3.Text = "Life Span";
            // 
            // Pricetextbox
            // 
            Pricetextbox.Location = new Point(130, 385);
            Pricetextbox.Name = "Pricetextbox";
            Pricetextbox.Size = new Size(100, 23);
            Pricetextbox.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 388);
            label4.Name = "label4";
            label4.Size = new Size(78, 15);
            label4.TabIndex = 7;
            label4.Text = "Price Per Unit";
            // 
            // Add
            // 
            Add.BackColor = Color.FromArgb(92, 124, 250);
            Add.FlatStyle = FlatStyle.Flat;
            Add.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Add.ForeColor = Color.White;
            Add.Location = new Point(296, 379);
            Add.Name = "Add";
            Add.Size = new Size(67, 31);
            Add.TabIndex = 12;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // Updatebtn
            // 
            Updatebtn.BackColor = Color.FromArgb(92, 124, 250);
            Updatebtn.FlatStyle = FlatStyle.Flat;
            Updatebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Updatebtn.ForeColor = Color.White;
            Updatebtn.Location = new Point(149, 27);
            Updatebtn.Name = "Updatebtn";
            Updatebtn.Size = new Size(67, 31);
            Updatebtn.TabIndex = 13;
            Updatebtn.Text = "Update";
            Updatebtn.UseVisualStyleBackColor = false;
            Updatebtn.Click += Updatebtn_Click;
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(554, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 14;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Addmedicine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Exit);
            Controls.Add(Updatebtn);
            Controls.Add(Add);
            Controls.Add(Pricetextbox);
            Controls.Add(label4);
            Controls.Add(Lifespantext);
            Controls.Add(label3);
            Controls.Add(medicinename);
            Controls.Add(label2);
            Controls.Add(Medicinelist);
            Controls.Add(label1);
            Controls.Add(Medicinelistdatagrid);
            Name = "Addmedicine";
            Size = new Size(589, 441);
            Load += Addmedicine_Load;
            ((System.ComponentModel.ISupportInitialize)Medicinelistdatagrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Medicinelistdatagrid;
        private Label label1;
        private Label Medicinelist;
        private Label label2;
        private TextBox medicinename;
        private TextBox Lifespantext;
        private Label label3;
        private TextBox Pricetextbox;
        private Label label4;
        private Button Add;
        private Button Updatebtn;
        private DataGridViewTextBoxColumn MedicineID;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn Lifespan;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewComboBoxColumn ProductStatus;
        private Button Exit;
    }
}
