using System;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class ChangePassword : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        private string _callerRole = "Landing";

        public ChangePassword(string callerRole = "Landing")
        {
            InitializeComponent();
            _callerRole = callerRole;
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string oldPassword = _oldPasswordVisible
                ? txtOldPasswordVisible.Text.Trim()
                : txtOldPassword.Password.Trim();

            string newPassword = _newPasswordVisible
                ? txtNewPasswordVisible.Text.Trim()
                : txtNewPassword.Password.Trim();

            string confirm = _confirmPasswordVisible
                ? txtConfirmPasswordVisible.Text.Trim()
                : txtConfirmPassword.Password.Trim();

            // ── Validation ────────────────────────────────────────────────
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

                    // ── Step 1: Fetch stored hash for username ─────────────
                    string fetchQuery = @"
                        SELECT PasswordHash
                        FROM dbo.UserTable
                        WHERE Username = @Username";

                    SqlCommand fetchCmd = new SqlCommand(fetchQuery, con);
                    fetchCmd.Parameters.AddWithValue("@Username", username);

                    object result = fetchCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show(
                            "Username not found.",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    string storedHash = result.ToString()!;

                    // ── Step 2: Verify old password using BCrypt ───────────
                    bool oldPasswordMatch = DatabaseHelper.VerifyPassword(
                        oldPassword, storedHash);

                    if (!oldPasswordMatch)
                    {
                        MessageBox.Show(
                            "Old password is incorrect.",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    // ── Step 3: Hash new password using BCrypt ────────────
                    string hashedNewPassword = DatabaseHelper.HashPassword(newPassword);

                    // ── Step 4: Update password in database ───────────────
                    string updateQuery = @"
                        UPDATE dbo.UserTable
                        SET    PasswordHash = @NewPassword
                        WHERE  Username     = @Username";

                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@NewPassword", hashedNewPassword);
                    updateCmd.Parameters.AddWithValue("@Username", username);
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Password changed successfully!\nPlease login with your new password.",
                        "Success", MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NavigateBack();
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
            NavigateBack();
        }

        private void NavigateBack()
        {
            switch (_callerRole)
            {
                case "Student":
                    new StudentLogin().Show();
                    break;
                case "Teacher":
                    new TeacherLogin().Show();
                    break;
                case "Admin":
                    new AdminLogin().Show();
                    break;
                default:
                    new LandingPage().Show();
                    break;
            }
            this.Close();
        }
        private void txtConfirmPassword_KeyDown(object sender,
    System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                btnUpdate_Click(sender, new RoutedEventArgs());
        }
        private bool _oldPasswordVisible = false;
        private bool _newPasswordVisible = false;
        private bool _confirmPasswordVisible = false;

        // ─── Show/Hide Old Password ───────────────────────────────────────
        private void btnShowOldPassword_Click(object sender, RoutedEventArgs e)
        {
            _oldPasswordVisible = !_oldPasswordVisible;
            if (_oldPasswordVisible)
            {
                txtOldPasswordVisible.Text = txtOldPassword.Password;
                txtOldPassword.Visibility = Visibility.Collapsed;
                txtOldPasswordVisible.Visibility = Visibility.Visible;
                btnShowOldPassword.Content = "🙈";
                txtOldPasswordVisible.Focus();
                txtOldPasswordVisible.CaretIndex = txtOldPasswordVisible.Text.Length;
            }
            else
            {
                txtOldPassword.Password = txtOldPasswordVisible.Text;
                txtOldPasswordVisible.Visibility = Visibility.Collapsed;
                txtOldPassword.Visibility = Visibility.Visible;
                btnShowOldPassword.Content = "👁️";
                txtOldPassword.Focus();
            }
        }

        // ─── Show/Hide New Password ───────────────────────────────────────
        private void btnShowNewPassword_Click(object sender, RoutedEventArgs e)
        {
            _newPasswordVisible = !_newPasswordVisible;
            if (_newPasswordVisible)
            {
                txtNewPasswordVisible.Text = txtNewPassword.Password;
                txtNewPassword.Visibility = Visibility.Collapsed;
                txtNewPasswordVisible.Visibility = Visibility.Visible;
                btnShowNewPassword.Content = "🙈";
                txtNewPasswordVisible.Focus();
                txtNewPasswordVisible.CaretIndex = txtNewPasswordVisible.Text.Length;
            }
            else
            {
                txtNewPassword.Password = txtNewPasswordVisible.Text;
                txtNewPasswordVisible.Visibility = Visibility.Collapsed;
                txtNewPassword.Visibility = Visibility.Visible;
                btnShowNewPassword.Content = "👁️";
                txtNewPassword.Focus();
            }
        }

        // ─── Show/Hide Confirm Password ───────────────────────────────────
        private void btnShowConfirmPassword_Click(object sender, RoutedEventArgs e)
        {
            _confirmPasswordVisible = !_confirmPasswordVisible;
            if (_confirmPasswordVisible)
            {
                txtConfirmPasswordVisible.Text = txtConfirmPassword.Password;
                txtConfirmPassword.Visibility = Visibility.Collapsed;
                txtConfirmPasswordVisible.Visibility = Visibility.Visible;
                btnShowConfirmPassword.Content = "🙈";
                txtConfirmPasswordVisible.Focus();
                txtConfirmPasswordVisible.CaretIndex = txtConfirmPasswordVisible.Text.Length;
            }
            else
            {
                txtConfirmPassword.Password = txtConfirmPasswordVisible.Text;
                txtConfirmPasswordVisible.Visibility = Visibility.Collapsed;
                txtConfirmPassword.Visibility = Visibility.Visible;
                btnShowConfirmPassword.Content = "👁️";
                txtConfirmPassword.Focus();
            }
        }
    }
}