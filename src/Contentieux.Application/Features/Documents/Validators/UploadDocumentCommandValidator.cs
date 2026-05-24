using Contentieux.Application.Features.Documents.Commands;
using Contentieux.Domain.Enums;
using FluentValidation;

namespace Contentieux.Application.Features.Documents.Validators;

public class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    private static readonly string[] AllowedContentTypes =
    [
        "application/pdf",
        "image/jpeg",
        "image/png"
    ];

    public UploadDocumentCommandValidator()
    {
        RuleFor(x => x.CaseId)
            .GreaterThan(0);

        RuleFor(x => x.FileName)
            .NotEmpty();

        RuleFor(x => x.FileSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(20971520);

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .Must(contentType => AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid content type.");

        RuleFor(x => x.DocumentType)
            .NotEmpty()
            .Must(value => Enum.TryParse<DocumentType>(value, true, out _))
            .WithMessage("Invalid document type.");
    }
}
