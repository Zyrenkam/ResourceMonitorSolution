using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace PR2_Service
{
    internal class SendEmail
    {
        public static bool Send(string host, int port, string from, string to, string user, string pass, string subject, string body)
        {
            // отправка письма с уведомлением на почту (для тестов использован Papercut SMTP)
            try
            {
                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(from);
                mailMessage.To.Add(to);
                mailMessage.Subject = subject; 
                mailMessage.Body = body; 

                // Настраиваем SMTP-клиент
                SmtpClient smtpClient = new SmtpClient(host, port);
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(user, pass); // Аутентификация
                smtpClient.EnableSsl = false; // Использование SSL/TLS для papercut выставили отсутствие шифрования
                smtpClient.Timeout = 10000;

                smtpClient.Send(mailMessage);

                Debug.WriteLine("Письмо отправлено");
                return true;
            }
            catch (Exception ex)
            {
                string fullError = ex.ToString();

                EventLog.WriteEntry("PR2_Service",
                    $"Ошибка Email: {fullError}",
                    EventLogEntryType.Error, 5001);

                return false;
            }
        }
    }
}
