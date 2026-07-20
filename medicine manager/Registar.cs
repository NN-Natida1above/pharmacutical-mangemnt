using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medicinemanager
{
    public partial class Registar : UserControl
    {
        private UserDashboard dashboard;
        public Registar()
        {
            InitializeComponent();
            Dragging drag = new Dragging(this);
            this.MouseDown += drag._MouseDown;
            this.MouseMove += drag._MouseMove;
            this.MouseUp += drag._MouseUp;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void createbtn_Click(object sender, EventArgs e)
        {
            Connectdb.Initiate();
            if (string.IsNullOrWhiteSpace(Firstname.Text) || string.IsNullOrWhiteSpace(lastname.Text) || string.IsNullOrWhiteSpace(contact.Text) || string.IsNullOrWhiteSpace(Usernamebox.Text) || string.IsNullOrWhiteSpace(password.Text))
            {
                MessageBox.Show("No Empty Fields Allowed");
                return;
            }

            SqlTransaction transaction = Connectdb.connection.BeginTransaction();

            try
            {
             string hashpass = BCrypt.Net.BCrypt.EnhancedHashPassword(password.Text);
                    string sqlEmp = @"Insert into Employees(Position,Username,Password,FirstName,LastName,DateOfBirth,Gender,ContactNumber,AccountStatus) VALUES (@pos,@user,@pass,@fn,@ln,@dob,@gen,@con,'Active')";

                    SqlCommand cmdEmp = new SqlCommand(sqlEmp, Connectdb.connection, transaction);
                    cmdEmp.Parameters.AddWithValue("@fn", Firstname.Text);
                    cmdEmp.Parameters.AddWithValue("@ln", lastname.Text);
                    cmdEmp.Parameters.AddWithValue("@gen", gender.Text);
                    cmdEmp.Parameters.AddWithValue("@con", contact.Text);
                    cmdEmp.Parameters.AddWithValue("@dob", dobpicker.Value);
                    cmdEmp.Parameters.AddWithValue("@user", Usernamebox.Text);
                    cmdEmp.Parameters.AddWithValue("@pass", hashpass);
                    cmdEmp.Parameters.AddWithValue("@pos", positionbox.Text);
                    cmdEmp.ExecuteNonQuery();
                    transaction.Commit();
                    MessageBox.Show("Profile Created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                MessageBox.Show("Database Error: " + ex.Message);
                MessageBox.Show("Insert Proper Values(a Number in contact) or Choose a Diffrent Username");


                }
                finally
                {
                    Connectdb.connection.Close();
                }
            }
        private void Exit_Click(object sender, EventArgs e)
        {

            Form mainDashboard = this.FindForm();
            mainDashboard.Controls.Remove(this);
            this.Dispose();
        }
    }
    } 
