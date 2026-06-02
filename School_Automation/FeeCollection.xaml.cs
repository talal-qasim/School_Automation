using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class FeeCollection : Window
    {
        private int _yearID;

        public FeeCollection()
        {
            InitializeComponent();
            dpPaymentDate.SelectedDate = DateTime.Today;
            txtYear.Text = DateTime.Today.Year.ToString();
            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;

            if (!DatabaseHelper.EnsureActiveYear(out _yearID))
            {
                MessageBox.Show("Set an active academic year first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string query = @"
                    SELECT e.EnrollmentID,
                           s.FullName + ' — ' + c.ClassName AS DisplayName,
                           e.MonthlyFee, e.AdmissionFee
                    FROM dbo.EnrollmentTable e
                    INNER JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    INNER JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    WHERE e.AcademicYearID = @YearID AND e.Status = 'Active' AND s.Status = 'Approved'
                    ORDER BY s.FullName";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand!.Parameters.AddWithValue("@YearID", _yearID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbStudent.ItemsSource = dt.DefaultView;
                cmbStudent.SelectionChanged += (_, _) => UpdateFeeInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateFeeInfo()
        {
            if (cmbStudent.SelectedItem is not DataRowView row)
            {
                txtFeeInfo.Text = "";
                dgPayments.ItemsSource = null;
                return;
            }

            txtFeeInfo.Text = $"Monthly fee: {row["MonthlyFee"]}   |   Admission fee: {row["AdmissionFee"]}";
            if (string.IsNullOrWhiteSpace(txtAmount.Text))
                txtAmount.Text = row["MonthlyFee"].ToString();

            int enrollmentID = Convert.ToInt32(row["EnrollmentID"]);
            LoadPayments(enrollmentID);
        }

        private void LoadPayments(int enrollmentID)
        {
            using SqlConnection con = DatabaseHelper.OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT [Month], [Year], AmountPaid, PaymentDate, ReceiptNumber
                  FROM dbo.FeePaymentTable WHERE EnrollmentID = @ID ORDER BY PaymentID DESC", con);
            da.SelectCommand!.Parameters.AddWithValue("@ID", enrollmentID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgPayments.ItemsSource = dt.DefaultView;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbMonth.SelectedItem == null)
            {
                MessageBox.Show("Select student and month.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) &&
                !decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Enter a valid amount.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int adminID = DatabaseHelper.GetAdminUserId();
            if (adminID == 0)
            {
                MessageBox.Show("Admin user not found. Log in as admin first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int enrollmentID = Convert.ToInt32(cmbStudent.SelectedValue);
            string month = ((ComboBoxItem)cmbMonth.SelectedItem).Content.ToString()!;
            string year = txtYear.Text.Trim();
            DateTime payDate = dpPaymentDate.SelectedDate ?? DateTime.Today;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.FeePaymentTable
                        (EnrollmentID, [Month], [Year], AmountPaid, PaymentDate, ReceiptNumber, CollectedByAdminID)
                    VALUES
                        (@EnrollmentID, @Month, @Year, @Amount, @PayDate, @Receipt, @AdminID)", con);
                cmd.Parameters.AddWithValue("@EnrollmentID", enrollmentID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@PayDate", payDate);
                cmd.Parameters.AddWithValue("@Receipt", DatabaseHelper.NewReceiptNumber("FEE"));
                cmd.Parameters.AddWithValue("@AdminID", adminID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Fee payment recorded.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPayments(enrollmentID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}
