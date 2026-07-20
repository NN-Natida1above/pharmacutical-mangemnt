namespace Medicinemanager
{
    partial class Request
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
            request1 = new Label();
            Doctorsname = new Label();
            Medicinetypebox = new ComboBox();
            Requestlabel2 = new Label();
            requestlabel3 = new Label();
            Pharmcom = new ComboBox();
            requestlabel4 = new Label();
            submitrebtn = new Button();
            patienttextbox = new TextBox();
            Exit = new Button();
            SuspendLayout();
            // 
            // request1
            // 
            request1.AutoSize = true;
            request1.Location = new Point(118, 66);
            request1.Name = "request1";
            request1.Size = new Size(13, 15);
            request1.TabIndex = 0;
            request1.Text = "I,";
            // 
            // Doctorsname
            // 
            Doctorsname.AutoSize = true;
            Doctorsname.Location = new Point(137, 66);
            Doctorsname.Name = "Doctorsname";
            Doctorsname.Size = new Size(0, 15);
            Doctorsname.TabIndex = 1;
            // 
            // Medicinetypebox
            // 
            Medicinetypebox.FormattingEnabled = true;
            Medicinetypebox.Location = new Point(118, 94);
            Medicinetypebox.Name = "Medicinetypebox";
            Medicinetypebox.Size = new Size(121, 23);
            Medicinetypebox.TabIndex = 2;
            // 
            // Requestlabel2
            // 
            Requestlabel2.AutoSize = true;
            Requestlabel2.Location = new Point(244, 66);
            Requestlabel2.Name = "Requestlabel2";
            Requestlabel2.Size = new Size(89, 15);
            Requestlabel2.TabIndex = 3;
            Requestlabel2.Text = ", am requesting";
            // 
            // requestlabel3
            // 
            requestlabel3.AutoSize = true;
            requestlabel3.Location = new Point(118, 133);
            requestlabel3.Name = "requestlabel3";
            requestlabel3.Size = new Size(142, 15);
            requestlabel3.TabIndex = 4;
            requestlabel3.Text = "for my Patient with the ID";
            // 
            // Pharmcom
            // 
            Pharmcom.FormattingEnabled = true;
            Pharmcom.Location = new Point(118, 244);
            Pharmcom.Name = "Pharmcom";
            Pharmcom.Size = new Size(121, 23);
            Pharmcom.TabIndex = 6;
            // 
            // requestlabel4
            // 
            requestlabel4.AutoSize = true;
            requestlabel4.Location = new Point(118, 214);
            requestlabel4.Name = "requestlabel4";
            requestlabel4.Size = new Size(100, 15);
            requestlabel4.TabIndex = 7;
            requestlabel4.Text = "to the pharmacist";
            // 
            // submitrebtn
            // 
            submitrebtn.BackColor = Color.FromArgb(92, 124, 250);
            submitrebtn.FlatStyle = FlatStyle.Flat;
            submitrebtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            submitrebtn.ForeColor = Color.White;
            submitrebtn.Location = new Point(121, 310);
            submitrebtn.Name = "submitrebtn";
            submitrebtn.Size = new Size(118, 44);
            submitrebtn.TabIndex = 11;
            submitrebtn.Text = "Submit Request";
            submitrebtn.UseVisualStyleBackColor = false;
            submitrebtn.Click += submitrebtn_Click;
            // 
            // patienttextbox
            // 
            patienttextbox.Location = new Point(118, 172);
            patienttextbox.Name = "patienttextbox";
            patienttextbox.Size = new Size(100, 23);
            patienttextbox.TabIndex = 12;
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.ForeColor = SystemColors.ButtonHighlight;
            Exit.Location = new Point(405, 0);
            Exit.Name = "Exit";
            Exit.Size = new Size(35, 23);
            Exit.TabIndex = 14;
            Exit.Text = "X";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Request
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(Exit);
            Controls.Add(patienttextbox);
            Controls.Add(submitrebtn);
            Controls.Add(requestlabel4);
            Controls.Add(Pharmcom);
            Controls.Add(requestlabel3);
            Controls.Add(Requestlabel2);
            Controls.Add(Medicinetypebox);
            Controls.Add(Doctorsname);
            Controls.Add(request1);
            Name = "Request";
            Size = new Size(440, 409);
            Load += Request_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label request1;
        private Label Doctorsname;
        private ComboBox Medicinetypebox;
        private Label Requestlabel2;
        private Label requestlabel3;
        private ComboBox Pharmcom;
        private Label requestlabel4;
        private Button submitrebtn;
        private TextBox patienttextbox;
        private Button Exit;
    }
}
