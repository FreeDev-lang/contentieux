using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Documents.Commands;

[RequirePermission("documents.create")]
public class UploadDocumentCommand : IRequest<int>
{
    public int CaseId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public Stream FileStream { get; set; } = Stream.Null;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string? Description { get; set; }
}
