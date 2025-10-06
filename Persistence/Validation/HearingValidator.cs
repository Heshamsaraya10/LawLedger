using FluentValidation;
using Services.Abstractions;
using Shared.ClientDtos;
using Shared.CourtDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class HearingValidator : AbstractValidator<HearingDto>
    {
        private readonly IMessageService _messageService;

        public HearingValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.CaseId)
             .GreaterThan(0).WithMessage(_messageService.GetMessage("RequiredCaseId"));

            RuleFor(x => x.CourtId)
             .GreaterThan(0).WithMessage(_messageService.GetMessage("RequiredCourtId"));

            RuleFor(x => x.CaseName)
              .NotEmpty().WithMessage(_messageService.GetMessage("RequiredCaseName"))
              .MaximumLength(200).WithMessage(_messageService.GetMessage("MaxLength200"));

            RuleFor(x => x.HearingDate)
                .NotEmpty().WithMessage(_messageService.GetMessage("RequiredHearingDate"))
                .GreaterThanOrEqualTo(DateTime.Now).WithMessage(_messageService.GetMessage("HearingDateCannotBePast"));

            RuleFor(x => x.Outcome)
                .MaximumLength(1000).WithMessage(_messageService.GetMessage("MaxLength1000"));

            RuleFor(x => x.JudgeNameAr)
               .ArabicName(_messageService);

            RuleFor(x => x.JudgeNameEn)
                .EnglishName(_messageService);
        }
    }
}
