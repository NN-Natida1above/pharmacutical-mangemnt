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
    public partial class Createpatie : UserControl
    {
        public Createpatie()
        {
            InitializeComponent();
            Dragging dragHelper = new Dragging(this);
            this.MouseDown += dragHelper._MouseDown;
            this.MouseMove += dragHelper._MouseMove;
            this.MouseUp += dragHelper._MouseUp;
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            Form mainDashboard = this.FindForm();
            mainDashboard.Controls.Remove(this);
            this.Dispose();
        }
        private void Createpatie_Load(object sender, EventArgs e)
        {

        }

        private void Createpatie_Load_1(object sender, EventArgs e)
        {

        }

        private void Createpatie_Load_2(object sender, EventArgs e)
        {

        }

        private void Createpatie_Load_3(object sender, EventArgs e)
        {

        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            Connectdb.Initiate();

            try
            {
               

             
                string query = @"INSERT INTO Patients (
            FirstName, LastName, Gender, DateOfBirth,
            HasCardiovascular, HasRespiratory, HasHematology, HasDigestive, HasMusculoskeletal,HasMental,
            FamilyHistoryExplanation, OtherMedicalConcerns, InjuriesAndDates, CurrentMedications,
            OccupationActivityLevel, ExerciseFrequency, StructuredPlanExplanation, Contact, Height, Weight
        ) VALUES (
            @fn, @ln, @gender, @dob,
            @cardio, @resp, @hem, @dig, @musco,@mental,
            @famEx, @otherEx, @injEx, @medEx,
            @occ, @exercise, @planEx, @cont,@hei,@wei
        )";

                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);

                cmd.Parameters.AddWithValue("@fn", First.Text);
                cmd.Parameters.AddWithValue("@ln", last.Text);
                cmd.Parameters.AddWithValue("@gender", gender.Text); 
                cmd.Parameters.AddWithValue("@dob", Dob.Value);
                cmd.Parameters.AddWithValue("@cont", Contact.Text);
                cmd.Parameters.AddWithValue("@hei", height.Text);
                cmd.Parameters.AddWithValue("@wei", weight.Text);
                cmd.Parameters.AddWithValue("@cardio", Cardiovascular.Checked);
                cmd.Parameters.AddWithValue("@resp", Respiratory.Checked);
                cmd.Parameters.AddWithValue("@hem", Blood.Checked);
                cmd.Parameters.AddWithValue("@dig", digestive.Checked);
                cmd.Parameters.AddWithValue("@mental", mental.Checked);
                cmd.Parameters.AddWithValue("@musco", musco.Checked);
                cmd.Parameters.AddWithValue("@famEx", Familyhistory.Text);
                cmd.Parameters.AddWithValue("@otherEx", other.Text);
                cmd.Parameters.AddWithValue("@injEx", Injuries.Text);
                cmd.Parameters.AddWithValue("@medEx", medication.Text);
                cmd.Parameters.AddWithValue("@occ", activity.Text);
                string exerciseFreq = "";
                if (exercisenever.Checked) exerciseFreq = "Never";
                else if (exercise12.Checked) exerciseFreq = "1-2 days";
                else if (exercise34.Checked) exerciseFreq = "3-4 days";
                else if (exercise5.Checked) exerciseFreq = "5+ days";
                cmd.Parameters.AddWithValue("@exercise", exerciseFreq);
                cmd.Parameters.AddWithValue("@planEx", exerciseplan.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Patient Record Created Successfully!");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving patient: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }
    }
}
