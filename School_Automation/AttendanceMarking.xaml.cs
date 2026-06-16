using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    /// <summary>Admin fallback: mark attendance for any class/section when no incharge is assigned.</summary>
    public partial class AttendanceMarking : Window
    {
        private int _yearID;
        private readonly ObservableCollection<AttendanceRow> _rows = new();

        public AttendanceMarking()
        {
            InitializeComponent();
            dpDate.SelectedDate = DateTime.Today;
            dgAttendance.ItemsSource = _rows;

            if (!DatabaseHelper.EnsureActiveYear(out _yearID))
            {
                MessageBox.Show("Set an active academic year first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DatabaseHelper.FillClasses(cmbClass);
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cmbSection.ItemsSource = null;
            if (cmbClass.SelectedValue == null) return;
            int classId = Convert.ToInt32(cmbClass.SelectedValue);
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT SectionID, SectionName FROM dbo.SectionTable
                    WHERE ClassID = @CID AND IsActive = 1 ORDER BY SectionName", con);
                da.SelectCommand!.Parameters.AddWithValue("@CID", classId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbSection.ItemsSource = dt.DefaultView;
                cmbSection.DisplayMemberPath = "SectionName";
                cmbSection.SelectedValuePath = "SectionID";
                if (dt.Rows.Count == 1) cmbSection.SelectedIndex = 0;
            }
            catch { }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSection.SelectedValue == null || dpDate.SelectedDate == null)
            {
                MessageBox.Show("Select class, section, and date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int sectionId = Convert.ToInt32(cmbSection.SelectedValue);
            DateTime date = dpDate.SelectedDate.Value.Date;
            _rows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT e.EnrollmentID, s.FullName, ISNULL(e.RollNumber,'') AS RollNumber,
                           a.AttendanceID, ISNULL(a.Status,'Present') AS Status,
                           a.LeaveType, a.LeaveReason
                    FROM dbo.EnrollmentTable e
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.AttendanceTable a ON a.EnrollmentID = e.EnrollmentID AND a.[Date] = @Date
                    WHERE e.SectionID = @SectionID AND e.AcademicYearID = @YearID
                      AND e.Status = 'Active' AND s.Status = 'FinalApproved'
                    ORDER BY e.RollNumber", con);
                da.SelectCommand!.Parameters.AddWithValue("@SectionID", sectionId);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                da.SelectCommand.Parameters.AddWithValue("@Date", date);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    _rows.Add(new AttendanceRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        AttendanceID = row["AttendanceID"] == DBNull.Value ? null : Convert.ToInt32(row["AttendanceID"]),
                        FullName = row["FullName"].ToString() ?? "",
                        RollNumber = row["RollNumber"].ToString() ?? "",
                        Status = NormalizeStatus(row["Status"]?.ToString()),
                        LeaveType = row["LeaveType"] == DBNull.Value ? "" : row["LeaveType"].ToString()!,
                        LeaveReason = row["LeaveReason"] == DBNull.Value ? "" : row["LeaveReason"].ToString()!
                    });
                }

                if (_rows.Count == 0)
                    MessageBox.Show("No active students in this section.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string NormalizeStatus(string? status) =>
            status is "Present" or "Absent" or "Leave" ? status : "Present";

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_rows.Count == 0 || dpDate.SelectedDate == null)
            {
                MessageBox.Show("Load students first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int adminId = DatabaseHelper.GetAdminUserId();
            DateTime date = dpDate.SelectedDate.Value.Date;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                using SqlTransaction tx = con.BeginTransaction();
                try
                {
                    foreach (AttendanceRow row in _rows)
                    {
                        string st = row.Status?.Trim() ?? "";
                        if (st is not ("Present" or "Absent" or "Leave"))
                        {
                            MessageBox.Show($"Invalid status for {row.FullName}.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                            tx.Rollback();
                            return;
                        }

                        if (row.AttendanceID.HasValue)
                        {
                            SqlCommand upd = new SqlCommand(@"
                                UPDATE dbo.AttendanceTable
                                SET Status = @Status, LeaveType = @LT, LeaveReason = @LR,
                                    MarkedByTeacherID = @TID, MarkedOn = GETDATE()
                                WHERE AttendanceID = @AID", con, tx);
                            upd.Parameters.AddWithValue("@Status", st);
                            upd.Parameters.AddWithValue("@LT", st == "Leave" ? row.LeaveType : (object)DBNull.Value);
                            upd.Parameters.AddWithValue("@LR", st == "Leave" ? row.LeaveReason : (object)DBNull.Value);
                            upd.Parameters.AddWithValue("@TID", adminId);
                            upd.Parameters.AddWithValue("@AID", row.AttendanceID.Value);
                            upd.ExecuteNonQuery();
                        }
                        else
                        {
                            SqlCommand ins = new SqlCommand(@"
                                INSERT INTO dbo.AttendanceTable
                                    (EnrollmentID, [Date], Status, LeaveType, LeaveReason, MarkedByTeacherID, MarkedOn)
                                VALUES (@EID, @Date, @Status, @LT, @LR, @TID, GETDATE())", con, tx);
                            ins.Parameters.AddWithValue("@EID", row.EnrollmentID);
                            ins.Parameters.AddWithValue("@Date", date);
                            ins.Parameters.AddWithValue("@Status", st);
                            ins.Parameters.AddWithValue("@LT", st == "Leave" ? row.LeaveType : (object)DBNull.Value);
                            ins.Parameters.AddWithValue("@LR", st == "Leave" ? row.LeaveReason : (object)DBNull.Value);
                            ins.Parameters.AddWithValue("@TID", adminId);
                            ins.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }

                MessageBox.Show("Attendance saved.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                btnLoad_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAllPresent_Click(object sender, RoutedEventArgs e)
        {
            foreach (AttendanceRow row in _rows) row.Status = "Present";
            dgAttendance.Items.Refresh();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

        public class AttendanceRow
        {
            public int EnrollmentID { get; set; }
            public int? AttendanceID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public string Status { get; set; } = "Present";
            public string LeaveType { get; set; } = "";
            public string LeaveReason { get; set; } = "";
        }
    }
}
