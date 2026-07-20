using BCrypt.Net;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace Medicinemanager
{
    public partial class Loginform : UserControl
    {
        public Loginform()
        {
            InitializeComponent();
        }
        //loginform
        private void loginbtn_Click(object sender, EventArgs e)
        {
            string username = Usertxt.Text;
            string password = Passwordtext.Text;
            Connectdb.Initiate();
            try
            {
                string query = $"SELECT UserID, Position, AccountStatus, Username, Password FROM Employees WHERE Username = @user";
                SqlCommand cmd = new SqlCommand(query, Connectdb.connection);
                cmd.Parameters.AddWithValue("@user", Usertxt.Text);


                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string status = reader["AccountStatus"].ToString();
                    string password2Bverified = reader["Password"].ToString();
                    if (status == "Inactive")
                    {
                        MessageBox.Show("Your Account is Inactive");



                        reader.Close();
                        return;
                    }
                    if (BCrypt.Net.BCrypt.EnhancedVerify(Passwordtext.Text, password2Bverified))
                    {
                        int currentUserId = (int)reader["UserID"];
                        string userPosition = reader["Position"].ToString();




                        reader.Close();

                        MessageBox.Show($"Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // when we call the dashboard it has to be based on whether thier active, thier display on the role, the userID makes sql easier you would just
                        UserDashboard dashboard = new UserDashboard(currentUserId, userPosition);
                        dashboard.Show();
                        this.Hide();
                    }
                }

                else
                {
                    reader.Close();
                    MessageBox.Show("Invalid credentials or account is inactive.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Execution Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connectdb.connection.Close();
            }
        }

        private void Loginform_Load(object sender, EventArgs e)
        {

        }
    }
}

