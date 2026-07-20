using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BCrypt.Net;
using Medicinemanager;

namespace Medicinemanager
{
    public partial class UserDashboard : Form
    {
        int _loggedUserId;
        string _loggedPosition;
        public static string _loggedusername;

        public UserDashboard()
        {
            InitializeComponent();
        }
      

           

        private void Form1_Load(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
            flowLayoutPanel1.Visible = false;
            Loginpanel.Visible = true;
            this.Size = new Size(650, 450);
            Loginpanel.BringToFront();
           
        }

        

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(Firstnamebox.Text) || string.IsNullOrWhiteSpace(Lastnamebox.Text) || string.IsNullOrWhiteSpace(Contactbox.Text))
            {
                MessageBox.Show("No Empty Fields Allowed");
                return;
            }

            Connectdb.Initiate();

            SqlTransaction transaction = Connectdb.connection.BeginTransaction();

            try
            {

                string sqlEmp = @"UPDATE Employees SET 
                          FirstName = @fn, 
                          LastName = @ln, 
                          Gender = @gen, 
                          ContactNumber = @con, 
                          DateOfBirth = @dob                   
                          WHERE UserId = @uid"
;

                SqlCommand cmdEmp = new SqlCommand(sqlEmp, Connectdb.connection, transaction);
                cmdEmp.Parameters.AddWithValue("@fn", Firstnamebox.Text);
                cmdEmp.Parameters.AddWithValue("@ln", Lastnamebox.Text);
                cmdEmp.Parameters.AddWithValue("@gen", Genderbox.Text);
                cmdEmp.Parameters.AddWithValue("@con", Contactbox.Text);
                cmdEmp.Parameters.AddWithValue("@dob", Dobpicker.Value);
                cmdEmp.Parameters.AddWithValue("@uid", _loggedUserId);
                cmdEmp.ExecuteNonQuery();
                transaction.Commit();
                MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid Input" + ex.Message);
                transaction.Rollback();



            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure you want to Logout", "Are you Sure", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (res == DialogResult.Yes)
            {
                tabControl1.Visible = false;
                flowLayoutPanel1.Visible = false;
                Loginpanel.Visible = true;
                this.Size = new Size(650, 450);
               
                Loginpanel.BringToFront();
            }

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void Changepassbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(oldpasstxt.Text) ||
        string.IsNullOrWhiteSpace(newpasstxt.Text) || string.IsNullOrWhiteSpace(comfirmtxt.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (newpasstxt.Text != comfirmtxt.Text)
            {
                MessageBox.Show("The new passwords do not match.");
                return;
            }

            if (oldpasstxt.Text == newpasstxt.Text)
            {
                MessageBox.Show("New password cannot be the same as your current password.");
                return;
            }

            Connectdb.Initiate();
            try
            {

                string checkSql = "SELECT Password FROM Employees WHERE UserId = @uid";
                SqlCommand cmd = new SqlCommand(checkSql, Connectdb.connection);
                cmd.Parameters.AddWithValue("@uid", _loggedUserId);
                string checkedpassword = cmd.ExecuteScalar().ToString();
                if (BCrypt.Net.BCrypt.EnhancedVerify(oldpasstxt.Text, checkedpassword))
                {
                    string newHashed = BCrypt.Net.BCrypt.EnhancedHashPassword(newpasstxt.Text);

                    string updateSql = "UPDATE Employees SET Password = @pass WHERE UserId = @uid";
                    SqlCommand updateCmd = new SqlCommand(updateSql, Connectdb.connection);
                    updateCmd.Parameters.AddWithValue("@pass", newHashed);
                    updateCmd.Parameters.AddWithValue("@uid", _loggedUserId);

                    updateCmd.ExecuteNonQuery();
                    MessageBox.Show("Password changed successfully!");
                }
                else
                {
                    MessageBox.Show("The current password you entered is incorrect.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();


            }
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
            Connectdb.Initiate();

            string query = @"SELECT *
                     FROM Employees WHERE UserId = @uid";
            
            SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
            cmd.Parameters.AddWithValue("@uid", _loggedUserId);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {

                Useridbox.Text = reader["UserId"].ToString();
                Postitionbox.Text = reader["Position"].ToString();
                Firstnamebox.Text = reader["FirstName"].ToString();
                Lastnamebox.Text = reader["LastName"].ToString();
                Contactbox.Text = reader["ContactNumber"].ToString();
                Genderbox.Text = reader["Gender"].ToString();
                Dobpicker.Value = Convert.ToDateTime(reader["DateOfBirth"]);
            }
            reader.Close();
            Connectdb.connection.Close();


        }

        private void Requestmedicine_Click(object sender, EventArgs e)
        {
            var ctrl = new Request();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();

        }

        private void Createstaffbtn_Click(object sender, EventArgs e)
        {
            


            var ctrl = new Registar();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();


        }

        private void Accountstatus_Click(object sender, EventArgs e)
        {
            var ctrl = new Accountstatus();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();


        }

        private void medicine4adminbtn_Click(object sender, EventArgs e)
        {

            var ctrl = new Addmedicine();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();
        }

        private void Createpatientprofilebtn_Click(object sender, EventArgs e)
        {

            var ctrl = new Createpatie();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string username = Usertxt.Text;
            string password = Passwordtext.Text;
            Connectdb.Initiate();
            try
            {
                string query = $"SELECT UserID, Position, AccountStatus, Username, Password FROM Employees WHERE Username = @user";
                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                cmd.Parameters.AddWithValue("@user", Usertxt.Text);


                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string status = reader["AccountStatus"].ToString();
                    string password2Bverified = reader["Password"].ToString();
                    if (status == "Inactive")
                    {
                        MessageBox.Show("Your Account is Inactive");



                        reader.Close();
                        return;
                    }
                    if (BCrypt.Net.BCrypt.EnhancedVerify(Passwordtext.Text, password2Bverified))
                    {
                        int currentUserId = (int)reader["UserID"];
                        string userPosition = reader["Position"].ToString();
                        string username1 = reader["Username"].ToString();

                        _loggedUserId = currentUserId;
                        _loggedPosition = userPosition;
                        _loggedusername = username1;


                        reader.Close();

                        MessageBox.Show($"Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Loginpanel.Visible = false;
                        flowLayoutPanel1.Visible = true;
                        tabControl1.Visible = true;

                        Seerequestbtn.Show();
                        Createpatientprofilebtn.Show();
                        Stockmanagerbtn.Show();
                        ViewPatientsprofile.Show();
                        Requestmedicine.Show();
                        Viewmedical.Show();
                        Createstaffbtn.Show();
                        Accountstatus.Show();
                        medicine4adminbtn.Show();

                        if (_loggedPosition == "Admin")
                        {
                            Seerequestbtn.Hide();
                            Createpatientprofilebtn.Hide();
                            Stockmanagerbtn.Hide();
                            ViewPatientsprofile.Hide();
                            Requestmedicine.Hide();
                            Viewmedical.Hide();


                        }
                        if (_loggedPosition == "Doctor")
                        {
                            Seerequestbtn.Hide();

                            Stockmanagerbtn.Hide();


                            Viewmedical.Hide();
                            Createstaffbtn.Hide();
                            Accountstatus.Hide();
                            medicine4adminbtn.Hide();


                        }


                        if (_loggedPosition == "Pharmacist")
                        {

                            Createpatientprofilebtn.Hide();

                            ViewPatientsprofile.Hide();
                            Requestmedicine.Hide();

                            Createstaffbtn.Hide();
                            Accountstatus.Hide();
                            medicine4adminbtn.Hide();

                        }
                       
                        this.Size = new Size(870, 500);
                    }
                    else
                    {
                        reader.Close();
                        MessageBox.Show("Invalid credentials or account is inactive.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            catch (System.Exception ex)
            {
                MessageBox.Show($"Execution Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void Seerequestbtn_Click(object sender, EventArgs e)
        {
            var ctrl = new acceptdeny();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();
        }

        private void Stockmanagerbtn_Click(object sender, EventArgs e)
        {
            var ctrl = new Medicinepharmacist();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();
        }

        private void ViewPatientsprofile_Click(object sender, EventArgs e)
        {
            var ctrl = new Viewpatient();
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();
        }

        private void Viewmedical_Click(object sender, EventArgs e)
        {
            var ctrl = new Viewmedical(); 
            Controls.Add(ctrl);
            ctrl.Show();
            ctrl.BringToFront();
        }
    }
}
    

