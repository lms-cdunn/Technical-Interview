using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SauceDemoTests
{
    public class AppSettings
    {
        public string BaseUrl { get; set; }
        public List<Credential> Credentials { get; set; }
        public BrowserOptions BrowserOptions { get; set; }
    }

    public class Credential
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class BrowserOptions
    {
        public bool Headless { get; set; }
        public string BrowserType { get; set; }
        public int SlowMo { get; set; }
    }

    public static class Configuration
    {
        private static AppSettings _settings;

        public static AppSettings Settings
        {
            get
            {
                if (_settings == null)
                {
                    var configText = File.ReadAllText("appsettings.json");
                    using var doc = JsonDocument.Parse(configText);
                    var appSettingsElement = doc.RootElement.GetProperty("AppSettings");
                    _settings = JsonSerializer.Deserialize<AppSettings>(appSettingsElement.GetRawText());
                }
                return _settings;
            }
        }
    }
}