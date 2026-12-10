using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace PR2
{
    internal class ConfigManager
    {
        private const string ConfigFileName = @"..\..\..\..\..\PR2_Service\PR2_Service\bin\Debug\config.json";

        public static AppSettings Load()
        {
            // получение настроек из json

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string serviceConfigPath = Path.GetFullPath(Path.Combine(baseDir, ConfigFileName));

            if (!File.Exists(serviceConfigPath))
            {
                var defaultSettings = new AppSettings();
                Save(defaultSettings);
                return defaultSettings;
            }

            try
            {
                string json = File.ReadAllText(serviceConfigPath);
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
            // сохранение настроек + шифрование пароля
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string serviceConfigPath = Path.GetFullPath(Path.Combine(baseDir, ConfigFileName));

            string realPassword = settings.SmtpPassword;
            settings.SmtpPassword = CryptoPass.Encrypt(realPassword);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(settings, options);

            File.WriteAllText(serviceConfigPath, json);

            settings.SmtpPassword = realPassword;
        }
    }
}
