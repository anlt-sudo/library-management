namespace Library.Api.Domain;

public class Loan : BaseEntity
{
    // BR-02 / FR-019: hạn trả = ngày mượn + 14 ngày.
    public const int LoanPeriodDays = 14;

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public DateOnly LoanDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }

    // FR-027; "hôm nay" truyền vào, Domain không đọc đồng hồ (FR-032).
    public LoanStatus StatusOn(DateOnly today)
    {
        if (ReturnDate is not null)
        {
            return LoanStatus.Returned;
        }

        return today > DueDate ? LoanStatus.Overdue : LoanStatus.Borrowing;
    }
}
