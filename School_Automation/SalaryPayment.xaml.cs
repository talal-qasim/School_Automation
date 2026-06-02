using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class SalaryPayment : Window
    {
        public SalaryPayment()
        {
            InitializeComponent();
            dpPaymentDate.SelectedDate = DateTime.Today;
            txtYear.Text = DateTime.Today.Year.ToString();
            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
            DatabaseHelper.FillApprovedTeachers(cmbTeacher);
            cmbTeacher.SelectionChanged += (_, _) => LoadHistory();
            LoadHistory();
        }

        private void LoadHistory()
        {
            if (cmbTeacher.SelectedValue == null)
            {
                dgSalary.ItemsSource = null;
                return;
            }

            int teacherID = Convert.ToInt32(cmbTeacher.SelectedValue);
            using SqlConnection con = DatabaseHelper.OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT [Month], [Year], Amount, PaymentDate, SlipNumber
                  FROM dbo.SalaryTable WHERE TeacherID = @ID ORDER BY SalaryID DESC", con);
            da.SelectCommand!.Parameters.AddWithValue("@ID", teacherID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgSalary.ItemsSource = dt.DefaultView;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbTeacher.SelectedValue == null || cmbMonth.SelectedItem == null)
            {
                MessageBox.Show("Select teacher and month.", "Validation",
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
                MessageBox.Show("Log in as admin first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.SalaryTable
                        (TeacherID, [Month], [Year], Amount, PaymentDate, SlipNumber, PaidByAdminID)
                    VALUES
                        (@TeacherID, @Month, @Year, @Amount, @PayDate, @Slip, @AdminID)", con);
                cmd.Parameters.AddWithValue("@TeacherID", cmbTeacher.SelectedValue);
                cmd.Parameters.AddWithValue("@Month", ((ComboBoxItem)cmbMonth.SelectedItem).Content.ToString());
                cmd.Parameters.AddWithValue("@Year", txtYear.Text.Trim());
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@PayDate", dpPaymentDate.SelectedDate ?? DateTime.Today);
                cmd.Parameters.AddWithValue("@Slip", DatabaseHelper.NewReceiptNumber("SLR"));
                cmd.Parameters.AddWithValue("@AdminID", adminID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Salary recorded.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                txtAmount.Clear();
                LoadHistory();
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
