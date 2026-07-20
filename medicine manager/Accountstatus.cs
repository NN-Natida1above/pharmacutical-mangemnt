using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medicinemanager
{
    public partial class Accountstatus : UserControl
    {
        public Accountstatus()
        {
            InitializeComponent();
            Dragging dragHelper = new Dragging(this);
            this.MouseDown += dragHelper._MouseDown;
            this.MouseMove += dragHelper._MouseMove;
            this.MouseUp += dragHelper._MouseUp;
            this.Click += dragHelper._Click;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Accountstatus_Load(object sender, EventArgs e)
        {

        }

        private void refreshbtn_Click(object sender, EventArgs e)
        {
            Connectdb.Initiate();
            try
            {
                string query = @"Select UserId,Username,Position, AccountStatus from Employees where Position=@pos";
                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                cmd.Parameters.AddWithValue("@pos", positioncombobox.Text);
                SqlDataReader read = cmd.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(read);
                read.Close();
                
                dataGridView1.DataSource = table;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
            finally
            {
                Connectdb.connection.Close();
            }


        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            try
            {
                Connectdb.Initiate();
                string script = "SELECT UserId, Username, Position, AccountStatus FROM Employees";
                SqlDataAdapter dataA = new SqlDataAdapter(script, Connectdb.connection);
                SqlCommandBuilder cb = new SqlCommandBuilder(dataA);
                //string update = "Update Employees SET AccountStatus = @aco";
                //SqlCommand custom = new SqlCommand(update,Connectdb.connection);
                //custom.Parameters.Add("aco",SqlDbType.VarChar,20,"AccountStatus");
                //dataA.UpdateCommand = custom;
                DataTable dataT = (DataTable)dataGridView1.DataSource;
                dataA.Update((DataTable)dataGridView1.DataSource);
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
        private void Exit_Click(object sender, EventArgs e)
        {
            Form mainDashboard = this.FindForm();
            mainDashboard.Controls.Remove(this);
            this.Dispose();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

