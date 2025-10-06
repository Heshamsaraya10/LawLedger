using FluentValidation;
using Services.Abstractions;
using Shared.BookingDtos;
using Shared.CaseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class ConsultationBookingValidator: AbstractValidator<ConsultationBookingDto>
    {
        private readonly IMessageService _messageService;

        public ConsultationBookingValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.ClientId)
              .GreaterThan(0)
              .WithMessage(_messageService.GetMessage("RequiredClientId"));

            RuleFor(x => x.LawyerId)
                .GreaterThan(0)
                .WithMessage(_messageService.GetMessage("RequiredLawyerId"));

            RuleFor(x => x.ScheduledAt)
                .NotEmpty()
                .WithMessage(_messageService.GetMessage("RequiredHearingDate"))
                .Must(BeAValidDate)
                .WithMessage(_messageService.GetMessage("HearingDateCannotBePast"));

            RuleFor(x => x.DurationMinutes)
                .InclusiveBetween(15, 180)
                .WithMessage(_messageService.GetMessage("InvalidDuration"));

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage(_messageService.GetMessage("MaxLength500"));

        }

        private bool BeAValidDate(DateTime date)
        {
            return date >= DateTime.UtcNow;
        }

    }
}
