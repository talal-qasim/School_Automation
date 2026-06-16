using System.Data;
using System.IO;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public static class DatabaseHelper
    {
        public static string ConnectionString => AppSettings.Instance.ConnectionString;
        public static string LessonPlanStorageRoot => AppSettings.Instance.LessonPlanStorageRoot;

        public static int CurrentAdminUserId { get; set; }

        public static SqlConnection OpenConnection()
        {
            var con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }

        public static void ExecuteSql(string sql)
        {
            using SqlConnection con = OpenConnection();
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
        }

        public static int GetActiveYearID()
        {
            using SqlConnection con = OpenConnection();
            object? result = new SqlCommand(
                @"SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1 ORDER BY YearID",
                con).ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public static bool EnsureActiveYear(out int yearID)
        {
            yearID = GetActiveYearID();
            return yearID > 0;
        }

        public static int GetAdminUserId()
        {
            if (CurrentAdminUserId > 0)
                return CurrentAdminUserId;

            using SqlConnection con = OpenConnection();
            object? result = new SqlCommand(
                @"SELECT TOP 1 UserID FROM dbo.UserTable WHERE Role = 'Admin' ORDER BY UserID",
                con).ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public static void FillApprovedTeachers(ComboBox combo)
        {
            using SqlConnection con = OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT TeacherID, FullName FROM dbo.TeacherTable
                  WHERE Status IN ('Approved','FinalApproved') ORDER BY FullName", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            combo.ItemsSource = dt.DefaultView;
            combo.DisplayMemberPath = "FullName";
            combo.SelectedValuePath = "TeacherID";
        }

        public static void FillClasses(ComboBox combo)
        {
            using SqlConnection con = OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT ClassID, ClassName FROM dbo.ClassTable
                  ORDER BY ISNULL(SortOrder, ClassID), ClassID", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            combo.ItemsSource = dt.DefaultView;
            combo.DisplayMemberPath = "ClassName";
            combo.SelectedValuePath = "ClassID";
        }

        public static void FillSubjectsForClass(ComboBox combo, int classID)
        {
            using SqlConnection con = OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT SubjectID, SubjectName FROM dbo.SubjectTable
                  WHERE ClassID = @ClassID ORDER BY SubjectName", con);
            da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            combo.ItemsSource = dt.DefaultView;
            combo.DisplayMemberPath = "SubjectName";
            combo.SelectedValuePath = "SubjectID";
        }

        public static string HashPassword(string password) =>
            BCrypt.Net.BCrypt.HashPassword(password);

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
                return false;

            if (storedHash.StartsWith("$2", StringComparison.Ordinal))
                return BCrypt.Net.BCrypt.Verify(password, storedHash);

            return password == storedHash;
        }

        public static bool NeedsRehash(string storedHash) =>
            string.IsNullOrEmpty(storedHash) || !storedHash.StartsWith("$2", StringComparison.Ordinal);

        public static string ResolveAppFilePath(string? storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
                return string.Empty;

            if (Path.IsPathRooted(storedPath) && File.Exists(storedPath))
                return storedPath;

            string relative = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, storedPath);
            return File.Exists(relative) ? relative : storedPath;
        }

        public static string NewReceiptNumber(string prefix) =>
            $"{prefix}-{DateTime.Now:yyyyMMddHHmmss}-{DateTime.UtcNow.Ticks % 100000:D5}";

        public static string CalculateGrade(int obtained, int total)
        {
            if (total <= 0) return "F";
            double pct = obtained * 100.0 / total;
            if (pct >= 90) return "A+";
            if (pct >= 80) return "A";
            if (pct >= 70) return "B";
            if (pct >= 60) return "C";
            if (pct >= 50) return "D";
            return "F";
        }

        public static void FillSectionsForClass(ComboBox combo, int classID)
        {
            using SqlConnection con = OpenConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT SectionID, SectionName FROM dbo.SectionTable
                  WHERE ClassID = @ClassID AND IsActive = 1 ORDER BY SectionName", con);
            da.SelectCommand!.Parameters.AddWithValue("@ClassID", classID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            combo.ItemsSource = dt.DefaultView;
            combo.DisplayMemberPath = "SectionName";
            combo.SelectedValuePath = "SectionID";
        }
    }
}
