namespace Medicinemanager
{
    partial class UserDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserDashboard));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            tabPage2 = new TabPage();
            Statuspicker = new ComboBox();
            Dobpicker = new DateTimePicker();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            Contactbox = new TextBox();
            Genderbox = new ComboBox();
            label10 = new Label();
            Updatebtn = new Button();
            label5 = new Label();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            Lastnamebox = new TextBox();
            Firstnamebox = new TextBox();
            Postitionbox = new TextBox();
            Useridbox = new TextBox();
            tabPage3 = new TabPage();
            oldpasstxt = new TextBox();
            label18 = new Label();
            Changepassbtn = new Button();
            comfirmtxt = new TextBox();
            label9 = new Label();
            newpasstxt = new TextBox();
            label8 = new Label();
            tabPage4 = new TabPage();
            Logoutbtn = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            Createstaffbtn = new Button();
            Accountstatus = new Button();
            Seerequestbtn = new Button();
            Stockmanagerbtn = new Button();
            Createpatientprofilebtn = new Button();
            ViewPatientsprofile = new Button();
            Requestmedicine = new Button();
            medicine4adminbtn = new Button();
            Viewmedical = new Button();
            Loginpanel = new Panel();
            label16 = new Label();
            loginbtn = new Button();
            label17 = new Label();
            label19 = new Label();
            Passwordtext = new TextBox();
            Usertxt = new TextBox();
            pictureBox2 = new PictureBox();
            MainContentPanel = new Panel();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            Loginpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(118, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.RightToLeft = RightToLeft.Yes;
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(684, 449);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            tabControl1.Click += tabControl1_Click;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(pictureBox1);
            tabPage1.Location = new Point(4, 27);
            tabPage1.Margin = new Padding(0);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(676, 418);
            tabPage1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Javanese Text", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(398, 125);
            label2.Name = "label2";
            label2.Size = new Size(139, 47);
            label2.TabIndex = 3;
            label2.Text = "-Hippocrates";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Blackadder ITC", 22F);
            label1.Location = new Point(61, 75);
            label1.Name = "label1";
            label1.Size = new Size(585, 39);
            label1.TabIndex = 4;
            label1.Text = "“Declare the past, diagnose the present, foretell the future.”";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(61, 221);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(578, 233);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // tabPage2
            // 
            tabPage2.AutoScroll = true;
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(Statuspicker);
            tabPage2.Controls.Add(Dobpicker);
            tabPage2.Controls.Add(label14);
            tabPage2.Controls.Add(label13);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(Contactbox);
            tabPage2.Controls.Add(Genderbox);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(Updatebtn);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(Lastnamebox);
            tabPage2.Controls.Add(Firstnamebox);
            tabPage2.Controls.Add(Postitionbox);
            tabPage2.Controls.Add(Useridbox);
            tabPage2.Location = new Point(4, 27);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(676, 418);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Manage";
            tabPage2.Click += tabPage2_Click;
            // 
            // Statuspicker
            // 
            Statuspicker.Enabled = false;
            Statuspicker.FormattingEnabled = true;
            Statuspicker.Location = new Point(454, 117);
            Statuspicker.Name = "Statuspicker";
            Statuspicker.Size = new Size(121, 23);
            Statuspicker.TabIndex = 24;
            Statuspicker.Text = "Active";
            // 
            // Dobpicker
            // 
            Dobpicker.Location = new Point(461, 56);
            Dobpicker.Name = "Dobpicker";
            Dobpicker.Size = new Size(200, 23);
            Dobpicker.TabIndex = 21;
            Dobpicker.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(349, 117);
            label14.Name = "label14";
            label14.Size = new Size(87, 15);
            label14.TabIndex = 20;
            label14.Text = "Account Status";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(355, 62);
            label13.Name = "label13";
            label13.Size = new Size(73, 15);
            label13.TabIndex = 18;
            label13.Text = "Date of Birth";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(157, 311);
            label12.Name = "label12";
            label12.Size = new Size(33, 15);
            label12.TabIndex = 16;
            label12.Text = "251+";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(62, 308);
            label11.Name = "label11";
            label11.Size = new Size(49, 15);
            label11.TabIndex = 15;
            label11.Text = "Contact";
            // 
            // Contactbox
            // 
            Contactbox.Location = new Point(196, 308);
            Contactbox.Name = "Contactbox";
            Contactbox.Size = new Size(100, 23);
            Contactbox.TabIndex = 14;
            // 
            // Genderbox
            // 
            Genderbox.FormattingEnabled = true;
            Genderbox.Items.AddRange(new object[] { "M", "F" });
            Genderbox.Location = new Point(171, 247);
            Genderbox.Name = "Genderbox";
            Genderbox.RightToLeft = RightToLeft.No;
            Genderbox.Size = new Size(75, 23);
            Genderbox.TabIndex = 13;
            Genderbox.Text = "Select";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(66, 250);
            label10.Name = "label10";
            label10.Size = new Size(45, 15);
            label10.TabIndex = 12;
            label10.Text = "Gender";
            // 
            // Updatebtn
            // 
            Updatebtn.BackColor = Color.FromArgb(92, 124, 250);
            Updatebtn.Cursor = Cursors.Hand;
            Updatebtn.FlatStyle = FlatStyle.Flat;
            Updatebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Updatebtn.ForeColor = Color.White;
            Updatebtn.Location = new Point(403, 234);
            Updatebtn.Name = "Updatebtn";
            Updatebtn.Size = new Size(216, 44);
            Updatebtn.TabIndex = 10;
            Updatebtn.Text = "Update User Information";
            Updatebtn.UseVisualStyleBackColor = false;
            Updatebtn.Click += Updatebtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(65, 201);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 7;
            label5.Text = "Last Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(65, 159);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 6;
            label6.Text = "First Name";
            // 
            // label4
            // 
            label4.Location = new Point(65, 104);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 5;
            label4.Text = "Position";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 62);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 4;
            label3.Text = "User's ID";
            // 
            // Lastnamebox
            // 
            Lastnamebox.Location = new Point(171, 193);
            Lastnamebox.Name = "Lastnamebox";
            Lastnamebox.Size = new Size(100, 23);
            Lastnamebox.TabIndex = 3;
            // 
            // Firstnamebox
            // 
            Firstnamebox.Location = new Point(171, 151);
            Firstnamebox.Name = "Firstnamebox";
            Firstnamebox.Size = new Size(100, 23);
            Firstnamebox.TabIndex = 2;
            // 
            // Postitionbox
            // 
            Postitionbox.Location = new Point(171, 96);
            Postitionbox.Name = "Postitionbox";
            Postitionbox.ReadOnly = true;
            Postitionbox.Size = new Size(100, 23);
            Postitionbox.TabIndex = 1;
            // 
            // Useridbox
            // 
            Useridbox.Location = new Point(171, 54);
            Useridbox.Name = "Useridbox";
            Useridbox.ReadOnly = true;
            Useridbox.Size = new Size(100, 23);
            Useridbox.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.White;
            tabPage3.Controls.Add(oldpasstxt);
            tabPage3.Controls.Add(label18);
            tabPage3.Controls.Add(Changepassbtn);
            tabPage3.Controls.Add(comfirmtxt);
            tabPage3.Controls.Add(label9);
            tabPage3.Controls.Add(newpasstxt);
            tabPage3.Controls.Add(label8);
            tabPage3.Location = new Point(4, 27);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(676, 418);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Change Password";
            tabPage3.Click += tabPage3_Click;
            // 
            // oldpasstxt
            // 
            oldpasstxt.Location = new Point(223, 111);
            oldpasstxt.Name = "oldpasstxt";
            oldpasstxt.Size = new Size(100, 23);
            oldpasstxt.TabIndex = 13;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(118, 114);
            label18.Name = "label18";
            label18.Size = new Size(79, 15);
            label18.TabIndex = 12;
            label18.Text = "Old Password";
            // 
            // Changepassbtn
            // 
            Changepassbtn.BackColor = Color.FromArgb(92, 124, 250);
            Changepassbtn.FlatStyle = FlatStyle.Flat;
            Changepassbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Changepassbtn.ForeColor = Color.White;
            Changepassbtn.Location = new Point(149, 284);
            Changepassbtn.Name = "Changepassbtn";
            Changepassbtn.Size = new Size(216, 44);
            Changepassbtn.TabIndex = 11;
            Changepassbtn.Text = "Change Password";
            Changepassbtn.UseVisualStyleBackColor = false;
            Changepassbtn.Click += Changepassbtn_Click;
            // 
            // comfirmtxt
            // 
            comfirmtxt.Location = new Point(223, 214);
            comfirmtxt.Name = "comfirmtxt";
            comfirmtxt.Size = new Size(100, 23);
            comfirmtxt.TabIndex = 4;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(82, 217);
            label9.Name = "label9";
            label9.Size = new Size(135, 15);
            label9.TabIndex = 3;
            label9.Text = "Comfirm New Password";
            // 
            // newpasstxt
            // 
            newpasstxt.Location = new Point(223, 163);
            newpasstxt.Name = "newpasstxt";
            newpasstxt.Size = new Size(100, 23);
            newpasstxt.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(118, 166);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 1;
            label8.Text = "New Password";
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.White;
            tabPage4.Controls.Add(Logoutbtn);
            tabPage4.Location = new Point(4, 27);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(676, 418);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Logout";
            // 
            // Logoutbtn
            // 
            Logoutbtn.BackColor = Color.FromArgb(92, 124, 250);
            Logoutbtn.FlatStyle = FlatStyle.Flat;
            Logoutbtn.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Logoutbtn.ForeColor = Color.White;
            Logoutbtn.Location = new Point(3, 6);
            Logoutbtn.Name = "Logoutbtn";
            Logoutbtn.Size = new Size(673, 412);
            Logoutbtn.TabIndex = 12;
            Logoutbtn.Text = "Logout";
            Logoutbtn.UseVisualStyleBackColor = false;
            Logoutbtn.Click += Logoutbtn_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.SteelBlue;
            flowLayoutPanel1.Controls.Add(Createstaffbtn);
            flowLayoutPanel1.Controls.Add(Accountstatus);
            flowLayoutPanel1.Controls.Add(Seerequestbtn);
            flowLayoutPanel1.Controls.Add(Stockmanagerbtn);
            flowLayoutPanel1.Controls.Add(Createpatientprofilebtn);
            flowLayoutPanel1.Controls.Add(ViewPatientsprofile);
            flowLayoutPanel1.Controls.Add(Requestmedicine);
            flowLayoutPanel1.Controls.Add(medicine4adminbtn);
            flowLayoutPanel1.Controls.Add(Viewmedical);
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(116, 451);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // Createstaffbtn
            // 
            Createstaffbtn.BackColor = Color.SkyBlue;
            Createstaffbtn.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Createstaffbtn, true);
            Createstaffbtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Createstaffbtn.ForeColor = Color.White;
            Createstaffbtn.Location = new Point(3, 3);
            Createstaffbtn.Name = "Createstaffbtn";
            Createstaffbtn.Size = new Size(109, 50);
            Createstaffbtn.TabIndex = 2;
            Createstaffbtn.Text = "Create Staff Member";
            Createstaffbtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            Createstaffbtn.UseVisualStyleBackColor = false;
            Createstaffbtn.Click += Createstaffbtn_Click;
            // 
            // Accountstatus
            // 
            Accountstatus.BackColor = Color.SkyBlue;
            Accountstatus.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Accountstatus, true);
            Accountstatus.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Accountstatus.ForeColor = Color.White;
            Accountstatus.Location = new Point(3, 59);
            Accountstatus.Name = "Accountstatus";
            Accountstatus.Size = new Size(109, 50);
            Accountstatus.TabIndex = 3;
            Accountstatus.Text = "Account Status";
            Accountstatus.TextImageRelation = TextImageRelation.TextBeforeImage;
            Accountstatus.UseVisualStyleBackColor = false;
            Accountstatus.Click += Accountstatus_Click;
            // 
            // Seerequestbtn
            // 
            Seerequestbtn.BackColor = Color.SkyBlue;
            Seerequestbtn.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Seerequestbtn, true);
            Seerequestbtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Seerequestbtn.ForeColor = Color.White;
            Seerequestbtn.Location = new Point(3, 115);
            Seerequestbtn.Name = "Seerequestbtn";
            Seerequestbtn.Size = new Size(109, 46);
            Seerequestbtn.TabIndex = 6;
            Seerequestbtn.Text = "See Requests";
            Seerequestbtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            Seerequestbtn.UseVisualStyleBackColor = false;
            Seerequestbtn.Click += Seerequestbtn_Click;
            // 
            // Stockmanagerbtn
            // 
            Stockmanagerbtn.BackColor = Color.SkyBlue;
            Stockmanagerbtn.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Stockmanagerbtn, true);
            Stockmanagerbtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Stockmanagerbtn.ForeColor = Color.White;
            Stockmanagerbtn.Location = new Point(3, 167);
            Stockmanagerbtn.Name = "Stockmanagerbtn";
            Stockmanagerbtn.Size = new Size(109, 46);
            Stockmanagerbtn.TabIndex = 7;
            Stockmanagerbtn.Text = "Manage Stock";
            Stockmanagerbtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            Stockmanagerbtn.UseVisualStyleBackColor = false;
            Stockmanagerbtn.Click += Stockmanagerbtn_Click;
            // 
            // Createpatientprofilebtn
            // 
            Createpatientprofilebtn.BackColor = Color.SkyBlue;
            Createpatientprofilebtn.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Createpatientprofilebtn, true);
            Createpatientprofilebtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Createpatientprofilebtn.ForeColor = Color.White;
            Createpatientprofilebtn.Location = new Point(3, 219);
            Createpatientprofilebtn.Name = "Createpatientprofilebtn";
            Createpatientprofilebtn.Size = new Size(109, 60);
            Createpatientprofilebtn.TabIndex = 10;
            Createpatientprofilebtn.Text = "Create Patient Profile";
            Createpatientprofilebtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            Createpatientprofilebtn.UseVisualStyleBackColor = false;
            Createpatientprofilebtn.Click += Createpatientprofilebtn_Click;
            // 
            // ViewPatientsprofile
            // 
            ViewPatientsprofile.BackColor = Color.SkyBlue;
            ViewPatientsprofile.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(ViewPatientsprofile, true);
            ViewPatientsprofile.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ViewPatientsprofile.ForeColor = Color.White;
            ViewPatientsprofile.Location = new Point(3, 285);
            ViewPatientsprofile.Name = "ViewPatientsprofile";
            ViewPatientsprofile.Size = new Size(109, 60);
            ViewPatientsprofile.TabIndex = 11;
            ViewPatientsprofile.Text = "View Patient's Profile";
            ViewPatientsprofile.TextImageRelation = TextImageRelation.TextBeforeImage;
            ViewPatientsprofile.UseVisualStyleBackColor = false;
            ViewPatientsprofile.Click += ViewPatientsprofile_Click;
            // 
            // Requestmedicine
            // 
            Requestmedicine.BackColor = Color.SkyBlue;
            Requestmedicine.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Requestmedicine, true);
            Requestmedicine.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Requestmedicine.ForeColor = Color.White;
            Requestmedicine.Location = new Point(3, 351);
            Requestmedicine.Name = "Requestmedicine";
            Requestmedicine.Size = new Size(109, 60);
            Requestmedicine.TabIndex = 12;
            Requestmedicine.Text = "Request Medicine for Patient";
            Requestmedicine.TextImageRelation = TextImageRelation.TextBeforeImage;
            Requestmedicine.UseVisualStyleBackColor = false;
            Requestmedicine.Click += Requestmedicine_Click;
            // 
            // medicine4adminbtn
            // 
            medicine4adminbtn.BackColor = Color.SkyBlue;
            medicine4adminbtn.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(medicine4adminbtn, true);
            medicine4adminbtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            medicine4adminbtn.ForeColor = Color.White;
            medicine4adminbtn.Location = new Point(3, 417);
            medicine4adminbtn.Name = "medicine4adminbtn";
            medicine4adminbtn.Size = new Size(109, 50);
            medicine4adminbtn.TabIndex = 13;
            medicine4adminbtn.Text = "Medicine Catalogue";
            medicine4adminbtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            medicine4adminbtn.UseVisualStyleBackColor = false;
            medicine4adminbtn.Click += medicine4adminbtn_Click;
            // 
            // Viewmedical
            // 
            Viewmedical.BackColor = Color.SkyBlue;
            Viewmedical.FlatStyle = FlatStyle.Flat;
            flowLayoutPanel1.SetFlowBreak(Viewmedical, true);
            Viewmedical.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Viewmedical.ForeColor = Color.White;
            Viewmedical.Location = new Point(3, 473);
            Viewmedical.Name = "Viewmedical";
            Viewmedical.Size = new Size(109, 70);
            Viewmedical.TabIndex = 14;
            Viewmedical.Text = "Browse Medical records";
            Viewmedical.TextImageRelation = TextImageRelation.TextBeforeImage;
            Viewmedical.UseVisualStyleBackColor = false;
            Viewmedical.Click += Viewmedical_Click;
            // 
            // Loginpanel
            // 
            Loginpanel.BackColor = Color.White;
            Loginpanel.Controls.Add(label16);
            Loginpanel.Controls.Add(loginbtn);
            Loginpanel.Controls.Add(label17);
            Loginpanel.Controls.Add(label19);
            Loginpanel.Controls.Add(Passwordtext);
            Loginpanel.Controls.Add(Usertxt);
            Loginpanel.Controls.Add(pictureBox2);
            Loginpanel.Location = new Point(0, 0);
            Loginpanel.Name = "Loginpanel";
            Loginpanel.Size = new Size(623, 374);
            Loginpanel.TabIndex = 5;
            // 
            // label16
            // 
            label16.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(-1, 110);
            label16.Name = "label16";
            label16.Size = new Size(239, 69);
            label16.TabIndex = 13;
            label16.Text = "Medicine Managment System";
            label16.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.FromArgb(92, 124, 250);
            loginbtn.BackgroundImageLayout = ImageLayout.Center;
            loginbtn.Cursor = Cursors.Hand;
            loginbtn.FlatStyle = FlatStyle.Flat;
            loginbtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.ForeColor = Color.White;
            loginbtn.Location = new Point(79, 326);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(100, 32);
            loginbtn.TabIndex = 12;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(26, 256);
            label17.Name = "label17";
            label17.Size = new Size(70, 15);
            label17.TabIndex = 11;
            label17.Text = "🔒 Password";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(26, 193);
            label19.Name = "label19";
            label19.Size = new Size(73, 15);
            label19.TabIndex = 10;
            label19.Text = "👤 Username";
            // 
            // Passwordtext
            // 
            Passwordtext.Location = new Point(106, 253);
            Passwordtext.Name = "Passwordtext";
            Passwordtext.Size = new Size(100, 23);
            Passwordtext.TabIndex = 9;
            Passwordtext.UseSystemPasswordChar = true;
            // 
            // Usertxt
            // 
            Usertxt.Location = new Point(106, 190);
            Usertxt.Name = "Usertxt";
            Usertxt.Size = new Size(100, 23);
            Usertxt.TabIndex = 8;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(240, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(383, 325);
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // MainContentPanel
            // 
            MainContentPanel.Anchor = AnchorStyles.None;
            MainContentPanel.AutoScroll = true;
            MainContentPanel.Location = new Point(0, 0);
            MainContentPanel.Name = "MainContentPanel";
            MainContentPanel.Size = new Size(373, 386);
            MainContentPanel.TabIndex = 6;
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(tabControl1);
            Controls.Add(Loginpanel);
            Controls.Add(MainContentPanel);
            Name = "UserDashboard";
            Text = "Dashboard";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            Loginpanel.ResumeLayout(false);
            Loginpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public TabControl tabControl1;
        private TabPage tabPage2;
        public FlowLayoutPanel flowLayoutPanel1;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TextBox Postitionbox;
        private TextBox Useridbox;
        private Label label5;
        private Label label6;
        private Label label4;
        private Label label3;
        private TextBox Lastnamebox;
        private TextBox Firstnamebox;
        private Button Updatebtn;
        private TextBox comfirmtxt;
        private Label label9;
        private TextBox newpasstxt;
        private Label label8;
        private Label label10;
        private Label label11;
        private TextBox Contactbox;
        private ComboBox Genderbox;
        private DateTimePicker Dobpicker;
        private Label label14;
        private Label label13;
        private Label label12;
        private ComboBox Statuspicker;
        private Button Changepassbtn;
        private Button Logoutbtn;
        private Button Createstaffbtn;
        private Button Accountstatus;
        private Button Seerequestbtn;
        private Button Stockmanagerbtn;
        private Button Createpatientprofilebtn;
        private Button ViewPatientsprofile;
        private TabPage tabPage1;
        private PictureBox pictureBox1;
        private Button Requestmedicine;
        private Button medicine4adminbtn;
        private Label label2;
        private Label label1;
        private TextBox oldpasstxt;
        private Label label18;
        private Button Viewmedical;
        private Panel Loginpanel;
        private Label label16;
        private Button loginbtn;
        private Label label17;
        private Label label19;
        private TextBox Passwordtext;
        private TextBox Usertxt;
        private PictureBox pictureBox2;
        public Panel MainContentPanel;
    }
}