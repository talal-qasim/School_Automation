using Microsoft.Data.SqlClient;
using System;
using System.Windows;
using System.Windows.Controls;

namespace School_Automation
{
    public partial class StudentLogin : Page
    {
        public StudentLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = _passwordVisible
                        ? txtPasswordVisible.Text.Trim()
                        : txtPassword.Password.Trim();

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
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string query = @"
                    SELECT UserID, ReferenceID, PasswordHash
                    FROM dbo.UserTable
                    WHERE Username = @Username
                    AND   Role     = 'Student'
                    AND   IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);

                using SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show(
                        "Invalid username or password.\nPlease check your credentials.",
                        "Login Failed", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                int userID = Convert.ToInt32(reader["UserID"]);
                string storedHash = reader["PasswordHash"].ToString()!;
                reader.Close();

                if (!DatabaseHelper.VerifyPassword(password, storedHash))
                {
                    MessageBox.Show(
                        "Invalid username or password.\nPlease check your credentials.",
                        "Login Failed", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                if (DatabaseHelper.NeedsRehash(storedHash))
                {
                    SqlCommand updateCmd = new SqlCommand(
                        "UPDATE dbo.UserTable SET PasswordHash = @Hash WHERE UserID = @ID", con);
                    updateCmd.Parameters.AddWithValue("@Hash", DatabaseHelper.HashPassword(password));
                    updateCmd.Parameters.AddWithValue("@ID", userID);
                    updateCmd.ExecuteNonQuery();
                }

                if (Application.Current.MainWindow is MainShell mainShell)
                    mainShell.Login(userID, "Student");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new LandingPage());
        }
        private void txtPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                btnLogin_Click(sender, e);
        }
        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new ChangePassword("Student"));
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
