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
    public partial class Request : UserControl
    {
        public Request()
        {
            InitializeComponent();
            Dragging drag = new Dragging(this);
            this.MouseDown += drag._MouseDown;
            this.MouseMove += drag._MouseMove;
            this.MouseUp += drag._MouseUp;
        }

        private void Request_Load(object sender, EventArgs e)
        {
            Connectdb.Initiate();

            Doctorsname.Text = UserDashboard._loggedusername;
            try
            {

                string mQuery = "SELECT Name FROM Medicine WHERE ProductStatus = 'Sellable(Continued)'";
                SqlDataAdapter daMed = new SqlDataAdapter(mQuery, Connectdb.connection);//check out data adapter
                DataTable dtMed = new DataTable();//data
                daMed.Fill(dtMed);
                Medicinetypebox.DataSource = dtMed;
                Medicinetypebox.DisplayMember = "Name";
                string pQuery = @"SELECT Username FROM Employees WHERE Position = 'Pharmacist'";
                SqlDataAdapter daPh = new SqlDataAdapter(pQuery, Connectdb.connection);
                DataTable dtPharma = new DataTable();
                daPh.Fill(dtPharma);
                Pharmcom.DataSource = dtPharma;
                Pharmcom.DisplayMember = "Username";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lists: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void submitrebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(patienttextbox.Text))
            {
                MessageBox.Show("Please enter Patient ID.");
              
            }

            try
            {
                Connectdb.Initiate();

                string insertQuery = @"INSERT INTO Request (MedicineName, DoctorName, PharmacistName, PatientID,DecisonStatus) 
                               VALUES (@med, @doc, @pharma, @patID, NULL)";

                SqlCommand cmd = new SqlCommand(insertQuery, Connectdb.connection);
                cmd.Parameters.AddWithValue("@med", Medicinetypebox.Text);
                cmd.Parameters.AddWithValue("@doc", Doctorsname.Text); 
                cmd.Parameters.AddWithValue("@pharma", Pharmcom.Text);
                cmd.Parameters.AddWithValue("@patID", patienttextbox.Text);
                cmd.ExecuteNonQuery();
                 MessageBox.Show("Request sent to the pharmacist successfully!");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Submission failed: " + ex.Message);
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

