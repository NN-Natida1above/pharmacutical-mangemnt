namespace Medicinemanager
{
    partial class Registar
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
            dobpicker = new DateTimePicker();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            contact = new TextBox();
            gender = new ComboBox();
            label10 = new Label();
            createbtn = new Button();
            label7 = new Label();
            Usernamebox = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label4 = new Label();
            lastname = new TextBox();
            Firstname = new TextBox();
            positionbox = new ComboBox();
            label1 = new Label();
            password = new TextBox();
            Exit = new Button();
            SuspendLayout();
            // 
            // dobpicker
            // 
            dobpicker.Location = new Point(411, 135);
            dobpicker.Name = "dobpicker";
            dobpicker.Size = new Size(200, 23);
            dobpicker.TabIndex = 43;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(305, 141);
            label13.Name = "label13";
            label13.Size = new Size(73, 15);
            label13.TabIndex = 41;
            label13.Text = "Date of Birth";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(410, 258);
            label12.Name = "label12";
            label12.Size = new Size(33, 15);
            label12.TabIndex = 40;
            label12.Text = "+251";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(315, 255);
            label11.Name = "label11";
            label11.Size = new Size(49, 15);
            label11.TabIndex = 39;
            label11.Text = "Contact";
            // 
            // contact
            // 
            contact.Location = new Point(449, 255);
            contact.Name = "contact";
            contact.Size = new Size(100, 23);
            contact.TabIndex = 38;
            // 
            // gender
            // 
            gender.FormattingEnabled = true;
            gender.Items.AddRange(new object[] { "M", "F" });
            gender.Location = new Point(424, 194);
            gender.Name = "gender";
            gender.Size = new Size(45, 23);
            gender.TabIndex = 37;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(319, 197);
            label10.Name = "label10";
            label10.Size = new Size(45, 15);
            label10.TabIndex = 36;
            label10.Text = "Gender";
            // 
            // createbtn
            // 
            createbtn.BackColor = Color.FromArgb(92, 124, 250);
            createbtn.FlatStyle = FlatStyle.Flat;
            createbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createbtn.ForeColor = Color.White;
            createbtn.Location = new Point(191, 343);
            createbtn.Name = "createbtn";
            createbtn.Size = new Size(216, 44);
            createbtn.TabIndex = 35;
            createbtn.Text = "Create Member";
            createbtn.UseVisualStyleBackColor = false;
            createbtn.Click += createbtn_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(31, 149);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 34;
            label7.Text = "Username";
            // 
            // Usernamebox
            // 
            Usernamebox.Location = new Point(137, 141);
            Usernamebox.Name = "Usernamebox";
            Usernamebox.Size = new Size(100, 23);
            Usernamebox.TabIndex = 33;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 276);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 32;
            label5.Text = "Last Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 234);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 31;
            label6.Text = "First Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 107);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 30;
            label4.Text = "Position";
            // 
            // lastname
            // 
            lastname.Location = new Point(140, 268);
            lastname.Name = "lastname";
            lastname.Size = new Size(100, 23);
            lastname.TabIndex = 28;
            // 
            // Firstname
            // 
            Firstname.Location = new Point(140, 226);
            Firstname.Name = "Firstname";
            Firstname.Size = new Size(100, 23);
            Firstname.TabIndex = 27;
            // 
            // positionbox
            // 
            positionbox.FormattingEnabled = true;
            positionbox.Items.AddRange(new object[] { "Doctor", "Pharmacist" });
            positionbox.Location = new Point(137, 107);
            positionbox.Name = "positionbox";
            positionbox.Size = new Size(100, 23);
            positionbox.TabIndex = 47;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 189);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 49;
            label1.Text = "Password";
            // 
            // password
            // 
            password.Location = new Point(137, 181);
            password.Name = "password";
            password.Size = new Size(100, 23);
            password.TabIndex = 48;
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(651, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 50;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Registar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            BackColor = Color.White;
            Controls.Add(Exit);
            Controls.Add(label1);
            Controls.Add(password);
            Controls.Add(positionbox);
            Controls.Add(dobpicker);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(contact);
            Controls.Add(gender);
            Controls.Add(label10);
            Controls.Add(createbtn);
            Controls.Add(label7);
            Controls.Add(Usernamebox);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(lastname);
            Controls.Add(Firstname);
            Name = "Registar";
            Size = new Size(689, 450);
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DateTimePicker dobpicker;
        private Label label13;
        private Label label12;
        private Label label11;
        private TextBox contact;
        private ComboBox gender;
        private Label label10;
        private Button createbtn;
        private Label label7;
        private TextBox Usernamebox;
        private Label label5;
        private Label label6;
        private Label label4;
        private TextBox lastname;
        private TextBox Firstname;
        private ComboBox positionbox;
        private Label label1;
        private TextBox password;
        private Button Exit;
    }
}