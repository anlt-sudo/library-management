namespace Library.Api.Domain;

public class Book : BaseEntity, ISoftDeletable
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public bool IsDeleted { get; set; }
}
