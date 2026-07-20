using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.Data.SqlClient;

namespace Medicinemanager
{//connectdb
    public static class Connectdb{
        private static string connectstring = "Data Source=.\\SQLEXPRESS;Initial Catalog=medicinemanager;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
        public static SqlConnection connection = new SqlConnection(connectstring);
        public static void Initiate()
        {
            try {
                if (connection.State == System.Data.ConnectionState.Closed)
                {

                    connection.Open();
                }
            }

            catch (System.Exception e) {
                MessageBox.Show($"Unable to connect to database{e.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        }
    
    }

