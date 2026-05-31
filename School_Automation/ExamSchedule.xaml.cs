using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public partial class ExamSchedule : Window
    {
        private string connectionString =
            @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";

        private List<ExamRow> scheduleRows = new List<ExamRow>();

        public ExamSchedule()
        {
            InitializeComponent();
            LoadClasses();
        }

        // ─── ExamRow Model ────────────────────────────────────────────────
        public class ExamRow
        {
            public string DayName { get; set; }
            public string ExamDate { get; set; }
            public string SubjectName { get; set; }
            public int? SubjectID { get; set; }
            public bool IsOff { get; set; }
            public string IsOffDisplay { get; set; }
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
                        "SELECT SubjectID, SubjectName FROM dbo.SubjectTable WHERE ClassID = @ClassID ORDER BY SubjectID", con);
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

        // ─── Class Selection Changed ──────────────────────────────────────
        private void cmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbClass.SelectedValue != null)
                LoadSubjects(Convert.ToInt32(cmbClass.SelectedValue));
        }

        // ─── Off Day Checked ──────────────────────────────────────────────
        private void chkIsOff_Checked(object sender, RoutedEventArgs e)
        {
            cmbSubject.IsEnabled = false;
            cmbSubject.SelectedIndex = -1;
        }

        private void chkIsOff_Unchecked(object sender, RoutedEventArgs e)
        {
            cmbSubject.IsEnabled = true;
        }

        // ─── Add Row ──────────────────────────────────────────────────────
        private void btnAddRow_Click(object sender, RoutedEventArgs e)
        {
            if (dpExamDate.SelectedDate == null)
            {
                MessageBox.Show("Please select Exam Date.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (chkIsOff.IsChecked == false && cmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Please select a Subject or mark as Off Day.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isOff = chkIsOff.IsChecked == true;
            DateTime examDate = dpExamDate.SelectedDate.Value;
            string dayName = examDate.DayOfWeek.ToString();

            string subjectName = isOff ? "Off" :
                ((DataRowView)cmbSubject.SelectedItem)["SubjectName"].ToString();
            int? subjectID = isOff ? (int?)null :
                Convert.ToInt32(cmbSubject.SelectedValue);

            scheduleRows.Add(new ExamRow
            {
                DayName = dayName,
                ExamDate = examDate.ToString("dd-MM-yyyy"),
                SubjectName = subjectName,
                SubjectID = subjectID,
                IsOff = isOff,
                IsOffDisplay = isOff ? "Yes" : "No"
            });

            RefreshGrid();

            // Reset row input fields
            dpExamDate.SelectedDate = null;
            cmbSubject.SelectedIndex = -1;
            chkIsOff.IsChecked = false;
        }

        // ─── Delete Individual Row ────────────────────────────────────────
        private void btnDeleteRow_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            ExamRow row = btn.Tag as ExamRow;
            if (row == null) return;

            scheduleRows.Remove(row);
            RefreshGrid();
        }

        // ─── Refresh Grid ─────────────────────────────────────────────────
        private void RefreshGrid()
        {
            dgSchedule.ItemsSource = null;
            dgSchedule.ItemsSource = scheduleRows;
        }

        // ─── Validate Fields ──────────────────────────────────────────────
        private bool ValidateFields()
        {
            if (cmbSpell.SelectedItem == null)
            { MessageBox.Show("Please select Spell Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (cmbClass.SelectedValue == null)
            { MessageBox.Show("Please select a Class.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (dpResultDate.SelectedDate == null)
            { MessageBox.Show("Please select Result Declaration Date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            if (scheduleRows.Count == 0)
            { MessageBox.Show("Please add at least one row to the schedule.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }

            return true;
        }

        // ─── Save and Download PDF ────────────────────────────────────────
        private void btnSaveDownload_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                string spellName = ((ComboBoxItem)cmbSpell.SelectedItem).Content.ToString();
                int classID = Convert.ToInt32(cmbClass.SelectedValue);
                string className = ((DataRowView)cmbClass.SelectedItem)["ClassName"].ToString();
                DateTime resultDate = dpResultDate.SelectedDate.Value;
                string resultDateStr = resultDate.ToString("dd-MM-yyyy");

                // ── Save to Database ──────────────────────────────────────
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    foreach (ExamRow row in scheduleRows)
                    {
                        string query = @"
                            INSERT INTO dbo.ExamScheduleTable
                                (SpellName, ClassID, ExamDate, DayName,
                                 SubjectID, IsOff, ResultDeclareDate)
                            VALUES
                                (@SpellName, @ClassID, @ExamDate, @DayName,
                                 @SubjectID, @IsOff, @ResultDeclareDate)";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@SpellName",
                            spellName);
                        cmd.Parameters.AddWithValue("@ClassID",
                            classID);
                        cmd.Parameters.AddWithValue("@ExamDate",
                            DateTime.ParseExact(row.ExamDate, "dd-MM-yyyy", null));
                        cmd.Parameters.AddWithValue("@DayName",
                            row.DayName);
                        cmd.Parameters.AddWithValue("@SubjectID",
                            row.SubjectID.HasValue ? (object)row.SubjectID.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsOff",
                            row.IsOff);
                        cmd.Parameters.AddWithValue("@ResultDeclareDate",
                            resultDate);
                        cmd.ExecuteNonQuery();
                    }
                }

                // ── Generate PDF ──────────────────────────────────────────
                List<ExamSchedulePdfGenerator.ScheduleRow> pdfRows = new();
                foreach (ExamRow row in scheduleRows)
                {
                    pdfRows.Add(new ExamSchedulePdfGenerator.ScheduleRow
                    {
                        DayName = row.DayName,
                        ExamDate = row.ExamDate,
                        SubjectName = row.SubjectName,
                        IsOff = row.IsOff
                    });
                }

                // ── Save Dialog ───────────────────────────────────────────
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"ExamSchedule_{className}_{spellName}",
                    DefaultExt = ".pdf",
                    Filter = "PDF Files (*.pdf)|*.pdf"
                };

                if (dlg.ShowDialog() == true)
                {
                    ExamSchedulePdfGenerator.Generate(
                        spellName, className, resultDateStr, pdfRows, dlg.FileName);

                    MessageBox.Show(
                        "Exam schedule saved to database and PDF downloaded successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Auto open PDF
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(dlg.FileName)
                        { UseShellExecute = true });

                    ClearAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ─── Clear All ────────────────────────────────────────────────────
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            cmbSpell.SelectedIndex = -1;
            cmbClass.SelectedIndex = -1;
            dpResultDate.SelectedDate = null;
            dpExamDate.SelectedDate = null;
            cmbSubject.SelectedIndex = -1;
            chkIsOff.IsChecked = false;
            scheduleRows.Clear();
            RefreshGrid();
        }
    }
}