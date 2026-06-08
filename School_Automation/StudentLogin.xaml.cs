using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Windows;
using BCrypt.Net;

namespace School_Automation
{
    public partial class StudentLogin : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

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
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                            SELECT UserID, ReferenceID, PasswordHash
                            FROM dbo.UserTable
                            WHERE Username = @Username
                            AND   Role     = 'Student'
                            AND   IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Username", username);

                    string storedHash = string.Empty;
                    int userID = 0;
                    bool userFound = false;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            storedHash = reader["PasswordHash"].ToString();
                            userID = Convert.ToInt32(reader["UserID"]);
                            userFound = true;
                        }
                    }

                    if (!userFound)
                    {
                        MessageBox.Show(
                            "Invalid username or password.\nPlease check your credentials.",
                            "Login Failed", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    bool passwordMatch = BCrypt.Net.BCrypt.Verify(password, storedHash);

                    if (passwordMatch)
                    {
                        MessageBox.Show(
                            "Login successful!\nStudent Dashboard coming in next step.",
                            "Welcome", MessageBoxButton.OK,
                            MessageBoxImage.Information);
                        MainShell dashboard = new MainShell(userID, "Student");
                        dashboard.Show();
                        this.Close();
                    }
                    else
                    {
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
        private void txtPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                btnLogin_Click(sender, e);
        }
        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ChangePassword cp = new ChangePassword("Student");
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