using System;
using System.Linq;
using System.ServiceProcess;
using System.Threading;

namespace PR2_Service
{
    internal static class Program
    {
        /// Точка входа для приложения
        private static Mutex _oneInstanceMutex;
        static void Main(string[] args)
        {
            // запрет на повторный запуск
            bool createdNew;
            _oneInstanceMutex = new Mutex(initiallyOwned: true, name: @"Global\PR2_Service_Mutex", createdNew: out createdNew);

            if (!createdNew)
            {
                Console.WriteLine("Экземпляр уже запущен");
                return;
            }

            // запуск с консоли для удобства
            try
            {
                if (Environment.UserInteractive || args.Contains("--console"))
                    RunConsoleMode();
                else
                    ServiceBase.Run(new Service1());
            }
            finally
            {
                _oneInstanceMutex.ReleaseMutex();
                _oneInstanceMutex.Dispose();
            }
        }

        private static void RunConsoleMode()
        {
            var service = new Service1();

            service.StartConsoleMode();

            Console.WriteLine("Служба запущена");

            Console.ReadLine();

            service.StopConsoleMode();
        }
    }
}
