using System.Configuration;
using System.Data;
using System.Windows;
using System.IO;

namespace School_Automation
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            CopyLogoToOutput();
        }

        private void CopyLogoToOutput()
        {
            string outputPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "logo.png");

            if (File.Exists(outputPath)) return;

            string[] possiblePaths = new string[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "logo.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "logo.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "logo.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "logo.png"),
            };

            foreach (string path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    File.Copy(fullPath, outputPath, true);
                    break;
                }
            }
        }
    }
}