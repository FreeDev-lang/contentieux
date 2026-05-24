using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Documents.Commands;

[RequirePermission("documents.delete")]
public class DeleteDocumentCommand : IRequest<Unit>
{
    public int DocumentId { get; set; }
}
