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
            string password = _passwordVisible
                        ? txtPasswordVisible.Text.Trim()
                        : txtPassword.Password.Trim();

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

                MainShell dashboard = new MainShell(userID, "Admin");
                dashboard.Show();
                this.Close();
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
        private void txtPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                btnLogin_Click(sender, e);
        }
        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ChangePassword cp = new ChangePassword("Admin");
            cp.Show();
            this.Close();
        }
        private void txtConfirmPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                btnLogin_Click(sender, e);
        }
        private bool _passwordVisible = false;

        private void btnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            _passwordVisible = !_passwordVisible;

            if (_passwordVisible)
            {
                txtPasswordVisible.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtPasswordVisible.Visibility = Visibility.Visible;
                btnShowPassword.Content = "🙈";
                txtPasswordVisible.Focus();
                txtPasswordVisible.CaretIndex = txtPasswordVisible.Text.Length;
            }
            else
            {
                txtPassword.Password = txtPasswordVisible.Text;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                btnShowPassword.Content = "👁️";
                txtPassword.Focus();
            }
        }
    }
}
