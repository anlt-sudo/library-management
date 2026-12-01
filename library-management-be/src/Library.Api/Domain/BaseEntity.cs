namespace Library.Api.Domain;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
}
