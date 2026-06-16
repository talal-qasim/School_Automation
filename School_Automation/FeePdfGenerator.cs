using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Fonts;

namespace School_Automation
{
    public class FeeVoucherData
    {
        public string StudentName { get; set; } = "";
        public string ClassName { get; set; } = "";
        public string RollNumber { get; set; } = "";
        public string Month { get; set; } = "";
        public decimal BaseFee { get; set; }
        public decimal Concession { get; set; }
        public decimal Fine { get; set; }
        public decimal Outstanding { get; set; }
        public decimal TotalDue { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class FeeReceiptData
    {
        public string StudentName { get; set; } = "";
        public string ClassName { get; set; } = "";
        public string RollNumber { get; set; } = "";
        public string Month { get; set; } = "";
        public string ReceiptNo { get; set; } = "";
        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; }
    }

    public class FeePdfGenerator
    {
        private const string SchoolName = "QAS SCHOOL SYSTEM MUZAFFARGARH";
        private const string SchoolAddress = "Behind Telephone Exchange, Saadaat Colony, Muzaffargarh";
        
        static FeePdfGenerator()
        {
            if (GlobalFontSettings.FontResolver == null)
            {
                GlobalFontSettings.FontResolver = new SimpleFontResolver();
            }
        }

        public static void GenerateFeeVoucher(string outputPath, FeeVoucherData data)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = $"Fee Voucher - {data.StudentName} - {data.Month}";
            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            double pageWidth = page.Width.Point;
            double marginX = 50;
            double currentY = 40;

            XFont fontTitle = new XFont("Arial", 18, XFontStyleEx.Bold);
            XFont fontHeader = new XFont("Arial", 14, XFontStyleEx.Bold);
            XFont fontNormal = new XFont("Arial", 12, XFontStyleEx.Regular);
            XFont fontNormalBold = new XFont("Arial", 12, XFontStyleEx.Bold);

            // Draw Header
            gfx.DrawString(SchoolName, fontTitle, XBrushes.DarkBlue, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 25;
            gfx.DrawString(SchoolAddress, fontNormal, XBrushes.DarkGray, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 40;
            
            gfx.DrawString("FEE VOUCHER", fontHeader, XBrushes.Black, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 40;

            // Student Info
            gfx.DrawString($"Student Name: {data.StudentName}", fontNormalBold, XBrushes.Black, marginX, currentY);
            gfx.DrawString($"Class: {data.ClassName}", fontNormal, XBrushes.Black, pageWidth - marginX - 150, currentY);
            currentY += 20;
            gfx.DrawString($"Roll No: {data.RollNumber}", fontNormal, XBrushes.Black, marginX, currentY);
            gfx.DrawString($"Month: {data.Month}", fontNormal, XBrushes.Black, pageWidth - marginX - 150, currentY);
            currentY += 20;
            gfx.DrawString($"Due Date: {data.DueDate:dd MMM yyyy}", fontNormal, XBrushes.Red, marginX, currentY);
            currentY += 40;

            // Draw Table
            double[] cols = { marginX, marginX + 250, marginX + 400 };
            gfx.DrawRectangle(XBrushes.LightGray, marginX, currentY, cols[2] - cols[0], 25);
            gfx.DrawString("Description", fontNormalBold, XBrushes.Black, cols[0] + 5, currentY + 5);
            gfx.DrawString("Amount (Rs)", fontNormalBold, XBrushes.Black, cols[1] + 5, currentY + 5);
            currentY += 30;

            void DrawRow(string desc, decimal amount)
            {
                gfx.DrawString(desc, fontNormal, XBrushes.Black, cols[0] + 5, currentY);
                gfx.DrawString(amount.ToString("N0"), fontNormal, XBrushes.Black, cols[1] + 5, currentY);
                currentY += 25;
            }

            DrawRow("Monthly Fee", data.BaseFee);
            if (data.Concession > 0) DrawRow("Concession", -data.Concession);
            if (data.Fine > 0) DrawRow("Late Fine", data.Fine);
            if (data.Outstanding > 0) DrawRow("Previous Arrears", data.Outstanding);

            currentY += 10;
            gfx.DrawLine(XPens.Black, marginX, currentY, cols[2], currentY);
            currentY += 10;

            gfx.DrawString("Total Payable", fontHeader, XBrushes.Black, cols[0] + 5, currentY);
            gfx.DrawString(data.TotalDue.ToString("N0"), fontHeader, XBrushes.Black, cols[1] + 5, currentY);
            currentY += 50;

            gfx.DrawString("Authorized Signature: __________________", fontNormal, XBrushes.Black, marginX, currentY);

            document.Save(outputPath);
        }

        public static void GenerateFeeReceipt(string outputPath, FeeReceiptData data)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = $"Payment Receipt - {data.ReceiptNo}";
            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            double pageWidth = page.Width.Point;
            double marginX = 50;
            double currentY = 40;

            XFont fontTitle = new XFont("Arial", 18, XFontStyleEx.Bold);
            XFont fontHeader = new XFont("Arial", 14, XFontStyleEx.Bold);
            XFont fontNormal = new XFont("Arial", 12, XFontStyleEx.Regular);
            XFont fontNormalBold = new XFont("Arial", 12, XFontStyleEx.Bold);

            // Draw Header
            gfx.DrawString(SchoolName, fontTitle, XBrushes.DarkBlue, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 25;
            gfx.DrawString(SchoolAddress, fontNormal, XBrushes.DarkGray, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 40;
            
            gfx.DrawString("FEE RECEIPT", fontHeader, XBrushes.Black, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 40;

            gfx.DrawString($"Receipt No: {data.ReceiptNo}", fontNormalBold, XBrushes.Black, marginX, currentY);
            gfx.DrawString($"Date: {data.PaymentDate:dd MMM yyyy}", fontNormal, XBrushes.Black, pageWidth - marginX - 150, currentY);
            currentY += 30;

            gfx.DrawString($"Received with thanks from:", fontNormal, XBrushes.Black, marginX, currentY);
            currentY += 20;
            gfx.DrawString($"Name: {data.StudentName}", fontNormalBold, XBrushes.Black, marginX, currentY);
            currentY += 20;
            gfx.DrawString($"Class: {data.ClassName}   Roll No: {data.RollNumber}", fontNormal, XBrushes.Black, marginX, currentY);
            currentY += 20;
            gfx.DrawString($"For the Month: {data.Month}", fontNormal, XBrushes.Black, marginX, currentY);
            currentY += 40;

            gfx.DrawString($"Amount Received: Rs. {data.AmountPaid:N0}", fontHeader, XBrushes.Black, marginX, currentY);
            currentY += 60;

            gfx.DrawString("Cashier Signature: __________________", fontNormal, XBrushes.Black, pageWidth - marginX - 250, currentY);

            document.Save(outputPath);
        }

        public static void GenerateRevenueReport(string outputPath, List<AdminDashboard.RevenueRow> rows, string month)
        {
            PdfDocument document = new PdfDocument();
            document.Info.Title = $"Revenue Report - {month}";
            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);

            double pageWidth = page.Width.Point;
            double marginX = 50;
            double currentY = 40;

            XFont fontTitle = new XFont("Arial", 18, XFontStyleEx.Bold);
            XFont fontHeader = new XFont("Arial", 14, XFontStyleEx.Bold);
            XFont fontNormal = new XFont("Arial", 10, XFontStyleEx.Regular);
            XFont fontNormalBold = new XFont("Arial", 10, XFontStyleEx.Bold);

            // Draw Header
            gfx.DrawString(SchoolName, fontTitle, XBrushes.DarkBlue, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 25;
            gfx.DrawString("REVENUE REPORT", fontHeader, XBrushes.Black, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 25;
            gfx.DrawString($"Month: {month}", fontNormalBold, XBrushes.Black, new XRect(0, currentY, pageWidth, 20), XStringFormats.Center);
            currentY += 40;

            double[] cols = { marginX, marginX + 150, marginX + 280, marginX + 400, marginX + 500 };
            
            // Header Row
            gfx.DrawRectangle(XBrushes.LightGray, cols[0], currentY, cols[4] - cols[0], 25);
            gfx.DrawString("Class", fontNormalBold, XBrushes.Black, cols[0] + 5, currentY + 7);
            gfx.DrawString("Expected (Rs)", fontNormalBold, XBrushes.Black, cols[1] + 5, currentY + 7);
            gfx.DrawString("Collected (Rs)", fontNormalBold, XBrushes.Black, cols[2] + 5, currentY + 7);
            gfx.DrawString("Outstanding (Rs)", fontNormalBold, XBrushes.Black, cols[3] + 5, currentY + 7);
            currentY += 30;

            decimal totalExp = 0, totalCol = 0, totalOut = 0;

            foreach (var row in rows)
            {
                gfx.DrawString(row.ClassName, fontNormal, XBrushes.Black, cols[0] + 5, currentY);
                gfx.DrawString(row.ExpectedRevenue.ToString("N0"), fontNormal, XBrushes.Black, cols[1] + 5, currentY);
                gfx.DrawString(row.CollectedRevenue.ToString("N0"), fontNormal, XBrushes.Black, cols[2] + 5, currentY);
                gfx.DrawString(row.OutstandingRevenue.ToString("N0"), fontNormal, XBrushes.Black, cols[3] + 5, currentY);
                
                totalExp += row.ExpectedRevenue;
                totalCol += row.CollectedRevenue;
                totalOut += row.OutstandingRevenue;
                
                currentY += 20;
                
                if (currentY > page.Height.Point - 50)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    currentY = 40;
                }
            }

            currentY += 10;
            gfx.DrawLine(XPens.Black, cols[0], currentY, cols[4], currentY);
            currentY += 10;
            
            gfx.DrawString("TOTALS", fontNormalBold, XBrushes.Black, cols[0] + 5, currentY);
            gfx.DrawString(totalExp.ToString("N0"), fontNormalBold, XBrushes.Black, cols[1] + 5, currentY);
            gfx.DrawString(totalCol.ToString("N0"), fontNormalBold, XBrushes.Black, cols[2] + 5, currentY);
            gfx.DrawString(totalOut.ToString("N0"), fontNormalBold, XBrushes.Black, cols[3] + 5, currentY);

            document.Save(outputPath);
        }
    }
}
