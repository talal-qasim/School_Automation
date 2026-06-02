using System;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class TeacherLogin : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        public TeacherLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Username and Password.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT UserID, ReferenceID
                        FROM dbo.UserTable
                        WHERE Username     = @Username
                        AND   PasswordHash = @Password
                        AND   Role         = 'Teacher'
                        AND   IsActive     = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int teacherID = Convert.ToInt32(reader["ReferenceID"]);
                        reader.Close();

                        MessageBox.Show(
                            "Login successful!\nTeacher Dashboard coming in next step.",
                            "Welcome", MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        // Uncomment when Teacher Dashboard is ready
                        // TeacherDashboard dashboard = new TeacherDashboard(teacherID);
                        // dashboard.Show();
                        // this.Close();
                    }
                    else
                    {
                        reader.Close();
                        MessageBox.Show(
                            "Invalid username or password.\nPlease check your credentials.",
                            "Login Failed", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            LandingPage landing = new LandingPage();
            landing.Show();
            this.Close();
        }
    }
}