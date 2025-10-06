using Microsoft.Extensions.Hosting;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services
{
    public class MessageService : IMessageService
    {
        private readonly Dictionary<string, string> _messages;
        public MessageService(IHostEnvironment host)
        {
            var filePath = Path.Combine(host.ContentRootPath, "Resources", "MessagesError.json");
            var json = File.ReadAllText(filePath);
            _messages = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }
        public string GetMessage(string key)
        {
            return _messages.ContainsKey(key) ? _messages[key] : "رسالة غير معرفة";

        }

        public async Task SendEmailAsync(string email, string subject, string body)
        {
            var smtpClient = new SmtpClient("smtp.yourserver.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("username", "password"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("noreply@lawoffice.com"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            await smtpClient.SendMailAsync(mailMessage);
        }

        public async Task SendSmsAsync(string phoneNumber, string message)
        {
            await Task.CompletedTask;
            Console.WriteLine($"SMS sent to {phoneNumber}: {message}");
        }
    }
}
