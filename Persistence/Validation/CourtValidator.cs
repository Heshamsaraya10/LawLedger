using Domain.Entities;
using FluentValidation;
using Services.Abstractions;
using Shared.CaseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class CourtValidator : AbstractValidator<Court>
    {
        private readonly IMessageService _messageService;

        public CourtValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.NameArabic)
              .NotEmpty().WithMessage(_messageService.GetMessage("RequiredCourtNameArabic"))
              .MaximumLength(200).WithMessage(_messageService.GetMessage("MaxLength200"));

            RuleFor(x => x.NameEnglish)
                .NotEmpty().WithMessage(_messageService.GetMessage("RequiredCourtNameEnglish"))
                .MaximumLength(200).WithMessage(_messageService.GetMessage("MaxLength200"));

            RuleFor(x => x.Location)
                .NotEmpty().WithMessage(_messageService.GetMessage("RequiredCourtLocation"))
                .MaximumLength(500).WithMessage(_messageService.GetMessage("MaxLength500"));

        }
    }
}
