using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class TeacherDashboard : Page
    {
        private readonly int _teacherID;
        private int _yearID;
        private int? _currentLessonPlanID;

        private readonly ObservableCollection<AttendanceRow> _attRows = new();
        private readonly ObservableCollection<ResultRow> _resRows = new();
        private readonly ObservableCollection<LessonRow> _lpRows = new();

        public TeacherDashboard(int teacherID = 0, string initialView = "Home")
        {
            InitializeComponent();
            _teacherID = teacherID == 0 ? 1 : teacherID; // Fallback for designer/test
            DatabaseHelper.EnsureActiveYear(out _yearID);
            LoadTeacherInfo();
            
            switch (initialView)
            {
                case "Attendance":
                    HideAllPanels();
                    pnlAttendance.Visibility = Visibility.Visible;
                    dpAttDate.SelectedDate = DateTime.Today;
                    LoadAssignedClasses(cmbAttClass);
                    break;
                case "Results":
                    HideAllPanels();
                    pnlResults.Visibility = Visibility.Visible;
                    LoadAssignedClasses(cmbResClass);
                    break;
                case "LessonPlan":
                    HideAllPanels();
                    pnlLessonPlan.Visibility = Visibility.Visible;
                    LoadAssignedClasses(cmbLPClass);
                    break;
                case "Promotion":
                    HideAllPanels();
                    pnlPromotion.Visibility = Visibility.Visible;
                    LoadAssignedClasses(cmbPromClass);
                    break;
                case "FeeStatus":
                    HideAllPanels();
                    pnlFeeStatus.Visibility = Visibility.Visible;
                    LoadAssignedClasses(cmbFeeClass);
                    cmbFeeMonth.SelectedIndex = DateTime.Now.Month - 1;
                    break;
                case "Salary":
                    HideAllPanels();
                    pnlSalary.Visibility = Visibility.Visible;
                    LoadSalary();
                    break;
                case "Notices":
                    HideAllPanels();
                    pnlNotices.Visibility = Visibility.Visible;
                    LoadNotices();
                    break;
                default:
                    LoadHome();
                    break;
            }
        }

        // ─── Hide All Panels ──────────────────────────────────────────────
        private void HideAllPanels()
        {
            pnlHome.Visibility = Visibility.Collapsed;
            pnlAttendance.Visibility = Visibility.Collapsed;
            pnlResults.Visibility = Visibility.Collapsed;
            pnlLessonPlan.Visibility = Visibility.Collapsed;
            pnlPromotion.Visibility = Visibility.Collapsed;
            pnlFeeStatus.Visibility = Visibility.Collapsed;
            pnlSalary.Visibility = Visibility.Collapsed;
            pnlNotices.Visibility = Visibility.Collapsed;
        }

        // ─── Load Teacher Info ────────────────────────────────────────────
        private void LoadTeacherInfo()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT FullName, Qualification
                    FROM dbo.TeacherTable
                    WHERE TeacherID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", _teacherID);

                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string name = reader["FullName"].ToString()!;
                    string qualification = reader["Qualification"].ToString()!;

                    // Sidebar elements removed

                    txtWelcome.Text = $"Welcome, {name}!";
                    txtTeacherInfo.Text = $"Qualification: {qualification}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teacher info:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Home ────────────────────────────────────────────────────
        private void LoadHome()
        {
            HideAllPanels();
            pnlHome.Visibility = Visibility.Visible;
            LoadHomeStats();
            LoadAssignments();
        }

        // ─── Home Stats ───────────────────────────────────────────────────
        private void LoadHomeStats()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                // Assigned classes count
                object classes = new SqlCommand(
                    $@"SELECT COUNT(DISTINCT ClassID)
                       FROM dbo.TeacherAssignmentTable
                       WHERE TeacherID = {_teacherID}
                       AND YearID = {_yearID}", con).ExecuteScalar();
                txtAssignedClasses.Text = classes?.ToString() ?? "0";

                // Assigned subjects count
                object subjects = new SqlCommand(
                    $@"SELECT COUNT(DISTINCT SubjectID)
                       FROM dbo.TeacherAssignmentTable
                       WHERE TeacherID = {_teacherID}
                       AND YearID = {_yearID}", con).ExecuteScalar();
                txtAssignedSubjects.Text = subjects?.ToString() ?? "0";

                // Total students in assigned classes
                object students = new SqlCommand(
                    $@"SELECT COUNT(DISTINCT e.StudentID)
                       FROM dbo.EnrollmentTable e
                       INNER JOIN dbo.TeacherAssignmentTable ta
                           ON e.ClassID = ta.ClassID
                       WHERE ta.TeacherID = {_teacherID}
                       AND e.AcademicYearID = {_yearID}
                       AND e.Status = 'Active'", con).ExecuteScalar();
                txtTotalStudents.Text = students?.ToString() ?? "0";

                // Last salary status
                object salary = new SqlCommand(
                    $@"SELECT TOP 1
                    CASE WHEN PaidByAdminID IS NOT NULL
                    THEN 'Paid'
                    ELSE 'Pending'
                    END
                    FROM dbo.SalaryTable
                    WHERE TeacherID = {_teacherID}
                    ORDER BY SalaryID DESC", con).ExecuteScalar();
                txtSalaryStatus.Text = salary?.ToString() ?? "Pending";
            }
            catch { }
        }

        // ─── Load Assignments ─────────────────────────────────────────────
        private void LoadAssignments()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT c.ClassName, s.SubjectName, a.YearName
                    FROM dbo.TeacherAssignmentTable ta
                    JOIN dbo.ClassTable         c ON ta.ClassID   = c.ClassID
                    JOIN dbo.SubjectTable        s ON ta.SubjectID = s.SubjectID
                    JOIN dbo.AcademicYearTable   a ON ta.YearID    = a.YearID
                    WHERE ta.TeacherID = @TeacherID
                    AND   ta.YearID    = @YearID
                    ORDER BY c.ClassName, s.SubjectName", con);
                da.SelectCommand!.Parameters.AddWithValue("@TeacherID", _teacherID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgAssignments.ItemsSource = dt.DefaultView;
            }
            catch { }
        }

        // ─── Load Assigned Classes into ComboBox ──────────────────────────
        private void LoadAssignedClasses(ComboBox combo)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT DISTINCT c.ClassID, c.ClassName
                    FROM dbo.TeacherAssignmentTable ta
                    JOIN dbo.ClassTable c ON ta.ClassID = c.ClassID
                    WHERE ta.TeacherID = @TeacherID
                    AND   ta.YearID    = @YearID
                    ORDER BY c.ClassName", con);
                da.SelectCommand!.Parameters.AddWithValue("@TeacherID", _teacherID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                combo.ItemsSource = dt.DefaultView;
                combo.DisplayMemberPath = "ClassName";
                combo.SelectedValuePath = "ClassID";
            }
            catch { }
        }

        // ─── Attendance ───────────────────────────────────────────────────
        private void cmbAttClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        { }

        private void btnLoadStudents_Click(object sender, RoutedEventArgs e)
        {
            if (cmbAttClass.SelectedValue == null || dpAttDate.SelectedDate == null)
            {
                MessageBox.Show("Please select class and date.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int classID = Convert.ToInt32(cmbAttClass.SelectedValue);
            DateTime attDate = dpAttDate.SelectedDate.Value;
            _attRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT e.EnrollmentID, s.FullName, e.RollNumber,
                           ISNULL(a.Status, 'Present') AS Status
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.AttendanceTable a
                        ON a.EnrollmentID = e.EnrollmentID
                        AND a.Date = @Date
                    WHERE e.ClassID        = @ClassID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status         = 'Active'
                    AND   s.Status         = 'Approved'
                    ORDER BY s.FullName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                da.SelectCommand.Parameters.AddWithValue("@Date", attDate);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    _attRows.Add(new AttendanceRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        FullName = row["FullName"].ToString()!,
                        RollNumber = row["RollNumber"].ToString()!,
                        Status = row["Status"].ToString()!
                    });
                }

                dgAttendance.ItemsSource = _attRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSaveAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (_attRows.Count == 0 || dpAttDate.SelectedDate == null)
            {
                MessageBox.Show("Load students first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DateTime attDate = dpAttDate.SelectedDate.Value;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (AttendanceRow row in _attRows)
                {
                    SqlCommand cmd = new SqlCommand(@"
                        MERGE dbo.AttendanceTable AS t
                        USING (SELECT @EnrollmentID AS EnrollmentID,
                                      @Date AS Date) AS s
                        ON t.EnrollmentID = s.EnrollmentID
                        AND t.Date        = s.Date
                        WHEN MATCHED THEN
                            UPDATE SET Status = @Status,
                                MarkedByTeacherID = @TeacherID,
                                MarkedOn = GETDATE()
                        WHEN NOT MATCHED THEN
                            INSERT (EnrollmentID, Date, Status,
                                    MarkedByTeacherID, MarkedOn)
                            VALUES (@EnrollmentID, @Date, @Status,
                                    @TeacherID, GETDATE());", con);
                    cmd.Parameters.AddWithValue("@EnrollmentID", row.EnrollmentID);
                    cmd.Parameters.AddWithValue("@Date", attDate);
                    cmd.Parameters.AddWithValue("@Status", row.Status);
                    cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Attendance saved successfully!",
                    "Success", MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Results ──────────────────────────────────────────────────────
        private void cmbResClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (cmbResClass.SelectedValue != null)
                DatabaseHelper.FillSubjectsForClass(cmbResSubject,
                    Convert.ToInt32(cmbResClass.SelectedValue));
        }

        private void btnLoadResults_Click(object sender, RoutedEventArgs e)
        {
            if (cmbResClass.SelectedValue == null ||
                cmbResSubject.SelectedValue == null ||
                cmbResSpell.SelectedItem == null)
            {
                MessageBox.Show("Select class, subject and spell.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int classID = Convert.ToInt32(cmbResClass.SelectedValue);
            int subjectID = Convert.ToInt32(cmbResSubject.SelectedValue);
            string spell = ((ComboBoxItem)cmbResSpell.SelectedItem)
                .Content.ToString()!;
            _resRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT e.EnrollmentID, s.FullName, e.RollNumber,
                           ISNULL(r.MarksObtained, 0) AS MarksObtained,
                           ISNULL(r.TotalMarks, 100)  AS TotalMarks,
                           ISNULL(r.Grade, '')         AS Grade
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.ResultTable r
                        ON r.EnrollmentID = e.EnrollmentID
                        AND r.SubjectID   = @SubjectID
                        AND r.SpellName   = @Spell
                    WHERE e.ClassID        = @ClassID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status         = 'Active'
                    AND   s.Status         = 'Approved'
                    ORDER BY s.FullName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@SubjectID", subjectID);
                da.SelectCommand.Parameters.AddWithValue("@Spell", spell);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    int obtained = Convert.ToInt32(row["MarksObtained"]);
                    int total = Convert.ToInt32(row["TotalMarks"]);
                    _resRows.Add(new ResultRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        FullName = row["FullName"].ToString()!,
                        RollNumber = row["RollNumber"].ToString()!,
                        MarksObtained = obtained,
                        TotalMarks = total,
                        Grade = DatabaseHelper.CalculateGrade(obtained, total)
                    });
                }

                dgResults.ItemsSource = _resRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSaveResults_Click(object sender, RoutedEventArgs e)
        {
            if (_resRows.Count == 0 || cmbResSubject.SelectedValue == null)
            {
                MessageBox.Show("Load students first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int subjectID = Convert.ToInt32(cmbResSubject.SelectedValue);
            string spell = ((ComboBoxItem)cmbResSpell.SelectedItem)
                .Content.ToString()!;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (ResultRow row in _resRows)
                {
                    string grade = DatabaseHelper.CalculateGrade(
                        row.MarksObtained, row.TotalMarks);
                    row.Grade = grade;

                    SqlCommand cmd = new SqlCommand(@"
                        MERGE dbo.ResultTable AS t
                        USING (SELECT @EnrollmentID AS EnrollmentID,
                                      @SubjectID    AS SubjectID,
                                      @Spell        AS SpellName) AS s
                        ON t.EnrollmentID = s.EnrollmentID
                        AND t.SubjectID   = s.SubjectID
                        AND t.SpellName   = s.SpellName
                        WHEN MATCHED THEN
                            UPDATE SET MarksObtained      = @Obtained,
                                       TotalMarks         = @Total,
                                       Grade              = @Grade,
                                       EnteredByTeacherID = @TeacherID,
                                       Status             = 'Pending'
                        WHEN NOT MATCHED THEN
                            INSERT (EnrollmentID, SubjectID, SpellName,
                                    MarksObtained, TotalMarks, Grade,
                                    EnteredByTeacherID, Status)
                            VALUES (@EnrollmentID, @SubjectID, @Spell,
                                    @Obtained, @Total, @Grade,
                                    @TeacherID, 'Pending');", con);
                    cmd.Parameters.AddWithValue("@EnrollmentID", row.EnrollmentID);
                    cmd.Parameters.AddWithValue("@SubjectID", subjectID);
                    cmd.Parameters.AddWithValue("@Spell", spell);
                    cmd.Parameters.AddWithValue("@Obtained", row.MarksObtained);
                    cmd.Parameters.AddWithValue("@Total", row.TotalMarks);
                    cmd.Parameters.AddWithValue("@Grade", grade);
                    cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Results saved successfully!\nPending admin approval.",
                    "Success", MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Lesson Plan ──────────────────────────────────────────────────
        private void cmbLPClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (cmbLPClass.SelectedValue != null)
                DatabaseHelper.FillSubjectsForClass(cmbLPSubject,
                    Convert.ToInt32(cmbLPClass.SelectedValue));
        }

        private void btnCreateLessonPlan_Click(object sender, RoutedEventArgs e)
        {
            if (cmbLPClass.SelectedValue == null ||
                cmbLPSubject.SelectedValue == null ||
                cmbLPMonth.SelectedItem == null)
            {
                MessageBox.Show("Select class, subject and month.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            _lpRows.Clear();
            dgLessonPlan.ItemsSource = _lpRows;
            _currentLessonPlanID = null;

            MessageBox.Show(
                "Plan created! Now add rows using the date and topic fields below.",
                "Ready", MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void btnAddLPRow_Click(object sender, RoutedEventArgs e)
        {
            if (dpLPDate.SelectedDate == null ||
                string.IsNullOrWhiteSpace(txtLPTopic.Text))
            {
                MessageBox.Show("Please select date and enter topic.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            _lpRows.Add(new LessonRow
            {
                LessonDate = dpLPDate.SelectedDate.Value.ToString("dd-MM-yyyy"),
                Topic = txtLPTopic.Text.Trim(),
                Description = txtLPDescription.Text.Trim()
            });

            dpLPDate.SelectedDate = null;
            txtLPTopic.Clear();
            txtLPDescription.Clear();
        }

        private void btnSubmitLessonPlan_Click(object sender, RoutedEventArgs e)
        {
            if (_lpRows.Count == 0 ||
                cmbLPClass.SelectedValue == null ||
                cmbLPSubject.SelectedValue == null ||
                cmbLPMonth.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please create a plan and add at least one row.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int classID = Convert.ToInt32(cmbLPClass.SelectedValue);
            int subjectID = Convert.ToInt32(cmbLPSubject.SelectedValue);
            string month = ((ComboBoxItem)cmbLPMonth.SelectedItem)
                .Content.ToString()!;
            string year = DateTime.Now.Year.ToString();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                // Insert lesson plan header
                SqlCommand headerCmd = new SqlCommand(@"
                    INSERT INTO dbo.LessonPlanTable
                        (TeacherID, ClassID, SubjectID, Month, Year, Status)
                    VALUES
                        (@TeacherID, @ClassID, @SubjectID,
                         @Month, @Year, 'Pending');
                    SELECT SCOPE_IDENTITY();", con);
                headerCmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                headerCmd.Parameters.AddWithValue("@ClassID", classID);
                headerCmd.Parameters.AddWithValue("@SubjectID", subjectID);
                headerCmd.Parameters.AddWithValue("@Month", month);
                headerCmd.Parameters.AddWithValue("@Year", year);

                int planID = Convert.ToInt32(headerCmd.ExecuteScalar());

                // Insert rows
                foreach (LessonRow row in _lpRows)
                {
                    SqlCommand rowCmd = new SqlCommand(@"
                        INSERT INTO dbo.LessonPlanDetailTable
                            (LessonPlanID, LessonDate, Topic, Description)
                        VALUES
                            (@PlanID, @Date, @Topic, @Description)", con);
                    rowCmd.Parameters.AddWithValue("@PlanID",
                        planID);
                    rowCmd.Parameters.AddWithValue("@Date",
                        DateTime.ParseExact(row.LessonDate, "dd-MM-yyyy", null));
                    rowCmd.Parameters.AddWithValue("@Topic",
                        row.Topic);
                    rowCmd.Parameters.AddWithValue("@Description",
                        string.IsNullOrWhiteSpace(row.Description)
                        ? DBNull.Value : row.Description);
                    rowCmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Lesson plan submitted successfully!\nPending admin approval.",
                    "Success", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _lpRows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Promotion ────────────────────────────────────────────────────
        private void cmbPromClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (cmbPromClass.SelectedValue == null) return;

            int classID = Convert.ToInt32(cmbPromClass.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT e.EnrollmentID, s.FullName,
                           e.RollNumber, c.ClassName
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    JOIN dbo.ClassTable   c ON e.ClassID   = c.ClassID
                    WHERE e.ClassID        = @ClassID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status         = 'Active'
                    AND   s.Status         = 'Approved'
                    ORDER BY s.FullName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgPromotion.ItemsSource = dt.DefaultView;

                // Load next class options
                DatabaseHelper.FillClasses(cmbPromNextClass);
            }
            catch { }
        }

        private void btnSendPromotion_Click(object sender, RoutedEventArgs e)
        {
            if (dgPromotion.SelectedItem == null ||
                cmbPromNextClass.SelectedValue == null)
            {
                MessageBox.Show(
                    "Select a student and proposed next class.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgPromotion.SelectedItem;
            int enrollmentID = Convert.ToInt32(row["EnrollmentID"]);
            int currentClassID = Convert.ToInt32(
                cmbPromClass.SelectedValue);
            int proposedClassID = Convert.ToInt32(
                cmbPromNextClass.SelectedValue);

            // Get StudentID from EnrollmentID
            int studentID = 0;
            using (SqlConnection con = DatabaseHelper.OpenConnection())
            {
                object result = new SqlCommand(
                    $"SELECT StudentID FROM dbo.EnrollmentTable WHERE EnrollmentID = {enrollmentID}",
                    con).ExecuteScalar()!;
                studentID = Convert.ToInt32(result);
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.PromotionRequestTable
                        (StudentID, CurrentClassID, ProposedClassID,
                         RequestedByTeacherID, Remarks, Status)
                    VALUES
                        (@StudentID, @CurrentClassID, @ProposedClassID,
                         @TeacherID, @Remarks, 'Pending')", con);
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.Parameters.AddWithValue("@CurrentClassID", currentClassID);
                cmd.Parameters.AddWithValue("@ProposedClassID", proposedClassID);
                cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                cmd.Parameters.AddWithValue("@Remarks",
                    string.IsNullOrWhiteSpace(txtPromRemarks.Text)
                    ? DBNull.Value : txtPromRemarks.Text.Trim());
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Promotion request sent to admin successfully!",
                    "Success", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                txtPromRemarks.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Fee Status ───────────────────────────────────────────────────
        private void cmbFeeClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e) => LoadFeeStatus();

        private void cmbFeeMonth_SelectionChanged(object sender,
            SelectionChangedEventArgs e) => LoadFeeStatus();

        private void LoadFeeStatus()
        {
            if (cmbFeeClass.SelectedValue == null ||
                cmbFeeMonth.SelectedItem == null) return;

            int classID = Convert.ToInt32(cmbFeeClass.SelectedValue);
            string month = ((ComboBoxItem)cmbFeeMonth.SelectedItem)
                .Content.ToString()!;
            string year = DateTime.Now.Year.ToString();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT s.FullName, e.RollNumber,
                           e.MonthlyFee,
                           CASE WHEN fp.PaymentID IS NOT NULL
                                THEN 'Paid'
                                ELSE 'Pending'
                           END AS FeeStatus,
                           ISNULL(CAST(fp.AmountPaid AS NVARCHAR), '—')
                               AS AmountPaid,
                           ISNULL(CAST(fp.PaymentDate AS NVARCHAR), '—')
                               AS PaymentDate
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.FeePaymentTable fp
                        ON fp.EnrollmentID = e.EnrollmentID
                        AND fp.Month = @Month
                        AND fp.Year  = @Year
                    WHERE e.ClassID        = @ClassID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status         = 'Active'
                    AND   s.Status         = 'Approved'
                    ORDER BY s.FullName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@Month", month);
                da.SelectCommand.Parameters.AddWithValue("@Year", year);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgFeeStatus.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Salary ───────────────────────────────────────────────────────
        private void LoadSalary()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT Month, Year, Amount, PaymentDate,
                   SlipNumber,
                   CASE WHEN PaidByAdminID IS NOT NULL
                        THEN 'Paid'
                        ELSE 'Pending'
                   END AS Status
            FROM dbo.SalaryTable
            WHERE TeacherID = @TeacherID
            ORDER BY SalaryID DESC", con);
                da.SelectCommand!.Parameters.AddWithValue(
                    "@TeacherID", _teacherID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgSalary.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Notices ──────────────────────────────────────────────────────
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
            catch { }
        }

        // ─── Data Models ──────────────────────────────────────────────────
        public class AttendanceRow
        {
            public int EnrollmentID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public string Status { get; set; } = "Present";
        }

        public class ResultRow : System.ComponentModel.INotifyPropertyChanged
        {
            public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
            private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));

            public int EnrollmentID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            
            private int _marksObtained;
            public int MarksObtained 
            { 
                get => _marksObtained; 
                set { 
                    if (_marksObtained != value) 
                    { 
                        _marksObtained = value; 
                        OnPropertyChanged(nameof(MarksObtained)); 
                        UpdateGrade(); 
                    } 
                } 
            }

            private int _totalMarks = 100;
            public int TotalMarks 
            { 
                get => _totalMarks; 
                set { 
                    if (_totalMarks != value) 
                    { 
                        _totalMarks = value; 
                        OnPropertyChanged(nameof(TotalMarks)); 
                        UpdateGrade(); 
                    } 
                } 
            }

            private string _grade = "";
            public string Grade 
            { 
                get => _grade; 
                set { 
                    if (_grade != value) 
                    { 
                        _grade = value; 
                        OnPropertyChanged(nameof(Grade)); 
                    } 
                } 
            }

            private void UpdateGrade()
            {
                Grade = DatabaseHelper.CalculateGrade(MarksObtained, TotalMarks);
            }
        }

        public class LessonRow
        {
            public string LessonDate { get; set; } = "";
            public string Topic { get; set; } = "";
            public string Description { get; set; } = "";
        }
    }
}