using System;
using System.Data;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class AdminDashboard : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        private string currentView = "PendingStudents";

        public AdminDashboard()
        {
            InitializeComponent();
            LoadStats();
            LoadPendingStudents();
        }

        // ─── Load Stats ───────────────────────────────────────────────────
        private void LoadStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    txtPendingStudentsCount.Text = GetCount(con,
                        "SELECT COUNT(*) FROM dbo.StudentTable WHERE Status='Pending'");
                    txtPendingTeachersCount.Text = GetCount(con,
                        "SELECT COUNT(*) FROM dbo.TeacherTable WHERE Status='Pending'");
                    txtTotalStudentsCount.Text = GetCount(con,
                        "SELECT COUNT(*) FROM dbo.StudentTable WHERE Status='Approved'");
                    txtTotalTeachersCount.Text = GetCount(con,
                        "SELECT COUNT(*) FROM dbo.TeacherTable WHERE Status='Approved'");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stats:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCount(SqlConnection con, string query)
        {
            return new SqlCommand(query, con).ExecuteScalar().ToString();
        }

        // ─── Load Pending Students ────────────────────────────────────────
        private void LoadPendingStudents()
        {
            currentView = "PendingStudents";
            txtGridTitle.Text = "Pending Student Requests";

            dgMain.Columns.Clear();
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "ID", Binding = new System.Windows.Data.Binding("StudentID"), Width = 50 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Full Name", Binding = new System.Windows.Data.Binding("FullName"), Width = 150 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Class", Binding = new System.Windows.Data.Binding("ClassName"), Width = 100 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Phone", Binding = new System.Windows.Data.Binding("PhoneNumber"), Width = 120 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Status", Binding = new System.Windows.Data.Binding("Status"), Width = 90 });

            LoadData(@"SELECT s.StudentID, s.FullName, c.ClassName,
                              s.PhoneNumber, s.Status
                       FROM dbo.StudentTable s
                       JOIN dbo.ClassTable c ON s.ClassID = c.ClassID
                       WHERE s.Status = 'Pending'");
        }

        // ─── Load Pending Teachers ────────────────────────────────────────
        private void LoadPendingTeachers()
        {
            currentView = "PendingTeachers";
            txtGridTitle.Text = "Pending Teacher Requests";

            dgMain.Columns.Clear();
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "ID", Binding = new System.Windows.Data.Binding("TeacherID"), Width = 50 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Full Name", Binding = new System.Windows.Data.Binding("FullName"), Width = 150 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Qualification", Binding = new System.Windows.Data.Binding("Qualification"), Width = 120 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Phone", Binding = new System.Windows.Data.Binding("PhoneNumber"), Width = 120 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Status", Binding = new System.Windows.Data.Binding("Status"), Width = 90 });

            LoadData(@"SELECT TeacherID, FullName, Qualification,
                              PhoneNumber, Status
                       FROM dbo.TeacherTable
                       WHERE Status = 'Pending'");
        }

        // ─── Load All Students ────────────────────────────────────────────
        private void LoadAllStudents()
        {
            currentView = "AllStudents";
            txtGridTitle.Text = "All Approved Students";

            dgMain.Columns.Clear();
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "ID", Binding = new System.Windows.Data.Binding("StudentID"), Width = 50 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Full Name", Binding = new System.Windows.Data.Binding("FullName"), Width = 150 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Class", Binding = new System.Windows.Data.Binding("ClassName"), Width = 100 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Phone", Binding = new System.Windows.Data.Binding("PhoneNumber"), Width = 120 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Registered On", Binding = new System.Windows.Data.Binding("RegisteredOn"), Width = 130 });

            LoadData(@"SELECT s.StudentID, s.FullName, c.ClassName,
                              s.PhoneNumber, s.RegisteredOn
                       FROM dbo.StudentTable s
                       JOIN dbo.ClassTable c ON s.ClassID = c.ClassID
                       WHERE s.Status = 'Approved'");
        }

        // ─── Load All Teachers ────────────────────────────────────────────
        private void LoadAllTeachers()
        {
            currentView = "AllTeachers";
            txtGridTitle.Text = "All Approved Teachers";

            dgMain.Columns.Clear();
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "ID", Binding = new System.Windows.Data.Binding("TeacherID"), Width = 50 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Full Name", Binding = new System.Windows.Data.Binding("FullName"), Width = 150 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Qualification", Binding = new System.Windows.Data.Binding("Qualification"), Width = 120 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Phone", Binding = new System.Windows.Data.Binding("PhoneNumber"), Width = 120 });
            dgMain.Columns.Add(new System.Windows.Controls.DataGridTextColumn
            { Header = "Registered On", Binding = new System.Windows.Data.Binding("RegisteredOn"), Width = 130 });

            LoadData(@"SELECT TeacherID, FullName, Qualification,
                              PhoneNumber, RegisteredOn
                       FROM dbo.TeacherTable
                       WHERE Status = 'Approved'");
        }

        // ─── Generic Data Loader ──────────────────────────────────────────
        private void LoadData(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgMain.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Approve ──────────────────────────────────────────────────────
        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (dgMain.SelectedItem == null)
            {
                MessageBox.Show("Please select a record first.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgMain.SelectedItem;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = currentView == "PendingStudents"
                        ? "UPDATE dbo.StudentTable SET Status='Approved' WHERE StudentID=@ID"
                        : "UPDATE dbo.TeacherTable SET Status='Approved' WHERE TeacherID=@ID";

                    string idColumn = currentView == "PendingStudents" ? "StudentID" : "TeacherID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", row[idColumn]);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record approved successfully!",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadStats();
                if (currentView == "PendingStudents") LoadPendingStudents();
                else LoadPendingTeachers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Reject ───────────────────────────────────────────────────────
        private void btnReject_Click(object sender, RoutedEventArgs e)
        {
            if (dgMain.SelectedItem == null)
            {
                MessageBox.Show("Please select a record first.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgMain.SelectedItem;

            MessageBoxResult confirm = MessageBox.Show(
                "Are you sure you want to reject this record?",
                "Confirm Reject", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.No) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = currentView == "PendingStudents"
                        ? "UPDATE dbo.StudentTable SET Status='Rejected' WHERE StudentID=@ID"
                        : "UPDATE dbo.TeacherTable SET Status='Rejected' WHERE TeacherID=@ID";

                    string idColumn = currentView == "PendingStudents" ? "StudentID" : "TeacherID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", row[idColumn]);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record rejected.",
                    "Done", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadStats();
                if (currentView == "PendingStudents") LoadPendingStudents();
                else LoadPendingTeachers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Sidebar Navigation ───────────────────────────────────────────
        private void btnPendingStudents_Click(object sender, RoutedEventArgs e) => LoadPendingStudents();
        private void btnPendingTeachers_Click(object sender, RoutedEventArgs e) => LoadPendingTeachers();
        private void btnAllStudents_Click(object sender, RoutedEventArgs e) => LoadAllStudents();
        private void btnAllTeachers_Click(object sender, RoutedEventArgs e) => LoadAllTeachers();
        private void btnAssignTeacher_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Teacher Assignment Panel coming soon!",
                "Coming Soon", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LandingPage landing = new LandingPage();
            landing.Show();
            this.Close();
        }

        private void btnExamSchedule_Click(object sender, RoutedEventArgs e)
        {
            ExamSchedule examForm = new ExamSchedule();
            examForm.Show();
        }
    }
}