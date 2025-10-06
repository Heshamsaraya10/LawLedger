using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IMessageService
    {
        string GetMessage(string key);

        Task SendEmailAsync(string email, string subject, string body);
        Task SendSmsAsync(string phoneNumber, string message);
    }
}
