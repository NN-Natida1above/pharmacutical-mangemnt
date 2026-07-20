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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Medicinemanager
{
    public partial class acceptdeny : UserControl
    {
        public acceptdeny()
        {
            InitializeComponent();
            Dragging drag = new Dragging(this);
            this.MouseDown += drag._MouseDown;
            this.MouseMove += drag._MouseMove;
            this.MouseUp += drag._MouseUp;

        }
        private void LoadPendingRequests()
        {
            try
            {

                Connectdb.Initiate();
                string loadScript = @"SELECT RequestID, MedicineName, DoctorName, PatientID, DecisonStatus
                              FROM Request 
                              WHERE DecisonStatus IS NULL and PharmacistName = @currentUser;";

                SqlDataAdapter dataA = new SqlDataAdapter(loadScript, Connectdb.connection);
                dataA.SelectCommand.Parameters.AddWithValue("@currentUser", UserDashboard._loggedusername);//made loggedusername to be static because error cs0120 said can't call static field
                DataTable dt = new DataTable();
                dataA.Fill(dt);
                Requesthandeling.DataSource = dt;

            }
            catch (Exception ex){
            
                MessageBox.Show("Error loading grid: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }
        private void refreshrequestbtn_Click(object sender, EventArgs e)
        {
            try
            {
                Connectdb.Initiate();
                string script = "SELECT RequestID, MedicineName, DoctorName, PatientID, DecisonStatus FROM Request";
                SqlDataAdapter dataA = new SqlDataAdapter(script, Connectdb.connection);
                SqlCommandBuilder cb = new SqlCommandBuilder(dataA);
                DataTable dataT = (DataTable)Requesthandeling.DataSource;

                    dataA.Update(dataT);
                    MessageBox.Show("Save Successful!", "Success");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving updates: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }

            LoadPendingRequests();
        }

        private void acceptdeny_Load(object sender, EventArgs e)
        {
            LoadPendingRequests();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Form mainDashboard = this.FindForm();
            mainDashboard.Controls.Remove(this);
            this.Dispose();
        }
    }
}

