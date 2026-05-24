using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Document
{
    public int DocumentId { get; set; }
    public int CaseId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string MimeType { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public string? Description { get; set; }
    public int UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }

    public Case Case { get; set; } = null!;
    public User UploadedByUser { get; set; } = null!;
}
