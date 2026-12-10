using System.ComponentModel;
using System.ServiceProcess;

namespace PR2_Service
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        private ServiceProcessInstaller processInstaller;
        private ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {
            processInstaller = new ServiceProcessInstaller { Account = ServiceAccount.LocalSystem };

            serviceInstaller = new ServiceInstaller
            {
                ServiceName = "PR2_Service",
                DisplayName = "ПР2 Мониторинг ресурсов",
                Description = "Служба сбора данных",
                StartType = ServiceStartMode.Automatic,
                ServicesDependedOn = new[] { "Tcpip" }
            };

            Installers.Add(processInstaller);
            Installers.Add(serviceInstaller);
        }

        public override void Install(System.Collections.IDictionary stateSaver)
        {
            base.Install(stateSaver);

            try
            {
                if (!System.Diagnostics.EventLog.SourceExists("PR2_Service"))
                    System.Diagnostics.EventLog.CreateEventSource("PR2_Service", "Application");
            }
            catch { }
        }

    }
}
