using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class AcademicYear : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        public AcademicYear()
        {
            InitializeComponent();
            LoadYears();
            ShowActiveYear();
        }

        // ─── Load All Years ───────────────────────────────────────────────
        private void LoadYears()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading years:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Show Active Year ─────────────────────────────────────────────
        private void ShowActiveYear()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT TOP 1 YearName
                        FROM dbo.AcademicYearTable
                        WHERE IsActive = 1";
                    object result = new SqlCommand(query, con)
                        .ExecuteScalar();

                    if (result != null)
                    {
                        txtActiveYear.Text =
                            $"Current Active Year: {result}";
                        pnlActiveYear.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        pnlActiveYear.Visibility = Visibility.Collapsed;
                    }
                }
            }
            catch { }
        }

        // ─── Add Year ─────────────────────────────────────────────────────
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
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if year name already exists
                    string checkQuery = @"
                        SELECT COUNT(*) FROM dbo.AcademicYearTable
                        WHERE YearName = @YearName";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@YearName",
                        txtYearName.Text.Trim());
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show(
                            "This academic year already exists!",
                            "Duplicate", MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    // Insert new year
                    string query = @"
                        INSERT INTO dbo.AcademicYearTable
                            (YearName, StartDate, EndDate, IsActive)
                        VALUES
                            (@YearName, @StartDate, @EndDate, 0)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@YearName",
                        txtYearName.Text.Trim());
                    cmd.Parameters.AddWithValue("@StartDate",
                        dpStartDate.SelectedDate.Value);
                    cmd.Parameters.AddWithValue("@EndDate",
                        dpEndDate.SelectedDate.Value);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Academic year added successfully!\nClick 'Set Active' to make it the current year.",
                        "Success", MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    txtYearName.Clear();
                    dpStartDate.SelectedDate = null;
                    dpEndDate.SelectedDate = null;

                    LoadYears();
                    ShowActiveYear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Set Active Year ──────────────────────────────────────────────
        private void btnSetActive_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int yearID = Convert.ToInt32(btn.Tag);

            MessageBoxResult confirm = MessageBox.Show(
                "Set this as the active academic year?\nAll new assignments and records will use this year.",
                "Confirm", MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm == MessageBoxResult.No) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Deactivate all years first
                    string deactivateQuery = @"
                        UPDATE dbo.AcademicYearTable
                        SET IsActive = 0";
                    new SqlCommand(deactivateQuery, con).ExecuteNonQuery();

                    // Set selected year as active
                    string activateQuery = @"
                        UPDATE dbo.AcademicYearTable
                        SET IsActive = 1
                        WHERE YearID = @YearID";
                    SqlCommand activateCmd = new SqlCommand(activateQuery, con);
                    activateCmd.Parameters.AddWithValue("@YearID", yearID);
                    activateCmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Academic year set as active successfully!",
                    "Success", MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadYears();
                ShowActiveYear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Close ────────────────────────────────────────────────────────
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}