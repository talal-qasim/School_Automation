using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class ExpenseEntry : Window
    {
        private int _yearID;

        public ExpenseEntry()
        {
            InitializeComponent();
            dpExpenseDate.SelectedDate = DateTime.Today;
            cmbCategory.SelectedIndex = 0;

            if (!DatabaseHelper.EnsureActiveYear(out _yearID))
            {
                MessageBox.Show("Set an active academic year first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadExpenses();
        }

        private string GetCategoryText()
        {
            if (cmbCategory.SelectedItem is ComboBoxItem item)
                return item.Content.ToString() ?? cmbCategory.Text;
            return cmbCategory.Text.Trim();
        }

        private void LoadExpenses()
        {
            using SqlConnection con = DatabaseHelper.OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT TOP 50 Category, Description, Amount, ExpenseDate
                  FROM dbo.ExpenseTable WHERE AcademicYearID = @YearID
                  ORDER BY ExpenseID DESC", con);
            da.SelectCommand!.Parameters.AddWithValue("@YearID", _yearID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgExpenses.ItemsSource = dt.DefaultView;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string category = GetCategoryText();
            if (string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Enter a category.", "Validation",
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
                    INSERT INTO dbo.ExpenseTable
                        (Category, Description, Amount, ExpenseDate, AcademicYearID, RecordedByAdminID)
                    VALUES
                        (@Category, @Description, @Amount, @ExpenseDate, @YearID, @AdminID)", con);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Description",
                    string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@ExpenseDate", dpExpenseDate.SelectedDate ?? DateTime.Today);
                cmd.Parameters.AddWithValue("@YearID", _yearID);
                cmd.Parameters.AddWithValue("@AdminID", adminID);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Expense saved.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                txtAmount.Clear();
                txtDescription.Clear();
                LoadExpenses();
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
