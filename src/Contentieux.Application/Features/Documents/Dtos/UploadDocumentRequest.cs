namespace Contentieux.Application.Features.Documents.Dtos;

public class UploadDocumentRequest
{
    public int CaseId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string? Description { get; set; }
}
