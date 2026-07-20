using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace Medicinemanager
{
    public partial class Addmedicine : UserControl
    {
        public Addmedicine()
        {
            InitializeComponent();
            Dragging dragHelper = new Dragging(this);
            this.MouseDown += dragHelper._MouseDown;
            this.MouseMove += dragHelper._MouseMove;
            this.MouseUp += dragHelper._MouseUp;
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            try
            {
                Connectdb.Initiate();
                //check if this is legal can i use datatable
                string script = "SELECT MedicineId, Name, PricePer100UI, LifeSpan, ProductStatus FROM Medicine";
                SqlDataAdapter dataA = new SqlDataAdapter(script, Connectdb.connection);
                SqlCommandBuilder cb = new SqlCommandBuilder(dataA);
                DataTable dataT = (DataTable)Medicinelistdatagrid.DataSource;
                dataA.Update((DataTable)Medicinelistdatagrid.DataSource);
                MessageBox.Show("Save Successfull");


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

        private void Addmedicine_Load(object sender, EventArgs e)
        {
            Connectdb.Initiate();

            try
            {

                string query = @"SELECT MedicineID, Name, PricePer100UI, Lifespan ,ProductStatus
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

        private void Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(medicinename.Text) || string.IsNullOrWhiteSpace(Lifespantext.Text) || string.IsNullOrWhiteSpace(Pricetextbox.Text))
            {
                MessageBox.Show("No Empty Fields Allowed");

            }
            Connectdb.Initiate();
            SqlTransaction transaction = Connectdb.connection.BeginTransaction();
            try
            {

                string sqlEmp = @"Insert into Medicine(Name,PricePer100UI,LifeSpan,ProductStatus,Quantity) VALUES (@name,@price,@life,'Sellable(Continued)','0')";

                SqlCommand cmdEmp = new SqlCommand(sqlEmp, Connectdb.connection,transaction);
                cmdEmp.Parameters.AddWithValue("@name", medicinename.Text);
                cmdEmp.Parameters.AddWithValue("@life", Lifespantext.Text);
                cmdEmp.Parameters.AddWithValue("@price", Pricetextbox.Text);
                cmdEmp.ExecuteNonQuery();
                transaction.Commit();
                MessageBox.Show("Medicine Created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
