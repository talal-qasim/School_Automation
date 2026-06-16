using System;
using System.IO;
using System.Security.Cryptography;

namespace School_Automation
{
    public static class FileHelper
    {
        public static string ComputeFileHash(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hash = sha256.ComputeHash(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        public static string GetDestinationDirectory(int year, string className, string subjectName, string month, int lessonPlanId, string subFolder)
        {
            string root = DatabaseHelper.LessonPlanStorageRoot;
            string path = Path.Combine(root, year.ToString(), SanitizeFileName(className), SanitizeFileName(subjectName), SanitizeFileName(month), $"LP-{lessonPlanId}", subFolder);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }
        
        public static string SanitizeFileName(string fileName)
        {
            string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            foreach (char c in invalidChars)
            {
                fileName = fileName.Replace(c.ToString(), "");
            }
            return fileName.Replace(" ", "_");
        }
        
        public static string CopyFileToStorage(string sourceFilePath, int year, string className, string subjectName, string month, int lessonPlanId, string subFolder)
        {
            string destDir = GetDestinationDirectory(year, className, subjectName, month, lessonPlanId, subFolder);
            string extension = Path.GetExtension(sourceFilePath).ToLower();
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string safeFileName = $"{timestamp}_{SanitizeFileName(Path.GetFileNameWithoutExtension(sourceFilePath))}{extension}";
            string destFilePath = Path.Combine(destDir, safeFileName);
            
            File.Copy(sourceFilePath, destFilePath, true);
            return destFilePath;
        }
    }
}
