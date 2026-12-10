using System.Diagnostics;

namespace PR2_Service
{
    internal class AppSettings
    {
        // описание структуры json 

        // сбор каждые 5 сек
        public int IntervalSeconds { get; set; } = 5;

        // при 85% загрузки проца шлем уведомление
        public int CpuThreshold { get; set; } = 85;
        public int CpuResetThreshold { get; set; } = 75;

        public string LogFilePath { get; set; } = "C:\\TempForPR2\\metrics.log";

        public string SmtpHost { get; set; } = "127.0.0.1";
        public int SmtpPort { get; set; } = 25;
        public string EmailFrom { get; set; } = "sender@example.com";
        public string EmailTo { get; set; } = "admin@example.com";
        public string SmtpUser { get; set; } = "user";
        public string SmtpPassword { get; set; } = "";

        public void Validate()
        {
            // проверка настроек на адекватность
            if (IntervalSeconds < 1)
            {
                Debug.WriteLine("Значение должно быть больше секунды");
                IntervalSeconds = 1;
            }
            else if (IntervalSeconds > 3600)
            {
                Debug.WriteLine("Значение слишком больше");
                IntervalSeconds = 3600;
            }

            if (CpuThreshold < 0 || CpuThreshold > 100)
            {
                Debug.WriteLine("Значение загрузки процессора не может быть <0 и >100");
                CpuThreshold = 85;
            }

            if (string.IsNullOrWhiteSpace(LogFilePath))
            {
                Debug.WriteLine("Файл не может быть пустым");
                LogFilePath = "C:\\TempForPR2\\metrics.log";
            }

            if (CpuResetThreshold >= CpuThreshold || CpuResetThreshold < 0)
            {
                Debug.WriteLine($"Некорректный порог сброса. Установлен {CpuThreshold - 10}%.");
                CpuResetThreshold = CpuThreshold - 10;
            }
        }
    }


}
