using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class StudentPromotion : Window
    {
        private int _fromYearID;
        private int _fromClassID;
        private int? _toClassID;
        private readonly ObservableCollection<PromotionRow> _rows = new();

        public StudentPromotion()
        {
            InitializeComponent();
            dgStudents.ItemsSource = _rows;

            if (!DatabaseHelper.EnsureActiveYear(out _fromYearID))
            {
                MessageBox.Show("Set an active academic year first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DatabaseHelper.FillClasses(cmbClass);
            LoadTargetYears();
        }

        private void LoadTargetYears()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT YearID, YearName FROM dbo.AcademicYearTable
                    WHERE YearID <> @Current ORDER BY StartDate", con);
                da.SelectCommand!.Parameters.AddWithValue("@Current", _fromYearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbTargetYear.ItemsSource = dt.DefaultView;
            }
            catch { }
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _rows.Clear();
            txtNextClass.Text = "";
            _toClassID = null;
            cmbTargetSection.ItemsSource = null;

            if (cmbClass.SelectedValue == null) return;
            _fromClassID = Convert.ToInt32(cmbClass.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                object? next = new SqlCommand(
                    "SELECT NextClassID FROM dbo.ClassTable WHERE ClassID = @ID", con)
                { Parameters = { new SqlParameter("@ID", _fromClassID) } }.ExecuteScalar();

                if (next == null || next == DBNull.Value)
                {
                    txtNextClass.Text = "No next class configured (set ClassTable.NextClassID).";
                    return;
                }

                _toClassID = Convert.ToInt32(next);
                object? name = new SqlCommand(
                    "SELECT ClassName FROM dbo.ClassTable WHERE ClassID = @ID", con)
                { Parameters = { new SqlParameter("@ID", _toClassID.Value) } }.ExecuteScalar();
                txtNextClass.Text = $"Promotes to: {name}";

                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT SectionID, SectionName FROM dbo.SectionTable
                    WHERE ClassID = @CID AND IsActive = 1 ORDER BY SectionName", con);
                da.SelectCommand!.Parameters.AddWithValue("@CID", _toClassID.Value);
                DataTable sec = new DataTable();
                da.Fill(sec);
                cmbTargetSection.ItemsSource = sec.DefaultView;
                if (sec.Rows.Count == 1) cmbTargetSection.SelectedIndex = 0;
            }
            catch { }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClass.SelectedValue == null)
            {
                MessageBox.Show("Select a class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _fromClassID = Convert.ToInt32(cmbClass.SelectedValue);
            _rows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT e.EnrollmentID, e.StudentID, s.FullName,
                           ISNULL(e.RollNumber,'') AS RollNumber,
                           ISNULL(s.RegistrationNumber,'') AS RegistrationNumber
                    FROM dbo.EnrollmentTable e
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    WHERE e.ClassID = @ClassID AND e.AcademicYearID = @YearID
                      AND e.Status = 'Active' AND s.Status = 'FinalApproved'
                    ORDER BY e.RollNumber, s.FullName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", _fromClassID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _fromYearID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    _rows.Add(new PromotionRow
                    {
                        IsSelected = true,
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        StudentID = Convert.ToInt32(row["StudentID"]),
                        FullName = row["FullName"].ToString() ?? "",
                        RollNumber = row["RollNumber"].ToString() ?? "",
                        RegistrationNumber = row["RegistrationNumber"].ToString() ?? "",
                        NotPromotedAction = "Held Back"
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (PromotionRow row in _rows) row.IsSelected = true;
            dgStudents.Items.Refresh();
        }

        private void btnPromote_Click(object sender, RoutedEventArgs e)
        {
            if (_toClassID == null)
            {
                MessageBox.Show("This class has no next class configured.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbTargetYear.SelectedValue == null)
            {
                MessageBox.Show("Select the target academic year.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_rows.Count == 0)
            {
                MessageBox.Show("Load students first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int targetYearID = Convert.ToInt32(cmbTargetYear.SelectedValue);
            int? targetSectionID = cmbTargetSection.SelectedValue != null
                ? Convert.ToInt32(cmbTargetSection.SelectedValue) : null;

            var promoted = _rows.Where(r => r.IsSelected).ToList();
            var notPromoted = _rows.Where(r => !r.IsSelected).ToList();

            if (promoted.Count > 0 && targetSectionID == null)
            {
                MessageBox.Show("Select a target section for promoted students.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int adminID = DatabaseHelper.GetAdminUserId();
            if (adminID == 0)
            {
                MessageBox.Show("Log in as admin first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show(
                    $"Process {_rows.Count} student(s)?\n" +
                    $"Promote: {promoted.Count}  |  Not promoted: {notPromoted.Count}",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            int ok = 0;
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                decimal promotedMonthly = 0, promotedAdmission = 0;
                decimal heldMonthly = 0, heldAdmission = 0;
                SqlCommand promotedFeeCmd = new SqlCommand(
                    "SELECT MonthlyFee, AdmissionFee FROM dbo.FeeStructureTable WHERE ClassID = @CID AND YearID = @YID", con);
                promotedFeeCmd.Parameters.AddWithValue("@CID", _toClassID.Value);
                promotedFeeCmd.Parameters.AddWithValue("@YID", targetYearID);
                using (var fr = promotedFeeCmd.ExecuteReader())
                {
                    if (fr.Read())
                    {
                        promotedMonthly = Convert.ToDecimal(fr["MonthlyFee"]);
                        promotedAdmission = Convert.ToDecimal(fr["AdmissionFee"]);
                    }
                }
                SqlCommand heldFeeCmd = new SqlCommand(
                    "SELECT MonthlyFee, AdmissionFee FROM dbo.FeeStructureTable WHERE ClassID = @CID AND YearID = @YID", con);
                heldFeeCmd.Parameters.AddWithValue("@CID", _fromClassID);
                heldFeeCmd.Parameters.AddWithValue("@YID", targetYearID);
                using (var hr = heldFeeCmd.ExecuteReader())
                {
                    if (hr.Read())
                    {
                        heldMonthly = Convert.ToDecimal(hr["MonthlyFee"]);
                        heldAdmission = Convert.ToDecimal(hr["AdmissionFee"]);
                    }
                }

                // Next roll number seed for target section
                int rollSeq = 0;
                if (targetSectionID.HasValue)
                {
                    object? cnt = new SqlCommand(@"
                        SELECT COUNT(*) FROM dbo.EnrollmentTable
                        WHERE SectionID = @SID AND AcademicYearID = @YID AND RollNumber IS NOT NULL", con)
                    {
                        Parameters = { new SqlParameter("@SID", targetSectionID.Value), new SqlParameter("@YID", targetYearID) }
                    }.ExecuteScalar();
                    rollSeq = Convert.ToInt32(cnt);
                }

                // Per-section roll counters for held-back students in target year (same class).
                var heldRollBySection = new Dictionary<int?, int>();
                using (var seedReader = new SqlCommand(@"
                    SELECT SectionID, COUNT(*) AS Cnt
                    FROM dbo.EnrollmentTable
                    WHERE ClassID = @CID AND AcademicYearID = @YID AND RollNumber IS NOT NULL
                    GROUP BY SectionID", con).ExecuteReader())
                {
                    while (seedReader.Read())
                    {
                        int? sid = seedReader["SectionID"] == DBNull.Value
                            ? null : Convert.ToInt32(seedReader["SectionID"]);
                        heldRollBySection[sid] = Convert.ToInt32(seedReader["Cnt"]);
                    }
                }

                using SqlTransaction tx = con.BeginTransaction();
                try
                {
                foreach (PromotionRow row in _rows)
                {
                        if (row.IsSelected)
                        {
                            // Close current-year enrollment
                            SqlCommand close = new SqlCommand(@"
                                UPDATE dbo.EnrollmentTable SET Status = 'Promoted'
                                WHERE EnrollmentID = @EID", con, tx);
                            close.Parameters.AddWithValue("@EID", row.EnrollmentID);
                            close.ExecuteNonQuery();

                            rollSeq++;
                            string roll = rollSeq.ToString("D2");

                            // New enrollment in target year + next class
                            SqlCommand ins = new SqlCommand(@"
                                INSERT INTO dbo.EnrollmentTable
                                    (StudentID, ClassID, AcademicYearID, SectionID, RollNumber,
                                     AdmissionFee, MonthlyFee, ActualMonthlyFee, ActualAdmissionFee, Status)
                                VALUES
                                    (@SID, @ClassID, @YearID, @SectionID, @Roll,
                                     @Adm, @Mon, @Mon, @Adm, 'Active');
                                SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx);
                            ins.Parameters.AddWithValue("@SID", row.StudentID);
                            ins.Parameters.AddWithValue("@ClassID", _toClassID.Value);
                            ins.Parameters.AddWithValue("@YearID", targetYearID);
                            ins.Parameters.AddWithValue("@SectionID", (object?)targetSectionID ?? DBNull.Value);
                            ins.Parameters.AddWithValue("@Roll", roll);
                            ins.Parameters.AddWithValue("@Adm", promotedAdmission);
                            ins.Parameters.AddWithValue("@Mon", promotedMonthly);
                            int newEnrollId = Convert.ToInt32(ins.ExecuteScalar());

                            SqlCommand hist = new SqlCommand(@"
                                INSERT INTO dbo.PromotionHistoryTable
                                    (StudentID, FromClassID, ToClassID, FromYearID, ToYearID,
                                     PromotionStatus, PromotedByAdminID, PromotedOn)
                                VALUES
                                    (@SID, @FromC, @ToC, @FromY, @ToY, 'Promoted', @Admin, GETDATE())", con, tx);
                            hist.Parameters.AddWithValue("@SID", row.StudentID);
                            hist.Parameters.AddWithValue("@FromC", _fromClassID);
                            hist.Parameters.AddWithValue("@ToC", _toClassID.Value);
                            hist.Parameters.AddWithValue("@FromY", _fromYearID);
                            hist.Parameters.AddWithValue("@ToY", targetYearID);
                            hist.Parameters.AddWithValue("@Admin", adminID);
                            hist.ExecuteNonQuery();

                            SqlCommand prom = new SqlCommand(@"
                                INSERT INTO dbo.PromotionTable
                                    (EnrollmentID, FromClassID, ToClassID, AcademicYearID, PromotedByAdminID)
                                VALUES (@NEID, @FromC, @ToC, @FromY, @Admin)", con, tx);
                            prom.Parameters.AddWithValue("@NEID", newEnrollId);
                            prom.Parameters.AddWithValue("@FromC", _fromClassID);
                            prom.Parameters.AddWithValue("@ToC", _toClassID.Value);
                            prom.Parameters.AddWithValue("@FromY", _fromYearID);
                            prom.Parameters.AddWithValue("@Admin", adminID);
                            prom.ExecuteNonQuery();
                        }
                        else if (row.NotPromotedAction == "Struck Off")
                        {
                            SqlCommand strike = new SqlCommand(@"
                                UPDATE dbo.EnrollmentTable
                                SET Status = 'Left', LeftOn = CAST(GETDATE() AS DATE),
                                    LeftReason = 'Struck off during promotion'
                                WHERE EnrollmentID = @EID", con, tx);
                            strike.Parameters.AddWithValue("@EID", row.EnrollmentID);
                            strike.ExecuteNonQuery();

                            SqlCommand hist = new SqlCommand(@"
                                INSERT INTO dbo.PromotionHistoryTable
                                    (StudentID, FromClassID, ToClassID, FromYearID, ToYearID,
                                     PromotionStatus, PromotedByAdminID, PromotedOn, OverrideReason)
                                VALUES
                                    (@SID, @FromC, @FromC, @FromY, @FromY, 'StruckOff', @Admin, GETDATE(), 'Struck off')", con, tx);
                            hist.Parameters.AddWithValue("@SID", row.StudentID);
                            hist.Parameters.AddWithValue("@FromC", _fromClassID);
                            hist.Parameters.AddWithValue("@FromY", _fromYearID);
                            hist.Parameters.AddWithValue("@Admin", adminID);
                            hist.ExecuteNonQuery();
                        }
                        else // Held Back — same class next year
                        {
                            SqlCommand close = new SqlCommand(@"
                                UPDATE dbo.EnrollmentTable SET Status = 'Promoted'
                                WHERE EnrollmentID = @EID", con, tx);
                            close.Parameters.AddWithValue("@EID", row.EnrollmentID);
                            close.ExecuteNonQuery();

                            // Roll in same class section — keep same section if possible
                            int? sectionId = null;
                            object? secObj = new SqlCommand(
                                "SELECT SectionID FROM dbo.EnrollmentTable WHERE EnrollmentID = @EID", con, tx)
                            { Parameters = { new SqlParameter("@EID", row.EnrollmentID) } }.ExecuteScalar();
                            if (secObj != null && secObj != DBNull.Value) sectionId = Convert.ToInt32(secObj);

                            if (!heldRollBySection.ContainsKey(sectionId))
                                heldRollBySection[sectionId] = 0;
                            heldRollBySection[sectionId]++;
                            string heldRoll = heldRollBySection[sectionId].ToString("D2");

                            SqlCommand ins = new SqlCommand(@"
                                INSERT INTO dbo.EnrollmentTable
                                    (StudentID, ClassID, AcademicYearID, SectionID, RollNumber,
                                     AdmissionFee, MonthlyFee, ActualMonthlyFee, ActualAdmissionFee, Status)
                                VALUES
                                    (@SID, @ClassID, @YearID, @SectionID, @Roll,
                                     @Adm, @Mon, @Mon, @Adm, 'Active')", con, tx);
                            ins.Parameters.AddWithValue("@SID", row.StudentID);
                            ins.Parameters.AddWithValue("@ClassID", _fromClassID);
                            ins.Parameters.AddWithValue("@YearID", targetYearID);
                            ins.Parameters.AddWithValue("@SectionID", (object?)sectionId ?? DBNull.Value);
                            ins.Parameters.AddWithValue("@Roll", heldRoll);
                            ins.Parameters.AddWithValue("@Adm", heldAdmission);
                            ins.Parameters.AddWithValue("@Mon", heldMonthly);
                            ins.ExecuteNonQuery();

                            SqlCommand hist = new SqlCommand(@"
                                INSERT INTO dbo.PromotionHistoryTable
                                    (StudentID, FromClassID, ToClassID, FromYearID, ToYearID,
                                     PromotionStatus, PromotedByAdminID, PromotedOn, OverrideReason)
                                VALUES
                                    (@SID, @FromC, @FromC, @FromY, @ToY, 'HeldBack', @Admin, GETDATE(), 'Held back')", con, tx);
                            hist.Parameters.AddWithValue("@SID", row.StudentID);
                            hist.Parameters.AddWithValue("@FromC", _fromClassID);
                            hist.Parameters.AddWithValue("@FromY", _fromYearID);
                            hist.Parameters.AddWithValue("@ToY", targetYearID);
                            hist.Parameters.AddWithValue("@Admin", adminID);
                            hist.ExecuteNonQuery();
                        }
                }

                    ok = _rows.Count;
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }

                MessageBox.Show($"Processed {ok} student(s) successfully.", "Done",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                btnLoad_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

        public class PromotionRow : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler? PropertyChanged;
            private bool _isSelected = true;
            public bool IsSelected
            {
                get => _isSelected;
                set { _isSelected = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected))); }
            }
            public int EnrollmentID { get; set; }
            public int StudentID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public string RegistrationNumber { get; set; } = "";
            public string NotPromotedAction { get; set; } = "Held Back"; // or "Struck Off"
        }
    }
}
