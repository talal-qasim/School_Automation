using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class ClassSectionManagement : Window
    {
        private DataTable _classesTable = new DataTable();

        public ClassSectionManagement()
        {
            InitializeComponent();
            LoadClasses();
        }

        // ─── Classes ──────────────────────────────────────────────────────
        private void LoadClasses()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                var da = new SqlDataAdapter(
                    @"SELECT ClassID, ClassName, ClassCode
                      FROM dbo.ClassTable
                      ORDER BY ISNULL(SortOrder, ClassID), ClassID", con);
                _classesTable = new DataTable();
                da.Fill(_classesTable);
                dgClasses.ItemsSource = _classesTable.DefaultView;

                // class picker for sections
                cmbClass.ItemsSource = _classesTable.DefaultView;
                cmbClass.DisplayMemberPath = "ClassName";
                cmbClass.SelectedValuePath = "ClassID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading classes:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSaveCodes_Click(object sender, RoutedEventArgs e)
        {
            // commit any in-progress cell edit
            dgClasses.CommitEdit(DataGridEditingUnit.Row, true);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (DataRow row in _classesTable.Rows)
                {
                    int classId = Convert.ToInt32(row["ClassID"]);
                    string? code = row["ClassCode"] == DBNull.Value
                        ? null
                        : row["ClassCode"].ToString()?.Trim().ToUpperInvariant();

                    var cmd = new SqlCommand(
                        "UPDATE dbo.ClassTable SET ClassCode = @Code WHERE ClassID = @Id", con);
                    cmd.Parameters.AddWithValue("@Code",
                        string.IsNullOrWhiteSpace(code) ? (object)DBNull.Value : code);
                    cmd.Parameters.AddWithValue("@Id", classId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Class codes saved.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadClasses();
            }
            catch (SqlException sx) when (sx.Number == 2601 || sx.Number == 2627)
            {
                MessageBox.Show("Duplicate class code. Each class code must be unique.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving codes:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Sections ─────────────────────────────────────────────────────
        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadSections();
        }

        private void LoadSections()
        {
            if (cmbClass.SelectedValue == null)
            {
                dgSections.ItemsSource = null;
                return;
            }

            try
            {
                int classId = Convert.ToInt32(cmbClass.SelectedValue);
                using SqlConnection con = DatabaseHelper.OpenConnection();
                var da = new SqlDataAdapter(
                    @"SELECT s.SectionID,
                             s.SectionName,
                             ISNULL(t.FullName, '—') AS InchargeName,
                             (SELECT COUNT(*) FROM dbo.EnrollmentTable e
                                WHERE e.SectionID = s.SectionID) AS StudentCount,
                             CASE WHEN s.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS StatusDisplay
                      FROM dbo.SectionTable s
                      LEFT JOIN dbo.TeacherTable t ON s.InchargeTeacherID = t.TeacherID
                      WHERE s.ClassID = @ClassID
                      ORDER BY s.SectionName", con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", classId);
                var dt = new DataTable();
                da.Fill(dt);
                dgSections.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sections:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddSection_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClass.SelectedValue == null)
            { MessageBox.Show("Select a class first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            string name = txtSectionName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            { MessageBox.Show("Enter a section name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                int classId = Convert.ToInt32(cmbClass.SelectedValue);
                using SqlConnection con = DatabaseHelper.OpenConnection();
                var cmd = new SqlCommand(
                    @"INSERT INTO dbo.SectionTable (ClassID, SectionName, IsActive)
                      VALUES (@ClassID, @Name, 1)", con);
                cmd.Parameters.AddWithValue("@ClassID", classId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.ExecuteNonQuery();

                txtSectionName.Clear();
                LoadSections();
            }
            catch (SqlException sx) when (sx.Number == 2601 || sx.Number == 2627)
            {
                MessageBox.Show("That section already exists for this class.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding section:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnToggleSection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            int sectionId = Convert.ToInt32(btn.Tag);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                var cmd = new SqlCommand(
                    "UPDATE dbo.SectionTable SET IsActive = 1 - IsActive WHERE SectionID = @Id", con);
                cmd.Parameters.AddWithValue("@Id", sectionId);
                cmd.ExecuteNonQuery();
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeleteSection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            int sectionId = Convert.ToInt32(btn.Tag);

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                var checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.EnrollmentTable WHERE SectionID = @Id", con);
                checkCmd.Parameters.AddWithValue("@Id", sectionId);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show(
                        $"Cannot delete: {count} student(s) are enrolled in this section.\nDeactivate it instead.",
                        "Blocked", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show("Delete this section?", "Confirm",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                var cmd = new SqlCommand("DELETE FROM dbo.SectionTable WHERE SectionID = @Id", con);
                cmd.Parameters.AddWithValue("@Id", sectionId);
                cmd.ExecuteNonQuery();
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting section:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}
