using System.ServiceProcess;
using System.Windows;

namespace PR2
{
    public partial class MainWindow : Window
    {
        private const string ServiceName = "PR2_Service";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            // Кнопка стоп
            try
            {
                using (ServiceController service = new ServiceController(ServiceName))
                {
                    if (service.Status == ServiceControllerStatus.Running)
                    {
                        service.Stop();
                        // Ждем максимум 10 секунд, чтобы не повесить интерфейс
                        service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                        MessageBox.Show("Служба остановлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Служба уже остановлена", "Инфо", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nЗапустите приложение от имени Администратора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка перезапуск
            try
            {
                using (ServiceController service = new ServiceController(ServiceName))
                {
                    if (service.Status != ServiceControllerStatus.Stopped)
                    {
                        service.Stop();
                        service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                    }

                    service.Start();
                    service.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                    MessageBox.Show("Служба перезапущена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nЗапустите приложение от имени Администратора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Кнопка ПОКАЗАТЬ ЛОГИ
        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            // чтение логов
            string logPath = @"C:\TempForPR2\metrics.log";
            try
            {
                if (!System.IO.File.Exists(logPath))
                {
                    MessageBox.Show("Файл лога не создан");
                    return;
                }
                string logText = System.IO.File.ReadAllText(logPath);
                logBox.Document.Blocks.Clear();

                var paragraph = new System.Windows.Documents.Paragraph();
                paragraph.Inlines.Add(new System.Windows.Documents.Run(logText));

                logBox.Document.Blocks.Add(paragraph);
                logBox.ScrollToEnd();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла {ex.Message}");
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            // Кнопка Сохранить
            try
            {
                if (!mailBox.Text.Contains('@'))
                {
                    MessageBox.Show("Некорректный адрес");
                    return;
                }

                var settings = ConfigManager.Load();

                settings.SmtpUser = mailBox.Text;
                settings.EmailFrom = mailBox.Text;
                settings.SmtpPassword = passBox.Password;

                ConfigManager.Save(settings);
                MessageBox.Show("Настройки сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения {ex.Message}");
            }
        }

        private void RichTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) { } // заглушка для логов
    }
}