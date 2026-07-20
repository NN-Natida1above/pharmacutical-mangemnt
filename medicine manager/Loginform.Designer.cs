namespace Medicinemanager
{
    partial class Loginform
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Loginform));
            pictureBox1 = new PictureBox();
            Usertxt = new TextBox();
            Passwordtext = new TextBox();
            label1 = new Label();
            label2 = new Label();
            loginbtn = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(230, -9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(383, 325);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Usertxt
            // 
            Usertxt.Location = new Point(92, 169);
            Usertxt.Name = "Usertxt";
            Usertxt.Size = new Size(100, 23);
            Usertxt.TabIndex = 1;
            // 
            // Passwordtext
            // 
            Passwordtext.Location = new Point(92, 232);
            Passwordtext.Name = "Passwordtext";
            Passwordtext.Size = new Size(100, 23);
            Passwordtext.TabIndex = 2;
            Passwordtext.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 172);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 3;
            label1.Text = "👤 Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 235);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 4;
            label2.Text = "🔒 Password";
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.FromArgb(92, 124, 250);
            loginbtn.BackgroundImageLayout = ImageLayout.Center;
            loginbtn.Cursor = Cursors.Hand;
            loginbtn.FlatStyle = FlatStyle.Flat;
            loginbtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.ForeColor = Color.White;
            loginbtn.Location = new Point(92, 298);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(100, 32);
            loginbtn.TabIndex = 5;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 82);
            label3.Name = "label3";
            label3.Size = new Size(239, 69);
            label3.TabIndex = 6;
            label3.Text = "Medicine Managment System";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Loginform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(label3);
            Controls.Add(loginbtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Passwordtext);
            Controls.Add(Usertxt);
            Controls.Add(pictureBox1);
            Name = "Loginform";
            Size = new Size(615, 360);
            Load += Loginform_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox Usertxt;
        private TextBox Passwordtext;
        private Label label1;
        private Label label2;
        private Button loginbtn;
        private Label label3;
    }
}
