using MediatR;

namespace Contentieux.Application.Features.Documents.Queries;

public class DownloadDocumentQuery : IRequest<(Stream Stream, string FileName, string ContentType)>
{
    public int DocumentId { get; set; }
}
