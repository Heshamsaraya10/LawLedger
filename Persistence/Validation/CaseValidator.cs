using FluentValidation;
using Services.Abstractions;
using Shared.CaseDtos;
using Shared.ClientDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class CaseValidator : AbstractValidator<CaseDto>
    {
        private readonly IMessageService _messageService;

        public CaseValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.Title)
                 .NotEmpty().WithMessage(_messageService.GetMessage("RequiredCaseTitle"))
                 .MaximumLength(200).WithMessage(_messageService.GetMessage("MaxLength200"));

            RuleFor(x => x.Description)
                 .MaximumLength(2000).WithMessage(_messageService.GetMessage("MaxLength2000"));

            RuleFor(x => x.Status)
            .IsInEnum().WithMessage(_messageService.GetMessage("InvalidCaseStatus"));

            RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage(_messageService.GetMessage("RequiredClientId"));

            //RuleFor(x => x.LawyerId)
            // .GreaterThan(0).WithMessage(_messageService.GetMessage("RequiredLawyerId"));

            RuleFor(x => x.OpenedDate)
               .NotEmpty().WithMessage(_messageService.GetMessage("RequiredOpenedDate"))
               .LessThanOrEqualTo(DateTime.Now)
               .WithMessage(_messageService.GetMessage("OpenedDateCannotBeFuture"));

            RuleFor(x => x.ClosedDate)
                  .GreaterThanOrEqualTo(x => x.OpenedDate)
                  .When(x => x.ClosedDate.HasValue)
                  .WithMessage(_messageService.GetMessage("ClosedDateMustBeAfterOpenedDate"));
        }
    }
}
