using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class StudentDashboard : Window
    {
        private readonly int _studentID;
        private int _enrollmentID;
        private int _classID;

        public StudentDashboard(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
            LoadStudentInfo();
            LoadHome();
        }

        // ─── Hide All Panels ──────────────────────────────────────────────
        private void HideAllPanels()
        {
            pnlHome.Visibility = Visibility.Collapsed;
            pnlResults.Visibility = Visibility.Collapsed;
            pnlAttendance.Visibility = Visibility.Collapsed;
            pnlFee.Visibility = Visibility.Collapsed;
            pnlLessonPlan.Visibility = Visibility.Collapsed;
            pnlNotices.Visibility = Visibility.Collapsed;
        }

        // ─── Load Student Info ────────────────────────────────────────────
        private void LoadStudentInfo()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string query = @"
                    SELECT s.FullName, c.ClassName,
                           e.EnrollmentID, e.ClassID,
                           e.RollNumber, e.MonthlyFee,
                           e.AdmissionFee
                    FROM dbo.StudentTable s
                    JOIN dbo.EnrollmentTable e
                        ON s.StudentID = e.StudentID
                    JOIN dbo.ClassTable c
                        ON e.ClassID = c.ClassID
                    WHERE s.StudentID    = @StudentID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status       = 'Active'";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentID", _studentID);
                cmd.Parameters.AddWithValue("@YearID",
                    DatabaseHelper.GetActiveYearID());

                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string name = reader["FullName"].ToString()!;
                    string className = reader["ClassName"].ToString()!;
                    string roll = reader["RollNumber"]?.ToString() ?? "—";

                    _enrollmentID = Convert.ToInt32(reader["EnrollmentID"]);
                    _classID = Convert.ToInt32(reader["ClassID"]);

                    // Sidebar
                    txtSidebarName.Text = name;
                    txtSidebarClass.Text = className;

                    // Home
                    txtWelcome.Text = $"Welcome, {name}!";
                    txtStudentInfo.Text = $"Class: {className}   |   Roll Number: {roll}";
                    txtRollNumber.Text = roll;

                    // Fee info
                    txtMonthlyFee.Text = reader["MonthlyFee"].ToString();
                    txtAdmissionFee.Text = reader["AdmissionFee"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student info:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Home ────────────────────────────────────────────────────
        private void LoadHome()
        {
            HideAllPanels();
            pnlHome.Visibility = Visibility.Visible;

            LoadHomeStats();
            LoadNoticesHome();
        }

        // ─── Home Stats ───────────────────────────────────────────────────
        private void LoadHomeStats()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                // Subject count
                object subCount = new SqlCommand(
                    $"SELECT COUNT(*) FROM dbo.SubjectTable WHERE ClassID = {_classID}",
                    con).ExecuteScalar();
                txtTotalSubjects.Text = subCount?.ToString() ?? "0";

                // Attendance percentage
                object total = new SqlCommand(
                    $"SELECT COUNT(*) FROM dbo.AttendanceTable WHERE EnrollmentID = {_enrollmentID}",
                    con).ExecuteScalar();
                object present = new SqlCommand(
                    $"SELECT COUNT(*) FROM dbo.AttendanceTable WHERE EnrollmentID = {_enrollmentID} AND Status = 'Present'",
                    con).ExecuteScalar();

                int totalDays = Convert.ToInt32(total);
                int presentDays = Convert.ToInt32(present);

                txtAttendancePct.Text = totalDays > 0
                    ? $"{(presentDays * 100 / totalDays)}%"
                    : "0%";

                // Fee pending months
                object paid = new SqlCommand(
                    $"SELECT COUNT(*) FROM dbo.FeePaymentTable WHERE EnrollmentID = {_enrollmentID}",
                    con).ExecuteScalar();
                int paidMonths = Convert.ToInt32(paid);
                int currentMonth = DateTime.Now.Month;
                int pending = currentMonth - paidMonths;
                txtFeePending.Text = pending > 0 ? pending.ToString() : "0";
            }
            catch { }
        }

        // ─── Notices on Home ──────────────────────────────────────────────
        private void LoadNoticesHome()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT TOP 5 Title, Content, PostedOn
                    FROM dbo.NoticeBoardTable
                    WHERE IsActive = 1
                    ORDER BY PostedOn DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgNoticesHome.ItemsSource = dt.DefaultView;
            }
            catch { }
        }

        // ─── Load Results ─────────────────────────────────────────────────
        private void LoadResults(string spell = "First Spell")
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT sub.SubjectName,
                           r.MarksObtained,
                           r.TotalMarks,
                           r.Grade,
                           r.Status
                    FROM dbo.ResultTable r
                    JOIN dbo.SubjectTable sub
                        ON r.SubjectID = sub.SubjectID
                    WHERE r.EnrollmentID = @EnrollmentID
                    AND   r.SpellName    = @Spell
                    AND   r.Status       = 'Approved'
                    ORDER BY sub.SubjectName", con);
                da.SelectCommand!.Parameters.AddWithValue(
                    "@EnrollmentID", _enrollmentID);
                da.SelectCommand.Parameters.AddWithValue("@Spell", spell);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgResults.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading results:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Attendance ──────────────────────────────────────────────
        private void LoadAttendance()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT Date, Status
                    FROM dbo.AttendanceTable
                    WHERE EnrollmentID = @EnrollmentID
                    ORDER BY Date DESC", con);
                da.SelectCommand!.Parameters.AddWithValue(
                    "@EnrollmentID", _enrollmentID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgAttendance.ItemsSource = dt.DefaultView;

                // Summary counts
                int present = 0, absent = 0, leave = 0;
                foreach (DataRow row in dt.Rows)
                {
                    switch (row["Status"].ToString())
                    {
                        case "Present": present++; break;
                        case "Absent": absent++; break;
                        case "Leave": leave++; break;
                    }
                }
                txtPresentCount.Text = present.ToString();
                txtAbsentCount.Text = absent.ToString();
                txtLeaveCount.Text = leave.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading attendance:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Fee ─────────────────────────────────────────────────────
        private void LoadFee()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT Month, Year, AmountPaid,
                           PaymentDate, ReceiptNumber
                    FROM dbo.FeePaymentTable
                    WHERE EnrollmentID = @EnrollmentID
                    ORDER BY PaymentID DESC", con);
                da.SelectCommand!.Parameters.AddWithValue(
                    "@EnrollmentID", _enrollmentID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgFee.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading fee:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Lesson Plan ─────────────────────────────────────────────
        private void LoadLessonPlan(string month = "", int subjectID = 0)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT lpd.LessonDate, sub.SubjectName,
                           lpd.Topic, lpd.Description
                    FROM dbo.LessonPlanDetailTable lpd
                    JOIN dbo.LessonPlanTable lp
                        ON lpd.LessonPlanID = lp.LessonPlanID
                    JOIN dbo.SubjectTable sub
                        ON lp.SubjectID = sub.SubjectID
                    WHERE lp.ClassID  = @ClassID
                    AND   lp.Status   = 'Approved'
                    AND   (@Month     = '' OR lp.Month = @Month)
                    AND   (@SubjectID = 0  OR lp.SubjectID = @SubjectID)
                    ORDER BY lpd.LessonDate";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", _classID);
                da.SelectCommand.Parameters.AddWithValue("@Month", month);
                da.SelectCommand.Parameters.AddWithValue("@SubjectID", subjectID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgLessonPlan.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading lesson plan:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Notices ─────────────────────────────────────────────────
        private void LoadNotices()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT Title, Content, PostedOn
                    FROM dbo.NoticeBoardTable
                    WHERE IsActive = 1
                    ORDER BY PostedOn DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgNotices.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading notices:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Sidebar Navigation ───────────────────────────────────────────
        private void btnNavHome_Click(object sender, RoutedEventArgs e)
            => LoadHome();

        private void btnNavResults_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            pnlResults.Visibility = Visibility.Visible;
            cmbResultSpell.SelectedIndex = 0;
            LoadResults("First Spell");
        }

        private void btnNavAttendance_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            pnlAttendance.Visibility = Visibility.Visible;
            LoadAttendance();
        }

        private void btnNavFee_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            pnlFee.Visibility = Visibility.Visible;
            LoadFee();
        }

        private void btnNavLessonPlan_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            pnlLessonPlan.Visibility = Visibility.Visible;
            DatabaseHelper.FillSubjectsForClass(cmbLessonSubject, _classID);
            LoadLessonPlan();
        }

        private void btnNavNotices_Click(object sender, RoutedEventArgs e)
        {
            HideAllPanels();
            pnlNotices.Visibility = Visibility.Visible;
            LoadNotices();
        }

        // ─── Filter Events ────────────────────────────────────────────────
        private void cmbResultSpell_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (cmbResultSpell.SelectedItem is ComboBoxItem item)
                LoadResults(item.Content.ToString()!);
        }

        private void cmbLessonMonth_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            string month = (cmbLessonMonth.SelectedItem as ComboBoxItem)
                ?.Content.ToString() ?? "";
            int subjectID = cmbLessonSubject.SelectedValue != null
                ? Convert.ToInt32(cmbLessonSubject.SelectedValue) : 0;
            LoadLessonPlan(month, subjectID);
        }

        private void cmbLessonSubject_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            string month = (cmbLessonMonth.SelectedItem as ComboBoxItem)
                ?.Content.ToString() ?? "";
            int subjectID = cmbLessonSubject.SelectedValue != null
                ? Convert.ToInt32(cmbLessonSubject.SelectedValue) : 0;
            LoadLessonPlan(month, subjectID);
        }

        // ─── Logout ───────────────────────────────────────────────────────
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LandingPage landing = new LandingPage();
            landing.Show();
            this.Close();
        }
    }
}