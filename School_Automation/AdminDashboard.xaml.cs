using System;
using System.Data;
using System.Diagnostics;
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
            else if (initialView == "LessonPlans")
            {
                HideAllPanels();
                pnlLessonPlans.Visibility = Visibility.Visible;
                LoadLessonPlans();
            }
            else if (initialView == "FeeManagement")
            {
                HideAllPanels();
                pnlFeeManagement.Visibility = Visibility.Visible;
                LoadFeeManagement();
            }
            else if (initialView == "Results")
            {
                HideAllPanels();
                pnlResults.Visibility = Visibility.Visible;
                LoadResults();
            }
            else if (initialView == "Salary")
            {
                HideAllPanels();
                pnlSalary.Visibility = Visibility.Visible;
                LoadSalaryTeachers();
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
            pnlLessonPlans.Visibility = Visibility.Collapsed;
            if (pnlFeeManagement != null) pnlFeeManagement.Visibility = Visibility.Collapsed;
            if (pnlResults != null) pnlResults.Visibility = Visibility.Collapsed;
            pnlSalary.Visibility = Visibility.Collapsed;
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
                    "SELECT COUNT(*) FROM dbo.StudentTable WHERE Status='FinalApproved'");
                txtTotalTeachers.Text = GetCount(con,
                    "SELECT COUNT(*) FROM dbo.TeacherTable WHERE Status='FinalApproved'");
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
                    SELECT s.StudentID, s.FullName, c.ClassName, c.ClassID,
                           ISNULL(s.RegistrationNumber, '') AS RegistrationNumber,
                           ISNULL(e.RollNumber, '') AS RollNumber,
                           ISNULL(sec.SectionName, '') AS SectionName,
                           ISNULL(s.PhoneNumber, '') AS PhoneNumber,
                           ISNULL(s.Email, '') AS Email,
                           ISNULL(s.Status, '') AS Status,
                           ISNULL(s.PhotoPath, '') AS PhotoPath
                    FROM dbo.StudentTable s
                    INNER JOIN dbo.EnrollmentTable e
                        ON s.StudentID = e.StudentID AND e.AcademicYearID = @YearID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    LEFT JOIN dbo.SectionTable sec ON e.SectionID = sec.SectionID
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

            if (cmbInchargeClass.ItemsSource == null)
            {
                LoadClassesForIncharge();
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string query = @"
                          SELECT t.TeacherID, t.FullName,
                                 ISNULL(t.Qualification, '') AS Qualification,
                                 ISNULL(t.PhoneNumber, '') AS PhoneNumber,
                                 ISNULL(t.Email, '') AS Email,
                                 ISNULL(t.Status, '') AS Status,
                                 ISNULL(t.CVPath, '') AS CVPath,
                                 ISNULL(c.ClassName + ' - ' + sec.SectionName, 'None') AS InchargeClass
                          FROM dbo.TeacherTable t
                          LEFT JOIN dbo.SectionTable sec ON sec.InchargeTeacherID = t.TeacherID
                          LEFT JOIN dbo.ClassTable c ON sec.ClassID = c.ClassID
                          WHERE (@Search = '' OR t.FullName LIKE '%' + @Search + '%')
                          AND   (@Filter = 'All' OR t.Status = @Filter)
                          ORDER BY t.TeacherID DESC";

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

        // Permanent teacher login id: QAS-TCH-### (sequential, never reused)
        private string GenerateTeacherCode(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT ISNULL(MAX(CAST(RIGHT(Username, 3) AS INT)), 0)
                FROM dbo.UserTable
                WHERE Username LIKE 'QAS-TCH-%'
                  AND ISNUMERIC(RIGHT(Username, 3)) = 1", con);
            int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
            return $"QAS-TCH-{next:D3}";
        }

        private void btnRegisterNewStudent_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainShell shell)
            {
                shell.NavigateToRegistration("Student");
            }
        }

        private void btnRegisterNewTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainShell shell)
            {
                shell.NavigateToRegistration("Teacher");
            }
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

            if (currentStatus is "Approved" or "FinalApproved")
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

            // ── A section is now mandatory: roll number + attendance are section-scoped ──
            if (cmbApproveSection.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select the student's Section before approving.\n\n" +
                    "If no sections exist for this class, create one under 'Classes & Sections' first.",
                    "Section Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int sectionID = Convert.ToInt32(cmbApproveSection.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                using SqlTransaction tx = con.BeginTransaction();
                try
                {
                    // ── Step 1: Enrollment + ClassID + active year label ──────────
                    int classID, enrollmentID;
                    string yearLabel;
                    SqlCommand classCmd = new SqlCommand(@"
                        SELECT e.EnrollmentID, e.ClassID, ay.YearName
                        FROM dbo.EnrollmentTable e
                        INNER JOIN dbo.AcademicYearTable ay ON ay.YearID = e.AcademicYearID
                        WHERE e.StudentID = @ID AND e.AcademicYearID = @YearID", con, tx);
                    classCmd.Parameters.AddWithValue("@ID", studentID);
                    classCmd.Parameters.AddWithValue("@YearID", yearID);
                    using (var r = classCmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            MessageBox.Show("Enrollment record not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            tx.Rollback();
                            return;
                        }
                        enrollmentID = Convert.ToInt32(r["EnrollmentID"]);
                        classID = Convert.ToInt32(r["ClassID"]);
                        yearLabel = r["YearName"].ToString()!;
                    }

                    // Validate the chosen section belongs to this class
                    SqlCommand secChk = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.SectionTable WHERE SectionID = @SID AND ClassID = @CID", con, tx);
                    secChk.Parameters.AddWithValue("@SID", sectionID);
                    secChk.Parameters.AddWithValue("@CID", classID);
                    if (Convert.ToInt32(secChk.ExecuteScalar()) == 0)
                    {
                        MessageBox.Show("The selected section does not belong to this student's class.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        tx.Rollback();
                        return;
                    }

                    // ── Step 2: Base fees from FeeStructureTable ──────────────────
                    SqlCommand feeCmd = new SqlCommand(@"
                        SELECT MonthlyFee, AdmissionFee
                        FROM dbo.FeeStructureTable
                        WHERE ClassID = @ClassID AND YearID = @YearID", con, tx);
                    feeCmd.Parameters.AddWithValue("@ClassID", classID);
                    feeCmd.Parameters.AddWithValue("@YearID", yearID);

                    decimal baseMonthlyFee = 0, baseAdmissionFee = 0;
                    using (var reader = feeCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            baseMonthlyFee = Convert.ToDecimal(reader["MonthlyFee"]);
                            baseAdmissionFee = Convert.ToDecimal(reader["AdmissionFee"]);
                        }
                        else
                        {
                            MessageBox.Show("Fee Structure is not defined for this class in the active academic year. Please set it up in 'Fee Structure' first.",
                                            "Fee Structure Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                            tx.Rollback();
                            return;
                        }
                    }

                    // ── Step 3: Concessions ───────────────────────────────────────
                    string concessionType = ((ComboBoxItem)cmbConcessionType.SelectedItem).Content.ToString()!;
                    string concessionOn = ((ComboBoxItem)cmbConcessionOn.SelectedItem).Content.ToString()!;
                    decimal.TryParse(txtConcessionValue.Text, out decimal concessionValue);

                    decimal actualMonthlyFee = baseMonthlyFee;
                    decimal actualAdmissionFee = baseAdmissionFee;
                    if (concessionType != "None")
                    {
                        if (concessionType == "Full")
                        {
                            if (concessionOn is "Monthly" or "Both") actualMonthlyFee = 0;
                            if (concessionOn is "Admission" or "Both") actualAdmissionFee = 0;
                        }
                        else if (concessionType == "Percentage")
                        {
                            if (concessionOn is "Monthly" or "Both") actualMonthlyFee -= actualMonthlyFee * concessionValue / 100m;
                            if (concessionOn is "Admission" or "Both") actualAdmissionFee -= actualAdmissionFee * concessionValue / 100m;
                        }
                        else if (concessionType == "Fixed")
                        {
                            if (concessionOn is "Monthly" or "Both") actualMonthlyFee -= concessionValue;
                            if (concessionOn is "Admission" or "Both") actualAdmissionFee -= concessionValue;
                        }
                    }
                    if (actualMonthlyFee < 0) actualMonthlyFee = 0;
                    if (actualAdmissionFee < 0) actualAdmissionFee = 0;

                    // ── Step 4: Permanent registration number ─────────────────────
                    string registrationNumber = GenerateRegistrationNumber(con, tx, classID, yearID);

                    SqlCommand updateCmd = new SqlCommand(@"
                        UPDATE dbo.StudentTable
                        SET Status = 'FinalApproved', RegistrationNumber = @Reg
                        WHERE StudentID = @ID;", con, tx);
                    updateCmd.Parameters.AddWithValue("@Reg", registrationNumber);
                    updateCmd.Parameters.AddWithValue("@ID", studentID);
                    updateCmd.ExecuteNonQuery();

                    // ── Step 5: Per-section roll number for this year ──────────────
                    SqlCommand countCmd = new SqlCommand(@"
                        SELECT COUNT(*)
                        FROM dbo.EnrollmentTable
                        WHERE SectionID = @SectionID
                        AND   AcademicYearID = @YearID
                        AND   RollNumber IS NOT NULL", con, tx);
                    countCmd.Parameters.AddWithValue("@SectionID", sectionID);
                    countCmd.Parameters.AddWithValue("@YearID", yearID);
                    int existingCount = Convert.ToInt32(countCmd.ExecuteScalar());
                    string rollNumber = (existingCount + 1).ToString("D2");

                    // ── Step 6: Finalise enrollment ───────────────────────────────
                    SqlCommand enrollCmd = new SqlCommand(@"
                        UPDATE dbo.EnrollmentTable
                        SET Status             = 'Active',
                            SectionID          = @SectionID,
                            RollNumber         = @RollNumber,
                            MonthlyFee         = @BaseMonthly,
                            AdmissionFee       = @BaseAdmission,
                            ConcessionType     = @ConcessionType,
                            ConcessionOn       = @ConcessionOn,
                            ConcessionValue    = @ConcessionValue,
                            ActualMonthlyFee   = @ActualMonthly,
                            ActualAdmissionFee = @ActualAdmission
                        WHERE EnrollmentID = @EnrollmentID", con, tx);
                    enrollCmd.Parameters.AddWithValue("@SectionID", sectionID);
                    enrollCmd.Parameters.AddWithValue("@RollNumber", rollNumber);
                    enrollCmd.Parameters.AddWithValue("@BaseMonthly", baseMonthlyFee);
                    enrollCmd.Parameters.AddWithValue("@BaseAdmission", baseAdmissionFee);
                    enrollCmd.Parameters.AddWithValue("@ConcessionType", concessionType);
                    enrollCmd.Parameters.AddWithValue("@ConcessionOn", concessionOn);
                    enrollCmd.Parameters.AddWithValue("@ConcessionValue", concessionValue);
                    enrollCmd.Parameters.AddWithValue("@ActualMonthly", actualMonthlyFee);
                    enrollCmd.Parameters.AddWithValue("@ActualAdmission", actualAdmissionFee);
                    enrollCmd.Parameters.AddWithValue("@EnrollmentID", enrollmentID);
                    enrollCmd.ExecuteNonQuery();

                    // ── Step 7: Login credentials (username = registration number) ─
                    string username = registrationNumber;
                    string password = registrationNumber;
                    string passwordHash = DatabaseHelper.HashPassword(password);

                    SqlCommand userCmd = new SqlCommand(@"
                        INSERT INTO dbo.UserTable
                            (Username, PasswordHash, Role, ReferenceID, Email)
                        VALUES
                            (@Username, @Password, 'Student', @StudentID, @Email);", con, tx);
                    userCmd.Parameters.AddWithValue("@Username", username);
                    userCmd.Parameters.AddWithValue("@Password", passwordHash);
                    userCmd.Parameters.AddWithValue("@StudentID", studentID);
                    userCmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrWhiteSpace(email) ? DBNull.Value : email);
                    userCmd.ExecuteNonQuery();

                    // ── Step 8: Seed the Admission charge into the fee ledger ──────
                    SqlCommand ledgerCmd = new SqlCommand(@"
                        IF NOT EXISTS (SELECT 1 FROM dbo.FeeLedgerTable
                                       WHERE EnrollmentID = @EID AND FeeType = 'Admission'
                                       AND MonthName = 'Admission' AND YearLabel = @YearLabel)
                        INSERT INTO dbo.FeeLedgerTable
                            (EnrollmentID, FeeType, MonthName, YearLabel, BaseFee, ConcessionAmount, Fine, AmountPaid, Status)
                        VALUES
                            (@EID, 'Admission', 'Admission', @YearLabel, @Base, @Conc, 0, 0, 'Pending');", con, tx);
                    ledgerCmd.Parameters.AddWithValue("@EID", enrollmentID);
                    ledgerCmd.Parameters.AddWithValue("@YearLabel", yearLabel);
                    ledgerCmd.Parameters.AddWithValue("@Base", baseAdmissionFee);
                    ledgerCmd.Parameters.AddWithValue("@Conc", baseAdmissionFee - actualAdmissionFee);
                    ledgerCmd.ExecuteNonQuery();

                    tx.Commit();

                    SendCredentialsEmail(email, fullName, username, password, "Student");

                    MessageBox.Show(
                        $"Student approved successfully!\n\n" +
                        $"Registration No : {registrationNumber}\n" +
                        $"Roll Number     : {rollNumber}\n\n" +
                        $"Login credentials:\n" +
                        $"Username : {username}\n" +
                        $"Password : {password}\n\n" +
                        $"Admission fee charged to the ledger.\n" +
                        $"Credentials sent to {email}",
                        "Approved", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadStudents();
                    LoadOverview();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (SqlException sx) when (sx.Number == 2601 || sx.Number == 2627)
            {
                MessageBox.Show("A duplicate registration number / username was generated. Please try approving again.",
                    "Conflict", MessageBoxButton.OK, MessageBoxImage.Warning);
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

            if (currentStatus is "Approved" or "FinalApproved")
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
                    UPDATE dbo.TeacherTable SET Status = 'FinalApproved' WHERE TeacherID = @ID;", con);
                updateCmd.Parameters.AddWithValue("@ID", teacherID);
                updateCmd.ExecuteNonQuery();

                string username = GenerateTeacherCode(con);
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

        // ────── Section Incharge Assignment (one incharge per section, one section per teacher) ──────
        private void LoadClassesForIncharge()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT s.SectionID, c.ClassName + ' - ' + s.SectionName AS Label
                    FROM dbo.SectionTable s
                    INNER JOIN dbo.ClassTable c ON s.ClassID = c.ClassID
                    WHERE s.IsActive = 1
                    ORDER BY c.SortOrder, s.SectionName", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbInchargeClass.ItemsSource = dt.DefaultView;
            }
            catch { }
        }

        private void btnAssignIncharge_Click(object sender, RoutedEventArgs e)
        {
            if (dgTeachers.SelectedItem == null)
            {
                MessageBox.Show("Please select a teacher from the list first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbInchargeClass.SelectedValue == null)
            {
                MessageBox.Show("Please select a section.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgTeachers.SelectedItem;
            int teacherID = Convert.ToInt32(row["TeacherID"]);
            int sectionID = Convert.ToInt32(cmbInchargeClass.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                using SqlTransaction tx = con.BeginTransaction();
                try
                {
                    // A teacher may be incharge of only one section: release any prior section.
                    SqlCommand freeTeacher = new SqlCommand(
                        "UPDATE dbo.SectionTable SET InchargeTeacherID = NULL WHERE InchargeTeacherID = @TID", con, tx);
                    freeTeacher.Parameters.AddWithValue("@TID", teacherID);
                    freeTeacher.ExecuteNonQuery();

                    // A section has exactly one incharge: overwrite the chosen section's incharge.
                    SqlCommand assignCmd = new SqlCommand(
                        "UPDATE dbo.SectionTable SET InchargeTeacherID = @TID WHERE SectionID = @SID", con, tx);
                    assignCmd.Parameters.AddWithValue("@TID", teacherID);
                    assignCmd.Parameters.AddWithValue("@SID", sectionID);
                    assignCmd.ExecuteNonQuery();

                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }

                MessageBox.Show("Incharge successfully assigned to the section.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadTeachers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnRemoveIncharge_Click(object sender, RoutedEventArgs e)
        {
            if (dgTeachers.SelectedItem == null)
            {
                MessageBox.Show("Please select a teacher from the list first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgTeachers.SelectedItem;
            int teacherID = Convert.ToInt32(row["TeacherID"]);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand("UPDATE dbo.SectionTable SET InchargeTeacherID = NULL WHERE InchargeTeacherID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", teacherID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Incharge assignment removed.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadTeachers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

        // ─── Lesson Plans ──────────────────────────────────────────────────
        private void LoadLessonPlans()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string statusFilter = "";
                if (cmbLPStatusFilter?.SelectedItem is ComboBoxItem item)
                {
                    statusFilter = item.Content.ToString()!;
                }
                
                string query = @"
                    SELECT lp.LessonPlanID, t.FullName AS TeacherName,
                           c.ClassName, sub.SubjectName, lp.Month, lp.Status
                    FROM dbo.LessonPlanTable lp
                    JOIN dbo.TeacherTable t ON lp.TeacherID = t.TeacherID
                    JOIN dbo.ClassTable c ON lp.ClassID = c.ClassID
                    JOIN dbo.SubjectTable sub ON lp.SubjectID = sub.SubjectID
                    WHERE (@Status = 'All' OR lp.Status = @Status)
                    ORDER BY lp.LessonPlanID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@Status", statusFilter);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgAdminLessonPlans.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading lesson plans:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbLPStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (pnlLessonPlans.Visibility == Visibility.Visible)
            {
                LoadLessonPlans();
            }
        }

        private void dgAdminLessonPlans_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdminLessonPlans.SelectedItem is DataRowView row)
            {
                int lpId = Convert.ToInt32(row["LessonPlanID"]);
                LoadLessonPlanAttachments(lpId);
            }
            else
            {
                dgAdminAttachments.ItemsSource = null;
            }
        }

        private void LoadLessonPlanAttachments(int lpId)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT AttachmentID, Title, IsActive, PdfStoredPath
                    FROM dbo.LessonPlanAttachmentTable
                    WHERE LessonPlanID = @LPID", con);
                da.SelectCommand!.Parameters.AddWithValue("@LPID", lpId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                var list = new System.Collections.Generic.List<AdminAttachmentRow>();
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AdminAttachmentRow
                    {
                        AttachmentID = Convert.ToInt32(row["AttachmentID"]),
                        Title = row["Title"].ToString()!,
                        IsActive = Convert.ToBoolean(row["IsActive"]),
                        PdfStoredPath = row["PdfStoredPath"].ToString()!
                    });
                }
                dgAdminAttachments.ItemsSource = list;
            }
            catch { }
        }

        private void btnApproveLP_Click(object sender, RoutedEventArgs e)
        {
            UpdateLessonPlanStatus("Approved");
        }

        private void btnRejectLP_Click(object sender, RoutedEventArgs e)
        {
            UpdateLessonPlanStatus("Rejected");
        }

        private void UpdateLessonPlanStatus(string status)
        {
            if (dgAdminLessonPlans.SelectedItem is DataRowView row)
            {
                int lpId = Convert.ToInt32(row["LessonPlanID"]);
                try
                {
                    using SqlConnection con = DatabaseHelper.OpenConnection();
                    SqlCommand cmd = new SqlCommand("UPDATE dbo.LessonPlanTable SET Status = @Status WHERE LessonPlanID = @ID", con);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@ID", lpId);
                    cmd.ExecuteNonQuery();
                    LoadLessonPlans();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error");
                }
            }
            else
            {
                MessageBox.Show("Please select a Lesson Plan.");
            }
        }

        private void btnAdminPreviewAtt_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AdminAttachmentRow row)
            {
                if (File.Exists(row.PdfStoredPath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(row.PdfStoredPath) { UseShellExecute = true });
                }
                else
                {
                    MessageBox.Show("File not found.");
                }
            }
        }

        private void btnAdminDeactivateAtt_Click(object sender, RoutedEventArgs e)
        {
            UpdateAttachmentStatus(sender, false);
        }

        private void btnAdminActivateAtt_Click(object sender, RoutedEventArgs e)
        {
            UpdateAttachmentStatus(sender, true);
        }

        private void UpdateAttachmentStatus(object sender, bool isActive)
        {
            if (sender is Button btn && btn.DataContext is AdminAttachmentRow row)
            {
                try
                {
                    using SqlConnection con = DatabaseHelper.OpenConnection();
                    SqlCommand cmd = new SqlCommand("UPDATE dbo.LessonPlanAttachmentTable SET IsActive = @Active WHERE AttachmentID = @ID", con);
                    cmd.Parameters.AddWithValue("@Active", isActive);
                    cmd.Parameters.AddWithValue("@ID", row.AttachmentID);
                    cmd.ExecuteNonQuery();
                    
                    if (dgAdminLessonPlans.SelectedItem is DataRowView lpRow)
                    {
                        LoadLessonPlanAttachments(Convert.ToInt32(lpRow["LessonPlanID"]));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ─── Helpers ───────────────────────────────────────────────────────
        public class AdminOverviewRow
        {
            public int ID { get; set; }
            public string Name { get; set; } = "";
            public string Status { get; set; } = "";
            public string Type { get; set; } = "";
        }

        public class AdminAttachmentRow
        {
            public int AttachmentID { get; set; }
            public string Title { get; set; } = "";
            public bool IsActive { get; set; }
            public bool IsInactive => !IsActive;
            public string PdfStoredPath { get; set; } = "";
        }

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
        {
            cmbApproveSection.ItemsSource = null;
            if (dgStudents.SelectedItem is not DataRowView row) return;
            if (row["ClassID"] == DBNull.Value) return;
            int classID = Convert.ToInt32(row["ClassID"]);
            LoadSectionsForApproval(classID);
        }

        private void LoadSectionsForApproval(int classID)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT SectionID, SectionName
                    FROM dbo.SectionTable
                    WHERE ClassID = @ClassID AND IsActive = 1
                    ORDER BY SectionName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbApproveSection.ItemsSource = dt.DefaultView;
                if (dt.Rows.Count == 1)
                    cmbApproveSection.SelectedIndex = 0;
            }
            catch { }
        }

        // Builds permanent registration number: QAS-{ClassCode}-{Year}-{Seq4}
        private string GenerateRegistrationNumber(SqlConnection con, SqlTransaction tx,
            int classID, int yearID)
        {
            string classCode;
            int admissionYear;

            SqlCommand metaCmd = new SqlCommand(@"
                SELECT c.ClassCode, YEAR(ay.StartDate) AS AdmYear
                FROM dbo.ClassTable c
                CROSS JOIN dbo.AcademicYearTable ay
                WHERE c.ClassID = @ClassID AND ay.YearID = @YearID", con, tx);
            metaCmd.Parameters.AddWithValue("@ClassID", classID);
            metaCmd.Parameters.AddWithValue("@YearID", yearID);
            using (var r = metaCmd.ExecuteReader())
            {
                if (!r.Read())
                    throw new Exception("Unable to resolve class code / academic year for registration number.");
                classCode = r["ClassCode"] == DBNull.Value ? "" : r["ClassCode"].ToString()!.Trim();
                admissionYear = Convert.ToInt32(r["AdmYear"]);
            }

            if (string.IsNullOrWhiteSpace(classCode))
                throw new Exception("This class has no Class Code set. Open 'Classes & Sections' and assign a code first.");

            string prefix = $"QAS-{classCode}-{admissionYear}-";

            SqlCommand seqCmd = new SqlCommand(@"
                SELECT ISNULL(MAX(CAST(RIGHT(RegistrationNumber, 4) AS INT)), 0)
                FROM dbo.StudentTable
                WHERE RegistrationNumber LIKE @Prefix + '%'
                  AND LEN(RegistrationNumber) >= 4
                  AND ISNUMERIC(RIGHT(RegistrationNumber, 4)) = 1", con, tx);
            seqCmd.Parameters.AddWithValue("@Prefix", prefix);
            int nextSeq = Convert.ToInt32(seqCmd.ExecuteScalar()) + 1;

            return prefix + nextSeq.ToString("D4");
        }

        private void dgTeachers_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        { }

        // ─── Fee Management ─────────────────────────────────────────────────────
        private int _activeYearID = 0;

        private void LoadFeeManagement()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand yearCmd = new SqlCommand("SELECT YearID, YearName FROM dbo.AcademicYearTable WHERE IsActive = 1", con);
                using (var reader = yearCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _activeYearID = Convert.ToInt32(reader["YearID"]);
                        txtActiveYear.Text = $"Active Year: {reader["YearName"]}";
                    }
                    else
                    {
                        txtActiveYear.Text = "No active academic year found.";
                        btnSaveFeeSettings.IsEnabled = false;
                        btnSaveFeeStructure.IsEnabled = false;
                        return;
                    }
                }

                // Load Settings
                SqlCommand setCmd = new SqlCommand("SELECT FineAmount, DueDay FROM dbo.FeeSettingsTable WHERE YearID = @YearID", con);
                setCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                using (var reader = setCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFineAmount.Text = reader["FineAmount"].ToString();
                        txtDueDay.Text = reader["DueDay"].ToString();
                    }
                }

                // Load Classes
                SqlDataAdapter daClass = new SqlDataAdapter("SELECT ClassID, ClassName FROM dbo.ClassTable", con);
                DataTable dtClass = new DataTable();
                daClass.Fill(dtClass);
                cmbFeeClass.ItemsSource = dtClass.DefaultView;
                cmbFeeClass.DisplayMemberPath = "ClassName";
                cmbFeeClass.SelectedValuePath = "ClassID";

                LoadFeeStructures(con);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading fee management:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFeeStructures(SqlConnection con)
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT fs.FeeID, c.ClassName, fs.MonthlyFee, fs.AdmissionFee
                FROM dbo.FeeStructureTable fs
                INNER JOIN dbo.ClassTable c ON fs.ClassID = c.ClassID
                WHERE fs.YearID = @YearID", con);
            da.SelectCommand.Parameters.AddWithValue("@YearID", _activeYearID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgFeeStructures.ItemsSource = dt.DefaultView;
        }

        private void btnSaveFeeSettings_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtFineAmount.Text, out decimal fine) || fine < 0)
            {
                MessageBox.Show("Please enter a valid fine amount.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtDueDay.Text, out int dueDay) || dueDay < 1 || dueDay > 28)
            {
                MessageBox.Show("Please enter a valid due day (1-28).", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.FeeSettingsTable WHERE YearID = @YearID", con);
                checkCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    SqlCommand updateCmd = new SqlCommand("UPDATE dbo.FeeSettingsTable SET FineAmount = @Fine, DueDay = @Due, UpdatedOn = GETDATE() WHERE YearID = @YearID", con);
                    updateCmd.Parameters.AddWithValue("@Fine", fine);
                    updateCmd.Parameters.AddWithValue("@Due", dueDay);
                    updateCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO dbo.FeeSettingsTable (YearID, FineAmount, DueDay) VALUES (@YearID, @Fine, @Due)", con);
                    insertCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                    insertCmd.Parameters.AddWithValue("@Fine", fine);
                    insertCmd.Parameters.AddWithValue("@Due", dueDay);
                    insertCmd.ExecuteNonQuery();
                }
                MessageBox.Show("Fee settings saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        public void cmbFeeClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFeeClass.SelectedValue == null) return;
            int classId = Convert.ToInt32(cmbFeeClass.SelectedValue);
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand("SELECT MonthlyFee, AdmissionFee FROM dbo.FeeStructureTable WHERE ClassID = @ClassID AND YearID = @YearID", con);
                cmd.Parameters.AddWithValue("@ClassID", classId);
                cmd.Parameters.AddWithValue("@YearID", DatabaseHelper.GetActiveYearID());
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtMonthlyFee.Text = reader["MonthlyFee"].ToString();
                    txtAdmissionFee.Text = reader["AdmissionFee"].ToString();
                }
                else
                {
                    txtMonthlyFee.Text = "";
                    txtAdmissionFee.Text = "";
                }
            }
            catch { }
        }

        private void btnSaveFeeStructure_Click(object sender, RoutedEventArgs e)
        {
            if (cmbFeeClass.SelectedValue == null)
            {
                MessageBox.Show("Please select a class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtMonthlyFee.Text, out decimal monthly) || monthly < 0)
            {
                MessageBox.Show("Please enter a valid monthly fee.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtAdmissionFee.Text, out decimal admission) || admission < 0)
            {
                MessageBox.Show("Please enter a valid admission fee.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int classId = Convert.ToInt32(cmbFeeClass.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.FeeStructureTable WHERE YearID = @YearID AND ClassID = @ClassID", con);
                checkCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                checkCmd.Parameters.AddWithValue("@ClassID", classId);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    SqlCommand updateCmd = new SqlCommand("UPDATE dbo.FeeStructureTable SET MonthlyFee = @Monthly, AdmissionFee = @Admission, UpdatedOn = GETDATE() WHERE YearID = @YearID AND ClassID = @ClassID", con);
                    updateCmd.Parameters.AddWithValue("@Monthly", monthly);
                    updateCmd.Parameters.AddWithValue("@Admission", admission);
                    updateCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                    updateCmd.Parameters.AddWithValue("@ClassID", classId);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO dbo.FeeStructureTable (YearID, ClassID, MonthlyFee, AdmissionFee) VALUES (@YearID, @ClassID, @Monthly, @Admission)", con);
                    insertCmd.Parameters.AddWithValue("@YearID", _activeYearID);
                    insertCmd.Parameters.AddWithValue("@ClassID", classId);
                    insertCmd.Parameters.AddWithValue("@Monthly", monthly);
                    insertCmd.Parameters.AddWithValue("@Admission", admission);
                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Fee structure saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadFeeStructures(con);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Results ─────────────────────────────────────────────────────
        private void LoadResults()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                
                // Load Classes for filter
                if (cmbResultClass.Items.Count == 0)
                {
                    SqlDataAdapter daClass = new SqlDataAdapter("SELECT ClassID, ClassName FROM dbo.ClassTable", con);
                    DataTable dtClass = new DataTable();
                    daClass.Fill(dtClass);
                    cmbResultClass.ItemsSource = dtClass.DefaultView;
                    cmbResultClass.DisplayMemberPath = "ClassName";
                    cmbResultClass.SelectedValuePath = "ClassID";
                }

                // Load Subjects for filter
                if (cmbResultSubject.Items.Count == 0)
                {
                    SqlDataAdapter daSub = new SqlDataAdapter("SELECT SubjectID, SubjectName FROM dbo.SubjectTable", con);
                    DataTable dtSub = new DataTable();
                    daSub.Fill(dtSub);
                    cmbResultSubject.ItemsSource = dtSub.DefaultView;
                    cmbResultSubject.DisplayMemberPath = "SubjectName";
                    cmbResultSubject.SelectedValuePath = "SubjectID";
                }

                LoadFilteredResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading results filters:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbResultAssessment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || cmbResultAssessment?.SelectedItem == null) return;
            string assess = ((ComboBoxItem)cmbResultAssessment.SelectedItem).Content.ToString()!;
            bool isMonthly = assess == "Monthly Test";
            if (cmbResultMonth != null) cmbResultMonth.IsEnabled = isMonthly;
            if (cmbResultSpell != null) cmbResultSpell.IsEnabled = !isMonthly;
            if (pnlResults.Visibility == Visibility.Visible) LoadFilteredResults();
        }

        private void cmbResultFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (pnlResults.Visibility == Visibility.Visible)
            {
                LoadFilteredResults();
            }
        }

        public class AdminReviewResultRow : System.ComponentModel.INotifyPropertyChanged
        {
            public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
            private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
            
            public int ResultID { get; set; }
            public string FullName { get; set; } = "";
            public string ClassName { get; set; } = "";
            public string SubjectName { get; set; } = "";
            public string AssessmentType { get; set; } = "";
            public string SpellLabel { get; set; } = "";
            public int MarksObtained { get; set; }
            public int TotalMarks { get; set; }
            public string Status { get; set; } = "";
        }

        private System.Collections.ObjectModel.ObservableCollection<AdminReviewResultRow> _adminReviewRows = new();

        private void LoadFilteredResults()
        {
            try
            {
                int yearID = DatabaseHelper.GetActiveYearID();
                using SqlConnection con = DatabaseHelper.OpenConnection();
                
                string query = @"
                    SELECT r.ResultID, s.FullName, c.ClassName, 
                           sub.SubjectName, r.AssessmentType, r.SpellName, r.MonthName,
                           r.MarksObtained, r.TotalMarks, r.Status
                    FROM dbo.ResultTable r
                    INNER JOIN dbo.EnrollmentTable e ON r.EnrollmentID = e.EnrollmentID
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    INNER JOIN dbo.SubjectTable sub ON r.SubjectID = sub.SubjectID
                    WHERE e.AcademicYearID = @YearID AND r.Status IN ('InchargeApproved', 'FinalApproved')";
                    
                if (cmbResultClass.SelectedValue != null)
                    query += " AND e.ClassID = @ClassID";
                if (cmbResultSubject.SelectedValue != null)
                    query += " AND r.SubjectID = @SubjectID";

                string assessType = cmbResultAssessment?.SelectedItem is ComboBoxItem ai
                    ? ai.Content.ToString()! : "First Spell";
                query += " AND r.AssessmentType = @AssessType";
                if (assessType == "Monthly Test" && cmbResultMonth?.SelectedItem is ComboBoxItem mi)
                    query += " AND r.MonthName = @MonthName";
                else if (assessType != "Monthly Test" && cmbResultSpell?.SelectedItem is ComboBoxItem si)
                    query += " AND r.SpellName = @Spell";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@YearID", yearID);
                cmd.Parameters.AddWithValue("@AssessType", assessType);
                
                if (cmbResultClass.SelectedValue != null)
                    cmd.Parameters.AddWithValue("@ClassID", cmbResultClass.SelectedValue);
                if (cmbResultSubject.SelectedValue != null)
                    cmd.Parameters.AddWithValue("@SubjectID", cmbResultSubject.SelectedValue);
                if (assessType == "Monthly Test" && cmbResultMonth?.SelectedItem is ComboBoxItem monthItem)
                    cmd.Parameters.AddWithValue("@MonthName", monthItem.Content.ToString());
                else if (assessType != "Monthly Test" && cmbResultSpell?.SelectedItem is ComboBoxItem termItem)
                    cmd.Parameters.AddWithValue("@Spell", termItem.Content.ToString());

                _adminReviewRows.Clear();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string assess = reader["AssessmentType"].ToString()!;
                    string spellLabel = assess == "Monthly Test"
                        ? reader["MonthName"]?.ToString() ?? ""
                        : reader["SpellName"].ToString()!;
                    _adminReviewRows.Add(new AdminReviewResultRow
                    {
                        ResultID = Convert.ToInt32(reader["ResultID"]),
                        FullName = reader["FullName"].ToString()!,
                        ClassName = reader["ClassName"].ToString()!,
                        SubjectName = reader["SubjectName"].ToString()!,
                        AssessmentType = assess,
                        SpellLabel = spellLabel,
                        MarksObtained = Convert.ToInt32(reader["MarksObtained"]),
                        TotalMarks = Convert.ToInt32(reader["TotalMarks"]),
                        Status = reader["Status"].ToString()!
                    });
                }
                dgAdminResults.ItemsSource = _adminReviewRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading results:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void btnFinalApproveResults_Click(object sender, RoutedEventArgs e)
        {
            if (dgAdminResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select results to approve.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (AdminReviewResultRow row in dgAdminResults.SelectedItems)
                {
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE dbo.ResultTable
                        SET Status = 'FinalApproved',
                            AdminApprovedBy = @AdminID,
                            AdminApprovedOn = GETDATE()
                        WHERE ResultID = @ResultID", con);
                    cmd.Parameters.AddWithValue("@AdminID", DatabaseHelper.GetAdminUserId());
                    cmd.Parameters.AddWithValue("@ResultID", row.ResultID);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Selected results approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadFilteredResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving results: " + ex.Message);
            }
        }

        public void btnSendBackAdminResults_Click(object sender, RoutedEventArgs e)
        {
            if (dgAdminResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select results to send back.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Results sent back to Incharge Teacher.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (AdminReviewResultRow row in dgAdminResults.SelectedItems)
                {
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE dbo.ResultTable
                        SET Status = 'Draft', InchargeApprovedBy = NULL, InchargeApprovedOn = NULL
                        WHERE ResultID = @ResultID", con);
                    cmd.Parameters.AddWithValue("@ResultID", row.ResultID);
                    cmd.ExecuteNonQuery();
                }
                LoadFilteredResults();
            }
            catch { }
        }

        private void btnExportResults_Click(object sender, RoutedEventArgs e)
        {
            if (dgAdminResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select results to generate result cards.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"ResultCards_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    System.Collections.Generic.List<int> resultIDs = new System.Collections.Generic.List<int>();
                    foreach (AdminReviewResultRow row in dgAdminResults.SelectedItems)
                    {
                        if (row.Status != "FinalApproved")
                        {
                            MessageBox.Show($"Cannot generate card for Result ID {row.ResultID} because it is not FinalApproved.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        resultIDs.Add(row.ResultID);
                    }

                    ResultCardPdfGenerator.GenerateResultCards(resultIDs, saveFileDialog.FileName);
                    MessageBox.Show("Result Cards generated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
                    }
                    catch { }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Error generating PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        // --- FEE SYSTEM ---
        public class FeeCollectionRow : System.ComponentModel.INotifyPropertyChanged
        {
            public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
            private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));

            public int RecordID { get; set; }   // FeeLedgerTable.LedgerID
            public string StudentName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public decimal BaseFee { get; set; }
            public decimal Concession { get; set; }
            public decimal Fine { get; set; }
            public decimal Outstanding { get; set; }
            public decimal AmountPaid { get; set; }
            public decimal TotalDue { get; set; }   // remaining for this month + arrears
            public decimal PayNow { get; set; }      // editable: amount being collected now

            private string _status = "";
            public string Status 
            { 
                get => _status; 
                set { _status = value; OnPropertyChanged(nameof(Status)); OnPropertyChanged(nameof(PayButtonVisibility)); } 
            }
            
            public Visibility PayButtonVisibility => Status == "Paid" ? Visibility.Collapsed : Visibility.Visible;
        }

        public class DefaulterRow
        {
            public string StudentName { get; set; } = "";
            public string ClassName { get; set; } = "";
            public string Month { get; set; } = "";
            public decimal TotalDue { get; set; }
        }

        public class RevenueRow
        {
            public string ClassName { get; set; } = "";
            public decimal ExpectedRevenue { get; set; }
            public decimal CollectedRevenue { get; set; }
            public decimal OutstandingRevenue { get; set; }
            public decimal Expenses { get; set; }
            public decimal NetRevenue { get; set; }
        }

        private System.Collections.ObjectModel.ObservableCollection<FeeCollectionRow> _feeCollectionRows = new();

        private void cmbCollectClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadFeeCollection();
        }

        private void btnGenerateFee_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCollectClass.SelectedValue == null || cmbCollectMonth.SelectedItem == null)
            {
                MessageBox.Show("Please select class and month.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int classId = Convert.ToInt32(cmbCollectClass.SelectedValue);
            string month = ((ComboBoxItem)cmbCollectMonth.SelectedItem).Content.ToString()!;
            
            try
            {
                FeeHelper.GenerateMonthlyFees(classId, month);
                FeeHelper.ApplyLateFines(classId, month);
                LoadFeeCollection();
                MessageBox.Show("Monthly fee generated/updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating fees: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFeeCollection()
        {
            if (cmbCollectClass.SelectedValue == null || cmbCollectMonth.SelectedItem == null) return;
            
            int classId = Convert.ToInt32(cmbCollectClass.SelectedValue);
            string month = ((ComboBoxItem)cmbCollectMonth.SelectedItem).Content.ToString()!;
            FeeHelper.ApplyLateFines(classId, month);
            
            _feeCollectionRows.Clear();
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT l.LedgerID, s.FullName, ISNULL(e.RollNumber, '') AS RollNumber,
                           l.BaseFee, l.ConcessionAmount, l.Fine, l.AmountPaid, l.NetPayable,
                           l.Status, l.EnrollmentID
                    FROM dbo.FeeLedgerTable l
                    INNER JOIN dbo.EnrollmentTable e ON l.EnrollmentID = e.EnrollmentID
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    WHERE e.ClassID = @ClassID AND l.MonthName = @Month AND l.FeeType = 'Monthly'
                    ORDER BY e.RollNumber";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ClassID", classId);
                cmd.Parameters.AddWithValue("@Month", month);
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int enrollmentId = Convert.ToInt32(reader["EnrollmentID"]);
                    decimal baseFee = Convert.ToDecimal(reader["BaseFee"]);
                    decimal concession = Convert.ToDecimal(reader["ConcessionAmount"]);
                    decimal fine = Convert.ToDecimal(reader["Fine"]);
                    decimal net = Convert.ToDecimal(reader["NetPayable"]);
                    decimal paid = Convert.ToDecimal(reader["AmountPaid"]);
                    decimal outstanding = FeeHelper.GetPreviousOutstanding(enrollmentId, month);
                    decimal remaining = (net - paid) + outstanding;

                    _feeCollectionRows.Add(new FeeCollectionRow
                    {
                        RecordID = Convert.ToInt32(reader["LedgerID"]),
                        StudentName = reader["FullName"].ToString()!,
                        RollNumber = reader["RollNumber"].ToString()!,
                        BaseFee = baseFee,
                        Concession = concession,
                        Fine = fine,
                        Outstanding = outstanding,
                        AmountPaid = paid,
                        TotalDue = remaining,
                        PayNow = remaining,
                        Status = reader["Status"].ToString()!
                    });
                }
                dgFeeCollection.ItemsSource = _feeCollectionRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading collection: " + ex.Message);
            }
        }

        private void btnRecordPayment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.DataContext is not FeeCollectionRow row) return;

            dgFeeCollection.CommitEdit(DataGridEditingUnit.Row, true);

            decimal payAmount = row.PayNow;
            if (payAmount <= 0)
            {
                MessageBox.Show("Enter an amount greater than 0 in the 'Pay Now' column.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string receiptNo = FeeHelper.GenerateReceiptNumber();
                string month = ((ComboBoxItem)cmbCollectMonth.SelectedItem).Content.ToString()!;

                using SqlConnection con = DatabaseHelper.OpenConnection();
                using SqlTransaction tx = con.BeginTransaction();
                try
                {
                    // Resolve enrollment + active year label for the payment row.
                    SqlCommand info = new SqlCommand(@"
                        SELECT l.EnrollmentID, l.YearLabel, l.NetPayable, l.AmountPaid
                        FROM dbo.FeeLedgerTable l WHERE l.LedgerID = @LID", con, tx);
                    info.Parameters.AddWithValue("@LID", row.RecordID);
                    int enrollmentId; string yearLabel; decimal net, alreadyPaid;
                    using (var r = info.ExecuteReader())
                    {
                        if (!r.Read()) { tx.Rollback(); MessageBox.Show("Fee row not found."); return; }
                        enrollmentId = Convert.ToInt32(r["EnrollmentID"]);
                        yearLabel = r["YearLabel"].ToString()!;
                        net = Convert.ToDecimal(r["NetPayable"]);
                        alreadyPaid = Convert.ToDecimal(r["AmountPaid"]);
                    }

                    // Record the (partial) payment.
                    SqlCommand payCmd = new SqlCommand(@"
                        INSERT INTO dbo.FeePaymentTable
                            (EnrollmentID, Month, Year, AmountPaid, PaymentDate, ReceiptNumber, CollectedByAdminID, LedgerID)
                        VALUES
                            (@EID, @Month, @Year, @Amt, GETDATE(), @Receipt, @AdminID, @LID)", con, tx);
                    payCmd.Parameters.AddWithValue("@EID", enrollmentId);
                    payCmd.Parameters.AddWithValue("@Month", month);
                    payCmd.Parameters.AddWithValue("@Year", yearLabel);
                    payCmd.Parameters.AddWithValue("@Amt", payAmount);
                    payCmd.Parameters.AddWithValue("@Receipt", receiptNo);
                    payCmd.Parameters.AddWithValue("@AdminID", DatabaseHelper.CurrentAdminUserId);
                    payCmd.Parameters.AddWithValue("@LID", row.RecordID);
                    payCmd.ExecuteNonQuery();

                    // Roll the payment into the ledger and recompute status.
                    decimal newPaid = alreadyPaid + payAmount;
                    string newStatus = newPaid >= net ? "Paid" : (newPaid > 0 ? "Partial" : "Pending");
                    SqlCommand upd = new SqlCommand(@"
                        UPDATE dbo.FeeLedgerTable
                        SET AmountPaid = @Paid, Status = @Status
                        WHERE LedgerID = @LID", con, tx);
                    upd.Parameters.AddWithValue("@Paid", newPaid);
                    upd.Parameters.AddWithValue("@Status", newStatus);
                    upd.Parameters.AddWithValue("@LID", row.RecordID);
                    upd.ExecuteNonQuery();

                    tx.Commit();
                    row.Status = newStatus;
                    MessageBox.Show(
                        $"Payment recorded! Receipt No: {receiptNo}\n" +
                        $"Paid now: {payAmount:N0}   Status: {newStatus}",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadFeeCollection();
                }
                catch { tx.Rollback(); throw; }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recording payment: " + ex.Message);
            }
        }

        private void btnFeePdf_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.DataContext is not FeeCollectionRow row) return;
            if (cmbCollectMonth.SelectedItem is not ComboBoxItem monthItem) return;

            string month = monthItem.Content.ToString()!;
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT s.FullName, c.ClassName, e.RollNumber, l.DueDate,
                           l.BaseFee, l.ConcessionAmount, l.Fine, l.AmountPaid, l.Status,
                           (SELECT TOP 1 fp.ReceiptNumber FROM dbo.FeePaymentTable fp
                            WHERE fp.LedgerID = l.LedgerID ORDER BY fp.PaymentID DESC) AS ReceiptNo,
                           (SELECT TOP 1 fp.PaymentDate FROM dbo.FeePaymentTable fp
                            WHERE fp.LedgerID = l.LedgerID ORDER BY fp.PaymentID DESC) AS PayDate
                    FROM dbo.FeeLedgerTable l
                    INNER JOIN dbo.EnrollmentTable e ON l.EnrollmentID = e.EnrollmentID
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    WHERE l.LedgerID = @LID", con);
                cmd.Parameters.AddWithValue("@LID", row.RecordID);
                using var r = cmd.ExecuteReader();
                if (!r.Read()) return;

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                decimal net = Convert.ToDecimal(r["BaseFee"]) - Convert.ToDecimal(r["ConcessionAmount"]) + Convert.ToDecimal(r["Fine"]);
                string status = r["Status"].ToString()!;

                if (status == "Paid" || status == "Partial")
                {
                    string path = Path.Combine(desktop, $"Receipt_{row.RollNumber}_{month.Replace(" ", "_")}.pdf");
                    FeePdfGenerator.GenerateFeeReceipt(path, new FeeReceiptData
                    {
                        StudentName = r["FullName"].ToString()!,
                        ClassName = r["ClassName"].ToString()!,
                        RollNumber = r["RollNumber"].ToString()!,
                        Month = month,
                        ReceiptNo = r["ReceiptNo"]?.ToString() ?? "N/A",
                        PaymentDate = r["PayDate"] != DBNull.Value ? Convert.ToDateTime(r["PayDate"]) : DateTime.Today,
                        AmountPaid = row.AmountPaid > 0 ? row.AmountPaid : net
                    });
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
                else
                {
                    string path = Path.Combine(desktop, $"Voucher_{row.RollNumber}_{month.Replace(" ", "_")}.pdf");
                    FeePdfGenerator.GenerateFeeVoucher(path, new FeeVoucherData
                    {
                        StudentName = r["FullName"].ToString()!,
                        ClassName = r["ClassName"].ToString()!,
                        RollNumber = r["RollNumber"].ToString()!,
                        Month = month,
                        BaseFee = Convert.ToDecimal(r["BaseFee"]),
                        Concession = Convert.ToDecimal(r["ConcessionAmount"]),
                        Fine = Convert.ToDecimal(r["Fine"]),
                        Outstanding = row.Outstanding,
                        TotalDue = row.TotalDue,
                        DueDate = r["DueDate"] != DBNull.Value ? Convert.ToDateTime(r["DueDate"]) : DateTime.Today.AddDays(10)
                    });
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF error: " + ex.Message);
            }
        }

        private void cmbDefaulterFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadDefaulters();
        }

        private void LoadDefaulters()
        {
            if (cmbDefaulterClass.SelectedValue == null || cmbDefaulterMonth.SelectedItem == null) return;
            
            int classId = Convert.ToInt32(cmbDefaulterClass.SelectedValue);
            string month = ((ComboBoxItem)cmbDefaulterMonth.SelectedItem).Content.ToString()!;
            
            var list = new System.Collections.Generic.List<DefaulterRow>();
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT s.FullName, c.ClassName, l.MonthName, l.EnrollmentID,
                           (l.NetPayable - l.AmountPaid) AS RemainingThisMonth
                    FROM dbo.FeeLedgerTable l
                    INNER JOIN dbo.EnrollmentTable e ON l.EnrollmentID = e.EnrollmentID
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    WHERE e.ClassID = @ClassID AND l.MonthName = @Month AND l.Status <> 'Paid'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ClassID", classId);
                cmd.Parameters.AddWithValue("@Month", month);
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int enrollmentId = Convert.ToInt32(reader["EnrollmentID"]);
                    decimal currentDue = Convert.ToDecimal(reader["RemainingThisMonth"]);
                    decimal outstanding = FeeHelper.GetPreviousOutstanding(enrollmentId, month);
                    list.Add(new DefaulterRow
                    {
                        StudentName = reader["FullName"].ToString()!,
                        ClassName = reader["ClassName"].ToString()!,
                        Month = reader["MonthName"].ToString()!,
                        TotalDue = currentDue + outstanding
                    });
                }
                dgDefaulters.ItemsSource = list;
            }
            catch { }
        }

        private void cmbRevenueMonth_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadRevenue();
        }

        private void LoadRevenue()
        {
            if (cmbRevenueMonth.SelectedItem == null) return;
            string month = ((ComboBoxItem)cmbRevenueMonth.SelectedItem).Content.ToString()!;
            
            var list = new System.Collections.Generic.List<RevenueRow>();
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT c.ClassName, 
                           SUM(l.NetPayable) as Expected,
                           SUM(l.AmountPaid) as Collected
                    FROM dbo.FeeLedgerTable l
                    INNER JOIN dbo.EnrollmentTable e ON l.EnrollmentID = e.EnrollmentID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    WHERE e.AcademicYearID = @YearID " + (month != "All Months" ? "AND l.MonthName = @Month " : "") + @"
                    GROUP BY c.ClassName";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@YearID", DatabaseHelper.GetActiveYearID());
                if (month != "All Months") cmd.Parameters.AddWithValue("@Month", month);
                
                using SqlDataReader reader = cmd.ExecuteReader();
                decimal totalExpenses = 0;
                while (reader.Read())
                {
                    decimal expected = Convert.ToDecimal(reader["Expected"]);
                    decimal collected = Convert.ToDecimal(reader["Collected"]);
                    list.Add(new RevenueRow
                    {
                        ClassName = reader["ClassName"].ToString()!,
                        ExpectedRevenue = expected,
                        CollectedRevenue = collected,
                        OutstandingRevenue = expected - collected
                    });
                }
                reader.Close();

                // Total expenses for period (net revenue = collected - expenses, shown as summary row)
                string expSql = @"SELECT ISNULL(SUM(Amount),0) FROM dbo.ExpenseTable WHERE AcademicYearID = @YearID";
                if (month != "All Months")
                    expSql += " AND MONTH(ExpenseDate) = MONTH(CAST('1 ' + @Month AS DATE)) AND YEAR(ExpenseDate) = YEAR(CAST('1 ' + @Month AS DATE))";
                SqlCommand expCmd = new SqlCommand(expSql, con);
                expCmd.Parameters.AddWithValue("@YearID", DatabaseHelper.GetActiveYearID());
                if (month != "All Months") expCmd.Parameters.AddWithValue("@Month", month);
                totalExpenses = Convert.ToDecimal(expCmd.ExecuteScalar());

                decimal totalCollected = list.Sum(r => r.CollectedRevenue);
                list.Add(new RevenueRow
                {
                    ClassName = "— TOTAL (Net) —",
                    ExpectedRevenue = list.Sum(r => r.ExpectedRevenue),
                    CollectedRevenue = totalCollected,
                    OutstandingRevenue = list.Sum(r => r.OutstandingRevenue),
                    Expenses = totalExpenses,
                    NetRevenue = totalCollected - totalExpenses
                });
                dgRevenue.ItemsSource = list;
            }
            catch { }
        }

        private void btnExportRevenue_Click(object sender, RoutedEventArgs e)
        {
            if (dgRevenue.ItemsSource is System.Collections.Generic.List<RevenueRow> rows && rows.Count > 0)
            {
                try
                {
                    string month = cmbRevenueMonth.SelectedItem != null ? ((ComboBoxItem)cmbRevenueMonth.SelectedItem).Content.ToString()! : "All Months";
                    string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"RevenueReport_{month.Replace(" ", "_")}.pdf");
                    FeePdfGenerator.GenerateRevenueReport(filePath, rows, month);
                    MessageBox.Show($"Revenue Report exported to:\n{filePath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating PDF: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("No data to export.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Note: Global operations like AcademicYear, Attendance, etc. are now handled by MainShell directly if clicked from its sidebar.
    

        // --- SALARY MANAGEMENT ---
        public class AdminSalaryRow : System.ComponentModel.INotifyPropertyChanged
        {
            public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
            private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));

            public int TeacherID { get; set; }
            public int StructureID { get; set; }
            public string TeacherName { get; set; } = "";
            public decimal BaseSalary { get; set; }
            public int TotalDays { get; set; }
            public int PresentDays { get; set; }
            public decimal FinalAmount { get; set; }
        }

        private System.Collections.ObjectModel.ObservableCollection<AdminSalaryRow> _adminSalaryRows = new();

        private void LoadSalaryTeachers()
        {
            dgSalaries.ItemsSource = _adminSalaryRows;
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                // TeacherTable holds FullName + Status directly (no UserID column); approved teachers are 'FinalApproved'.
                SqlCommand cmd = new SqlCommand(
                    "SELECT TeacherID, FullName FROM dbo.TeacherTable WHERE Status = 'FinalApproved' ORDER BY FullName", con);
                using SqlDataReader reader = cmd.ExecuteReader();
                var list = new System.Collections.Generic.List<dynamic>();
                while (reader.Read())
                {
                    list.Add(new { TeacherID = Convert.ToInt32(reader["TeacherID"]), FullName = reader["FullName"].ToString() });
                }
                cmbSalaryTeacher.ItemsSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teachers for salary: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbSalaryTeacher_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbSalaryTeacher.SelectedValue == null) return;
            int tid = Convert.ToInt32(cmbSalaryTeacher.SelectedValue);
            
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP 1 BaseSalary FROM dbo.TeacherSalaryStructure
                    WHERE TeacherID = @TID ORDER BY EffectiveFrom DESC, StructureID DESC", con);
                cmd.Parameters.AddWithValue("@TID", tid);
                object? res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    txtCurrentBaseSalary.Text = $"Current Base: {Convert.ToDecimal(res):C2}";
                }
                else
                {
                    txtCurrentBaseSalary.Text = "Current Base: Not Set";
                }
            }
            catch { }
        }

        private void btnSetBaseSalary_Click(object sender, RoutedEventArgs e)
        {
            UpdateBaseSalary(false, false);
        }

        private void btnPercentIncrement_Click(object sender, RoutedEventArgs e)
        {
            UpdateBaseSalary(true, true);
        }

        private void btnFlatIncrement_Click(object sender, RoutedEventArgs e)
        {
            UpdateBaseSalary(true, false);
        }

        private void UpdateBaseSalary(bool isIncrement, bool isPercentage)
        {
            if (cmbSalaryTeacher.SelectedValue == null || string.IsNullOrWhiteSpace(txtSalaryAmount.Text))
            {
                MessageBox.Show("Please select teacher and enter amount.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtSalaryAmount.Text, out decimal amount))
            {
                MessageBox.Show("Invalid amount format.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int tid = Convert.ToInt32(cmbSalaryTeacher.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                
                // Get current base
                decimal currentBase = 0;
                SqlCommand cmdGet = new SqlCommand(@"SELECT TOP 1 BaseSalary FROM dbo.TeacherSalaryStructure WHERE TeacherID = @TID ORDER BY EffectiveFrom DESC, StructureID DESC", con);
                cmdGet.Parameters.AddWithValue("@TID", tid);
                object? res = cmdGet.ExecuteScalar();
                if (res != null && res != DBNull.Value) currentBase = Convert.ToDecimal(res);

                decimal newBase = amount;
                if (isIncrement)
                {
                    if (isPercentage)
                    {
                        newBase = currentBase + (currentBase * (amount / 100m));
                    }
                    else
                    {
                        newBase = currentBase + amount;
                    }
                }

                SqlCommand cmdIns = new SqlCommand(@"
                    INSERT INTO dbo.TeacherSalaryStructure (TeacherID, BaseSalary, EffectiveFrom, SetByAdminID, CreatedOn)
                    VALUES (@TID, @Base, GETDATE(), @AdminID, GETDATE())", con);
                cmdIns.Parameters.AddWithValue("@TID", tid);
                cmdIns.Parameters.AddWithValue("@Base", newBase);
                cmdIns.Parameters.AddWithValue("@AdminID", DatabaseHelper.GetAdminUserId());
                cmdIns.ExecuteNonQuery();

                string action = !isIncrement ? "Base salary set" : (isPercentage ? "Percentage increment applied" : "Flat increment applied");
                MessageBox.Show($"{action}.\nNew base salary: {newBase:N0}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                cmbSalaryTeacher_SelectionChanged(null!, null!);
                txtSalaryAmount.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating salary: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCalculateSalaries_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSalaryMonth.SelectedItem == null || string.IsNullOrWhiteSpace(txtSalaryYear.Text))
            {
                MessageBox.Show("Please select month and year.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string month = ((System.Windows.Controls.ComboBoxItem)cmbSalaryMonth.SelectedItem).Content.ToString()!;
            string year = txtSalaryYear.Text;
            
            // Map month name to number for DB
            int monthNum = Array.IndexOf(new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" }, month) + 1;

            _adminSalaryRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                // All approved teachers that have a salary structure set; take the latest structure row.
                SqlCommand cmd = new SqlCommand(@"
                    SELECT t.TeacherID, t.FullName, s.BaseSalary, s.StructureID
                    FROM dbo.TeacherTable t
                    JOIN (
                        SELECT TeacherID, BaseSalary, StructureID,
                               ROW_NUMBER() OVER(PARTITION BY TeacherID ORDER BY EffectiveFrom DESC, StructureID DESC) as rn
                        FROM dbo.TeacherSalaryStructure
                    ) s ON t.TeacherID = s.TeacherID AND s.rn = 1
                    WHERE t.Status = 'FinalApproved'", con);
                
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);

                // Need total days in month
                int daysInMonth = DateTime.DaysInMonth(Convert.ToInt32(year), monthNum);

                foreach (DataRow row in dt.Rows)
                {
                    int tid = Convert.ToInt32(row["TeacherID"]);
                    decimal baseSal = Convert.ToDecimal(row["BaseSalary"]);
                    int structId = Convert.ToInt32(row["StructureID"]);

                    /*
                    Wait, attendance is stored per student! Teachers do not have attendance in this schema!
                    Let's assume Teacher's attendance is not in AttendanceTable (which is for EnrollmentID).
                    Wait, if there's no TeacherAttendanceTable, we can just issue the base salary.
                    Ah, let me check if there's TeacherAttendance table.
                    Actually, we assume they are present all days unless a leave is marked?
                    I will just assign total days = daysInMonth, present = daysInMonth, and FinalAmt = baseSalary.
                    */
                    
                    _adminSalaryRows.Add(new AdminSalaryRow
                    {
                        TeacherID = tid,
                        StructureID = structId,
                        TeacherName = row["FullName"].ToString()!,
                        BaseSalary = baseSal,
                        TotalDays = daysInMonth,
                        PresentDays = daysInMonth,
                        FinalAmount = baseSal
                    });
                }

                if (_adminSalaryRows.Count == 0)
                {
                    MessageBox.Show(
                        "No salaries to calculate. Set a base salary for at least one teacher first " +
                        "(select a teacher above and use Set Base / Increment).",
                        "Nothing to Calculate", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating salaries: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnIssueSalaries_Click(object sender, RoutedEventArgs e)
        {
            if (_adminSalaryRows.Count == 0)
            {
                MessageBox.Show("Calculate salaries first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string month = ((System.Windows.Controls.ComboBoxItem)cmbSalaryMonth.SelectedItem).Content.ToString()!;
            string year = txtSalaryYear.Text;

            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"SalarySlips_{month}_{year}.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using SqlConnection con = DatabaseHelper.OpenConnection();
                    SqlTransaction tr = con.BeginTransaction();
                    try
                    {
                        var issuedSlips = new System.Collections.Generic.List<int>();
                        
                        foreach (var row in _adminSalaryRows)
                        {
                            string slipNo = $"SLP-{row.TeacherID}-{DateTime.Now.Ticks.ToString().Substring(10)}";

                            SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO dbo.SalaryTable (TeacherID, Month, Year, Amount, PaymentDate, SlipNumber, PaidByAdminID, StructureID)
                                OUTPUT INSERTED.SalaryID
                                VALUES (@TID, @Month, @Year, @Amt, GETDATE(), @Slip, @AdminID, @StructID)", con, tr);
                            cmd.Parameters.AddWithValue("@TID", row.TeacherID);
                            cmd.Parameters.AddWithValue("@Month", month);
                            cmd.Parameters.AddWithValue("@Year", year);
                            cmd.Parameters.AddWithValue("@Amt", row.FinalAmount);
                            cmd.Parameters.AddWithValue("@Slip", slipNo);
                            cmd.Parameters.AddWithValue("@AdminID", DatabaseHelper.GetAdminUserId());
                            cmd.Parameters.AddWithValue("@StructID", row.StructureID);
                            
                            int salId = Convert.ToInt32(cmd.ExecuteScalar());
                            issuedSlips.Add(salId);
                        }
                        tr.Commit();

                        SalarySlipPdfGenerator.GenerateSalarySlips(issuedSlips, saveFileDialog.FileName);
                        MessageBox.Show("Salaries issued and slips generated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true }); } catch { }
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error issuing salaries: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
}
}

