using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class ResultsEntry : Window
    {
        private int _yearID;
        private readonly ObservableCollection<ResultEntryRow> _entryRows = new();

        public ResultsEntry()
        {
            InitializeComponent();
            dgResults.ItemsSource = _entryRows;
            cmbSpell.SelectedIndex = 0;

            if (!DatabaseHelper.EnsureActiveYear(out _yearID))
            {
                MessageBox.Show("Set an active academic year first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DatabaseHelper.FillClasses(cmbClass);
            DatabaseHelper.FillApprovedTeachers(cmbTeacher);
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbClass.SelectedValue != null)
                DatabaseHelper.FillSubjectsForClass(cmbSubject, Convert.ToInt32(cmbClass.SelectedValue));
        }

        private void btnLoadResults_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClass.SelectedValue == null || cmbSubject.SelectedValue == null || cmbSpell.SelectedItem == null)
            {
                MessageBox.Show("Select class, subject, and spell.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int classID = Convert.ToInt32(cmbClass.SelectedValue);
            int subjectID = Convert.ToInt32(cmbSubject.SelectedValue);
            string spell = ((ComboBoxItem)cmbSpell.SelectedItem).Content.ToString()!;
            _entryRows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT e.EnrollmentID, s.FullName,
                           ISNULL(r.MarksObtained, 0) AS MarksObtained,
                           ISNULL(r.TotalMarks, 100) AS TotalMarks,
                           ISNULL(r.Grade, '') AS Grade
                    FROM dbo.EnrollmentTable e
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    LEFT JOIN dbo.ResultTable r
                        ON r.EnrollmentID = e.EnrollmentID
                       AND r.SubjectID = @SubjectID AND r.SpellName = @Spell
                    WHERE e.ClassID = @ClassID AND e.AcademicYearID = @YearID
                      AND e.Status = 'Active' AND s.Status = 'Approved'
                    ORDER BY s.FullName";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                da.SelectCommand.Parameters.AddWithValue("@SubjectID", subjectID);
                da.SelectCommand.Parameters.AddWithValue("@Spell", spell);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    int obtained = Convert.ToInt32(row["MarksObtained"]);
                    int total = Convert.ToInt32(row["TotalMarks"]);
                    if (total <= 0) total = 100;
                    _entryRows.Add(new ResultEntryRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        FullName = row["FullName"].ToString() ?? "",
                        MarksObtained = obtained,
                        TotalMarks = total,
                        Grade = string.IsNullOrEmpty(row["Grade"]?.ToString())
                            ? DatabaseHelper.CalculateGrade(obtained, total)
                            : row["Grade"]!.ToString()!
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSaveResults_Click(object sender, RoutedEventArgs e)
        {
            if (cmbTeacher.SelectedValue == null || cmbSubject.SelectedValue == null || cmbSpell.SelectedItem == null || _entryRows.Count == 0)
            {
                MessageBox.Show("Load students and select teacher first.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int teacherID = Convert.ToInt32(cmbTeacher.SelectedValue);
            int subjectID = Convert.ToInt32(cmbSubject.SelectedValue);
            string spell = ((ComboBoxItem)cmbSpell.SelectedItem).Content.ToString()!;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (ResultEntryRow row in _entryRows)
                {
                    if (row.MarksObtained < 0 || row.TotalMarks <= 0 || row.MarksObtained > row.TotalMarks)
                    {
                        MessageBox.Show($"Invalid marks for {row.FullName}.", "Validation",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string grade = DatabaseHelper.CalculateGrade(row.MarksObtained, row.TotalMarks);
                    row.Grade = grade;

                    string merge = @"
                        MERGE dbo.ResultTable AS t
                        USING (SELECT @EnrollmentID AS EnrollmentID, @SubjectID AS SubjectID, @Spell AS SpellName) AS s
                        ON t.EnrollmentID = s.EnrollmentID AND t.SubjectID = s.SubjectID AND t.SpellName = s.SpellName
                        WHEN MATCHED THEN
                            UPDATE SET MarksObtained = @Obtained, TotalMarks = @Total, Grade = @Grade,
                                EnteredByTeacherID = @TeacherID, Status = 'Pending',
                                ApprovedByAdminID = NULL
                        WHEN NOT MATCHED THEN
                            INSERT (EnrollmentID, SubjectID, SpellName, MarksObtained, TotalMarks, Grade,
                                    EnteredByTeacherID, Status)
                            VALUES (@EnrollmentID, @SubjectID, @Spell, @Obtained, @Total, @Grade, @TeacherID, 'Pending');";

                    SqlCommand cmd = new SqlCommand(merge, con);
                    cmd.Parameters.AddWithValue("@EnrollmentID", row.EnrollmentID);
                    cmd.Parameters.AddWithValue("@SubjectID", subjectID);
                    cmd.Parameters.AddWithValue("@Spell", spell);
                    cmd.Parameters.AddWithValue("@Obtained", row.MarksObtained);
                    cmd.Parameters.AddWithValue("@Total", row.TotalMarks);
                    cmd.Parameters.AddWithValue("@Grade", grade);
                    cmd.Parameters.AddWithValue("@TeacherID", teacherID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Results saved (pending admin approval).", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void tabMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (tabMain.SelectedItem is TabItem tab && tab.Header?.ToString() == "Approve Results")
                LoadPendingResults();
        }

        private void LoadPendingResults()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT r.ResultID, s.FullName, sub.SubjectName, r.SpellName,
                           CAST(r.MarksObtained AS VARCHAR) + '/' + CAST(r.TotalMarks AS VARCHAR) AS MarksDisplay,
                           r.Grade
                    FROM dbo.ResultTable r
                    INNER JOIN dbo.EnrollmentTable e ON r.EnrollmentID = e.EnrollmentID
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    INNER JOIN dbo.SubjectTable sub ON r.SubjectID = sub.SubjectID
                    WHERE r.Status = 'Pending' AND e.AcademicYearID = @YearID
                    ORDER BY r.ResultID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgPendingResults.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnApproveResult_Click(object sender, RoutedEventArgs e)
        {
            if (dgPendingResults.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Select a result row.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int adminID = DatabaseHelper.GetAdminUserId();
            if (adminID == 0)
            {
                MessageBox.Show("Admin user not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int resultID = Convert.ToInt32(row["ResultID"]);
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    UPDATE dbo.ResultTable
                    SET Status = 'Approved', ApprovedByAdminID = @AdminID
                    WHERE ResultID = @ID", con);
                cmd.Parameters.AddWithValue("@AdminID", adminID);
                cmd.Parameters.AddWithValue("@ID", resultID);
                cmd.ExecuteNonQuery();
                LoadPendingResults();
                MessageBox.Show("Result approved.", "Done",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public class ResultEntryRow
        {
            public int EnrollmentID { get; set; }
            public string FullName { get; set; } = "";
            public int MarksObtained { get; set; }
            public int TotalMarks { get; set; } = 100;
            public string Grade { get; set; } = "";
        }
    }
}
