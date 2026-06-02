using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class TeacherAssignment : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        public TeacherAssignment()
        {
            InitializeComponent();
            LoadTeachers();
            LoadClasses();
            LoadAssignments();
        }

        // ─── Load Teachers ────────────────────────────────────────────────
        private void LoadTeachers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        @"SELECT TeacherID, FullName
                          FROM dbo.TeacherTable
                          WHERE Status = 'Approved'
                          ORDER BY FullName", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbTeacher.ItemsSource = dt.DefaultView;
                    cmbTeacher.DisplayMemberPath = "FullName";
                    cmbTeacher.SelectedValuePath = "TeacherID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teachers:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Classes ─────────────────────────────────────────────────
        private void LoadClasses()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT ClassID, ClassName FROM dbo.ClassTable ORDER BY ClassID", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbClass.ItemsSource = dt.DefaultView;
                    cmbClass.DisplayMemberPath = "ClassName";
                    cmbClass.SelectedValuePath = "ClassID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading classes:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load Subjects by Class ───────────────────────────────────────
        private void LoadSubjects(int classID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        @"SELECT SubjectID, SubjectName
                          FROM dbo.SubjectTable
                          WHERE ClassID = @ClassID
                          ORDER BY SubjectName", con);
                    da.SelectCommand.Parameters.AddWithValue("@ClassID", classID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbSubject.ItemsSource = dt.DefaultView;
                    cmbSubject.DisplayMemberPath = "SubjectName";
                    cmbSubject.SelectedValuePath = "SubjectID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading subjects:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Load All Assignments ─────────────────────────────────────────
        private void LoadAssignments()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(@"
                        SELECT ta.AssignmentID,
                               t.FullName   AS TeacherName,
                               c.ClassName,
                               s.SubjectName,
                               a.YearName
                        FROM dbo.TeacherAssignmentTable ta
                        JOIN dbo.TeacherTable          t  ON ta.TeacherID  = t.TeacherID
                        JOIN dbo.ClassTable            c  ON ta.ClassID    = c.ClassID
                        JOIN dbo.SubjectTable          s  ON ta.SubjectID  = s.SubjectID
                        JOIN dbo.AcademicYearTable     a  ON ta.YearID     = a.YearID
                        ORDER BY ta.AssignmentID DESC", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgAssignments.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assignments:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Get Active Academic Year ─────────────────────────────────────
        private int GetActiveYearID()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"
                    SELECT TOP 1 YearID
                    FROM dbo.AcademicYearTable
                    WHERE IsActive = 1";
                object result = new SqlCommand(query, con).ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        // ─── Teacher Selected → Show Info ─────────────────────────────────
        private void cmbTeacher_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (cmbTeacher.SelectedItem == null) return;

            DataRowView row = (DataRowView)cmbTeacher.SelectedItem;
            txtTeacherInfo.Text = $"Selected: {row["FullName"]}";
            pnlTeacherInfo.Visibility = Visibility.Visible;
        }

        // ─── Class Selected → Load Subjects ──────────────────────────────
        private void cmbClass_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (cmbClass.SelectedValue != null)
                LoadSubjects(Convert.ToInt32(cmbClass.SelectedValue));
        }

        // ─── Add Assignment ───────────────────────────────────────────────
        private void btnAddAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (cmbTeacher.SelectedValue == null)
            { MessageBox.Show("Please select a Teacher.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (cmbClass.SelectedValue == null)
            { MessageBox.Show("Please select a Class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (cmbSubject.SelectedValue == null)
            { MessageBox.Show("Please select a Subject.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            int yearID = GetActiveYearID();
            if (yearID == 0)
            {
                MessageBox.Show(
                    "No active academic year found!\nPlease set up an academic year first.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int teacherID = Convert.ToInt32(cmbTeacher.SelectedValue);
            int classID = Convert.ToInt32(cmbClass.SelectedValue);
            int subjectID = Convert.ToInt32(cmbSubject.SelectedValue);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if assignment already exists
                    string checkQuery = @"
                        SELECT COUNT(*) FROM dbo.TeacherAssignmentTable
                        WHERE TeacherID = @TeacherID
                        AND   ClassID   = @ClassID
                        AND   SubjectID = @SubjectID
                        AND   YearID    = @YearID";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@TeacherID", teacherID);
                    checkCmd.Parameters.AddWithValue("@ClassID", classID);
                    checkCmd.Parameters.AddWithValue("@SubjectID", subjectID);
                    checkCmd.Parameters.AddWithValue("@YearID", yearID);

                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show(
                            "This assignment already exists!",
                            "Duplicate", MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    // Insert assignment
                    string query = @"
                        INSERT INTO dbo.TeacherAssignmentTable
                            (TeacherID, ClassID, SubjectID, YearID)
                        VALUES
                            (@TeacherID, @ClassID, @SubjectID, @YearID)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@TeacherID", teacherID);
                    cmd.Parameters.AddWithValue("@ClassID", classID);
                    cmd.Parameters.AddWithValue("@SubjectID", subjectID);
                    cmd.Parameters.AddWithValue("@YearID", yearID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Teacher assigned successfully!",
                        "Success", MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Reset dropdowns
                    cmbTeacher.SelectedIndex = -1;
                    cmbClass.SelectedIndex = -1;
                    cmbSubject.SelectedIndex = -1;
                    pnlTeacherInfo.Visibility = Visibility.Collapsed;

                    LoadAssignments();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Delete Assignment ────────────────────────────────────────────
        private void btnDeleteAssignment_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int assignmentID = Convert.ToInt32(btn.Tag);

            MessageBoxResult confirm = MessageBox.Show(
                "Are you sure you want to remove this assignment?",
                "Confirm", MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.No) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        DELETE FROM dbo.TeacherAssignmentTable
                        WHERE AssignmentID = @ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", assignmentID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Assignment removed successfully!",
                    "Done", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Refresh ──────────────────────────────────────────────────────
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAssignments();
        }

        // ─── Close ────────────────────────────────────────────────────────
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}