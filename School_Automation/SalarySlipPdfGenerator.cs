using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace School_Automation
{
    public static class SalarySlipPdfGenerator
    {
        public static void GenerateSalarySlips(List<int> salaryIDs, string outputPath)
        {
            if (salaryIDs == null || salaryIDs.Count == 0) return;

            PdfDocument document = new PdfDocument();
            document.Info.Title = "Salary Slips";

            foreach (int sid in salaryIDs)
            {
                GenerateSingleSlip(document, sid);
            }

            document.Save(outputPath);
        }

        private static void GenerateSingleSlip(PdfDocument document, int salaryID)
        {
            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont fontTitle = new XFont("Arial", 24, XFontStyleEx.Bold);
            XFont fontSubtitle = new XFont("Arial", 14, XFontStyleEx.Regular);
            XFont fontHeader = new XFont("Arial", 12, XFontStyleEx.Bold);
            XFont fontNormal = new XFont("Arial", 11, XFontStyleEx.Regular);
            XFont fontSummary = new XFont("Arial", 14, XFontStyleEx.Bold);

            string teacherName = "";
            string month = "";
            string year = "";
            string slipNumber = "";
            string paymentDate = "";
            decimal amount = 0;

            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT s.Month, s.Year, s.Amount, s.PaymentDate, s.SlipNumber,
                           u.FullName
                    FROM dbo.SalaryTable s
                    JOIN dbo.TeacherTable t ON s.TeacherID = t.TeacherID
                    JOIN dbo.UserTable u ON t.UserID = u.UserID
                    WHERE s.SalaryID = @SID", con);
                cmd.Parameters.AddWithValue("@SID", salaryID);
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    month = reader["Month"].ToString()!;
                    year = reader["Year"].ToString()!;
                    amount = Convert.ToDecimal(reader["Amount"]);
                    paymentDate = Convert.ToDateTime(reader["PaymentDate"]).ToString("dd MMM yyyy");
                    slipNumber = reader["SlipNumber"].ToString()!;
                    teacherName = reader["FullName"].ToString()!;
                }
                reader.Close();

                int margin = 40;
                int y = margin;
                int width = (int)page.Width.Point - 2 * margin;

                // Header
                gfx.DrawString("QAS School System", fontTitle, XBrushes.DarkBlue, new XRect(margin, y, width, 30), XStringFormats.Center);
                y += 35;
                gfx.DrawString("SALARY SLIP", fontSubtitle, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.Center);
                y += 30;

                gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y, margin + width, y);
                y += 15;

                // Info
                gfx.DrawString($"Slip Number: {slipNumber}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                gfx.DrawString($"Payment Date: {paymentDate}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopRight);
                y += 25;
                
                gfx.DrawString($"Employee Name: {teacherName}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                gfx.DrawString($"For Month: {month} {year}", fontHeader, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopRight);
                y += 25;

                gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y, margin + width, y);
                y += 30;

                // Earnings
                gfx.DrawString("Earnings", fontSummary, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                gfx.DrawString("Amount (PKR)", fontSummary, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopRight);
                y += 25;
                gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y, margin + width, y);
                y += 15;

                gfx.DrawString("Base Salary", fontNormal, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                gfx.DrawString($"{amount:N2}", fontNormal, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopRight);
                y += 25;

                // Additions/Deductions could go here if implemented...

                gfx.DrawLine(new XPen(XColors.Black, 1), margin, y, margin + width, y);
                y += 15;

                gfx.DrawString("Net Payable", fontSummary, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopLeft);
                gfx.DrawString($"{amount:N2}", fontSummary, XBrushes.Black, new XRect(margin, y, width, 20), XStringFormats.TopRight);
                
                y += 100;
                gfx.DrawLine(new XPen(XColors.Black, 1), margin, y, margin + 200, y);
                gfx.DrawLine(new XPen(XColors.Black, 1), margin + width - 200, y, margin + width, y);
                y += 5;
                gfx.DrawString("Employer Signature", fontNormal, XBrushes.Black, new XRect(margin, y, 200, 20), XStringFormats.TopCenter);
                gfx.DrawString("Employee Signature", fontNormal, XBrushes.Black, new XRect(margin + width - 200, y, 200, 20), XStringFormats.TopCenter);

            }
            catch (Exception ex)
            {
                gfx.DrawString("Error generating slip: " + ex.Message, fontNormal, XBrushes.Red, new XRect(40, 40, 500, 50), XStringFormats.TopLeft);
            }
        }
    }
}
