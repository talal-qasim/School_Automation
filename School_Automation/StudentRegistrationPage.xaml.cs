using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Data;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class StudentRegistrationPage : Page
    {
        private string selectedPhotoPath = string.Empty;

        private string photoFolder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "StudentPhotos");

        public StudentRegistrationPage()
        {
            InitializeComponent();
            LoadClasses();
            EnsureFoldersExist();
        }

        private void EnsureFoldersExist()
        {
            if (!Directory.Exists(photoFolder))
                Directory.CreateDirectory(photoFolder);
        }

        private void LoadClasses()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ClassID, ClassName FROM dbo.ClassTable ORDER BY ClassID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbClass.ItemsSource = dt.DefaultView;
                cmbClass.DisplayMemberPath = "ClassName";
                cmbClass.SelectedValuePath = "ClassID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading classes:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select Passport Photo",
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                selectedPhotoPath = dlg.FileName;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(selectedPhotoPath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                imgPhotoPreview.Source = bitmap;

                txtPhotoName.Text = Path.GetFileName(selectedPhotoPath);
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

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            { MessageBox.Show("Please enter Email Address.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (cmbClass.SelectedValue == null)
            { MessageBox.Show("Please select a Class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(selectedPhotoPath))
            { MessageBox.Show("Please upload a Passport Photo.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            { MessageBox.Show("Please enter Address.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            return true;
        }

        private string SavePhoto(string sourcePath, string studentName)
        {
            string extension = Path.GetExtension(sourcePath);
            string fileName = $"{studentName.Replace(" ", "_")}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
            string destPath = Path.Combine(photoFolder, fileName);
            File.Copy(sourcePath, destPath, true);
            return Path.Combine("StudentPhotos", fileName);
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            int yearID = DatabaseHelper.GetActiveYearID();
            if (yearID == 0)
            {
                MessageBox.Show(
                    "No active academic year found.\nPlease ask the admin to set an academic year first.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                string savedPhotoPath = SavePhoto(
                    selectedPhotoPath, txtFullName.Text.Trim());
                int classID = Convert.ToInt32(cmbClass.SelectedValue);

                using SqlConnection con = DatabaseHelper.OpenConnection();
                using SqlTransaction tx = con.BeginTransaction();

                try
                {
                    string studentQuery = @"
                        INSERT INTO dbo.StudentTable
                            (FullName, FatherName, FatherOccupation,
                             DateOfBirth, Gender, PhoneNumber,
                             BForm, Email, PhotoPath,
                             Address, Status)
                        VALUES
                            (@FullName, @FatherName, @FatherOccupation,
                             @DOB, @Gender, @Phone,
                             @BForm, @Email, @PhotoPath,
                             @Address, 'Pending');
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    SqlCommand studentCmd = new SqlCommand(studentQuery, con, tx);
                    studentCmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    studentCmd.Parameters.AddWithValue("@FatherName", txtFatherName.Text.Trim());
                    studentCmd.Parameters.AddWithValue("@FatherOccupation", txtFatherOccupation.Text.Trim());
                    studentCmd.Parameters.AddWithValue("@DOB", dpDOB.SelectedDate!.Value);
                    studentCmd.Parameters.AddWithValue("@Gender",
                        ((ComboBoxItem)cmbGender.SelectedItem!).Content.ToString()!);
                    studentCmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    studentCmd.Parameters.AddWithValue("@BForm", txtBForm.Text.Trim());
                    studentCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    studentCmd.Parameters.AddWithValue("@PhotoPath", savedPhotoPath);
                    studentCmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                    int newStudentID = (int)studentCmd.ExecuteScalar()!;

                    string enrollmentQuery = @"
                        INSERT INTO dbo.EnrollmentTable
                            (StudentID, ClassID, AcademicYearID, Status)
                        VALUES
                            (@StudentID, @ClassID, @AcademicYearID, 'Pending');";

                    SqlCommand enrollCmd = new SqlCommand(enrollmentQuery, con, tx);
                    enrollCmd.Parameters.AddWithValue("@StudentID", newStudentID);
                    enrollCmd.Parameters.AddWithValue("@ClassID", classID);
                    enrollCmd.Parameters.AddWithValue("@AcademicYearID", yearID);
                    enrollCmd.ExecuteNonQuery();

                    tx.Commit();

                    MessageBox.Show(
                        $"Student registered successfully!\n\nYour application is pending admin approval.\nStudent ID: {newStudentID}",
                        "Registration Submitted",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    ClearFields();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving record:\n{ex.Message}",
                    "Database Error", MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
            txtEmail.Clear();
            cmbClass.SelectedIndex = -1;
            txtAddress.Clear();
            imgPhotoPreview.Source = null;
            txtPhotoName.Text = "No photo selected";
            selectedPhotoPath = string.Empty;
            txtFullName.Focus();
        }
    }
}
