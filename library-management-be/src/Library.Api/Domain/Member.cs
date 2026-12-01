namespace Library.Api.Domain;

public class Member : BaseEntity, ISoftDeletable
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly RegisteredDate { get; set; }
    public bool IsDeleted { get; set; }
}
