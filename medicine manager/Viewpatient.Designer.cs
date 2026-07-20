namespace Medicinemanager
{
    partial class Viewpatient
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            refershmedicalbtn = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Lastnamebrowse = new TextBox();
            firstnamebrowse = new TextBox();
            doctorbrowseID = new DataGridView();
            PatientID = new DataGridViewTextBoxColumn();
            Firstname = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            tabPage2 = new TabPage();
            Blood = new CheckBox();
            musco = new CheckBox();
            mental = new CheckBox();
            digestive = new CheckBox();
            Respiratory = new CheckBox();
            Cardiovascular = new CheckBox();
            label16 = new Label();
            exerciseplan = new RichTextBox();
            label23 = new Label();
            activity = new ComboBox();
            label22 = new Label();
            medication = new RichTextBox();
            label18 = new Label();
            exercise12 = new RadioButton();
            exercise34 = new RadioButton();
            exercise5 = new RadioButton();
            label17 = new Label();
            exercisenever = new RadioButton();
            Injuries = new RichTextBox();
            label14 = new Label();
            other = new RichTextBox();
            label13 = new Label();
            Familyhistory = new RichTextBox();
            label12 = new Label();
            Hepatitis = new CheckBox();
            label11 = new Label();
            weight = new TextBox();
            label4 = new Label();
            height = new TextBox();
            label10 = new Label();
            Dob = new DateTimePicker();
            label9 = new Label();
            gender = new ComboBox();
            label8 = new Label();
            Contact = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            First = new TextBox();
            last = new TextBox();
            label20 = new Label();
            checkprofilebtn = new Button();
            PatientIDtxtbox = new TextBox();
            label25 = new Label();
            label19 = new Label();
            label15 = new Label();
            Exit = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)doctorbrowseID).BeginInit();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(553, 626);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(refershmedicalbtn);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(Lastnamebrowse);
            tabPage1.Controls.Add(firstnamebrowse);
            tabPage1.Controls.Add(doctorbrowseID);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(545, 598);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Browse";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // refershmedicalbtn
            // 
            refershmedicalbtn.BackColor = Color.FromArgb(92, 124, 250);
            refershmedicalbtn.FlatStyle = FlatStyle.Flat;
            refershmedicalbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            refershmedicalbtn.ForeColor = Color.White;
            refershmedicalbtn.Location = new Point(364, 115);
            refershmedicalbtn.Name = "refershmedicalbtn";
            refershmedicalbtn.Size = new Size(75, 44);
            refershmedicalbtn.TabIndex = 86;
            refershmedicalbtn.Text = "Refresh";
            refershmedicalbtn.UseVisualStyleBackColor = false;
            refershmedicalbtn.Click += refershmedicalbtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(225, 132);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 5;
            label3.Text = "Last Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(105, 132);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 4;
            label2.Text = "First Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 118);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 3;
            label1.Text = "Search by:";
            // 
            // Lastnamebrowse
            // 
            Lastnamebrowse.Location = new Point(225, 115);
            Lastnamebrowse.Name = "Lastnamebrowse";
            Lastnamebrowse.Size = new Size(100, 23);
            Lastnamebrowse.TabIndex = 2;
            // 
            // firstnamebrowse
            // 
            firstnamebrowse.Location = new Point(105, 115);
            firstnamebrowse.Name = "firstnamebrowse";
            firstnamebrowse.Size = new Size(100, 23);
            firstnamebrowse.TabIndex = 1;
            // 
            // doctorbrowseID
            // 
            doctorbrowseID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            doctorbrowseID.Columns.AddRange(new DataGridViewColumn[] { PatientID, Firstname, LastName });
            doctorbrowseID.Location = new Point(58, 177);
            doctorbrowseID.Name = "doctorbrowseID";
            doctorbrowseID.Size = new Size(343, 291);
            doctorbrowseID.TabIndex = 0;
            doctorbrowseID.CellContentClick += dataGridView1_CellContentClick;
            // 
            // PatientID
            // 
            PatientID.DataPropertyName = "PatientId";
            PatientID.HeaderText = "Patient ID";
            PatientID.Name = "PatientID";
            PatientID.ReadOnly = true;
            // 
            // Firstname
            // 
            Firstname.DataPropertyName = "FirstName";
            Firstname.HeaderText = "First Name";
            Firstname.Name = "Firstname";
            Firstname.ReadOnly = true;
            // 
            // LastName
            // 
            LastName.DataPropertyName = "LastName";
            LastName.HeaderText = "Last Name";
            LastName.Name = "LastName";
            LastName.ReadOnly = true;
            // 
            // tabPage2
            // 
            tabPage2.AutoScroll = true;
            tabPage2.Controls.Add(Blood);
            tabPage2.Controls.Add(musco);
            tabPage2.Controls.Add(mental);
            tabPage2.Controls.Add(digestive);
            tabPage2.Controls.Add(Respiratory);
            tabPage2.Controls.Add(Cardiovascular);
            tabPage2.Controls.Add(label16);
            tabPage2.Controls.Add(exerciseplan);
            tabPage2.Controls.Add(label23);
            tabPage2.Controls.Add(activity);
            tabPage2.Controls.Add(label22);
            tabPage2.Controls.Add(medication);
            tabPage2.Controls.Add(label18);
            tabPage2.Controls.Add(exercise12);
            tabPage2.Controls.Add(exercise34);
            tabPage2.Controls.Add(exercise5);
            tabPage2.Controls.Add(label17);
            tabPage2.Controls.Add(exercisenever);
            tabPage2.Controls.Add(Injuries);
            tabPage2.Controls.Add(label14);
            tabPage2.Controls.Add(other);
            tabPage2.Controls.Add(label13);
            tabPage2.Controls.Add(Familyhistory);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(Hepatitis);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(weight);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(height);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(Dob);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(gender);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(Contact);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(First);
            tabPage2.Controls.Add(last);
            tabPage2.Controls.Add(label20);
            tabPage2.Controls.Add(checkprofilebtn);
            tabPage2.Controls.Add(PatientIDtxtbox);
            tabPage2.Controls.Add(label25);
            tabPage2.Controls.Add(label19);
            tabPage2.Controls.Add(label15);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(545, 598);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Check Profile";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // Blood
            // 
            Blood.AutoSize = true;
            Blood.Location = new Point(25, 693);
            Blood.Name = "Blood";
            Blood.Size = new Size(284, 19);
            Blood.TabIndex = 202;
            Blood.Text = "Hematology/Blood (Anemia, Bleeding Disorders)";
            Blood.UseVisualStyleBackColor = true;
            // 
            // musco
            // 
            musco.AutoSize = true;
            musco.Location = new Point(25, 768);
            musco.Name = "musco";
            musco.Size = new Size(164, 19);
            musco.TabIndex = 201;
            musco.Text = "Musculoskeletal (Arthritis)";
            musco.UseVisualStyleBackColor = true;
            // 
            // mental
            // 
            mental.AutoSize = true;
            mental.Location = new Point(25, 743);
            mental.Name = "mental";
            mental.Size = new Size(417, 19);
            mental.TabIndex = 200;
            mental.Text = "Neurological & Mental (Epilepsy Seizures, Neurological & Emotional Disorder)";
            mental.UseVisualStyleBackColor = true;
            // 
            // digestive
            // 
            digestive.AutoSize = true;
            digestive.Location = new Point(25, 713);
            digestive.Name = "digestive";
            digestive.Size = new Size(434, 19);
            digestive.TabIndex = 199;
            digestive.Text = "Digestive & Hepatic (Digestive Problems, Ulcer Disease, Hepatitis, Liver Disease)";
            digestive.UseVisualStyleBackColor = true;
            // 
            // Respiratory
            // 
            Respiratory.AutoSize = true;
            Respiratory.Location = new Point(25, 668);
            Respiratory.Name = "Respiratory";
            Respiratory.Size = new Size(360, 19);
            Respiratory.TabIndex = 198;
            Respiratory.Text = "Respiratory (Asthma, Tuberculosis, Sleep Apnea, C-PAP use,Etc)";
            Respiratory.UseVisualStyleBackColor = true;
            // 
            // Cardiovascular
            // 
            Cardiovascular.AutoSize = true;
            Cardiovascular.Location = new Point(25, 643);
            Cardiovascular.Name = "Cardiovascular";
            Cardiovascular.Size = new Size(390, 19);
            Cardiovascular.TabIndex = 197;
            Cardiovascular.Text = "Cardiovascular (Heart Disease, Heart Attack, High Blood Pressure,Etc)";
            Cardiovascular.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(37, 563);
            label16.Name = "label16";
            label16.Size = new Size(230, 32);
            label16.TabIndex = 196;
            label16.Text = "Medical Information";
            // 
            // exerciseplan
            // 
            exerciseplan.Location = new Point(48, 1378);
            exerciseplan.Margin = new Padding(2);
            exerciseplan.Name = "exerciseplan";
            exerciseplan.Size = new Size(207, 58);
            exerciseplan.TabIndex = 194;
            exerciseplan.Text = "";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(47, 1351);
            label23.Margin = new Padding(2, 0, 2, 0);
            label23.Name = "label23";
            label23.Size = new Size(403, 15);
            label23.TabIndex = 193;
            label23.Text = "Are you currently following a structured exercise plan?if yes,please explain. ";
            // 
            // activity
            // 
            activity.FormattingEnabled = true;
            activity.Items.AddRange(new object[] { "Intense", "Moderate", "Stagnent", "None" });
            activity.Location = new Point(37, 1185);
            activity.Margin = new Padding(2);
            activity.Name = "activity";
            activity.Size = new Size(129, 23);
            activity.TabIndex = 192;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(29, 1168);
            label22.Margin = new Padding(2, 0, 2, 0);
            label22.Name = "label22";
            label22.Size = new Size(137, 15);
            label22.TabIndex = 191;
            label22.Text = "Occupation activity level";
            // 
            // medication
            // 
            medication.Location = new Point(36, 1096);
            medication.Margin = new Padding(2);
            medication.Name = "medication";
            medication.Size = new Size(207, 58);
            medication.TabIndex = 190;
            medication.Text = "";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(36, 1072);
            label18.Margin = new Padding(2, 0, 2, 0);
            label18.Name = "label18";
            label18.Size = new Size(263, 15);
            label18.TabIndex = 189;
            label18.Text = "Please list your current Medication/Supplements";
            // 
            // exercise12
            // 
            exercise12.AutoSize = true;
            exercise12.Location = new Point(48, 1265);
            exercise12.Margin = new Padding(2);
            exercise12.Name = "exercise12";
            exercise12.Size = new Size(69, 19);
            exercise12.TabIndex = 188;
            exercise12.TabStop = true;
            exercise12.Text = "1-2 days";
            exercise12.UseVisualStyleBackColor = true;
            // 
            // exercise34
            // 
            exercise34.AutoSize = true;
            exercise34.Location = new Point(48, 1286);
            exercise34.Margin = new Padding(2);
            exercise34.Name = "exercise34";
            exercise34.Size = new Size(69, 19);
            exercise34.TabIndex = 187;
            exercise34.TabStop = true;
            exercise34.Text = "3-4 days";
            exercise34.UseVisualStyleBackColor = true;
            // 
            // exercise5
            // 
            exercise5.AutoSize = true;
            exercise5.Location = new Point(48, 1307);
            exercise5.Margin = new Padding(2);
            exercise5.Name = "exercise5";
            exercise5.Size = new Size(63, 19);
            exercise5.TabIndex = 186;
            exercise5.TabStop = true;
            exercise5.Text = "5+days";
            exercise5.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(36, 1221);
            label17.Margin = new Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new Size(49, 15);
            label17.TabIndex = 185;
            label17.Text = "Exercise";
            // 
            // exercisenever
            // 
            exercisenever.AutoSize = true;
            exercisenever.Location = new Point(48, 1245);
            exercisenever.Margin = new Padding(2);
            exercisenever.Name = "exercisenever";
            exercisenever.Size = new Size(56, 19);
            exercisenever.TabIndex = 184;
            exercisenever.TabStop = true;
            exercisenever.Text = "Never";
            exercisenever.UseVisualStyleBackColor = true;
            // 
            // Injuries
            // 
            Injuries.Location = new Point(37, 1010);
            Injuries.Margin = new Padding(2);
            Injuries.Name = "Injuries";
            Injuries.Size = new Size(207, 58);
            Injuries.TabIndex = 183;
            Injuries.Text = "";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label14.Location = new Point(25, 982);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(230, 15);
            label14.TabIndex = 182;
            label14.Text = "Please list any injuries and  Dates of Each";
            // 
            // other
            // 
            other.Location = new Point(37, 912);
            other.Margin = new Padding(2);
            other.Name = "other";
            other.Size = new Size(207, 58);
            other.TabIndex = 181;
            other.Text = "";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.Location = new Point(25, 885);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(340, 15);
            label13.TabIndex = 180;
            label13.Text = "Any other medical problems/concerns not already identified";
            // 
            // Familyhistory
            // 
            Familyhistory.Location = new Point(48, 825);
            Familyhistory.Margin = new Padding(2);
            Familyhistory.Name = "Familyhistory";
            Familyhistory.Size = new Size(207, 58);
            Familyhistory.TabIndex = 179;
            Familyhistory.Text = "";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label12.Location = new Point(48, 804);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(338, 15);
            label12.TabIndex = 178;
            label12.Text = "Any family history of the above,if yes please explain:";
            // 
            // Hepatitis
            // 
            Hepatitis.AutoSize = true;
            Hepatitis.Location = new Point(148, 1072);
            Hepatitis.Margin = new Padding(2);
            Hepatitis.Name = "Hepatitis";
            Hepatitis.Size = new Size(73, 19);
            Hepatitis.TabIndex = 177;
            Hepatitis.Text = "Hepatitis";
            Hepatitis.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.Location = new Point(41, 614);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(263, 15);
            label11.TabIndex = 176;
            label11.Text = "Have you ever had(please check all that apply)";
            // 
            // weight
            // 
            weight.Location = new Point(48, 522);
            weight.Margin = new Padding(2);
            weight.Name = "weight";
            weight.Size = new Size(106, 23);
            weight.TabIndex = 175;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(37, 499);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(111, 15);
            label4.TabIndex = 174;
            label4.Text = "Client Weight(Kgs)";
            // 
            // height
            // 
            height.Location = new Point(48, 469);
            height.Margin = new Padding(2);
            height.Name = "height";
            height.Size = new Size(106, 23);
            height.TabIndex = 173;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(37, 442);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(110, 15);
            label10.TabIndex = 172;
            label10.Text = "Client Heigth(cms)";
            // 
            // Dob
            // 
            Dob.Location = new Point(48, 406);
            Dob.Margin = new Padding(2);
            Dob.Name = "Dob";
            Dob.Size = new Size(211, 23);
            Dob.TabIndex = 171;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.Location = new Point(37, 378);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(100, 15);
            label9.TabIndex = 170;
            label9.Text = "Client Birth Date";
            // 
            // gender
            // 
            gender.FormattingEnabled = true;
            gender.Items.AddRange(new object[] { "M", "F" });
            gender.Location = new Point(48, 337);
            gender.Margin = new Padding(2);
            gender.Name = "gender";
            gender.Size = new Size(106, 23);
            gender.TabIndex = 169;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(37, 315);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 168;
            label8.Text = "Client Gender";
            // 
            // Contact
            // 
            Contact.Location = new Point(44, 270);
            Contact.Margin = new Padding(2);
            Contact.Name = "Contact";
            Contact.Size = new Size(106, 23);
            Contact.TabIndex = 167;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(33, 239);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(91, 15);
            label5.TabIndex = 166;
            label5.Text = "Phone Number";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 6F);
            label6.Location = new Point(185, 212);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(42, 11);
            label6.TabIndex = 165;
            label6.Text = "Last Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 6F);
            label7.Location = new Point(46, 212);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(43, 11);
            label7.TabIndex = 164;
            label7.Text = "First Name";
            // 
            // First
            // 
            First.Location = new Point(44, 191);
            First.Margin = new Padding(2);
            First.Name = "First";
            First.Size = new Size(106, 23);
            First.TabIndex = 162;
            // 
            // last
            // 
            last.Location = new Point(185, 191);
            last.Margin = new Padding(2);
            last.Name = "last";
            last.Size = new Size(106, 23);
            last.TabIndex = 163;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label20.Location = new Point(33, 169);
            label20.Margin = new Padding(2, 0, 2, 0);
            label20.Name = "label20";
            label20.Size = new Size(75, 15);
            label20.TabIndex = 161;
            label20.Text = "Client Name";
            // 
            // checkprofilebtn
            // 
            checkprofilebtn.BackColor = Color.FromArgb(92, 124, 250);
            checkprofilebtn.FlatStyle = FlatStyle.Flat;
            checkprofilebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkprofilebtn.ForeColor = Color.White;
            checkprofilebtn.Location = new Point(259, 61);
            checkprofilebtn.Name = "checkprofilebtn";
            checkprofilebtn.Size = new Size(71, 44);
            checkprofilebtn.TabIndex = 160;
            checkprofilebtn.Text = "Check";
            checkprofilebtn.UseVisualStyleBackColor = false;
            checkprofilebtn.Click += checkprofilebtn_Click;
            // 
            // PatientIDtxtbox
            // 
            PatientIDtxtbox.Location = new Point(143, 74);
            PatientIDtxtbox.Name = "PatientIDtxtbox";
            PatientIDtxtbox.Size = new Size(100, 23);
            PatientIDtxtbox.TabIndex = 159;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(25, 74);
            label25.Name = "label25";
            label25.Size = new Size(115, 15);
            label25.TabIndex = 158;
            label25.Text = "Search By Patient ID:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(74, 1589);
            label19.Name = "label19";
            label19.Size = new Size(0, 15);
            label19.TabIndex = 157;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(25, 124);
            label15.Name = "label15";
            label15.Size = new Size(219, 32);
            label15.TabIndex = 155;
            label15.Text = "Patient Information";
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(518, -2);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 203;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Viewpatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Exit);
            Controls.Add(tabControl1);
            Name = "Viewpatient";
            Size = new Size(556, 593);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)doctorbrowseID).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControl1;
        private TabPage tabPage1;
        private Button refershmedicalbtn;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox Lastnamebrowse;
        private TextBox firstnamebrowse;
        private DataGridView doctorbrowseID;
        private TabPage tabPage2;
        private Button checkprofilebtn;
        private TextBox PatientIDtxtbox;
        private Label label25;
        private Label label19;
        private Label label15;
        private DataGridViewTextBoxColumn PatientID;
        private DataGridViewTextBoxColumn Firstname;
        private DataGridViewTextBoxColumn LastName;
        private CheckBox musco;
        private CheckBox mental;
        private CheckBox digestive;
        private CheckBox Respiratory;
        private CheckBox Cardiovascular;
        private Label label16;
        private RichTextBox exerciseplan;
        private Label label23;
        private ComboBox activity;
        private Label label22;
        private RichTextBox medication;
        private Label label18;
        private RadioButton exercise12;
        private RadioButton exercise34;
        private RadioButton exercise5;
        private Label label17;
        private RadioButton exercisenever;
        private RichTextBox Injuries;
        private Label label14;
        private RichTextBox other;
        private Label label13;
        private RichTextBox Familyhistory;
        private Label label12;
        private CheckBox Hepatitis;
        private Label label11;
        private TextBox weight;
        private Label label4;
        private TextBox height;
        private Label label10;
        private DateTimePicker Dob;
        private Label label9;
        private ComboBox gender;
        private Label label8;
        private TextBox Contact;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox First;
        private TextBox last;
        private Label label20;
        private CheckBox Blood;
        private Button Exit;
    }
}
