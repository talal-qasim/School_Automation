using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class AdminDashboard : Page
    {
        // School email credentials for sending auto emails
        private const string SchoolEmail = "qasschoolsystem@gmail.com";
        private const string SchoolPassword = "your_app_password_here";

        public AdminDashboard(string initialView = "Overview")
        {
            InitializeComponent();
            
            if (initialView == "Students")
            {
                HideAllPanels();
                pnlStudents.Visibility = Visibility.Visible;
                LoadStudents();
            }
            else if (initialView == "Teachers")
            {
                HideAllPanels();
                pnlTeachers.Visibility = Visibility.Visible;
                LoadTeachers();
            }
            else
            {
                LoadOverview();
            }
        }

        // ─── Show/Hide Panels ─────────────────────────────────────────────
        private void HideAllPanels()
        {
            pnlOverview.Visibility = Visibility.Collapsed;
            pnlStudents.Visibility = Visibility.Collapsed;
            pnlTeachers.Visibility = Visibility.Collapsed;
        }

        // ─── Overview ─────────────────────────────────────────────────────
        private void LoadOverview()
        {
            HideAllPanels();
            pnlOverview.Visibility = Visibility.Visible;

            try
            {
                int yearID = DatabaseHelper.GetActiveYearID();

                using SqlConnection con = DatabaseHelper.OpenConnection();

                txtTotalStudents.Text = GetCount(con,
                    "SELECT COUNT(*) FROM dbo.StudentTable WHERE Status='Approved'");
                txtTotalTeachers.Text = GetCount(con,
                    "SELECT COUNT(*) FROM dbo.TeacherTable WHERE Status='Approved'");
                txtPendingStudents.Text = GetCount(con,
                    "SELECT COUNT(*) FROM dbo.StudentTable WHERE Status='Pending'");
                txtPendingTeachers.Text = GetCount(con,
                    "SELECT COUNT(*) FROM dbo.TeacherTable WHERE Status='Pending'");

                if (yearID > 0)
                {
                    string query = @"
                        SELECT TOP 10 s.StudentID, s.FullName,
                               c.ClassName, s.PhoneNumber, s.Status
                        FROM dbo.StudentTable s
                        INNER JOIN dbo.EnrollmentTable e
                            ON s.StudentID = e.StudentID AND e.AcademicYearID = @YearID
                        INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                        WHERE s.Status = 'Pending'
                        ORDER BY s.StudentID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand!.Parameters.AddWithValue("@YearID", yearID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgOverviewStudents.ItemsSource = dt.DefaultView;
                }
                else
                {
                    dgOverviewStudents.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading overview:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCount(SqlConnection con, string query)
        {
            object? result = new SqlCommand(query, con).ExecuteScalar();
            return result?.ToString() ?? "0";
        }

        // ─── Load Students ────────────────────────────────────────────────
        private void LoadStudents(string search = "", string filter = "All")
        {
            if (dgStudents == null)
                return;

            int yearID = DatabaseHelper.GetActiveYearID();
            if (yearID == 0)
            {
                dgStudents.ItemsSource = null;
                MessageBox.Show(
                    "No active academic year. Set one under Academic Year before viewing students.",
                    "Configuration", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string query = @"
                    SELECT s.StudentID, s.FullName, c.ClassName,
                           ISNULL(s.PhoneNumber, '') AS PhoneNumber,
                           ISNULL(s.Email, '') AS Email,
                           ISNULL(s.Status, '') AS Status,
                           ISNULL(s.PhotoPath, '') AS PhotoPath
                    FROM dbo.StudentTable s
                    INNER JOIN dbo.EnrollmentTable e
                        ON s.StudentID = e.StudentID AND e.AcademicYearID = @YearID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    WHERE (@Search = '' OR s.FullName LIKE '%' + @Search + '%')
                    AND   (@Filter = 'All' OR s.Status = @Filter)
                    ORDER BY s.StudentID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@Search", search);
                da.SelectCommand.Parameters.AddWithValue("@Filter", filter);
                da.SelectCommand.Parameters.AddWithValue("@YearID", yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgStudents.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Teachers ────────────────────────────────────────────────
        private void LoadTeachers(string search = "", string filter = "All")
        {
            if (dgTeachers == null)
                return;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string query = @"
                        SELECT TeacherID, FullName,
                               ISNULL(Qualification, '') AS Qualification,
                               ISNULL(PhoneNumber, '') AS PhoneNumber,
                               ISNULL(Email, '') AS Email,
                               ISNULL(Status, '') AS Status,
                               ISNULL(CVPath, '') AS CVPath
                        FROM dbo.TeacherTable
                        WHERE (@Search = '' OR FullName LIKE '%' + @Search + '%')
                        AND   (@Filter = 'All' OR Status = @Filter)
                        ORDER BY TeacherID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@Search",search);
                    da.SelectCommand.Parameters.AddWithValue("@Filter",filter);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgTeachers.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teachers:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Auto Generate Username ───────────────────────────────────────
        private string GenerateUsername(string fullName, string role)
        {
            string baseName = fullName.Replace(" ", "").ToLower();
            string username = $"{baseName}@qasschoolsystem";

            using SqlConnection con = DatabaseHelper.OpenConnection();
            int counter = 1;
                string checkQuery = "SELECT COUNT(*) FROM dbo.UserTable WHERE Username = @Username";

                while (true)
                {
                    string testName = counter == 1 ? username : $"{baseName}{counter}@qasschoolsystem";
                    SqlCommand cmd = new SqlCommand(checkQuery, con);
                    cmd.Parameters.AddWithValue("@Username", testName);
                    int count = (int)cmd.ExecuteScalar();

                    if (count == 0)
                        return testName;

                counter++;
            }
        }

        private void btnRegisterNewStudent_Click(object sender, RoutedEventArgs e)
        {
            MainWindow studentRegistration = new MainWindow();
            studentRegistration.Show();
        }

        private void btnRegisterNewTeacher_Click(object sender, RoutedEventArgs e)
        {
            TeacherRegistration teacherRegistration = new TeacherRegistration();
            teacherRegistration.Show();
        }

        // ─── Students ─────────────────────────────────────────────────────
        // ─── Send Email ───────────────────────────────────────────────────
        private void SendCredentialsEmail(string toEmail, string name,
            string username, string password, string role)
        {
            try
            {
                SmtpClient smtp = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(SchoolEmail, SchoolPassword),
                    EnableSsl = true
                };

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(SchoolEmail, "QAS School System"),
                    Subject = "Your QAS School System Account",
                    Body = $@"Dear {name},

Your account has been approved!

Role     : {role}
Username : {username}
Password : {password}

Please login at your earliest convenience.
You can change your password anytime from the landing page.

Regards,
QAS School System Muzaffargarh"
                };

                mail.To.Add(toEmail);
                smtp.Send(mail);
            }
            catch
            {
                // Email failed silently — credentials still saved
            }
        }

        // ─── Approve Student ──────────────────────────────────────────────
        private void btnApproveStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null)
            {
                MessageBox.Show("Please select a student first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgStudents.SelectedItem;
            string currentStatus = row["Status"].ToString();

            if (currentStatus == "Approved")
            {
                MessageBox.Show("This student is already approved.",
                    "Info", MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            int studentID = Convert.ToInt32(row["StudentID"]);
            string fullName = row["FullName"].ToString();
            string email = row["Email"].ToString();

            int yearID = DatabaseHelper.GetActiveYearID();
            if (yearID == 0)
            {
                MessageBox.Show("No active academic year is set.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                // ── Step 1: Approve student and activate enrollment ───────────
                SqlCommand updateCmd = new SqlCommand(@"
            UPDATE dbo.StudentTable
            SET Status = 'Approved'
            WHERE StudentID = @ID;

            UPDATE dbo.EnrollmentTable
            SET Status = 'Active'
            WHERE StudentID      = @ID
            AND   AcademicYearID = @YearID;", con);
                updateCmd.Parameters.AddWithValue("@ID", studentID);
                updateCmd.Parameters.AddWithValue("@YearID", yearID);
                updateCmd.ExecuteNonQuery();

                // ── Step 2: Get ClassID for this student ──────────────────────
                SqlCommand classCmd = new SqlCommand(@"
            SELECT ClassID
            FROM dbo.EnrollmentTable
            WHERE StudentID      = @ID
            AND   AcademicYearID = @YearID", con);
                classCmd.Parameters.AddWithValue("@ID", studentID);
                classCmd.Parameters.AddWithValue("@YearID", yearID);
                int classID = Convert.ToInt32(classCmd.ExecuteScalar());

                // ── Step 3: Count existing roll numbers in same class ─────────
                SqlCommand countCmd = new SqlCommand(@"
            SELECT COUNT(*)
            FROM dbo.EnrollmentTable
            WHERE ClassID        = @ClassID
            AND   AcademicYearID = @YearID
            AND   RollNumber     IS NOT NULL", con);
                countCmd.Parameters.AddWithValue("@ClassID", classID);
                countCmd.Parameters.AddWithValue("@YearID", yearID);
                int existingCount = Convert.ToInt32(countCmd.ExecuteScalar());

                // ── Step 4: Generate roll number → 01, 02, 03... ─────────────
                string rollNumber = (existingCount + 1).ToString("D2");

                // ── Step 5: Save roll number to EnrollmentTable ───────────────
                SqlCommand rollCmd = new SqlCommand(@"
            UPDATE dbo.EnrollmentTable
            SET    RollNumber    = @RollNumber
            WHERE  StudentID      = @ID
            AND    AcademicYearID = @YearID", con);
                rollCmd.Parameters.AddWithValue("@RollNumber", rollNumber);
                rollCmd.Parameters.AddWithValue("@ID", studentID);
                rollCmd.Parameters.AddWithValue("@YearID", yearID);
                rollCmd.ExecuteNonQuery();

                // ── Step 6: Generate credentials ─────────────────────────────
                string username = GenerateUsername(fullName, "Student");
                string password = username;
                string passwordHash = DatabaseHelper.HashPassword(password);

                SqlCommand userCmd = new SqlCommand(@"
            INSERT INTO dbo.UserTable
                (Username, PasswordHash, Role, ReferenceID, Email)
            VALUES
                (@Username, @Password, 'Student', @StudentID, @Email);", con);
                userCmd.Parameters.AddWithValue("@Username", username);
                userCmd.Parameters.AddWithValue("@Password", passwordHash);
                userCmd.Parameters.AddWithValue("@StudentID", studentID);
                userCmd.Parameters.AddWithValue("@Email",
                    string.IsNullOrWhiteSpace(email) ? DBNull.Value : email);
                userCmd.ExecuteNonQuery();

                // ── Step 7: Send email ────────────────────────────────────────
                SendCredentialsEmail(email, fullName, username, password, "Student");

                // ── Step 8: Show success message ──────────────────────────────
                MessageBox.Show(
                    $"Student approved successfully!\n\n" +
                    $"Roll Number : {rollNumber}\n\n" +
                    $"Credentials generated:\n" +
                    $"Username : {username}\n" +
                    $"Password : {password}\n\n" +
                    $"Credentials sent to {email}",
                    "Approved", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadStudents();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Reject Student ───────────────────────────────────────────────
        private void btnRejectStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null)
            {
                MessageBox.Show("Please select a student first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Are you sure you want to reject this student?",
                "Confirm", MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.No) return;

            DataRowView row = (DataRowView)dgStudents.SelectedItem;
            int studentID = Convert.ToInt32(row["StudentID"]);

            int yearID = DatabaseHelper.GetActiveYearID();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string sql = "UPDATE dbo.StudentTable SET Status = 'Rejected' WHERE StudentID = @ID";
                if (yearID > 0)
                    sql += "; UPDATE dbo.EnrollmentTable SET Status = 'Rejected' WHERE StudentID = @ID AND AcademicYearID = @YearID";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ID", studentID);
                if (yearID > 0)
                    cmd.Parameters.AddWithValue("@YearID", yearID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student rejected.",
                    "Done", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadStudents();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Approve Teacher ──────────────────────────────────────────────
        private void btnApproveTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (dgTeachers.SelectedItem == null)
            {
                MessageBox.Show("Please select a teacher first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgTeachers.SelectedItem;
            string currentStatus = row["Status"].ToString();

            if (currentStatus == "Approved")
            {
                MessageBox.Show("This teacher is already approved.",
                    "Info", MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            int teacherID = Convert.ToInt32(row["TeacherID"]);
            string fullName = row["FullName"].ToString();
            string email = row["Email"].ToString();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                SqlCommand updateCmd = new SqlCommand(@"
                    UPDATE dbo.TeacherTable SET Status = 'Approved' WHERE TeacherID = @ID;", con);
                updateCmd.Parameters.AddWithValue("@ID", teacherID);
                updateCmd.ExecuteNonQuery();

                string username = GenerateUsername(fullName, "Teacher");
                string password = username;
                string passwordHash = DatabaseHelper.HashPassword(password);

                SqlCommand userCmd = new SqlCommand(@"
                    INSERT INTO dbo.UserTable
                        (Username, PasswordHash, Role, ReferenceID, Email)
                    VALUES
                        (@Username, @Password, 'Teacher', @TeacherID, @Email);", con);
                userCmd.Parameters.AddWithValue("@Username", username);
                userCmd.Parameters.AddWithValue("@Password", passwordHash);
                userCmd.Parameters.AddWithValue("@TeacherID", teacherID);
                userCmd.Parameters.AddWithValue("@Email",
                    string.IsNullOrWhiteSpace(email) ? DBNull.Value : email);
                userCmd.ExecuteNonQuery();

                SendCredentialsEmail(email, fullName, username, password, "Teacher");

                MessageBox.Show(
                    $"Teacher approved successfully!\n\nCredentials generated:\nUsername: {username}\nPassword: {password}\n\nCredentials sent to {email}",
                    "Approved", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadTeachers();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Reject Teacher ───────────────────────────────────────────────
        private void btnRejectTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (dgTeachers.SelectedItem == null)
            {
                MessageBox.Show("Please select a teacher first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Are you sure you want to reject this teacher?",
                "Confirm", MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.No) return;

            DataRowView row = (DataRowView)dgTeachers.SelectedItem;
            int teacherID = Convert.ToInt32(row["TeacherID"]);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    UPDATE dbo.TeacherTable SET Status = 'Rejected' WHERE TeacherID = @ID;", con);
                cmd.Parameters.AddWithValue("@ID", teacherID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Teacher rejected.",
                    "Done", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadTeachers();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── View Photo ───────────────────────────────────────────────────
        private void btnViewPhoto_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null)
            {
                MessageBox.Show("Please select a student first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgStudents.SelectedItem;
            string photoPath = DatabaseHelper.ResolveAppFilePath(row["PhotoPath"]?.ToString());

            if (string.IsNullOrWhiteSpace(photoPath) ||
                !File.Exists(photoPath))
            {
                MessageBox.Show("No photo found for this student.",
                    "Info", MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // Open photo with default viewer
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(photoPath)
                { UseShellExecute = true });
        }

        // ─── View CV ──────────────────────────────────────────────────────
        private void btnViewCV_Click(object sender, RoutedEventArgs e)
        {
            if (dgTeachers.SelectedItem == null)
            {
                MessageBox.Show("Please select a teacher first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgTeachers.SelectedItem;
            string cvPath = DatabaseHelper.ResolveAppFilePath(row["CVPath"]?.ToString());

            if (string.IsNullOrWhiteSpace(cvPath) ||
                !File.Exists(cvPath))
            {
                MessageBox.Show("No CV found for this teacher.",
                    "Info", MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // Open CV with default PDF viewer
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(cvPath)
                { UseShellExecute = true });
        }

        // ─── Search ───────────────────────────────────────────────────────
        private void txtStudentSearch_TextChanged(object sender,
            TextChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            string filter = ((ComboBoxItem)cmbStudentFilter.SelectedItem)
                ?.Content.ToString() ?? "All";
            LoadStudents(txtStudentSearch.Text.Trim(), filter);
        }

        private void txtTeacherSearch_TextChanged(object sender,
            TextChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            string filter = ((ComboBoxItem)cmbTeacherFilter.SelectedItem)
                ?.Content.ToString() ?? "All";
            LoadTeachers(txtTeacherSearch.Text.Trim(), filter);
        }

        private void cmbStudentFilter_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            string filter = ((ComboBoxItem)cmbStudentFilter.SelectedItem)
                ?.Content.ToString() ?? "All";
            LoadStudents(txtStudentSearch.Text.Trim(), filter);
        }

        private void cmbTeacherFilter_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            string filter = ((ComboBoxItem)cmbTeacherFilter.SelectedItem)
                ?.Content.ToString() ?? "All";
            LoadTeachers(txtTeacherSearch.Text.Trim(), filter);
        }

        private void dgStudents_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        { }

        private void dgTeachers_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        { }

        // Note: Global operations like AcademicYear, Attendance, etc. are now handled by MainShell directly if clicked from its sidebar.
    }
}
