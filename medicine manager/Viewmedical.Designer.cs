namespace Medicinemanager
{
    partial class Viewmedical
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
            medicalidcheck = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            checkbtn = new Button();
            musco = new CheckBox();
            mental = new CheckBox();
            digestive = new CheckBox();
            Blood = new CheckBox();
            Respiratory = new CheckBox();
            Cardiovascular = new CheckBox();
            medication = new RichTextBox();
            other = new RichTextBox();
            Exit = new Button();
            SuspendLayout();
            // 
            // medicalidcheck
            // 
            medicalidcheck.Location = new Point(198, 50);
            medicalidcheck.Name = "medicalidcheck";
            medicalidcheck.Size = new Size(100, 23);
            medicalidcheck.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(94, 53);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 1;
            label1.Text = "Search by ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 105);
            label2.Name = "label2";
            label2.Size = new Size(130, 15);
            label2.TabIndex = 91;
            label2.Text = "The Patients conditions";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 299);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 93;
            label4.Text = "Other conditions";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(306, 299);
            label5.Name = "label5";
            label5.Size = new Size(110, 15);
            label5.TabIndex = 95;
            label5.Text = "Current Medication";
            // 
            // checkbtn
            // 
            checkbtn.BackColor = Color.FromArgb(92, 124, 250);
            checkbtn.FlatStyle = FlatStyle.Flat;
            checkbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkbtn.ForeColor = Color.White;
            checkbtn.Location = new Point(333, 50);
            checkbtn.Name = "checkbtn";
            checkbtn.Size = new Size(71, 30);
            checkbtn.TabIndex = 155;
            checkbtn.Text = "Check";
            checkbtn.UseVisualStyleBackColor = false;
            checkbtn.Click += checkbtn_Click;
            // 
            // musco
            // 
            musco.AutoSize = true;
            musco.Location = new Point(44, 253);
            musco.Name = "musco";
            musco.Size = new Size(164, 19);
            musco.TabIndex = 161;
            musco.Text = "Musculoskeletal (Arthritis)";
            musco.UseVisualStyleBackColor = true;
            // 
            // mental
            // 
            mental.AutoSize = true;
            mental.Location = new Point(44, 226);
            mental.Name = "mental";
            mental.Size = new Size(417, 19);
            mental.TabIndex = 160;
            mental.Text = "Neurological & Mental (Epilepsy Seizures, Neurological & Emotional Disorder)";
            mental.UseVisualStyleBackColor = true;
            // 
            // digestive
            // 
            digestive.AutoSize = true;
            digestive.Location = new Point(44, 201);
            digestive.Name = "digestive";
            digestive.Size = new Size(434, 19);
            digestive.TabIndex = 159;
            digestive.Text = "Digestive & Hepatic (Digestive Problems, Ulcer Disease, Hepatitis, Liver Disease)";
            digestive.UseVisualStyleBackColor = true;
            // 
            // Blood
            // 
            Blood.AutoSize = true;
            Blood.Location = new Point(44, 181);
            Blood.Name = "Blood";
            Blood.Size = new Size(284, 19);
            Blood.TabIndex = 158;
            Blood.Text = "Hematology/Blood (Anemia, Bleeding Disorders)";
            Blood.UseVisualStyleBackColor = true;
            // 
            // Respiratory
            // 
            Respiratory.AutoSize = true;
            Respiratory.Location = new Point(44, 156);
            Respiratory.Name = "Respiratory";
            Respiratory.Size = new Size(360, 19);
            Respiratory.TabIndex = 157;
            Respiratory.Text = "Respiratory (Asthma, Tuberculosis, Sleep Apnea, C-PAP use,Etc)";
            Respiratory.UseVisualStyleBackColor = true;
            // 
            // Cardiovascular
            // 
            Cardiovascular.AutoSize = true;
            Cardiovascular.Location = new Point(44, 131);
            Cardiovascular.Name = "Cardiovascular";
            Cardiovascular.Size = new Size(390, 19);
            Cardiovascular.TabIndex = 156;
            Cardiovascular.Text = "Cardiovascular (Heart Disease, Heart Attack, High Blood Pressure,Etc)";
            Cardiovascular.UseVisualStyleBackColor = true;
            // 
            // medication
            // 
            medication.Location = new Point(281, 332);
            medication.Margin = new Padding(2);
            medication.Name = "medication";
            medication.Size = new Size(180, 78);
            medication.TabIndex = 163;
            medication.Text = "";
            // 
            // other
            // 
            other.Location = new Point(28, 332);
            other.Margin = new Padding(2);
            other.Name = "other";
            other.Size = new Size(180, 78);
            other.TabIndex = 162;
            other.Text = "";
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(500, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 164;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Viewmedical
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(Exit);
            Controls.Add(medication);
            Controls.Add(other);
            Controls.Add(musco);
            Controls.Add(mental);
            Controls.Add(digestive);
            Controls.Add(Blood);
            Controls.Add(Respiratory);
            Controls.Add(Cardiovascular);
            Controls.Add(checkbtn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(medicalidcheck);
            Name = "Viewmedical";
            Size = new Size(535, 435);
            Load += Viewmedical_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox medicalidcheck;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private Button checkbtn;
        private CheckBox musco;
        private CheckBox mental;
        private CheckBox digestive;
        private CheckBox Blood;
        private CheckBox Respiratory;
        private CheckBox Cardiovascular;
        private RichTextBox medication;
        private RichTextBox other;
        private Button Exit;
    }
}
