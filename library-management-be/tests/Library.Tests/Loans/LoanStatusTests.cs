using Library.Api.Domain;

namespace Library.Tests.Loans;

// specs/dd/loan.md §7 (T106): Loan.StatusOn thuần, không cần CSDL.
public class LoanStatusTests
{
    private static readonly DateOnly DueDate = new(2026, 12, 15);

    [Fact]
    public void FR027_overdue_when_today_after_due_date()
    {
        Assert.Equal(LoanStatus.Overdue, NewLoan().StatusOn(new DateOnly(2026, 12, 16)));
    }

    [Theory]
    [InlineData("2026-12-15")]
    [InlineData("2026-12-01")]
    public void FR027_borrowing_on_due_date(string today)
    {
        Assert.Equal(LoanStatus.Borrowing, NewLoan().StatusOn(DateOnly.Parse(today)));
    }

    [Fact]
    public void FR027_returned_late_is_returned()
    {
        var loan = NewLoan(returnDate: new DateOnly(2026, 12, 20));

        Assert.Equal(LoanStatus.Returned, loan.StatusOn(new DateOnly(2026, 12, 25)));
    }

    private static Loan NewLoan(DateOnly? returnDate = null) => new()
    {
        Code = "L0001",
        LoanDate = DueDate.AddDays(-Loan.LoanPeriodDays),
        DueDate = DueDate,
        ReturnDate = returnDate,
    };
}
