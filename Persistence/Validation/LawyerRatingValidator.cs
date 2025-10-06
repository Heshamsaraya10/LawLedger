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
    public class LawyerRatingValidator : AbstractValidator<LawyerRatingDto>
    {

        private readonly IMessageService _messageService;

        public LawyerRatingValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.LawyerId)
              .GreaterThan(0)
              .WithMessage(_messageService.GetMessage("InvalidLawyerId"));

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .WithMessage(_messageService.GetMessage("InvalidClientId"));

            RuleFor(x => x.Score)
                .InclusiveBetween(1, 5)
                .WithMessage(_messageService.GetMessage("ScoreMustBeBetween1And5"));

            RuleFor(x => x.Comment)
                .MaximumLength(500)
                .WithMessage(_messageService.GetMessage("MaxLength500"));
        }
    }
}
