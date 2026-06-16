using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class TeacherAssignment : Window
    {
        public TeacherAssignment()
        {
            InitializeComponent();
            LoadTeachers();
            LoadClasses();
            LoadAssignments();
        }

        private void LoadTeachers()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT TeacherID, FullName
                      FROM dbo.TeacherTable
                      WHERE Status IN ('Approved','FinalApproved')
                      ORDER BY FullName", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbTeacher.ItemsSource = dt.DefaultView;
                cmbTeacher.DisplayMemberPath = "FullName";
                cmbTeacher.SelectedValuePath = "TeacherID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teachers:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadClasses()
        {
            try
            {
                DatabaseHelper.FillClasses(cmbClass);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading classes:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSections(int classID)
        {
            try
            {
                DatabaseHelper.FillSectionsForClass(cmbSection, classID);
                if (cmbSection.Items.Count == 1)
                    cmbSection.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sections:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSubjects(int classID)
        {
            try
            {
                DatabaseHelper.FillSubjectsForClass(cmbSubject, classID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading subjects:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAssignments()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT ta.AssignmentID,
                           t.FullName   AS TeacherName,
                           c.ClassName,
                           ISNULL(sec.SectionName, 'All') AS SectionName,
                           s.SubjectName,
                           a.YearName
                    FROM dbo.TeacherAssignmentTable ta
                    JOIN dbo.TeacherTable          t   ON ta.TeacherID  = t.TeacherID
                    JOIN dbo.ClassTable            c   ON ta.ClassID    = c.ClassID
                    JOIN dbo.SubjectTable          s   ON ta.SubjectID  = s.SubjectID
                    JOIN dbo.AcademicYearTable     a   ON ta.YearID     = a.YearID
                    LEFT JOIN dbo.SectionTable     sec ON ta.SectionID = sec.SectionID
                    ORDER BY ta.AssignmentID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgAssignments.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assignments:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbTeacher_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTeacher.SelectedItem == null) return;

            DataRowView row = (DataRowView)cmbTeacher.SelectedItem;
            txtTeacherInfo.Text = $"Selected: {row["FullName"]}";
            pnlTeacherInfo.Visibility = Visibility.Visible;
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbClass.SelectedValue == null) return;
            int classID = Convert.ToInt32(cmbClass.SelectedValue);
            LoadSections(classID);
            LoadSubjects(classID);
        }

        private void btnAddAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (cmbTeacher.SelectedValue == null)
            { MessageBox.Show("Please select a Teacher.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (cmbClass.SelectedValue == null)
            { MessageBox.Show("Please select a Class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (cmbSection.SelectedValue == null)
            { MessageBox.Show("Please select a Section.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (cmbSubject.SelectedValue == null)
            { MessageBox.Show("Please select a Subject.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (!DatabaseHelper.EnsureActiveYear(out int yearID))
            {
                MessageBox.Show(
                    "No active academic year found!\nPlease set up an academic year first.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int teacherID = Convert.ToInt32(cmbTeacher.SelectedValue);
            int classID = Convert.ToInt32(cmbClass.SelectedValue);
            int sectionID = Convert.ToInt32(cmbSection.SelectedValue);
            int subjectID = Convert.ToInt32(cmbSubject.SelectedValue);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                string checkQuery = @"
                    SELECT COUNT(*) FROM dbo.TeacherAssignmentTable
                    WHERE TeacherID = @TeacherID
                    AND   ClassID   = @ClassID
                    AND   SubjectID = @SubjectID
                    AND   SectionID = @SectionID
                    AND   YearID    = @YearID";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@TeacherID", teacherID);
                checkCmd.Parameters.AddWithValue("@ClassID", classID);
                checkCmd.Parameters.AddWithValue("@SubjectID", subjectID);
                checkCmd.Parameters.AddWithValue("@SectionID", sectionID);
                checkCmd.Parameters.AddWithValue("@YearID", yearID);

                if ((int)checkCmd.ExecuteScalar()! > 0)
                {
                    MessageBox.Show(
                        "This assignment already exists for this section!",
                        "Duplicate", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.TeacherAssignmentTable
                        (TeacherID, ClassID, SubjectID, SectionID, YearID)
                    VALUES
                        (@TeacherID, @ClassID, @SubjectID, @SectionID, @YearID)", con);
                cmd.Parameters.AddWithValue("@TeacherID", teacherID);
                cmd.Parameters.AddWithValue("@ClassID", classID);
                cmd.Parameters.AddWithValue("@SubjectID", subjectID);
                cmd.Parameters.AddWithValue("@SectionID", sectionID);
                cmd.Parameters.AddWithValue("@YearID", yearID);
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Teacher assigned successfully!",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                cmbTeacher.SelectedIndex = -1;
                cmbClass.SelectedIndex = -1;
                cmbSection.ItemsSource = null;
                cmbSubject.ItemsSource = null;
                pnlTeacherInfo.Visibility = Visibility.Collapsed;

                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeleteAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            int assignmentID = Convert.ToInt32(btn.Tag);

            if (MessageBox.Show(
                    "Are you sure you want to remove this assignment?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM dbo.TeacherAssignmentTable WHERE AssignmentID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", assignmentID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Assignment removed successfully!",
                    "Done", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadAssignments();

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}
