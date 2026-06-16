using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class StudentDashboard : Page
    {
        private int _studentID;
        private int _enrollmentID;
        private int _classID;
        private int? _sectionID;
        private string _studentName = "";
        private string _className = "";
        private string _rollNumber = "";

        public StudentDashboard(int studentID = 0, string initialView = "Home")
        {
            InitializeComponent();
            _studentID = studentID == 0 ? 1 : studentID; // Fallback
            LoadStudentInfo();
            
            switch (initialView)
            {
                case "Results":
                    HideAllPanels();
                    pnlResults.Visibility = Visibility.Visible;
                    cmbResultSpell.SelectedIndex = 0;
                    LoadResults("First Spell");
                    break;
                case "Attendance":
                    HideAllPanels();
                    pnlAttendance.Visibility = Visibility.Visible;
                    LoadAttendance();
                    break;
                case "Fee":
                    HideAllPanels();
                    pnlFee.Visibility = Visibility.Visible;
                    LoadFee();
                    break;
                case "LessonPlan":
                    HideAllPanels();
                    pnlLessonPlan.Visibility = Visibility.Visible;
                    DatabaseHelper.FillSubjectsForClass(cmbLessonSubject, _classID);
                    LoadLessonPlan();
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
                           e.EnrollmentID, e.ClassID, e.SectionID,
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
                    _studentName = name;
                    string className = reader["ClassName"].ToString()!;
                    _className = className;
                    string roll = reader["RollNumber"]?.ToString() ?? "—";
                    _rollNumber = roll;

                    _enrollmentID = Convert.ToInt32(reader["EnrollmentID"]);
                    _classID = Convert.ToInt32(reader["ClassID"]);
                    if (reader["SectionID"] != DBNull.Value)
                        _sectionID = Convert.ToInt32(reader["SectionID"]);

                    // Sidebar
                    // Sidebar elements removed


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
                    FROM dbo.NoticeBoardTable n
                    WHERE n.IsActive = 1
                      AND (n.NoticeType = 'All'
                           OR (n.NoticeType = 'Class' AND n.ClassID = @ClassID)
                           OR (n.NoticeType = 'Section' AND n.SectionID = @SectionID))
                    ORDER BY PostedOn DESC", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", _classID);
                da.SelectCommand.Parameters.AddWithValue("@SectionID", (object?)_sectionID ?? DBNull.Value);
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

        public class StudentFeeRow
        {
            public int RecordID { get; set; }
            public string Month { get; set; } = "";
            public decimal BaseFee { get; set; }
            public decimal Concession { get; set; }
            public decimal Fine { get; set; }
            public decimal Outstanding { get; set; }
            public decimal TotalDue { get; set; }
            public string Status { get; set; } = "";
            public string ActionText => Status == "Paid" ? "Receipt" : "Voucher";
            public string ReceiptNo { get; set; } = "";
            public DateTime? PaymentDate { get; set; }
        }

        private void LoadFee()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                
                // Get monthly fee setup
                SqlCommand cmdSetup = new SqlCommand("SELECT MonthlyFee, AdmissionFee FROM dbo.FeeStructureTable WHERE ClassID = @ClassID AND YearID = @YearID", con);
                cmdSetup.Parameters.AddWithValue("@ClassID", _classID);
                cmdSetup.Parameters.AddWithValue("@YearID", DatabaseHelper.GetActiveYearID());
                using (var readerSetup = cmdSetup.ExecuteReader())
                {
                    if (readerSetup.Read())
                    {
                        txtMonthlyFee.Text = readerSetup["MonthlyFee"].ToString();
                        txtAdmissionFee.Text = readerSetup["AdmissionFee"].ToString();
                    }
                }

                // Get fee ledger rows (one charge per month/type); attach latest receipt if paid.
                var list = new System.Collections.Generic.List<StudentFeeRow>();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT l.LedgerID, l.MonthName, l.BaseFee, l.ConcessionAmount, l.Fine,
                           l.Status, l.AmountPaid, l.NetPayable,
                           p.ReceiptNumber, p.PaymentDate
                    FROM dbo.FeeLedgerTable l
                    OUTER APPLY (
                        SELECT TOP 1 ReceiptNumber, PaymentDate
                        FROM dbo.FeePaymentTable fp
                        WHERE fp.LedgerID = l.LedgerID
                        ORDER BY fp.PaymentID DESC) p
                    WHERE l.EnrollmentID = @EnrollmentID
                    ORDER BY l.LedgerID", con);
                cmd.Parameters.AddWithValue("@EnrollmentID", _enrollmentID);
                
                decimal pendingTotal = 0;

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string month = reader["MonthName"].ToString()!;
                        decimal baseFee = Convert.ToDecimal(reader["BaseFee"]);
                        decimal concession = Convert.ToDecimal(reader["ConcessionAmount"]);
                        decimal fine = Convert.ToDecimal(reader["Fine"]);
                        decimal net = Convert.ToDecimal(reader["NetPayable"]);
                        decimal paid = Convert.ToDecimal(reader["AmountPaid"]);
                        string status = reader["Status"].ToString()!;
                        decimal outstanding = FeeHelper.GetPreviousOutstanding(_enrollmentID, month);
                        decimal totalDue = (net - paid) + outstanding;

                        if (status != "Paid")
                        {
                            pendingTotal += totalDue;
                        }

                        list.Add(new StudentFeeRow
                        {
                            RecordID = Convert.ToInt32(reader["LedgerID"]),
                            Month = month,
                            BaseFee = baseFee,
                            Concession = concession,
                            Fine = fine,
                            Outstanding = outstanding,
                            TotalDue = totalDue,
                            Status = status,
                            ReceiptNo = reader["ReceiptNumber"] != DBNull.Value ? reader["ReceiptNumber"].ToString()! : "",
                            PaymentDate = reader["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(reader["PaymentDate"]) : null
                        });
                    }
                }
                
                dgFee.ItemsSource = list;
                txtFeePending.Text = pendingTotal.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading fee:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDownloadFeePdf_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is StudentFeeRow row)
            {
                try
                {
                    string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    if (row.Status == "Pending")
                    {
                        string path = System.IO.Path.Combine(desktop, $"FeeVoucher_{row.Month.Replace(" ", "")}_{_studentName}.pdf");
                        var data = new FeeVoucherData
                        {
                            StudentName = _studentName,
                            ClassName = _className,
                            RollNumber = _rollNumber,
                            Month = row.Month,
                            BaseFee = row.BaseFee,
                            Concession = row.Concession,
                            Fine = row.Fine,
                            Outstanding = row.Outstanding,
                            TotalDue = row.TotalDue,
                            DueDate = DateTime.Now.AddDays(7) // Example due date
                        };
                        FeePdfGenerator.GenerateFeeVoucher(path, data);
                        MessageBox.Show($"Fee Voucher downloaded to Desktop!\n{path}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        string path = System.IO.Path.Combine(desktop, $"FeeReceipt_{row.ReceiptNo}.pdf");
                        var data = new FeeReceiptData
                        {
                            StudentName = _studentName,
                            ClassName = _className,
                            RollNumber = _rollNumber,
                            Month = row.Month,
                            ReceiptNo = row.ReceiptNo,
                            PaymentDate = row.PaymentDate ?? DateTime.Now,
                            AmountPaid = row.TotalDue
                        };
                        FeePdfGenerator.GenerateFeeReceipt(path, data);
                        MessageBox.Show($"Fee Receipt downloaded to Desktop!\n{path}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating PDF: " + ex.Message);
                }
            }
        }


        // ─── Load Lesson Plan ─────────────────────────────────────────────
        private void LoadLessonPlan(string month = "", int subjectID = 0)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT lpd.DetailID, lpd.LessonDate, sub.SubjectName,
                           lpd.Topic, lpd.Description, lpd.ProgressStatus, lpd.CompletedOn,
                           CAST(CASE WHEN att.AttachmentID IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasAttachment,
                           att.PdfStoredPath, att.PdfFileName
                    FROM dbo.LessonPlanDetailTable lpd
                    JOIN dbo.LessonPlanTable lp
                        ON lpd.LessonPlanID = lp.LessonPlanID
                    JOIN dbo.SubjectTable sub
                        ON lp.SubjectID = sub.SubjectID
                    LEFT JOIN dbo.LessonPlanAttachmentTable att
                        ON (att.DetailID = lpd.DetailID OR (att.LessonPlanID = lp.LessonPlanID AND att.DetailID IS NULL))
                        AND att.IsActive = 1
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
                
                DataView futureView = new DataView(dt);
                futureView.RowFilter = "ProgressStatus = 'Planned' OR ProgressStatus = 'Revised'";
                dgLessonPlanFuture.ItemsSource = futureView;

                DataView pastView = new DataView(dt);
                pastView.RowFilter = "ProgressStatus = 'Completed' OR ProgressStatus = 'Skipped'";
                dgLessonPlanPast.ItemsSource = pastView;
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
                    FROM dbo.NoticeBoardTable n
                    WHERE n.IsActive = 1
                      AND (n.NoticeType = 'All'
                           OR (n.NoticeType = 'Class' AND n.ClassID = @ClassID)
                           OR (n.NoticeType = 'Section' AND n.SectionID = @SectionID))
                    ORDER BY PostedOn DESC", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", _classID);
                da.SelectCommand.Parameters.AddWithValue("@SectionID", (object?)_sectionID ?? DBNull.Value);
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

        private void btnPreviewPdf_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.DataContext is DataRowView row)
            {
                string pdfPath = row["PdfStoredPath"].ToString()!;
                if (File.Exists(pdfPath))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(pdfPath) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not open PDF:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("File not found on the server.", "Missing File", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void btnDownloadPdf_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.DataContext is DataRowView row)
            {
                string pdfPath = row["PdfStoredPath"].ToString()!;
                string pdfFileName = row["PdfFileName"].ToString()!;
                if (File.Exists(pdfPath))
                {
                    var sfd = new Microsoft.Win32.SaveFileDialog
                    {
                        FileName = pdfFileName,
                        Filter = "PDF Document|*.pdf"
                    };
                    if (sfd.ShowDialog() == true)
                    {
                        File.Copy(pdfPath, sfd.FileName, true);
                        MessageBox.Show("File downloaded successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("File not found on the server.", "Missing File", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        // Note: Sidebar navigation handlers were removed as navigation is handled by MainShell
    }
}