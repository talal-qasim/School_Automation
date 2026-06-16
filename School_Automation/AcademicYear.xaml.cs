using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class AcademicYear : Window
    {
        public AcademicYear()
        {
            InitializeComponent();
            LoadYears();
            ShowActiveYear();
        }

        private void LoadYears()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT YearID, YearName,
                           StartDate, EndDate,
                           IsActive,
                           CASE WHEN IsActive = 1
                                THEN 'Active'
                                ELSE 'Inactive'
                           END AS StatusDisplay
                    FROM dbo.AcademicYearTable
                    ORDER BY YearID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgYears.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading years:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowActiveYear()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                object? result = new SqlCommand(@"
                    SELECT TOP 1 YearName
                    FROM dbo.AcademicYearTable
                    WHERE IsActive = 1", con).ExecuteScalar();

                if (result != null)
                {
                    txtActiveYear.Text = $"Current Active Year: {result}";
                    pnlActiveYear.Visibility = Visibility.Visible;
                }
                else
                {
                    pnlActiveYear.Visibility = Visibility.Collapsed;
                }
            }
            catch { }
        }

        private void btnAddYear_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYearName.Text))
            { MessageBox.Show("Please enter Year Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (dpStartDate.SelectedDate == null)
            { MessageBox.Show("Please select Start Date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (dpEndDate.SelectedDate == null)
            { MessageBox.Show("Please select End Date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (dpEndDate.SelectedDate <= dpStartDate.SelectedDate)
            { MessageBox.Show("End Date must be after Start Date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();

                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.AcademicYearTable WHERE YearName = @YearName", con);
                checkCmd.Parameters.AddWithValue("@YearName", txtYearName.Text.Trim());
                if ((int)checkCmd.ExecuteScalar()! > 0)
                {
                    MessageBox.Show("This academic year already exists!",
                        "Duplicate", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.AcademicYearTable
                        (YearName, StartDate, EndDate, IsActive)
                    VALUES
                        (@YearName, @StartDate, @EndDate, 0)", con);
                cmd.Parameters.AddWithValue("@YearName", txtYearName.Text.Trim());
                cmd.Parameters.AddWithValue("@StartDate", dpStartDate.SelectedDate.Value);
                cmd.Parameters.AddWithValue("@EndDate", dpEndDate.SelectedDate.Value);
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Academic year added successfully!\nClick 'Set Active' to make it the current year.",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                txtYearName.Clear();
                dpStartDate.SelectedDate = null;
                dpEndDate.SelectedDate = null;
                LoadYears();
                ShowActiveYear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSetActive_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            int yearID = Convert.ToInt32(btn.Tag);
            if (MessageBox.Show(
                    "Set this as the active academic year?\nAll new assignments and records will use this year.",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                new SqlCommand("UPDATE dbo.AcademicYearTable SET IsActive = 0", con).ExecuteNonQuery();
                SqlCommand activateCmd = new SqlCommand(
                    "UPDATE dbo.AcademicYearTable SET IsActive = 1 WHERE YearID = @YearID", con);
                activateCmd.Parameters.AddWithValue("@YearID", yearID);
                activateCmd.ExecuteNonQuery();

                MessageBox.Show("Academic year set as active successfully!",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadYears();
                ShowActiveYear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}
