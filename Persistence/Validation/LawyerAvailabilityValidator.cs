using FluentValidation;
using Services.Abstractions;
using Shared.LawyerDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class LawyerAvailabilityValidator : AbstractValidator<LawyerAvailabilityDto>
    {
        private readonly IMessageService _messageService;

        public LawyerAvailabilityValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.LawyerId)
                .GreaterThan(0)
                .WithMessage(_messageService.GetMessage("RequiredLawyerId"));

            RuleFor(x => x.DayOfWeek)
                .IsInEnum()
                .WithMessage(_messageService.GetMessage("InvalidDayOfWeek"));

            RuleFor(x => x.StartTime)
                .NotEmpty()
                .WithMessage(_messageService.GetMessage("RequiredStartTime"));

            RuleFor(x => x.EndTime)
                .NotEmpty()
                .WithMessage(_messageService.GetMessage("RequiredEndTime"))
                .GreaterThan(x => x.StartTime)
                .WithMessage(_messageService.GetMessage("EndTimeMustBeAfterStartTime"));

        }
    }
}
