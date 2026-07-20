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
    public partial class Medicinepharmacist : UserControl
    {
        public Medicinepharmacist()
        {
            InitializeComponent();
            Dragging drag = new Dragging(this);
            this.MouseDown += drag._MouseDown;
            this.MouseMove += drag._MouseMove;
            this.MouseUp += drag._MouseUp;
        }

        private void Updatequantiybtn_Click(object sender, EventArgs e)
        {
            try
            {
                Connectdb.Initiate();
                //check if this is legal can i use datatable
                string script = "SELECT MedicineId, Name, PricePer100UI, LifeSpan, Quantity FROM Medicine";

                SqlDataAdapter dataA = new SqlDataAdapter(script, Connectdb.connection);
                SqlCommandBuilder cb = new SqlCommandBuilder(dataA);
                DataTable dataT = (DataTable)Medicinelistdatagrid.DataSource;
                dataA.Update((DataTable)Medicinelistdatagrid.DataSource);
                MessageBox.Show("Save Successfull");



            }
            catch (Exception ex)
            {
                MessageBox.Show("You added a Negative quantity");
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void Medicinelistdatagrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
           
        }

        

        private void Medicinepharmacist_Load(object sender, EventArgs e)
        {

            Connectdb.Initiate();
            try
            {

                string query = @"SELECT MedicineID, Name, PricePer100UI, Lifespan ,Quantity
                     FROM Medicine ";

                //is this legal ask instructor
                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                SqlDataReader read = cmd.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(read);
                read.Close();
                Medicinelistdatagrid.DataSource = table;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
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
