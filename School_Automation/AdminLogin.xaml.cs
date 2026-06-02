using System;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class AdminLogin : Window
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both Username and Password.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string query = @"SELECT UserID, PasswordHash
                                 FROM dbo.UserTable
                                 WHERE Username = @Username AND Role = 'Admin'";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);

                using SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Invalid username or password.",
                        "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int userID = reader.GetInt32(0);
                string storedHash = reader.GetString(1);
                reader.Close();

                if (!DatabaseHelper.VerifyPassword(password, storedHash))
                {
                    MessageBox.Show("Invalid username or password.",
                        "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (DatabaseHelper.NeedsRehash(storedHash))
                {
                    string newHash = DatabaseHelper.HashPassword(password);
                    SqlCommand updateCmd = new SqlCommand(
                        "UPDATE dbo.UserTable SET PasswordHash = @Hash WHERE UserID = @ID", con);
                    updateCmd.Parameters.AddWithValue("@Hash", newHash);
                    updateCmd.Parameters.AddWithValue("@ID", userID);
                    updateCmd.ExecuteNonQuery();
                }

                DatabaseHelper.CurrentAdminUserId = userID;

                AdminDashboard dashboard = new AdminDashboard();
                dashboard.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            LandingPage landing = new LandingPage();
            landing.Show();
            Close();
        }
    }
}
