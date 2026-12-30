namespace BlogCms.Stores.Tags.Settings
{
    using System.IO;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using BlogCms.Settings;
    using Microsoft.Extensions.Logging;

    public class SettingsStore : ISettingsStore
    {
        private readonly ILogger<SettingsStore> _logger;

        public SettingsStore(ILogger<SettingsStore> logger)
        {
            _logger = logger;
            Current = Load();
        }

        private static readonly string SETTINGS_FILE_PATH = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BlogCms/settings.json");

        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
            }
        };

        public AppSettings Current { get; private set; }

        public bool Save(AppSettings newSettings)
        {
            Current = newSettings;

            try
            {
                string jsonString = JsonSerializer.Serialize(Current, SerializerOptions);
                Directory.CreateDirectory(Path.GetDirectoryName(SETTINGS_FILE_PATH)!);
                File.WriteAllText(SETTINGS_FILE_PATH, jsonString);
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to save settings.");
                return false;
            }
        }

        private AppSettings Load()
        {
            try
            {
                if (File.Exists(SETTINGS_FILE_PATH) == false)
                {
                    return new AppSettings();
                }

                string settingsJson = File.ReadAllText(SETTINGS_FILE_PATH);
                AppSettings? appSettings = JsonSerializer.Deserialize<AppSettings>(settingsJson, SerializerOptions);

                return appSettings ?? new AppSettings();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to load settings.");
                return new AppSettings();
            }
        }
    }
}