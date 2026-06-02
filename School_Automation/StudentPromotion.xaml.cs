using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class StudentPromotion : Window
    {
        private int _yearID;
        private int _fromClassID;
        private int? _toClassID;
        private readonly ObservableCollection<PromotionRow> _rows = new();

        public StudentPromotion()
        {
            InitializeComponent();
            dgStudents.ItemsSource = _rows;

            if (!DatabaseHelper.EnsureActiveYear(out _yearID))
            {
                MessageBox.Show("Set an active academic year first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DatabaseHelper.FillClasses(cmbClass);
        }

        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _rows.Clear();
            txtNextClass.Text = "";
            _toClassID = null;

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
                    txtNextClass.Text = "No next class configured (set NextClassID on ClassTable).";
                    return;
                }

                _toClassID = Convert.ToInt32(next);
                object? name = new SqlCommand(
                    "SELECT ClassName FROM dbo.ClassTable WHERE ClassID = @ID", con)
                { Parameters = { new SqlParameter("@ID", _toClassID.Value) } }.ExecuteScalar();
                txtNextClass.Text = $"Promotes to: {name}";
            }
            catch { }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClass.SelectedValue == null)
            {
                MessageBox.Show("Select a class.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _fromClassID = Convert.ToInt32(cmbClass.SelectedValue);
            _rows.Clear();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT e.EnrollmentID, s.FullName,
                           ISNULL(e.RollNumber, '') AS RollNumber, e.Status
                    FROM dbo.EnrollmentTable e
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    WHERE e.ClassID = @ClassID AND e.AcademicYearID = @YearID
                      AND e.Status = 'Active' AND s.Status = 'Approved'
                    ORDER BY s.FullName";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@ClassID", _fromClassID);
                da.SelectCommand.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    _rows.Add(new PromotionRow
                    {
                        EnrollmentID = Convert.ToInt32(row["EnrollmentID"]),
                        FullName = row["FullName"].ToString() ?? "",
                        RollNumber = row["RollNumber"].ToString() ?? "",
                        Status = row["Status"].ToString() ?? ""
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (PromotionRow row in _rows)
                row.IsSelected = true;
            dgStudents.Items.Refresh();
        }

        private void btnPromote_Click(object sender, RoutedEventArgs e)
        {
            if (_toClassID == null)
            {
                MessageBox.Show("This class has no next class configured.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selected = _rows.Where(r => r.IsSelected).ToList();
            if (selected.Count == 0)
            {
                MessageBox.Show("Select at least one student.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int adminID = DatabaseHelper.GetAdminUserId();
            if (adminID == 0)
            {
                MessageBox.Show("Log in as admin first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show($"Promote {selected.Count} student(s) to the next class?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            int promoted = 0;
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                foreach (PromotionRow row in selected)
                {
                    using SqlTransaction tx = con.BeginTransaction();
                    try
                    {
                        SqlCommand exists = new SqlCommand(@"
                            SELECT COUNT(*)
                            FROM dbo.PromotionTable
                            WHERE EnrollmentID = @EID AND AcademicYearID = @YID", con, tx);
                        exists.Parameters.AddWithValue("@EID", row.EnrollmentID);
                        exists.Parameters.AddWithValue("@YID", _yearID);
                        if ((int)exists.ExecuteScalar()! > 0)
                        {
                            tx.Rollback();
                            continue;
                        }

                        SqlCommand promote = new SqlCommand(@"
                            INSERT INTO dbo.PromotionTable
                                (EnrollmentID, FromClassID, ToClassID, AcademicYearID, PromotedByAdminID)
                            VALUES (@EID, @From, @To, @YearID, @AdminID);
                            UPDATE dbo.EnrollmentTable
                            SET ClassID = @To, Status = 'Active'
                            WHERE EnrollmentID = @EID AND AcademicYearID = @YearID;", con, tx);
                        promote.Parameters.AddWithValue("@EID", row.EnrollmentID);
                        promote.Parameters.AddWithValue("@From", _fromClassID);
                        promote.Parameters.AddWithValue("@To", _toClassID.Value);
                        promote.Parameters.AddWithValue("@YearID", _yearID);
                        promote.Parameters.AddWithValue("@AdminID", adminID);
                        promote.ExecuteNonQuery();
                        tx.Commit();
                        promoted++;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }

                MessageBox.Show($"Promoted {promoted} student(s).", "Done",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                btnLoad_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

        public class PromotionRow
        {
            public bool IsSelected { get; set; }
            public int EnrollmentID { get; set; }
            public string FullName { get; set; } = "";
            public string RollNumber { get; set; } = "";
            public string Status { get; set; } = "";
        }
    }
}
