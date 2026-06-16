using System.IO;
using System.Text.Json;

namespace School_Automation
{
    public class AppSettingsData
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string SchoolName { get; set; } = "School Automation System";
        public string LogoPath { get; set; } = string.Empty;
        public string LessonPlanStorageRoot { get; set; } = @"C:\SchoolFiles\LessonPlans";
    }

    public static class AppSettings
    {
        private static AppSettingsData? _instance;
        private static readonly string SettingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        public static AppSettingsData Instance
        {
            get
            {
                if (_instance == null)
                {
                    Load();
                }
                return _instance!;
            }
        }

        public static void Load()
        {
            if (File.Exists(SettingsFilePath))
            {
                var json = File.ReadAllText(SettingsFilePath);
                _instance = JsonSerializer.Deserialize<AppSettingsData>(json) ?? new AppSettingsData();
            }
            else
            {
                _instance = new AppSettingsData();
            }
        }

        public static void Save()
        {
            var json = JsonSerializer.Serialize(_instance, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
        }
    }
}
