using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Timers;

namespace PR2_Service
{
    internal class MonitorEngine
    {
        private System.Timers.Timer _timer;

        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        private readonly SaveStack<string> _logQueue = new SaveStack<string>();
        private readonly string _logFilePath;

        private bool _isCpuAlarmActive = false;

        private readonly AppSettings _settings;

        public MonitorEngine(AppSettings settings)
        {
            // инициализация таймера
            _settings = settings;
            _timer = new System.Timers.Timer(_settings.IntervalSeconds * 1000);

            _logFilePath = _settings.LogFilePath;
        }

        public void Start()
        {
            // автосброс таймера и запуск
            _timer.AutoReset = true;
            _timer.Elapsed += OnTimerElapsed;
            _timer.Start();

        }

        public void Stop()
        {
            // остановка таймера и скидывание накопленной инфы из очереди в файл
            _timer.Stop();
            _timer.Elapsed -= OnTimerElapsed;

            if (_semaphore.Wait(5000))
                _semaphore.Release();

            // Перед остановкой сбрасываем остатки из очереди на диск
            FlushQueueToFile();
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            // проверяет семафор, собирает метрики, работа с почтой

            if (!_semaphore.Wait(0))
            {
                return;
            }

            try
            {
                double cpu = SystemMetricsProvider.GetCpuUsage();
                double ram = SystemMetricsProvider.GetRamUsage();
                double disk = SystemMetricsProvider.GetDiskUsage();
                var net = SystemMetricsProvider.GetNetworkSpeed();

                if (!_isCpuAlarmActive && cpu >= _settings.CpuThreshold)
                {
                    //тревога
                    _isCpuAlarmActive = true;
                    EventLog.WriteEntry("PR2_Service", $"Загрзука ЦПУ превысила порог {_settings.CpuThreshold}", EventLogEntryType.Warning, 4001);

                    string msg = "Загрузка превысила допустимые нормы";
                    SendEmail.Send(
                            _settings.SmtpHost, _settings.SmtpPort,
                            _settings.EmailFrom, _settings.EmailTo,
                            _settings.SmtpUser, _settings.SmtpPassword,
                            "Внимание", msg);
                }
                else if (_isCpuAlarmActive && cpu <= _settings.CpuResetThreshold)
                {
                    // Нагрузка упала ниже порога сброса
                    _isCpuAlarmActive = false;
                    EventLog.WriteEntry("PR2_Service", $"Загрузка CPU нормализовалась ({cpu}%).", EventLogEntryType.Information, 4002);
                }

                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss};{cpu:F1};{ram:F1};{disk:F1};{net.RxKbps:F2};{net.TxKbps:F2}";

                _logQueue.Enqueue(line);

                if (_logQueue.Count >= 5)
                    FlushQueueToFile();
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("PR2_Service", $"Ошибка {ex.Message}", EventLogEntryType.Error, 3005);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private void FlushQueueToFile()
        {
            // сбор данных и запись в файл
            if (_logQueue.Count == 0) return;

            try
            {
                bool fileExists = File.Exists(_logFilePath);

                using (StreamWriter sw = new StreamWriter(_logFilePath, append: true))
                {
                    if (!fileExists)
                        sw.WriteLine("Timestamp;CPU(%);RAM(%);Disk(%);Rx(KB/s);Tx(KB/s)");

                    while (_logQueue.Count > 0)
                        sw.WriteLine(_logQueue.Dequeue());
                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("PR2_Service", $"Ошибка записи в файл: {ex.Message}", EventLogEntryType.Error, 3006);
            }
        }
    }
}
