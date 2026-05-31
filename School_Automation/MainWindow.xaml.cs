using System;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Data;

namespace School_Automation
{
    public partial class MainWindow : Window
    {
        private string connectionString =
@"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        public MainWindow()
        {
            InitializeComponent();
            LoadClasses();
        }

        // ─── Load classes from database into ComboBox ──────────────────────
        private void LoadClasses()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ClassID, ClassName FROM dbo.ClassTable ORDER BY ClassID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbClass.ItemsSource = dt.DefaultView;
                    cmbClass.DisplayMemberPath = "ClassName";
                    cmbClass.SelectedValuePath = "ClassID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading classes:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { MessageBox.Show("Please enter Full Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtFatherName.Text))
            { MessageBox.Show("Please enter Father Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtFatherOccupation.Text))
            { MessageBox.Show("Please enter Father's Occupation.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (dpDOB.SelectedDate == null)
            { MessageBox.Show("Please select Date of Birth.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (cmbGender.SelectedItem == null)
            { MessageBox.Show("Please select Gender.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            { MessageBox.Show("Please enter Phone Number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtBForm.Text))
            { MessageBox.Show("Please enter B-Form / CNIC.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (cmbClass.SelectedValue == null)
            { MessageBox.Show("Please select a Class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            { MessageBox.Show("Please enter Address.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            return true;
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        INSERT INTO dbo.StudentTable
                            (FullName, FatherName, FatherOccupation, DateOfBirth,
                             Gender, PhoneNumber, BForm, ClassID, Address)
                        VALUES
                            (@FullName, @FatherName, @FatherOccupation, @DOB,
                             @Gender, @Phone, @BForm, @ClassID, @Address);
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@FatherName", txtFatherName.Text.Trim());
                    cmd.Parameters.AddWithValue("@FatherOccupation", txtFatherOccupation.Text.Trim());
                    cmd.Parameters.AddWithValue("@DOB", dpDOB.SelectedDate.Value);
                    cmd.Parameters.AddWithValue("@Gender", ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@BForm", txtBForm.Text.Trim());
                    cmd.Parameters.AddWithValue("@ClassID", cmbClass.SelectedValue);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                    int newID = Convert.ToInt32(cmd.ExecuteScalar());

                    MessageBox.Show(
                        $"Student has been successfully registered!\n\nAssigned Student ID: {newID}",
                        "Registration Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving record:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtFatherName.Clear();
            txtFatherOccupation.Clear();
            dpDOB.SelectedDate = null;
            cmbGender.SelectedIndex = -1;
            txtPhone.Clear();
            txtBForm.Clear();
            cmbClass.SelectedIndex = -1;
            txtAddress.Clear();
            txtFullName.Focus();
        }
    }
}