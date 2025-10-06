using FluentValidation;
using Services.Abstractions;
using Shared.DocumentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Validation
{
    public class DocumentValidator:AbstractValidator<DocumentDto>
    {
        private readonly IMessageService _messageService;

        public DocumentValidator(IMessageService messageService)
        {
            _messageService = messageService;

            RuleFor(x => x.CaseId)
            .GreaterThan(0)
            .WithMessage(_messageService.GetMessage("InvalidCaseId"));

            RuleFor(x => x.FileNameAr)
             .NotEmpty().WithMessage(_messageService.GetMessage("RequiredFileNameAr"))
             .MaximumLength(250).WithMessage(_messageService.GetMessage("MaxLength250"))
             .ArabicName(_messageService);

            RuleFor(x => x.FileNameEn)
              .NotEmpty().WithMessage(_messageService.GetMessage("RequiredFileNameEn"))
              .MaximumLength(250).WithMessage(_messageService.GetMessage("MaxLength250"))
              .EnglishName(_messageService);

            RuleFor(x => x.FilePath)
              .NotEmpty().WithMessage(_messageService.GetMessage("RequiredFilePath"))
              .MaximumLength(500).WithMessage(_messageService.GetMessage("MaxLength500"));

            RuleFor(x => x.ContentType)
             .NotEmpty().WithMessage(_messageService.GetMessage("RequiredContentType"))
             .MaximumLength(100).WithMessage(_messageService.GetMessage("MaxLength100"));

            RuleFor(x => x.FileSize)
             .GreaterThan(0)
             .WithMessage(_messageService.GetMessage("InvalidFileSize"));

            //RuleFor(x => x.UploadedByUserId)
            //    .GreaterThan(0)
            //    .WithMessage(_messageService.GetMessage("InvalidUserId"));
        }
    }
}
