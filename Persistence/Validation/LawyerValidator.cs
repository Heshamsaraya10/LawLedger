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
    public class LawyerValidator : AbstractValidator<LawyerDto>
    {
        private readonly IMessageService _messageService;

        public LawyerValidator(IMessageService messageService)
        {
            _messageService = messageService;


            RuleFor(x => x.NameArabic).ArabicName(_messageService);
            RuleFor(x => x.NameEnglish).EnglishName(_messageService);

            RuleFor(x => x.Email)
              .NotEmpty().WithMessage(_messageService.GetMessage("RequiredEmail"))
              .EmailAddress().WithMessage(_messageService.GetMessage("InvalidEmail"));

            RuleFor(x => x.PhoneNumber)
               .NotEmpty().WithMessage(_messageService.GetMessage("RequiredPhone"))
               .Matches(@"^\+?\d{8,15}$").WithMessage(_messageService.GetMessage("InvalidPhoneNumber"));

            RuleFor(x => x.BarLicenseNumber)
                .NotEmpty().WithMessage(_messageService.GetMessage("RequiredBarLicense"))
                .MaximumLength(50).WithMessage(_messageService.GetMessage("MaxLength50"));

            RuleFor(x => x.CasesName)
             .MaximumLength(500).WithMessage(_messageService.GetMessage("MaxLength500"));



        }
    }
}
