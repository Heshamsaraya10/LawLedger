using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Jobs
{
    public class CaseDeadlineReminderJob
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMessageService _messageService;


        public CaseDeadlineReminderJob(ICaseRepository caseRepository, IMessageService messageService )
        {
            _caseRepository = caseRepository;
            _messageService = messageService;

        }

        public async Task ExecuteAsync()
        {

            var today = DateTime.Today;
            var upcomingDate = today.AddDays(3);

            var upcomingCases = await _caseRepository.GetAll()
        .Where(c => !c.IsDeleted
                 && c.NextHearingDate.HasValue
                 && c.NextHearingDate.Value.Date >= today
                 && c.NextHearingDate.Value.Date <= upcomingDate)
        .Include(c => c.Lawyer)
        .Include(c => c.Client)
        .ToListAsync();

            foreach (var c in upcomingCases)
            {

                var subject = $"Upcoming Deadline for Case: {c.Title}";
                var message = $"Case '{c.Title}' has a hearing scheduled on {c.NextHearingDate.Value:dd/MM/yyyy}.";

                if (c.Lawyer != null)
                    await _messageService.SendEmailAsync(c.Lawyer.Email, subject, message);


                if (c.Client != null)
                    await _messageService.SendEmailAsync(c.Client.Email, subject, message);
            }


        }
    }
}
