using System;
using System.Diagnostics;
using System.ServiceProcess;


namespace PR2_Service
{
    public partial class Service1 : ServiceBase
    {
        private MonitorEngine _engine;

        private const string LogSource = "PR2_Service";
        private const string LogName = "Application";

        public Service1()
        {
            InitializeComponent();
            this.CanStop = true;
            this.CanPauseAndContinue = true;
            this.AutoLog = true;
        }

        public void StartConsoleMode() => OnStart(Array.Empty<string>());
        public void StopConsoleMode() => OnStop();

        protected override void OnStart(string[] args)
        {
            // Запуск службы
            EnsureEventSource();

            var settings = ConfigManager.Load();

            _engine = new MonitorEngine(settings);
            _engine.Start();

            EventLog.WriteEntry(LogSource, "Служба запущена", EventLogEntryType.Information, 1001);
        }

        protected override void OnPause()
        {
            // Пауза
            EventLog.WriteEntry(LogSource, "Служба приостановлена", EventLogEntryType.Information, 1002);
        }

        protected override void OnContinue()
        {
            // Перезапуск службы
            EventLog.WriteEntry(LogSource, "Служба возобновлена", EventLogEntryType.Information, 1003);
        }

        protected override void OnStop()
        {
            // Остановка службы
            _engine?.Stop();
            _engine = null;

            EventLog.WriteEntry(LogSource, "Служба остановлена", EventLogEntryType.Information, 1004);
        }

        private static void EnsureEventSource()
        {
            // Создание источника, если не создан
            try
            {
                if (!EventLog.SourceExists(LogSource))
                {
                    EventLog.CreateEventSource(LogSource, LogName);
                    System.Threading.Thread.Sleep(1000);
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Не удалось создать источник EventLog: {ex.Message}");
            }
        }
    }
}
