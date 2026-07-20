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

namespace Medicinemanager
{
    public partial class Viewpatient : UserControl
    {
        public Viewpatient()
        {
            InitializeComponent();
            Dragging dragHelper = new Dragging(this);
            this.MouseDown += dragHelper._MouseDown;
            this.MouseMove += dragHelper._MouseMove;
            this.MouseUp += dragHelper._MouseUp;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void checkprofilebtn_Click(object sender, EventArgs e)
        {

            try
            {
                Connectdb.Initiate();

                string query = @"SELECT FirstName, LastName, Gender, DateOfBirth, Contact, Height, Weight,
                                HasCardiovascular, HasRespiratory, HasHematology, HasDigestive, HasMental, HasMusculoskeletal,
                                FamilyHistoryExplanation, OtherMedicalConcerns, InjuriesAndDates, CurrentMedications,
                                OccupationActivityLevel, ExerciseFrequency, StructuredPlanExplanation
                         FROM Patients 
                         WHERE PatientId = @id";

                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                cmd.Parameters.AddWithValue("@id", PatientIDtxtbox.Text);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    First.Text = reader["FirstName"].ToString();
                    last.Text = reader["LastName"].ToString();
                    gender.Text = reader["Gender"].ToString();
                    Dob.Value = Convert.ToDateTime(reader["DateOfBirth"]);
                    Contact.Text = reader["Contact"].ToString();
                    height.Text = reader["Height"].ToString();
                    weight.Text = reader["Weight"].ToString();
                    Cardiovascular.Checked = Convert.ToBoolean(reader["HasCardiovascular"]);
                    Respiratory.Checked = Convert.ToBoolean(reader["HasRespiratory"]);
                    Blood.Checked = Convert.ToBoolean(reader["HasHematology"]);
                    digestive.Checked = Convert.ToBoolean(reader["HasDigestive"]);
                    mental.Checked = Convert.ToBoolean(reader["HasMental"]);
                    musco.Checked = Convert.ToBoolean(reader["HasMusculoskeletal"]);
                    Familyhistory.Text = reader["FamilyHistoryExplanation"].ToString();
                    other.Text = reader["OtherMedicalConcerns"].ToString();
                    Injuries.Text = reader["InjuriesAndDates"].ToString();
                    medication.Text = reader["CurrentMedications"].ToString();
                    activity.Text = reader["OccupationActivityLevel"].ToString();
                    string exerciseFreq = reader["ExerciseFrequency"].ToString();

                    if (exerciseFreq == "Never") exercisenever.Checked = true;
                    else if (exerciseFreq == "1-2 days") exercise12.Checked = true;
                    else if (exerciseFreq == "3-4 days") exercise34.Checked = true;
                    else if (exerciseFreq == "5+ days") exercise5.Checked = true;

                    exerciseplan.Text = reader["StructuredPlanExplanation"].ToString();
                }
                else
                {
                    MessageBox.Show("No patient found with ID: " + PatientIDtxtbox.Text, "Profile Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading comprehensive medical profile: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void refershmedicalbtn_Click(object sender, EventArgs e)
        {
            try
            {
                Connectdb.Initiate();
                string query = @"SELECT PatientId, FirstName, LastName 
                         FROM Patients 
                         WHERE FirstName = @fn OR LastName = @ln";

                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                cmd.Parameters.AddWithValue("@fn", firstnamebrowse.Text);
                cmd.Parameters.AddWithValue("@ln", Lastnamebrowse.Text);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string id = reader["PatientId"].ToString();
                    string fname = reader["FirstName"].ToString();
                    string lname = reader["LastName"].ToString();

                    doctorbrowseID.Rows.Add(id, fname, lname);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        private void Exit_Click(object sender, EventArgs e)
        {
            Form mainDashboard = this.FindForm();
            mainDashboard.Controls.Remove(this);
            this.Dispose();
        }
    }
}
