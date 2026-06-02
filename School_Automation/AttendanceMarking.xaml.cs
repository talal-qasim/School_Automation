using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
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
                MessageBox.Show("Set an active academic year first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DatabaseHelper.FillClasses(cmbClass);
            DatabaseHelper.FillApprovedTeachers(cmbTeacher);
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClass.SelectedValue == null || cmbTeacher.SelectedValue == null || dpDate.SelectedDate == null)
            {
                MessageBox.Show("Select class, teacher, and date.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int classID = Convert.ToInt32(cmbClass.SelectedValue);
            DateTime date = dpDate.SelectedDate.Value.Date;
            _rows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT e.EnrollmentID, s.FullName,
                           ISNULL(e.RollNumber, '') AS RollNumber,
                           ISNULL(a.Status, 'Present') AS Status
                    FROM dbo.EnrollmentTable e
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.AttendanceTable a
                        ON a.EnrollmentID = e.EnrollmentID AND a.[Date] = @Date
                    WHERE e.ClassID = @ClassID
                      AND e.AcademicYearID = @YearID
                      AND e.Status = 'Active'
                      AND s.Status = 'Approved'
                    ORDER BY s.FullName";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                da.SelectCommand.Parameters.AddWithValue("@Date", date);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    _rows.Add(new AttendanceRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        FullName = row["FullName"].ToString() ?? "",
                        RollNumber = row["RollNumber"].ToString() ?? "",
                        Status = NormalizeStatus(row["Status"]?.ToString())
                    });
                }

                if (_rows.Count == 0)
                    MessageBox.Show("No active students in this class.", "Info",
                        MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string NormalizeStatus(string? status)
        {
            if (status is "Present" or "Absent" or "Leave")
                return status;
            return "Present";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbTeacher.SelectedValue == null || dpDate.SelectedDate == null || _rows.Count == 0)
            {
                MessageBox.Show("Load students first.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int teacherID = Convert.ToInt32(cmbTeacher.SelectedValue);
            DateTime date = dpDate.SelectedDate.Value.Date;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (AttendanceRow row in _rows)
                {
                    string st = row.Status?.Trim() ?? "";
                    if (st is not ("Present" or "Absent" or "Leave"))
                    {
                        MessageBox.Show($"Invalid status for {row.FullName}. Use Present, Absent, or Leave.",
                            "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    row.Status = st;
                    string merge = @"
                        MERGE dbo.AttendanceTable AS t
                        USING (SELECT @EnrollmentID AS EnrollmentID, @Date AS [Date]) AS s
                        ON t.EnrollmentID = s.EnrollmentID AND t.[Date] = s.[Date]
                        WHEN MATCHED THEN
                            UPDATE SET Status = @Status, MarkedByTeacherID = @TeacherID, MarkedOn = GETDATE()
                        WHEN NOT MATCHED THEN
                            INSERT (EnrollmentID, [Date], Status, MarkedByTeacherID)
                            VALUES (@EnrollmentID, @Date, @Status, @TeacherID);";

                    SqlCommand cmd = new SqlCommand(merge, con);
                    cmd.Parameters.AddWithValue("@EnrollmentID", row.EnrollmentID);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Status", row.Status);
                    cmd.Parameters.AddWithValue("@TeacherID", teacherID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Attendance saved.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAllPresent_Click(object sender, RoutedEventArgs e)
        {
            foreach (AttendanceRow row in _rows)
                row.Status = "Present";
            dgAttendance.Items.Refresh();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

        public class AttendanceRow
        {
            public int EnrollmentID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public string Status { get; set; } = "Present";
        }
    }
}
