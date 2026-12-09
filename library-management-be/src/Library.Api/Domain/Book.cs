namespace Library.Api.Domain;

public class Book : BaseEntity, ISoftDeletable
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // Không bắt buộc; null = không có năm (FR-033).
    public int? PublishedYear { get; set; }

    public int Quantity { get; set; }
    public bool IsDeleted { get; set; }
}
