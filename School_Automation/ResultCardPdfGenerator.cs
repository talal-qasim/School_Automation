using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace School_Automation
{
    public static class ResultCardPdfGenerator
    {
        public static void GenerateResultCards(List<int> resultIDs, string outputPath)
        {
            if (resultIDs == null || resultIDs.Count == 0) return;

            List<(int EnrollmentID, string SpellName, string AssessmentType, string MonthName)> targets = new();

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                string idsStr = string.Join(",", resultIDs);
                string q = $@"
                    SELECT DISTINCT r.EnrollmentID, r.SpellName, r.AssessmentType, ISNULL(r.MonthName,'') AS MonthName
                    FROM dbo.ResultTable r WHERE r.ResultID IN ({idsStr})";
                using SqlCommand cmd = new SqlCommand(q, con);
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    targets.Add((
                        Convert.ToInt32(reader["EnrollmentID"]),
                        reader["SpellName"].ToString()!,
                        reader["AssessmentType"].ToString()!,
                        reader["MonthName"].ToString()!
                    ));
                }
            }
            catch { return; }

            PdfDocument document = new PdfDocument();
            document.Info.Title = "Result Cards";

            foreach (var target in targets)
            {
                GenerateSingleCard(document, target.EnrollmentID, target.SpellName, target.AssessmentType, target.MonthName);
            }

            document.Save(outputPath);
        }

        private static void GenerateSingleCard(PdfDocument document, int enrollmentID, string spellName, string assessmentType, string monthName)
        {
            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont fontTitle = new XFont("Arial", 24, XFontStyleEx.Bold);
            XFont fontSubtitle = new XFont("Arial", 14, XFontStyleEx.Regular);
            XFont fontHeader = new XFont("Arial", 12, XFontStyleEx.Bold);
            XFont fontNormal = new XFont("Arial", 11, XFontStyleEx.Regular);
            XFont fontSummary = new XFont("Arial", 14, XFontStyleEx.Bold);

            string studentName = "";
            string rollNumber = "";
            string className = "";
            string academicYear = "";
            int classID = 0;
            int yearID = 0;

            string sectionName = "";
            int? sectionId = null;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmdInfo = new SqlCommand(@"
                    SELECT s.FullName, e.RollNumber, c.ClassName, c.ClassID, a.YearName, a.YearID,
                           e.SectionID, ISNULL(sec.SectionName,'') AS SectionName
                    FROM dbo.EnrollmentTable e
                    JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
                    JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
                    JOIN dbo.AcademicYearTable a ON e.AcademicYearID = a.YearID
                    LEFT JOIN dbo.SectionTable sec ON e.SectionID = sec.SectionID
                    WHERE e.EnrollmentID = @EnrollmentID", con);
                cmdInfo.Parameters.AddWithValue("@EnrollmentID", enrollmentID);
                using SqlDataReader rInfo = cmdInfo.ExecuteReader();
                if (rInfo.Read())
                {
                    studentName = rInfo["FullName"].ToString()!;
                    rollNumber = rInfo["RollNumber"].ToString()!;
                    className = rInfo["ClassName"].ToString()!;
                    classID = Convert.ToInt32(rInfo["ClassID"]);
                    academicYear = rInfo["YearName"].ToString()!;
                    yearID = Convert.ToInt32(rInfo["YearID"]);
                    sectionName = rInfo["SectionName"].ToString()!;
                    if (rInfo["SectionID"] != DBNull.Value) sectionId = Convert.ToInt32(rInfo["SectionID"]);
                }
                rInfo.Close();

                string marksFilter = assessmentType == "Monthly Test"
                    ? "AND r.AssessmentType = 'Monthly Test' AND r.MonthName = @Month"
                    : "AND r.AssessmentType = @AssessType AND r.SpellName = @SpellName";

                DataTable dtMarks = new DataTable();
                SqlCommand cmdMarks = new SqlCommand($@"
                    SELECT sub.SubjectName, r.TotalMarks, r.MarksObtained, r.Grade
                    FROM dbo.ResultTable r
                    JOIN dbo.SubjectTable sub ON r.SubjectID = sub.SubjectID
                    WHERE r.EnrollmentID = @EnrollmentID {marksFilter}
                      AND r.Status = 'FinalApproved'", con);
                cmdMarks.Parameters.AddWithValue("@EnrollmentID", enrollmentID);
                cmdMarks.Parameters.AddWithValue("@SpellName", spellName);
                cmdMarks.Parameters.AddWithValue("@AssessType", assessmentType);
                if (assessmentType == "Monthly Test")
                    cmdMarks.Parameters.AddWithValue("@Month", monthName);
                using SqlDataAdapter daMarks = new SqlDataAdapter(cmdMarks);
                daMarks.Fill(dtMarks);

                int sumTotal = 0;
                int sumObtained = 0;
                foreach (DataRow r in dtMarks.Rows)
                {
                    sumTotal += Convert.ToInt32(r["TotalMarks"]);
                    sumObtained += Convert.ToInt32(r["MarksObtained"]);
                }

                double percentage = sumTotal > 0 ? (sumObtained * 100.0) / sumTotal : 0;
                string overallGrade = DatabaseHelper.CalculateGrade(sumObtained, sumTotal);

                int position = 1;
                string posFilter = sectionId.HasValue
                    ? "AND e.SectionID = @SectionID"
                    : "AND e.ClassID = @ClassID";
                SqlCommand cmdPos = new SqlCommand($@"
                    SELECT r.EnrollmentID, SUM(r.MarksObtained) as SumMarks
                    FROM dbo.ResultTable r
                    JOIN dbo.EnrollmentTable e ON r.EnrollmentID = e.EnrollmentID
                    WHERE e.AcademicYearID = @YearID {posFilter}
                      AND r.AssessmentType = @AssessType
                      AND r.SpellName = @SpellName
                      AND r.Status = 'FinalApproved'
                    GROUP BY r.EnrollmentID
                    ORDER BY SUM(r.MarksObtained) DESC", con);
                cmdPos.Parameters.AddWithValue("@ClassID", classID);
                if (sectionId.HasValue) cmdPos.Parameters.AddWithValue("@SectionID", sectionId.Value);
                cmdPos.Parameters.AddWithValue("@YearID", yearID);
                cmdPos.Parameters.AddWithValue("@SpellName", spellName);
                cmdPos.Parameters.AddWithValue("@AssessType", assessmentType);
                using SqlDataReader rPos = cmdPos.ExecuteReader();
                int currentPos = 1;
                while (rPos.Read())
                {
                    if (Convert.ToInt32(rPos["EnrollmentID"]) == enrollmentID)
                    {
                        position = currentPos;
                        break;
                    }
                    currentPos++;
                }
                rPos.Close();

                int totalDays = 0;
                int presentDays = 0;
                SqlCommand cmdAtt = new SqlCommand(@"
                    SELECT Status, COUNT(*) as Cnt
                    FROM dbo.AttendanceTable
                    WHERE EnrollmentID = @EnrollmentID
                    GROUP BY Status", con);
                cmdAtt.Parameters.AddWithValue("@EnrollmentID", enrollmentID);
                using SqlDataReader rAtt = cmdAtt.ExecuteReader();
                while (rAtt.Read())
                {
                    int cnt = Convert.ToInt32(rAtt["Cnt"]);
                    totalDays += cnt;
                    if (rAtt["Status"].ToString() == "Present")
                    {
                        presentDays += cnt;
                    }
                }
                rAtt.Close();
                double attPct = totalDays > 0 ? (presentDays * 100.0) / totalDays : 0;

                int margin = 40;
                int y = margin;
                int width = (int)page.Width.Point - 2 * margin;

                gfx.DrawString("QAS School System", fontTitle, XBrushes.DarkBlue, new XRect(margin, y, width, 30), XStringFormats.Center);
                y += 35;
                gfx.DrawString("MUZAFFARGARH", fontSubtitle, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.Center);
                y += 30;

                gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y, margin + width, y);
                y += 15;

                string termLabel = assessmentType == "Monthly Test"
                    ? $"Monthly Test: {monthName}"
                    : $"Term: {spellName}";
                gfx.DrawString($"{termLabel} | Year: {academicYear}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                y += 20;
                string secPart = string.IsNullOrEmpty(sectionName) ? "" : $" | Section: {sectionName}";
                gfx.DrawString($"Student: {studentName} | Roll No: {rollNumber} | Class: {className}{secPart}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                y += 25;

                gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y, margin + width, y);
                y += 15;

                int col1 = margin;
                int col2 = margin + 250;
                int col3 = margin + 350;
                int col4 = margin + 450;

                gfx.DrawString("Subject", fontHeader, XBrushes.Black, new XRect(col1, y, 200, 20), XStringFormats.TopLeft);
                gfx.DrawString("Total", fontHeader, XBrushes.Black, new XRect(col2, y, 100, 20), XStringFormats.TopLeft);
                gfx.DrawString("Obtained", fontHeader, XBrushes.Black, new XRect(col3, y, 100, 20), XStringFormats.TopLeft);
                gfx.DrawString("Grade", fontHeader, XBrushes.Black, new XRect(col4, y, 100, 20), XStringFormats.TopLeft);
                y += 20;
                gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y, margin + width, y);
                y += 10;

                foreach (DataRow row in dtMarks.Rows)
                {
                    gfx.DrawString(row["SubjectName"].ToString()!, fontNormal, XBrushes.Black, new XRect(col1, y, 200, 20), XStringFormats.TopLeft);
                    gfx.DrawString(row["TotalMarks"].ToString()!, fontNormal, XBrushes.Black, new XRect(col2, y, 100, 20), XStringFormats.TopLeft);
                    gfx.DrawString(row["MarksObtained"].ToString()!, fontNormal, XBrushes.Black, new XRect(col3, y, 100, 20), XStringFormats.TopLeft);
                    gfx.DrawString(row["Grade"].ToString()!, fontNormal, XBrushes.Black, new XRect(col4, y, 100, 20), XStringFormats.TopLeft);
                    y += 20;
                    gfx.DrawLine(new XPen(XColors.LightGray, 0.5), margin, y, margin + width, y);
                    y += 10;
                }

                y += 10;
                gfx.DrawString($"Total: {sumObtained} / {sumTotal} ({percentage:F1}%)", fontSummary, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                y += 25;
                gfx.DrawString($"Overall Grade: {overallGrade}", fontSummary, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                y += 25;
                gfx.DrawString($"Position in Class: {GetOrdinal(position)}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                y += 20;
                gfx.DrawString($"Attendance: {attPct:F1}%", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
            }
            catch (Exception ex)
            {
                gfx.DrawString("Error generating card: " + ex.Message, fontNormal, XBrushes.Red, new XRect(40, 40, 500, 50), XStringFormats.TopLeft);
            }
        }

        private static string GetOrdinal(int num)
        {
            if (num <= 0) return num.ToString();
            switch (num % 100)
            {
                case 11:
                case 12:
                case 13:
                    return num + "th";
            }
            switch (num % 10)
            {
                case 1: return num + "st";
                case 2: return num + "nd";
                case 3: return num + "rd";
                default: return num + "th";
            }
        }
    }
}
