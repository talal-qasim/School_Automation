using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Fonts;

namespace School_Automation
{
    // ── Built-in Font Resolver ────────────────────────────────────────────
    public class SimpleFontResolver : IFontResolver
    {
        public string DefaultFaceName => "TimesNewRoman";

        public byte[] GetFont(string faceName)
        {
            string winFonts = @"C:\Windows\Fonts\";

            switch (faceName)
            {
                case "TimesNewRoman#Bold":
                    return File.ReadAllBytes(winFonts + "timesbd.ttf");
                case "TimesNewRoman#Italic":
                    return File.ReadAllBytes(winFonts + "timesi.ttf");
                case "TimesNewRoman#BoldItalic":
                    return File.ReadAllBytes(winFonts + "timesbi.ttf");
                default:
                    return File.ReadAllBytes(winFonts + "times.ttf");
            }
        }

        public FontResolverInfo ResolveTypeface(string familyName,
            bool isBold, bool isItalic)
        {
            if (isBold && isItalic)
                return new FontResolverInfo("TimesNewRoman#BoldItalic");
            if (isBold)
                return new FontResolverInfo("TimesNewRoman#Bold");
            if (isItalic)
                return new FontResolverInfo("TimesNewRoman#Italic");
            return new FontResolverInfo("TimesNewRoman");
        }
    }

    public class ExamSchedulePdfGenerator
    {
        private const string SchoolName = "QAS SCHOOL SYSTEM MUZAFFARGARH";
        private const string SchoolAddress = "Behind Telephone Exchange, Saadaat Colony, Muzaffargarh";
        private const string LogoFileName = "Logo__White_background_.png";

        public class ScheduleRow
        {
            public string DayName { get; set; }
            public string ExamDate { get; set; }
            public string SubjectName { get; set; }
            public bool IsOff { get; set; }
        }

        public static string Generate(
            string spellName,
            string className,
            string resultDeclareDate,
            List<ScheduleRow> rows,
            string savePath)
        {
            try
            {
                // Set font resolver once
                if (GlobalFontSettings.FontResolver == null)
                    GlobalFontSettings.FontResolver = new SimpleFontResolver();

                PdfDocument document = new PdfDocument();
                document.Info.Title = $"Exam Schedule - {className}";

                PdfPage page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;

                XGraphics gfx = XGraphics.FromPdfPage(page);

                double pageWidth = page.Width.Point;
                double pageHeight = page.Height.Point;
                double marginX = 50;
                double currentY = 40;

                // ── Fonts ─────────────────────────────────────────────────
                XFont fontTitle = new XFont("TimesNewRoman", 18, XFontStyleEx.Bold);
                XFont fontAddress = new XFont("TimesNewRoman", 10, XFontStyleEx.Regular);
                XFont fontSubTitle = new XFont("TimesNewRoman", 13, XFontStyleEx.Bold);
                XFont fontHeader = new XFont("TimesNewRoman", 12, XFontStyleEx.Bold);
                XFont fontCell = new XFont("TimesNewRoman", 11, XFontStyleEx.Regular);
                XFont fontNote = new XFont("TimesNewRoman", 11, XFontStyleEx.Bold);
                XFont fontNoteText = new XFont("TimesNewRoman", 11, XFontStyleEx.Italic);

                // ── Watermark Logo Search with Fallbacks ──────────────────
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogoFileName);

                // Self-Healing Step 1: Search upwards (for Visual Studio debug environments)
                if (!File.Exists(logoPath))
                {
                    string fallbackPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", LogoFileName);
                    if (File.Exists(fallbackPath))
                    {
                        logoPath = fallbackPath;
                    }
                }

                // Self-Healing Step 2: Scan directories for *any* file containing the word "logo"
                if (!File.Exists(logoPath))
                {
                    string foundFile = FindAnyLogoFile(AppDomain.CurrentDomain.BaseDirectory);
                    if (foundFile != null)
                    {
                        logoPath = foundFile;
                    }
                }

                // Diagnostics Check: If still not found, throw an informative error instead of failing silently
                if (!File.Exists(logoPath))
                {
                    throw new FileNotFoundException(
                        $"Watermark logo image not found!\n\n" +
                        $"Target Name: '{LogoFileName}'\n" +
                        $"Searched Folder: '{AppDomain.CurrentDomain.BaseDirectory}'\n\n" +
                        $"Please check if your logo file is named exactly right and resides in your project directory.");
                }

                // ── Draw Watermark ────────────────────────────────────────
                // Dynamically generate a faded 12% opacity watermark version of the logo in memory
                using (XImage logo = LoadFadedLogo(logoPath, 0.12))
                {
                    double logoSize = 320;
                    double logoX = (pageWidth - logoSize) / 2;
                    double logoY = (pageHeight - logoSize) / 2;

                    XGraphicsState state = gfx.Save();
                    gfx.DrawImage(logo, logoX, logoY, logoSize, logoSize);
                    gfx.Restore(state);
                }

                // ── School Name ───────────────────────────────────────────
                gfx.DrawString(
                    SchoolName, fontTitle, XBrushes.Black,
                    new XRect(marginX, currentY, pageWidth - marginX * 2, 30),
                    XStringFormats.TopCenter);
                currentY += 30;

                // ── School Address ────────────────────────────────────────
                gfx.DrawString(
                    SchoolAddress, fontAddress, XBrushes.DarkGray,
                    new XRect(marginX, currentY, pageWidth - marginX * 2, 20),
                    XStringFormats.TopCenter);
                currentY += 24;

                // ── Divider Line ──────────────────────────────────────────
                gfx.DrawLine(
                    new XPen(XColors.DarkGray, 1),
                    marginX, currentY,
                    pageWidth - marginX, currentY);
                currentY += 16;

                // ── Exam Schedule Title ───────────────────────────────────
                gfx.DrawString(
                    $"Exam Schedule for {className}          Spell: {spellName}",
                    fontSubTitle, XBrushes.Black,
                    new XRect(marginX, currentY, pageWidth - marginX * 2, 24),
                    XStringFormats.TopCenter);
                currentY += 36;

                // ── Table Setup ───────────────────────────────────────────
                double tableWidth = pageWidth - marginX * 2;
                double col1Width = tableWidth * 0.25;
                double col2Width = tableWidth * 0.35;
                double col3Width = tableWidth * 0.40;
                double rowHeight = 28;

                XColor headerBg = XColor.FromArgb(255, 60, 52, 137);

                double col1X = marginX;
                double col2X = marginX + col1Width;
                double col3X = marginX + col1Width + col2Width;

                // ── Table Header ──────────────────────────────────────────
                gfx.DrawRectangle(new XSolidBrush(headerBg),
                    col1X, currentY, tableWidth, rowHeight);

                gfx.DrawString("Day", fontHeader, XBrushes.White,
                    new XRect(col1X, currentY, col1Width, rowHeight),
                    XStringFormats.Center);
                gfx.DrawString("Date", fontHeader, XBrushes.White,
                    new XRect(col2X, currentY, col2Width, rowHeight),
                    XStringFormats.Center);
                gfx.DrawString("Subject", fontHeader, XBrushes.White,
                    new XRect(col3X, currentY, col3Width, rowHeight),
                    XStringFormats.Center);

                gfx.DrawRectangle(new XPen(XColors.Gray, 0.5),
                    col1X, currentY, tableWidth, rowHeight);
                currentY += rowHeight;

                // ── Table Rows ────────────────────────────────────────────
                bool alternate = false;
                foreach (ScheduleRow row in rows)
                {
                    string subject = row.IsOff ? "Off" : row.SubjectName;

                    // FIX: Alternate rows use semi-transparent purple so logo shows underneath
                    if (alternate)
                    {
                        XColor transparentLightBg = XColor.FromArgb(180, 245, 245, 250);
                        gfx.DrawRectangle(new XSolidBrush(transparentLightBg),
                            col1X, currentY, tableWidth, rowHeight);
                    }
                    // Note: Standard rows are left fully transparent to let the watermark pop through!

                    gfx.DrawString(row.DayName, fontCell, XBrushes.Black,
                        new XRect(col1X, currentY, col1Width, rowHeight),
                        XStringFormats.Center);
                    gfx.DrawString(row.ExamDate, fontCell, XBrushes.Black,
                        new XRect(col2X, currentY, col2Width, rowHeight),
                        XStringFormats.Center);
                    gfx.DrawString(subject, fontCell, XBrushes.Black,
                        new XRect(col3X, currentY, col3Width, rowHeight),
                        XStringFormats.Center);

                    gfx.DrawRectangle(new XPen(XColors.LightGray, 0.5),
                        col1X, currentY, tableWidth, rowHeight);

                    currentY += rowHeight;
                    alternate = !alternate;
                }

                // ── Note ──────────────────────────────────────────────────
                currentY += 24;
                gfx.DrawString("Note:", fontNote, XBrushes.Black,
                    new XPoint(marginX, currentY));
                currentY += 18;
                gfx.DrawString(
                    $"  Result will be declared on {resultDeclareDate}",
                    fontNoteText, XBrushes.Black,
                    new XPoint(marginX, currentY));

                document.Save(savePath);
                return savePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"PDF generation failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Scans directories upward to find any image file containing the word "logo".
        /// Helps automatically bypass minor filename spelling mistakes or folder mismatches.
        /// </summary>
        private static string FindAnyLogoFile(string startDir)
        {
            string currentDir = startDir;
            for (int i = 0; i < 4; i++)
            {
                if (Directory.Exists(currentDir))
                {
                    try
                    {
                        foreach (string file in Directory.GetFiles(currentDir, "*", SearchOption.AllDirectories))
                        {
                            string name = Path.GetFileName(file).ToLower();
                            if (name.Contains("logo") && (name.EndsWith(".png") || name.EndsWith(".jpg") || name.EndsWith(".jpeg")))
                            {
                                return file;
                            }
                        }
                    }
                    catch { /* Skip folder read errors */ }
                }
                var parent = Directory.GetParent(currentDir);
                if (parent == null) break;
                currentDir = parent.FullName;
            }
            return null;
        }

        /// <summary>
        /// Loads the target image and uses WPF rendering to fade it dynamically to the requested opacity.
        /// </summary>
        private static XImage LoadFadedLogo(string logoPath, double opacity)
        {
            BitmapImage original = new BitmapImage();
            original.BeginInit();
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.UriSource = new Uri(logoPath, UriKind.Absolute);
            original.EndInit();

            DrawingVisual drawingVisual = new DrawingVisual();
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                drawingContext.PushOpacity(opacity);
                drawingContext.DrawImage(original, new Rect(0, 0, original.PixelWidth, original.PixelHeight));
                drawingContext.Pop();
            }

            RenderTargetBitmap bmp = new RenderTargetBitmap(
                original.PixelWidth, original.PixelHeight, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(drawingVisual);

            MemoryStream ms = new MemoryStream();
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bmp));
            encoder.Save(ms);
            ms.Position = 0;

            return XImage.FromStream(ms);
        }
    }
}