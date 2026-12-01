namespace Library.Api.Domain;

// Book và Member xoá mềm (FR-009, FR-016); Loan thì không.
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}
