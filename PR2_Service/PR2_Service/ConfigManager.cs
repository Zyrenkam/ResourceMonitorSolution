using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace PR2_Service
{
    internal class ConfigManager
    {
        private const string ConfigFileName = "config.json";

        public static AppSettings Load()
        {
            // получение настроек из json
            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(exePath, ConfigFileName);

            if (!File.Exists(fullPath))
            {
                var defaultSettings = new AppSettings();
                Save(defaultSettings);
                return defaultSettings;
            }

            try
            {
                string json = File.ReadAllText(fullPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var settings = JsonSerializer.Deserialize<AppSettings>(json, options);

                var result = settings ?? new AppSettings();
                result.Validate();

                result.SmtpPassword = CryptoPass.Decrypt(result.SmtpPassword);

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка чтения настроек {ex.Message}");
                return new AppSettings();
            }
        }

        public static void Save(AppSettings settings)
        {
            // сохранение настроек, шифрование пароля 
            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(exePath, ConfigFileName);

            string realPassword = settings.SmtpPassword;
            settings.SmtpPassword = CryptoPass.Encrypt(realPassword);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(settings, options);

            File.WriteAllText(fullPath, json);

            settings.SmtpPassword = realPassword;
        }
    }
}
