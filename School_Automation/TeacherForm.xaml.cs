using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class TeacherRegistration : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        // Stores selected CV path
        private string selectedCVPath = string.Empty;
        private string selectedPhotoPath = string.Empty;

        // Folders where files will be saved
        private string cvFolder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TeacherCVs");
        private string photoFolder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TeacherPhotos");

        public TeacherRegistration()
        {
            InitializeComponent();
            EnsureFoldersExist();
        }

        // ─── Create folders if they dont exist ───────────────────────────
        private void EnsureFoldersExist()
        {
            if (!Directory.Exists(cvFolder))
                Directory.CreateDirectory(cvFolder);
            if (!Directory.Exists(photoFolder))
                Directory.CreateDirectory(photoFolder);
        }

        // ─── Upload CV ────────────────────────────────────────────────────
        private void btnUploadCV_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select CV",
                Filter = "PDF Files (*.pdf)|*.pdf"
            };

            if (dlg.ShowDialog() == true)
            {
                selectedCVPath = dlg.FileName;
                txtCVName.Text = Path.GetFileName(selectedCVPath);
            }
        }

        // ─── Save CV to Folder ────────────────────────────────────────────
        private string SaveCV(string sourcePath, string teacherName)
        {
            string fileName = $"{teacherName.Replace(" ", "_")}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string destPath = Path.Combine(cvFolder, fileName);
            File.Copy(sourcePath, destPath, true);
            return destPath;
        }

        // ─── Upload Photo ─────────────────────────────────────────────────
        private void btnUploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select Profile Photo",
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                selectedPhotoPath = dlg.FileName;
                txtPhotoName.Text = Path.GetFileName(selectedPhotoPath);

                System.Windows.Media.Imaging.BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(selectedPhotoPath);
                bmp.EndInit();
                imgPhotoPreview.Source = bmp;
            }
        }

        // ─── Save Photo to Folder ─────────────────────────────────────────
        private string SavePhoto(string sourcePath, string teacherName)
        {
            if (string.IsNullOrWhiteSpace(sourcePath)) return string.Empty;
            string ext = Path.GetExtension(sourcePath);
            string fileName = $"{teacherName.Replace(" ", "_")}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
            string destPath = Path.Combine(photoFolder, fileName);
            File.Copy(sourcePath, destPath, true);
            return Path.Combine("TeacherPhotos", fileName);
        }

        // ─── Validation ───────────────────────────────────────────────────
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { MessageBox.Show("Please enter Full Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtFatherName.Text))
            { MessageBox.Show("Please enter Father Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (dpDOB.SelectedDate == null)
            { MessageBox.Show("Please select Date of Birth.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (cmbGender.SelectedItem == null)
            { MessageBox.Show("Please select Gender.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtCNIC.Text))
            { MessageBox.Show("Please enter CNIC.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            { MessageBox.Show("Please enter Phone Number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            { MessageBox.Show("Please enter Email Address.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (cmbQualification.SelectedItem == null)
            { MessageBox.Show("Please select Qualification.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtSubjectSpecialization.Text))
            { MessageBox.Show("Please enter Subject Specialization.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(selectedCVPath))
            { MessageBox.Show("Please upload your CV.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            { MessageBox.Show("Please enter Address.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            return true;
        }

        // ─── Submit ───────────────────────────────────────────────────────
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                // Save files to folder
                string savedCVPath = SaveCV(selectedCVPath, txtFullName.Text.Trim());
                string savedPhotoPath = SavePhoto(selectedPhotoPath, txtFullName.Text.Trim());

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        INSERT INTO dbo.TeacherTable
                            (FullName, FatherName, DateOfBirth, Gender,
                             CNIC, PhoneNumber, Email, Qualification,
                             PreviousSchool, SubjectSpecialization, CVPath, PhotoPath, Address, Status)
                        VALUES
                            (@FullName, @FatherName, @DOB, @Gender,
                             @CNIC, @Phone, @Email, @Qualification,
                             @PreviousSchool, @SubjectSpecialization, @CVPath, @PhotoPath, @Address, 'Pending');
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FullName",
                        txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@FatherName",
                        txtFatherName.Text.Trim());
                    cmd.Parameters.AddWithValue("@DOB",
                        dpDOB.SelectedDate.Value);
                    cmd.Parameters.AddWithValue("@Gender",
                        ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString());
                    cmd.Parameters.AddWithValue("@CNIC",
                        txtCNIC.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone",
                        txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email",
                        txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Qualification",
                        ((ComboBoxItem)cmbQualification.SelectedItem).Content.ToString());
                    cmd.Parameters.AddWithValue("@PreviousSchool",
                        string.IsNullOrWhiteSpace(txtPreviousSchool.Text)
                        ? DBNull.Value : txtPreviousSchool.Text.Trim());
                    cmd.Parameters.AddWithValue("@SubjectSpecialization",
                        txtSubjectSpecialization.Text.Trim());
                    cmd.Parameters.AddWithValue("@CVPath",
                        savedCVPath);
                    cmd.Parameters.AddWithValue("@PhotoPath",
                        string.IsNullOrWhiteSpace(savedPhotoPath) ? DBNull.Value : savedPhotoPath);
                    cmd.Parameters.AddWithValue("@Address",
                        txtAddress.Text.Trim());

                    int newID = Convert.ToInt32(cmd.ExecuteScalar());

                    MessageBox.Show(
                        $"Teacher registered successfully!\n\nYour application is pending admin approval.\nTeacher ID: {newID}",
                        "Registration Submitted",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving record:\n{ex.Message}",
                    "Database Error", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // ─── Clear ────────────────────────────────────────────────────────
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtFatherName.Clear();
            dpDOB.SelectedDate = null;
            cmbGender.SelectedIndex = -1;
            txtCNIC.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            cmbQualification.SelectedIndex = -1;
            txtPreviousSchool.Clear();
            txtSubjectSpecialization.Clear();
            txtAddress.Clear();
            txtCVName.Text = "No CV selected";
            txtPhotoName.Text = "No photo selected";
            imgPhotoPreview.Source = null;
            selectedCVPath = string.Empty;
            selectedPhotoPath = string.Empty;
            txtFullName.Focus();
        }
    }
}