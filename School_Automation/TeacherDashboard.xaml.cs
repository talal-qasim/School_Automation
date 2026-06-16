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
        private int? _inchargeClassID = null;
        private int? _inchargeSectionID = null;
        private string _inchargeSectionLabel = "";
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

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string name = reader["FullName"].ToString()!;
                        string qualification = reader["Qualification"].ToString()!;
                        txtWelcome.Text = $"Welcome, {name}!";
                        txtTeacherInfo.Text = $"Qualification: {qualification}";
                    }
                }

                // Incharge is now section-level (SectionTable.InchargeTeacherID), not TeacherTable.InchargeClassID.
                SqlCommand secCmd = new SqlCommand(@"
                    SELECT TOP 1 sec.SectionID, sec.ClassID,
                           c.ClassName + ' - ' + sec.SectionName AS Label
                    FROM dbo.SectionTable sec
                    INNER JOIN dbo.ClassTable c ON sec.ClassID = c.ClassID
                    WHERE sec.InchargeTeacherID = @ID AND sec.IsActive = 1", con);
                secCmd.Parameters.AddWithValue("@ID", _teacherID);
                using (SqlDataReader sr = secCmd.ExecuteReader())
                {
                    if (sr.Read())
                    {
                        _inchargeSectionID = Convert.ToInt32(sr["SectionID"]);
                        _inchargeClassID = Convert.ToInt32(sr["ClassID"]);
                        _inchargeSectionLabel = sr["Label"].ToString()!;
                    }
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
                if (combo.Name == "cmbAttClass" || combo.Name == "cmbFeeClass" || combo.Name == "cmbReviewClass")
                {
                    if (_inchargeClassID == null)
                    {
                        combo.ItemsSource = null;
                        return;
                    }
                    SqlDataAdapter da = new SqlDataAdapter(@"
                        SELECT ClassID, ClassName
                        FROM dbo.ClassTable
                        WHERE ClassID = @ClassID", con);
                    da.SelectCommand!.Parameters.AddWithValue("@ClassID", _inchargeClassID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    combo.ItemsSource = dt.DefaultView;
                    combo.DisplayMemberPath = "ClassName";
                    combo.SelectedValuePath = "ClassID";
                    if (dt.Rows.Count > 0)
                        combo.SelectedIndex = 0;
                }
                else
                {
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
            }
            catch { }
        }

        // ─── Attendance ───────────────────────────────────────────────────
        private void cmbAttClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        { }

        private void btnLoadStudents_Click(object sender, RoutedEventArgs e)
        {
            if (dpAttDate.SelectedDate == null)
            {
                MessageBox.Show("Please select a date.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Attendance is section-scoped: only the section incharge marks their own section.
            if (_inchargeSectionID == null)
            {
                MessageBox.Show(
                    "You are not assigned as a section incharge, so you cannot mark attendance.\n" +
                    "Ask the admin to assign you as a section incharge under Teachers → Assign Section Incharge.",
                    "Not a Section Incharge", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DateTime attDate = dpAttDate.SelectedDate.Value;
            _attRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT e.EnrollmentID, s.FullName, ISNULL(e.RollNumber, '') AS RollNumber,
                           a.AttendanceID,
                           ISNULL(a.Status, 'Present') AS Status,
                           a.LeaveType, a.LeaveReason
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.AttendanceTable a
                        ON a.EnrollmentID = e.EnrollmentID
                        AND a.Date = @Date
                    WHERE e.SectionID      = @SectionID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status         = 'Active'
                    AND   s.Status         = 'FinalApproved'
                    ORDER BY e.RollNumber, s.FullName", con);
                da.SelectCommand!.Parameters.AddWithValue("@SectionID", _inchargeSectionID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                da.SelectCommand.Parameters.AddWithValue("@Date", attDate);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Status"].ToString()!;
                    _attRows.Add(new AttendanceRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        AttendanceID = row["AttendanceID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["AttendanceID"]),
                        FullName = row["FullName"].ToString()!,
                        RollNumber = row["RollNumber"].ToString()!,
                        Status = status,
                        OldStatus = status,
                        LeaveType = row["LeaveType"] == DBNull.Value ? "" : row["LeaveType"].ToString()!,
                        LeaveReason = row["LeaveReason"] == DBNull.Value ? "" : row["LeaveReason"].ToString()!
                    });
                }

                dgAttendance.ItemsSource = _attRows;

                // Show edit-reason box only when editing a past date that already has records.
                bool isPast = attDate.Date < DateTime.Today;
                bool hasExisting = dt.Select("AttendanceID IS NOT NULL").Length > 0;
                if (pnlEditReason != null)
                    pnlEditReason.Visibility = (isPast && hasExisting) ? Visibility.Visible : Visibility.Collapsed;

                if (!string.IsNullOrEmpty(_inchargeSectionLabel) && txtTeacherInfo != null)
                    txtTeacherInfo.Text = $"Section Incharge: {_inchargeSectionLabel}";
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
                MessageBox.Show("Load students first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime attDate = dpAttDate.SelectedDate.Value;
            
            if (pnlEditReason.Visibility == Visibility.Visible && string.IsNullOrWhiteSpace(txtEditReason.Text))
            {
                MessageBox.Show("Please provide a reason for editing past attendance.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlTransaction tr = con.BeginTransaction();
                
                try
                {
                    foreach (AttendanceRow row in _attRows)
                    {
                        if (row.AttendanceID.HasValue) // Update existing
                        {
                            if (row.Status != row.OldStatus || row.OldStatus == "Leave") // Log change or leave edit
                            {
                                // Log the edit if it's a status change
                                if (row.Status != row.OldStatus && pnlEditReason.Visibility == Visibility.Visible)
                                {
                                    SqlCommand logCmd = new SqlCommand(@"
                                        INSERT INTO dbo.AttendanceEditLog 
                                        (AttendanceID, EditedByTeacherID, EditedOn, OldStatus, NewStatus, Reason)
                                        VALUES (@AttID, @TeacherID, GETDATE(), @Old, @New, @Reason)", con, tr);
                                    logCmd.Parameters.AddWithValue("@AttID", row.AttendanceID.Value);
                                    logCmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                                    logCmd.Parameters.AddWithValue("@Old", row.OldStatus);
                                    logCmd.Parameters.AddWithValue("@New", row.Status);
                                    logCmd.Parameters.AddWithValue("@Reason", txtEditReason.Text);
                                    logCmd.ExecuteNonQuery();
                                }
                                
                                SqlCommand cmd = new SqlCommand(@"
                                    UPDATE dbo.AttendanceTable 
                                    SET Status = @Status, LeaveType = @LeaveType, LeaveReason = @LeaveReason, 
                                        MarkedByTeacherID = @TeacherID, MarkedOn = GETDATE()
                                    WHERE AttendanceID = @AttID", con, tr);
                                cmd.Parameters.AddWithValue("@Status", row.Status);
                                cmd.Parameters.AddWithValue("@LeaveType", row.Status == "Leave" ? row.LeaveType : (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@LeaveReason", row.Status == "Leave" ? row.LeaveReason : (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                                cmd.Parameters.AddWithValue("@AttID", row.AttendanceID.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else // Insert new
                        {
                            SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO dbo.AttendanceTable 
                                (EnrollmentID, Date, Status, LeaveType, LeaveReason, MarkedByTeacherID, MarkedOn)
                                VALUES (@EnrollmentID, @Date, @Status, @LeaveType, @LeaveReason, @TeacherID, GETDATE())", con, tr);
                            cmd.Parameters.AddWithValue("@EnrollmentID", row.EnrollmentID);
                            cmd.Parameters.AddWithValue("@Date", attDate);
                            cmd.Parameters.AddWithValue("@Status", row.Status);
                            cmd.Parameters.AddWithValue("@LeaveType", row.Status == "Leave" ? row.LeaveType : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@LeaveReason", row.Status == "Leave" ? row.LeaveReason : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tr.Commit();
                    MessageBox.Show("Attendance saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Reload to update IDs and clear edit box
                    btnLoadStudents_Click(null, null);
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Results ──────────────────────────────────────────────────────
        private void cmbResAssessment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || cmbResAssessment?.SelectedItem == null) return;
            string assess = ((ComboBoxItem)cmbResAssessment.SelectedItem).Content.ToString()!;
            bool isMonthly = assess == "Monthly Test";
            if (cmbResMonth != null) cmbResMonth.IsEnabled = isMonthly;
            if (cmbResSpell != null) cmbResSpell.IsEnabled = !isMonthly;
        }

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
                cmbResAssessment.SelectedItem == null)
            {
                MessageBox.Show("Select class, subject and assessment type.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string assessType = ((ComboBoxItem)cmbResAssessment.SelectedItem).Content.ToString()!;
            string spell = assessType;
            string? monthName = null;
            if (assessType == "Monthly Test")
            {
                if (cmbResMonth.SelectedItem == null)
                {
                    MessageBox.Show("Select month for monthly test.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                monthName = ((ComboBoxItem)cmbResMonth.SelectedItem).Content.ToString()!;
                spell = monthName;
            }
            else if (cmbResSpell.SelectedItem == null)
            {
                MessageBox.Show("Select spell.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                spell = ((ComboBoxItem)cmbResSpell.SelectedItem).Content.ToString()!;
            }

            int classID = Convert.ToInt32(cmbResClass.SelectedValue);
            int subjectID = Convert.ToInt32(cmbResSubject.SelectedValue);
            _resRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string resultJoin = assessType == "Monthly Test"
                    ? @"AND r.AssessmentType = 'Monthly Test' AND r.MonthName = @Month"
                    : @"AND r.AssessmentType = @AssessType AND r.SpellName = @Spell";

                SqlDataAdapter da = new SqlDataAdapter($@"
                    SELECT e.EnrollmentID, s.FullName, ISNULL(e.RollNumber,'') AS RollNumber,
                           ISNULL(r.MarksObtained, 0) AS MarksObtained,
                           ISNULL(r.TotalMarks, 100)  AS TotalMarks,
                           ISNULL(r.Grade, '')         AS Grade
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.ResultTable r
                        ON r.EnrollmentID = e.EnrollmentID
                        AND r.SubjectID   = @SubjectID
                        {resultJoin}
                    WHERE e.ClassID        = @ClassID
                    AND   e.AcademicYearID = @YearID
                    AND   e.Status         = 'Active'
                    AND   s.Status         = 'FinalApproved'
                    ORDER BY e.RollNumber", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@SubjectID", subjectID);
                da.SelectCommand.Parameters.AddWithValue("@Spell", spell);
                da.SelectCommand.Parameters.AddWithValue("@AssessType", assessType);
                if (monthName != null)
                    da.SelectCommand.Parameters.AddWithValue("@Month", monthName);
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
            if (_resRows.Count == 0 || cmbResSubject.SelectedValue == null || cmbResAssessment.SelectedItem == null)
            {
                MessageBox.Show("Load students first.",
                    "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int subjectID = Convert.ToInt32(cmbResSubject.SelectedValue);
            string assessType = ((ComboBoxItem)cmbResAssessment.SelectedItem).Content.ToString()!;
            string spell;
            string? monthName = null;
            if (assessType == "Monthly Test")
            {
                monthName = ((ComboBoxItem)cmbResMonth.SelectedItem!).Content.ToString()!;
                spell = monthName;
            }
            else
            {
                spell = ((ComboBoxItem)cmbResSpell.SelectedItem!).Content.ToString()!;
            }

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
                                      @AssessType   AS AssessmentType,
                                      @Spell        AS SpellName,
                                      @Month        AS MonthName) AS s
                        ON t.EnrollmentID = s.EnrollmentID
                        AND t.SubjectID   = s.SubjectID
                        AND t.AssessmentType = s.AssessmentType
                        AND t.SpellName   = s.SpellName
                        AND ISNULL(t.MonthName,'') = ISNULL(s.MonthName,'')
                        WHEN MATCHED THEN
                            UPDATE SET MarksObtained = @Obtained, TotalMarks = @Total, Grade = @Grade,
                                       EnteredByTeacherID = @TeacherID, Status = 'Draft'
                        WHEN NOT MATCHED THEN
                            INSERT (EnrollmentID, SubjectID, AssessmentType, SpellName, MonthName,
                                    MarksObtained, TotalMarks, Grade, EnteredByTeacherID, Status)
                            VALUES (@EnrollmentID, @SubjectID, @AssessType, @Spell, @Month,
                                    @Obtained, @Total, @Grade, @TeacherID, 'Draft');", con);
                    cmd.Parameters.AddWithValue("@EnrollmentID", row.EnrollmentID);
                    cmd.Parameters.AddWithValue("@SubjectID", subjectID);
                    cmd.Parameters.AddWithValue("@AssessType", assessType);
                    cmd.Parameters.AddWithValue("@Spell", spell);
                    cmd.Parameters.AddWithValue("@Month", (object?)monthName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Obtained", row.MarksObtained);
                    cmd.Parameters.AddWithValue("@Total", row.TotalMarks);
                    cmd.Parameters.AddWithValue("@Grade", grade);
                    cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Results saved successfully!\nPending incharge/admin approval.",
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
                        (TeacherID, ClassID, SubjectID, SectionID, Month, Year, Status)
                    VALUES
                        (@TeacherID, @ClassID, @SubjectID, @SectionID,
                         @Month, @Year, 'Pending');
                    SELECT SCOPE_IDENTITY();", con);
                headerCmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                headerCmd.Parameters.AddWithValue("@ClassID", classID);
                headerCmd.Parameters.AddWithValue("@SubjectID", subjectID);
                headerCmd.Parameters.AddWithValue("@SectionID", (object?)_inchargeSectionID ?? DBNull.Value);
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
                // Teacher sees: All + class/subject assignments + incharge section
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT Title, Content, PostedOn
                    FROM dbo.NoticeBoardTable n
                    WHERE n.IsActive = 1
                      AND (
                        n.NoticeType = 'All'
                        OR (n.NoticeType = 'Class' AND n.ClassID IN (
                            SELECT ClassID FROM dbo.TeacherAssignmentTable WHERE TeacherID = @TID AND YearID = @YID))
                        OR (n.NoticeType = 'Section' AND n.SectionID = @SecID)
                      )
                    ORDER BY n.PostedOn DESC", con);
                da.SelectCommand!.Parameters.AddWithValue("@TID", _teacherID);
                da.SelectCommand.Parameters.AddWithValue("@YID", _yearID);
                da.SelectCommand.Parameters.AddWithValue("@SecID", (object?)_inchargeSectionID ?? DBNull.Value);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgNotices.ItemsSource = dt.DefaultView;
            }
            catch { }
        }

        // ─── Data Models ──────────────────────────────────────────────────
        public class AttendanceRow : System.ComponentModel.INotifyPropertyChanged
        {
            public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
            private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));

            public int EnrollmentID { get; set; }
            public int? AttendanceID { get; set; }
            public string OldStatus { get; set; } = "";
            
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            
            private string _status = "Present";
            public string Status
            {
                get => _status;
                set { _status = value; OnPropertyChanged(nameof(Status)); }
            }

            private string _leaveType = "";
            public string LeaveType
            {
                get => _leaveType;
                set { _leaveType = value; OnPropertyChanged(nameof(LeaveType)); }
            }

            private string _leaveReason = "";
            public string LeaveReason
            {
                get => _leaveReason;
                set { _leaveReason = value; OnPropertyChanged(nameof(LeaveReason)); }
            }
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
        
        public class ReviewResultRow : System.ComponentModel.INotifyPropertyChanged
        {
            public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
            private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
            
            public int ResultID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public string SubjectName { get; set; } = "";
            public int MarksObtained { get; set; }
            public int TotalMarks { get; set; }
            public string Grade { get; set; } = "";
            public string Status { get; set; } = "";
        }

        private ObservableCollection<ReviewResultRow> _reviewRows = new();

        private void btnLoadReviewResults_Click(object sender, RoutedEventArgs e)
        {
            if (cmbReviewClass.SelectedValue == null)
            {
                MessageBox.Show("Class not selected.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int classID = Convert.ToInt32(cmbReviewClass.SelectedValue);
            string subjectFilter = "";
            if (cmbReviewSubject.SelectedValue != null)
            {
                subjectFilter = " AND r.SubjectID = @SubjectID";
            }
            string spellFilter = "";
            if (cmbReviewSpell.SelectedItem != null)
            {
                spellFilter = " AND r.SpellName = @Spell";
            }

            _reviewRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand($@"
                    SELECT r.ResultID, e.RollNumber, s.FullName, sub.SubjectName,
                           r.MarksObtained, r.TotalMarks, r.Grade, r.Status
                    FROM dbo.ResultTable r
                    JOIN dbo.EnrollmentTable e ON r.EnrollmentID = e.EnrollmentID
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    JOIN dbo.SubjectTable sub ON r.SubjectID = sub.SubjectID
                    WHERE e.ClassID = @ClassID AND e.AcademicYearID = @YearID AND r.Status = 'Draft'
                    {subjectFilter} {spellFilter}
                    ORDER BY e.RollNumber, sub.SubjectName", con);
                
                cmd.Parameters.AddWithValue("@ClassID", classID);
                cmd.Parameters.AddWithValue("@YearID", _yearID);
                if (cmbReviewSubject.SelectedValue != null)
                    cmd.Parameters.AddWithValue("@SubjectID", Convert.ToInt32(cmbReviewSubject.SelectedValue));
                if (cmbReviewSpell.SelectedItem != null)
                {
                    string spell = ((ComboBoxItem)cmbReviewSpell.SelectedItem).Content.ToString()!;
                    cmd.Parameters.AddWithValue("@Spell", spell);
                }

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    _reviewRows.Add(new ReviewResultRow
                    {
                        ResultID = Convert.ToInt32(reader["ResultID"]),
                        RollNumber = reader["RollNumber"].ToString()!,
                        FullName = reader["FullName"].ToString()!,
                        SubjectName = reader["SubjectName"].ToString()!,
                        MarksObtained = Convert.ToInt32(reader["MarksObtained"]),
                        TotalMarks = Convert.ToInt32(reader["TotalMarks"]),
                        Grade = reader["Grade"].ToString()!,
                        Status = reader["Status"].ToString()!
                    });
                }
                dgReviewResults.ItemsSource = _reviewRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading review results: " + ex.Message);
            }
        }

        private void btnApproveResults_Click(object sender, RoutedEventArgs e)
        {
            if (dgReviewResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select results to approve.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (ReviewResultRow row in dgReviewResults.SelectedItems)
                {
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE dbo.ResultTable
                        SET Status = 'InchargeApproved',
                            InchargeApprovedBy = @TeacherID,
                            InchargeApprovedOn = GETDATE()
                        WHERE ResultID = @ResultID", con);
                    cmd.Parameters.AddWithValue("@TeacherID", _teacherID);
                    cmd.Parameters.AddWithValue("@ResultID", row.ResultID);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Selected results approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                btnLoadReviewResults_Click(null!, null!);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving results: " + ex.Message);
            }
        }

        private void btnSendBackResults_Click(object sender, RoutedEventArgs e)
        {
            if (dgReviewResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select results to send back.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Could also set status back to 'Draft' or 'Needs Revision'
            MessageBox.Show("Results sent back to Subject Teacher.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            // Example update
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (ReviewResultRow row in dgReviewResults.SelectedItems)
                {
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE dbo.ResultTable
                        SET Status = 'Draft'
                        WHERE ResultID = @ResultID", con);
                    cmd.Parameters.AddWithValue("@ResultID", row.ResultID);
                    cmd.ExecuteNonQuery();
                }
                btnLoadReviewResults_Click(null!, null!);
            }
            catch { }
        }

        private void btnAttOriginal_Click(object sender, RoutedEventArgs e) { }
        private void btnAttPdf_Click(object sender, RoutedEventArgs e) { }
        private void btnAddAttachment_Click(object sender, RoutedEventArgs e) { }
    }
}
