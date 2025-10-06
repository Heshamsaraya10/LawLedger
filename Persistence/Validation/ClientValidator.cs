using Domain.Entities;
using FluentValidation;
using Services.Abstractions;
using Shared.ClientDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class ClientValidator : AbstractValidator<ClientDto>
    {
        private readonly IMessageService _messageService;

        public ClientValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.NameArabic).ArabicName(_messageService);
            RuleFor(x => x.NameEnglish).EnglishName(_messageService);
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage(_messageService.GetMessage("RequiredPhone"));

            RuleFor(x => x.Email).NotEmpty().WithMessage(messageService.GetMessage("RequiredEmail"))
                                .EmailAddress().WithMessage(messageService.GetMessage("InvalidEmail"));

            RuleFor(x => x.Address).NotEmpty().WithMessage(messageService.GetMessage("RequiredAddress"));

        }

    }
}
