using System;
using System.Globalization;
using System.Data;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public static class FeeHelper
    {
        /// <summary>Map a fee month name to a due date within the active academic year's calendar span.</summary>
        private static DateTime? ResolveMonthlyDueDate(SqlConnection con, int yearId, string monthName, int dueDay)
        {
            using SqlCommand ayCmd = new SqlCommand(
                "SELECT StartDate, EndDate FROM dbo.AcademicYearTable WHERE YearID = @YID", con);
            ayCmd.Parameters.AddWithValue("@YID", yearId);
            using var reader = ayCmd.ExecuteReader();
            if (!reader.Read()) return null;

            DateTime start = Convert.ToDateTime(reader["StartDate"]).Date;
            DateTime end = Convert.ToDateTime(reader["EndDate"]).Date;

            if (!DateTime.TryParseExact(monthName, "MMMM", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime monthProbe))
                return null;

            int month = monthProbe.Month;
            int calendarYear = start.Year == end.Year
                ? start.Year
                : month >= start.Month ? start.Year : end.Year;

            int day = Math.Min(dueDay, DateTime.DaysInMonth(calendarYear, month));
            var dueDate = new DateTime(calendarYear, month, day);
            if (dueDate < start || dueDate > end)
                return null;
            return dueDate;
        }

        // Ensures one Monthly ledger charge exists per ACTIVE enrollment for the given class+month.
        // Charges use each student's per-enrollment fees (gross MonthlyFee + concession), so
        // concessions assigned at approval flow straight into the ledger. Idempotent.
        public static void GenerateMonthlyFees(int classId, string monthName)
        {
            int yearId = DatabaseHelper.GetActiveYearID();
            using SqlConnection con = DatabaseHelper.OpenConnection();

            // Resolve the active academic year label (stored on every ledger row).
            string yearLabel = monthName;
            SqlCommand yearCmd = new SqlCommand("SELECT YearName FROM dbo.AcademicYearTable WHERE YearID = @YID", con);
            yearCmd.Parameters.AddWithValue("@YID", yearId);
            object? yObj = yearCmd.ExecuteScalar();
            if (yObj != null && yObj != DBNull.Value) yearLabel = yObj.ToString()!;

            // Optional due-day from settings (used for DueDate display only).
            int dueDay = 10;
            SqlCommand settingsCmd = new SqlCommand(
                "SELECT TOP 1 DueDay FROM dbo.FeeSettingsTable WHERE YearID = @YearID", con);
            settingsCmd.Parameters.AddWithValue("@YearID", yearId);
            object? dObj = settingsCmd.ExecuteScalar();
            if (dObj != null && dObj != DBNull.Value) dueDay = Convert.ToInt32(dObj);

            DateTime? dueDate = ResolveMonthlyDueDate(con, yearId, monthName, dueDay);

            string insertQuery = @"
                INSERT INTO dbo.FeeLedgerTable
                    (EnrollmentID, FeeType, MonthName, YearLabel, BaseFee, ConcessionAmount, Fine, AmountPaid, Status, DueDate)
                SELECT e.EnrollmentID, 'Monthly', @Month, @YearLabel,
                       ISNULL(e.MonthlyFee, 0),
                       ISNULL(e.MonthlyFee, 0) - ISNULL(e.ActualMonthlyFee, ISNULL(e.MonthlyFee, 0)),
                       0, 0, 'Pending', @DueDate
                FROM dbo.EnrollmentTable e
                WHERE e.ClassID = @ClassID AND e.AcademicYearID = @YearID AND e.Status = 'Active'
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.FeeLedgerTable l
                      WHERE l.EnrollmentID = e.EnrollmentID AND l.FeeType = 'Monthly'
                        AND l.MonthName = @Month AND l.YearLabel = @YearLabel
                  )";

            SqlCommand cmd = new SqlCommand(insertQuery, con);
            cmd.Parameters.AddWithValue("@ClassID", classId);
            cmd.Parameters.AddWithValue("@YearID", yearId);
            cmd.Parameters.AddWithValue("@Month", monthName);
            cmd.Parameters.AddWithValue("@YearLabel", yearLabel);
            cmd.Parameters.AddWithValue("@DueDate", (object?)dueDate ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Apply late fine to unpaid Monthly ledger rows past their due date.</summary>
        public static void ApplyLateFines(int? classId = null, string? monthName = null)
        {
            int yearId = DatabaseHelper.GetActiveYearID();
            using SqlConnection con = DatabaseHelper.OpenConnection();

            decimal fineAmount = 0;
            SqlCommand setCmd = new SqlCommand(
                "SELECT TOP 1 FineAmount FROM dbo.FeeSettingsTable WHERE YearID = @YID", con);
            setCmd.Parameters.AddWithValue("@YID", yearId);
            object? f = setCmd.ExecuteScalar();
            if (f != null && f != DBNull.Value) fineAmount = Convert.ToDecimal(f);
            if (fineAmount <= 0) return;

            string sql = @"
                UPDATE l SET l.Fine = @Fine
                FROM dbo.FeeLedgerTable l
                INNER JOIN dbo.EnrollmentTable e ON l.EnrollmentID = e.EnrollmentID
                WHERE l.FeeType = 'Monthly' AND l.Status <> 'Paid'
                  AND l.DueDate IS NOT NULL AND l.DueDate < CAST(GETDATE() AS DATE)
                  AND l.Fine = 0 AND (l.NetPayable - l.AmountPaid) > 0
                  AND e.AcademicYearID = @YearID";
            if (classId.HasValue) sql += " AND e.ClassID = @ClassID";
            if (!string.IsNullOrEmpty(monthName)) sql += " AND l.MonthName = @Month";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Fine", fineAmount);
            cmd.Parameters.AddWithValue("@YearID", yearId);
            if (classId.HasValue) cmd.Parameters.AddWithValue("@ClassID", classId.Value);
            if (!string.IsNullOrEmpty(monthName)) cmd.Parameters.AddWithValue("@Month", monthName);
            cmd.ExecuteNonQuery();
        }

        // Remaining balance across all OTHER unpaid ledger rows for an enrollment (arrears).
        public static decimal GetPreviousOutstanding(int enrollmentId, string excludeMonth)
        {
            using SqlConnection con = DatabaseHelper.OpenConnection();
            string query = @"
                SELECT SUM(NetPayable - AmountPaid)
                FROM dbo.FeeLedgerTable
                WHERE EnrollmentID = @EnrollmentID
                  AND Status <> 'Paid'
                  AND MonthName <> @Month";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@EnrollmentID", enrollmentId);
            cmd.Parameters.AddWithValue("@Month", excludeMonth);
            object? result = cmd.ExecuteScalar();
            if (result != DBNull.Value && result != null)
                return Convert.ToDecimal(result);
            return 0;
        }

        public static string GenerateReceiptNumber() =>
            DatabaseHelper.NewReceiptNumber("FEE");
    }
}
