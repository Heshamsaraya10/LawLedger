using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Jobs
{
    public class HearingReminderJob
    {
        private readonly IHearingRepository _hearingRepository;
        private readonly IMessageService _messageService;

        public HearingReminderJob(IHearingRepository hearingRepository, IMessageService messageService)
        {
            _hearingRepository = hearingRepository;
            _messageService = messageService;
        }

        public async Task ExecuteAsync()
        {
            var today = DateTime.Today;
            var upcomingDate = today.AddDays(3);

            var upcomingHearings = await _hearingRepository.GetAll()
               .Where(h => !h.IsDeleted
                        && h.HearingDate.Date >= today
                        && h.HearingDate.Date <= upcomingDate)
               .ToListAsync();

            foreach (var hearing in upcomingHearings)
            {
                var subject = $"Upcoming Hearing Reminder: {hearing.Case?.Title}";
                var message = $"Hearing for case '{hearing.Case?.Title}' is scheduled on {hearing.HearingDate:dd/MM/yyyy}.";

                if (hearing.Case?.Lawyer != null)
                    await _messageService.SendEmailAsync(hearing.Case.Lawyer.Email, subject, message);

                if (hearing.Case?.Client != null)
                    await _messageService.SendEmailAsync(hearing.Case.Client.Email, subject, message);
            }

        }
    }
}
