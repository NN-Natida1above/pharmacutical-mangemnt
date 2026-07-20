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
    public partial class Viewmedical : UserControl
    {
        public Viewmedical()
        {
            InitializeComponent();
            Dragging dragHelper = new Dragging(this);
            this.MouseDown += dragHelper._MouseDown;
            this.MouseMove += dragHelper._MouseMove;
            this.MouseUp += dragHelper._MouseUp;
        }

        private void Viewmedical_Load(object sender, EventArgs e)
        {

        }
        private void Exit_Click(object sender, EventArgs e)
        {

            Form mainDashboard = this.FindForm();
            mainDashboard.Controls.Remove(this);
            this.Dispose();
        }

        private void checkbtn_Click(object sender, EventArgs e)
        {
            Connectdb.Initiate();
            try
            {
                string query = @"SELECT PatientId, HasMental, HasHematology, HasRespiratory, 
                                HasCardiovascular, HasDigestive, HasMusculoskeletal, 
                                OtherMedicalConcerns, CurrentMedications 
                         FROM Patients 
                         WHERE PatientId = @id";

                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                cmd.Parameters.AddWithValue("@id", medicalidcheck.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    mental.Checked = Convert.ToBoolean(reader["HasMental"]);
                    Blood.Checked = Convert.ToBoolean(reader["HasHematology"]);
                    Respiratory.Checked = Convert.ToBoolean(reader["HasRespiratory"]);
                    Cardiovascular.Checked = Convert.ToBoolean(reader["HasCardiovascular"]);
                    digestive.Checked = Convert.ToBoolean(reader["HasDigestive"]);
                    musco.Checked = Convert.ToBoolean(reader["HasMusculoskeletal"]);
                    mental.Checked = Convert.ToBoolean(reader["HasMental"]);
                    other.Text = reader["OtherMedicalConcerns"].ToString();
                    medication.Text = reader["CurrentMedications"].ToString();
                }
                else
                {
                 
                    MessageBox.Show("Patient ID not found.", "No Match", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }
    }
    }

