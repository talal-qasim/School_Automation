using System;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class ChangePassword : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        public ChangePassword()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string oldPassword = txtOldPassword.Password.Trim();
            string newPassword = txtNewPassword.Password.Trim();
            string confirm = txtConfirmPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(username))
            { MessageBox.Show("Please enter Username.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrWhiteSpace(oldPassword))
            { MessageBox.Show("Please enter Old Password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (string.IsNullOrWhiteSpace(newPassword))
            { MessageBox.Show("Please enter New Password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (newPassword.Length < 6)
            { MessageBox.Show("New password must be at least 6 characters.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (newPassword != confirm)
            { MessageBox.Show("New password and confirm password do not match.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (newPassword == oldPassword)
            { MessageBox.Show("New password cannot be same as old password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check username and old password
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.UserTable
                        WHERE Username     = @Username
                        AND   PasswordHash = @OldPassword";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    checkCmd.Parameters.AddWithValue("@OldPassword", oldPassword);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show(
                            "Username or old password is incorrect.",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    // Update password
                    string updateQuery = @"
                        UPDATE dbo.UserTable
                        SET    PasswordHash = @NewPassword
                        WHERE  Username     = @Username";

                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@NewPassword", newPassword);
                    updateCmd.Parameters.AddWithValue("@Username", username);
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Password changed successfully!\nPlease login with your new password.",
                        "Success", MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LandingPage landing = new LandingPage();
                    landing.Show();
                    this.Close();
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