using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Dtos;
using Library.Api.Errors;
using Library.Api.Repositories;
using Library.Api.Services;
using Library.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests.Loans;

// specs/dd/loan.md §7. Phiếu "có sẵn" (quá hạn, đã trả) chèn thẳng qua LibraryDbContext để đặt ngày tuỳ ý.
[Collection(PostgresCollection.Name)]
public class LoanServiceTests(PostgresFixture postgres)
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    // ---- Lập phiếu (T094) ----

    [Fact]
    public async Task FR017_creates_loan_and_updates_counts()
    {
        await using var db = await SeedAsync();

        LoanDto loan;
        await using (var context = db.CreateContext())
        {
            loan = await Service(context).CreateAsync(Request(loanDate: Today));
        }

        Assert.Equal("L0001", loan.Code);
        Assert.Equal("M0001", loan.MemberCode);
        Assert.Equal("Nguyễn Văn An", loan.MemberName);
        Assert.Equal("B0001", loan.BookCode);
        Assert.Equal("Dế Mèn phiêu lưu ký", loan.BookTitle);
        Assert.Equal(Today, loan.LoanDate);
        Assert.Null(loan.ReturnDate);
        Assert.Equal(LoanStatus.Borrowing, loan.Status);

        await using var read = db.CreateContext();
        Assert.Equal(4, await AvailableAsync(read, "B0001"));
        Assert.Equal(1, await ActiveLoansOfMemberAsync(read, "M0001"));
    }

    [Theory]
    [InlineData("2026-12-01", "2026-12-15")]
    [InlineData("2026-11-20", "2026-12-04")]
    public async Task BR02_FR019_due_date_is_loan_date_plus_14(string loanDate, string dueDate)
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var loan = await Service(context).CreateAsync(Request(loanDate: DateOnly.Parse(loanDate)));

        Assert.Equal(DateOnly.Parse(dueDate), loan.DueDate);
    }

    [Fact]
    public async Task FR017_default_loan_date_is_today()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var loan = await Service(context).CreateAsync(Request(loanDate: null));

        Assert.Equal(Today, loan.LoanDate);
        Assert.Equal(Today.AddDays(14), loan.DueDate);
    }

    [Fact]
    public async Task FR017_generates_next_loan_code()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0002", "B0001", Today.AddDays(-30), returnDate: Today.AddDays(-20), code: "L0007");
        await using var context = db.CreateContext();

        var loan = await Service(context).CreateAsync(Request());

        Assert.Equal("L0008", loan.Code);
    }

    [Theory]
    [InlineData(null, "B0001", "memberCode", "Vui lòng nhập thành viên.")]
    [InlineData("", "B0001", "memberCode", "Vui lòng nhập thành viên.")]
    [InlineData("   ", "B0001", "memberCode", "Vui lòng nhập thành viên.")]
    [InlineData("M0001", null, "bookCode", "Vui lòng nhập sách.")]
    [InlineData("M0001", "", "bookCode", "Vui lòng nhập sách.")]
    [InlineData("M0001", "  ", "bookCode", "Vui lòng nhập sách.")]
    public async Task FR017_rejects_missing_member_or_book(
        string? memberCode, string? bookCode, string field, string message)
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(new CreateLoanRequest { MemberCode = memberCode, BookCode = bookCode }));

        Assert.Equal(ErrorCodes.ValidationRequired, error.Code);
        Assert.Equal(field, error.Field);
        Assert.Equal(message, error.Message);
    }

    [Theory]
    [InlineData("M0999")]
    [InlineData("M0003")] // đã xoá
    [InlineData("m0001")] // phân biệt hoa thường
    public async Task FR017_rejects_unknown_or_deleted_member(string memberCode)
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(memberCode: memberCode)));

        Assert.Equal(ErrorCodes.MemberNotFound, error.Code);
        Assert.Equal("memberCode", error.Field);
    }

    [Theory]
    [InlineData("B0999")]
    [InlineData("B0003")] // đã xoá
    public async Task FR017_rejects_unknown_or_deleted_book(string bookCode)
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(bookCode: bookCode)));

        Assert.Equal(ErrorCodes.BookNotFound, error.Code);
        Assert.Equal("bookCode", error.Field);
    }

    [Fact]
    public async Task FR018_rejects_future_loan_date()
    {
        await using var db = await SeedAsync();
        await using (var context = db.CreateContext())
        {
            var error = await Assert.ThrowsAsync<BusinessException>(() =>
                Service(context).CreateAsync(Request(loanDate: Today.AddDays(1))));

            Assert.Equal(ErrorCodes.LoanDateInFuture, error.Code);
            Assert.Equal("loanDate", error.Field);
        }

        await using var read = db.CreateContext();
        Assert.Equal(0, await read.Loans.CountAsync());
    }

    [Fact]
    public async Task FR018_allows_past_loan_date_even_if_already_overdue()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var loan = await Service(context).CreateAsync(Request(loanDate: Today.AddDays(-30)));

        Assert.Equal(Today.AddDays(-16), loan.DueDate);
        Assert.Equal(LoanStatus.Overdue, loan.Status);
    }

    [Fact]
    public async Task BR01_FR020_rejects_fourth_loan()
    {
        await using var db = await SeedAsync();
        for (var i = 0; i < 3; i++)
        {
            await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-i));
        }

        await using (var context = db.CreateContext())
        {
            var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(Request()));

            Assert.Equal(ErrorCodes.LoanLimitReached, error.Code);
            Assert.Null(error.Field);
            Assert.Equal("Thành viên đã mượn đủ 3 cuốn chưa trả, không thể mượn thêm.", error.Message);
        }

        await using var read = db.CreateContext();
        Assert.Equal(3, await read.Loans.CountAsync());
    }

    [Fact]
    public async Task BR01_FR020_returned_loans_do_not_count()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-5));
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-4));
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-10), returnDate: Today.AddDays(-2));
        await using var context = db.CreateContext();

        var loan = await Service(context).CreateAsync(Request());

        Assert.Equal(LoanStatus.Borrowing, loan.Status);
    }

    [Fact]
    public async Task BR03_FR021_rejects_when_member_has_overdue()
    {
        await using var db = await SeedAsync();
        // Hạn trả = hôm qua.
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-15));
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(Request()));

        Assert.Equal(ErrorCodes.LoanMemberHasOverdue, error.Code);
        Assert.Null(error.Field);
    }

    [Fact]
    public async Task BR03_FR021_due_today_or_returned_late_does_not_block()
    {
        await using var db = await SeedAsync();
        // Hạn trả đúng hôm nay → vẫn Đang mượn.
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-14));
        // Đã trả trễ → không còn quá hạn.
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-40), returnDate: Today.AddDays(-20));
        await using var context = db.CreateContext();

        var loan = await Service(context).CreateAsync(Request());

        Assert.Equal(LoanStatus.Borrowing, loan.Status);
    }

    [Fact]
    public async Task FR022_rejects_when_no_copy_left()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0002", "B0002", Today.AddDays(-1));
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(bookCode: "B0002")));

        Assert.Equal(ErrorCodes.LoanBookUnavailable, error.Code);
        Assert.Equal("bookCode", error.Field);
        Assert.Equal("Sách Vũ trụ đã hết, không còn cuốn nào để cho mượn.", error.Message);
    }

    [Fact]
    public async Task FR023_allows_second_copy_of_same_book()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0001", "B0004", Today.AddDays(-1));

        await using (var context = db.CreateContext())
        {
            var loan = await Service(context).CreateAsync(Request(bookCode: "B0004"));
            Assert.Equal("B0004", loan.BookCode);
        }

        await using var read = db.CreateContext();
        Assert.Equal(0, await AvailableAsync(read, "B0004"));
        Assert.Equal(2, await ActiveLoansOfMemberAsync(read, "M0001"));
    }

    // ---- Thứ tự kiểm tra luật (T095) ----

    [Fact]
    public async Task FR017_required_member_checked_before_book()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(new CreateLoanRequest()));

        Assert.Equal(ErrorCodes.ValidationRequired, error.Code);
        Assert.Equal("memberCode", error.Field);
    }

    [Fact]
    public async Task FR017_required_fields_checked_before_existence()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(new CreateLoanRequest { MemberCode = "M0999" }));

        Assert.Equal(ErrorCodes.ValidationRequired, error.Code);
        Assert.Equal("bookCode", error.Field);
    }

    [Fact]
    public async Task FR017_member_not_found_checked_before_book_not_found()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(memberCode: "M0999", bookCode: "B0999")));

        Assert.Equal(ErrorCodes.MemberNotFound, error.Code);
    }

    [Fact]
    public async Task FR017_book_not_found_checked_before_FR018()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(bookCode: "B0999", loanDate: Today.AddDays(1))));

        Assert.Equal(ErrorCodes.BookNotFound, error.Code);
    }

    [Fact]
    public async Task FR018_checked_before_BR03()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-20));
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(loanDate: Today.AddDays(1))));

        Assert.Equal(ErrorCodes.LoanDateInFuture, error.Code);
    }

    [Fact]
    public async Task BR03_FR021_checked_before_BR01()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-20)); // quá hạn
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-2));
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-1));
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(Request()));

        Assert.Equal(ErrorCodes.LoanMemberHasOverdue, error.Code);
    }

    [Fact]
    public async Task BR01_FR020_checked_before_FR022()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0001", "B0002", Today.AddDays(-3)); // B0002 còn 0
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-2));
        await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-1));
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(Request(bookCode: "B0002")));

        Assert.Equal(ErrorCodes.LoanLimitReached, error.Code);
    }

    // ---- Trả sách (T096) ----

    [Fact]
    public async Task FR024_return_defaults_to_today_and_restores_counts()
    {
        await using var db = await SeedAsync();
        var code = await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-3));

        LoanDto loan;
        await using (var context = db.CreateContext())
        {
            loan = await Service(context).ReturnAsync(code, null);
        }

        Assert.Equal(Today, loan.ReturnDate);
        Assert.Equal(LoanStatus.Returned, loan.Status);
        Assert.Equal("Nguyễn Văn An", loan.MemberName);
        Assert.Equal("Dế Mèn phiêu lưu ký", loan.BookTitle);

        await using var read = db.CreateContext();
        Assert.Equal(5, await AvailableAsync(read, "B0001"));
        Assert.Equal(0, await ActiveLoansOfMemberAsync(read, "M0001"));
        Assert.Equal(Today, (await read.Loans.SingleAsync()).ReturnDate);
    }

    [Fact]
    public async Task FR024_accepts_return_on_loan_date_or_after_due_date()
    {
        await using var db = await SeedAsync();
        var sameDay = await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-3));
        var overdue = await AddLoanAsync(db, "M0002", "B0001", Today.AddDays(-30));
        await using var context = db.CreateContext();

        var first = await Service(context).ReturnAsync(sameDay, new ReturnLoanRequest { ReturnDate = Today.AddDays(-3) });
        var second = await Service(context).ReturnAsync(overdue, new ReturnLoanRequest());

        Assert.Equal(Today.AddDays(-3), first.ReturnDate);
        Assert.Equal(LoanStatus.Returned, first.Status);
        Assert.Equal(Today, second.ReturnDate);
        Assert.Equal(LoanStatus.Returned, second.Status);
    }

    [Fact]
    public async Task FR024_rejects_return_date_before_loan_date()
    {
        await using var db = await SeedAsync();
        var code = await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-3));

        await using (var context = db.CreateContext())
        {
            var error = await Assert.ThrowsAsync<BusinessException>(() =>
                Service(context).ReturnAsync(code, new ReturnLoanRequest { ReturnDate = Today.AddDays(-4) }));

            Assert.Equal(ErrorCodes.ReturnDateBeforeLoanDate, error.Code);
            Assert.Equal("returnDate", error.Field);
        }

        await using var read = db.CreateContext();
        Assert.Null((await read.Loans.SingleAsync()).ReturnDate);
    }

    [Fact]
    public async Task FR024_rejects_return_date_in_future()
    {
        await using var db = await SeedAsync();
        var code = await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-3));
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).ReturnAsync(code, new ReturnLoanRequest { ReturnDate = Today.AddDays(1) }));

        Assert.Equal(ErrorCodes.ReturnDateInFuture, error.Code);
        Assert.Equal("returnDate", error.Field);
    }

    [Fact]
    public async Task FR024_return_unknown_loan_not_found()
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).ReturnAsync("L0999", null));

        Assert.Equal(ErrorCodes.LoanNotFound, error.Code);
    }

    [Fact]
    public async Task FR025_rejects_return_twice()
    {
        await using var db = await SeedAsync();
        var code = await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-3));
        await using (var context = db.CreateContext())
        {
            await Service(context).ReturnAsync(code, null);
        }

        await using var again = db.CreateContext();
        // Ngày trả sai nhưng vẫn báo đã trả trước (dd/loan.md §3.3).
        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(again).ReturnAsync(code, new ReturnLoanRequest { ReturnDate = Today.AddDays(5) }));

        Assert.Equal(ErrorCodes.LoanAlreadyReturned, error.Code);
    }

    // ---- Danh sách (T092) ----

    [Fact]
    public async Task FR026_lists_all_loans_newest_first_with_names()
    {
        await using var db = await SeedAsync();
        await AddLoanAsync(db, "M0003", "B0001", Today.AddDays(-30), returnDate: Today.AddDays(-25)); // thành viên đã xoá
        await AddLoanAsync(db, "M0001", "B0003", Today.AddDays(-20), returnDate: Today.AddDays(-10)); // sách đã xoá
        await AddLoanAsync(db, "M0002", "B0001", Today.AddDays(-1));
        await using var context = db.CreateContext();

        var loans = await Service(context).ListAsync(null);

        Assert.Equal(["L0003", "L0002", "L0001"], loans.Select(l => l.Code));
        Assert.Equal("Lê Hoàng Cường", loans[2].MemberName);
        Assert.Equal("Truyện Kiều", loans[1].BookTitle);
        var newest = loans[0];
        Assert.Equal("M0002", newest.MemberCode);
        Assert.Equal("Trần Thị Bình", newest.MemberName);
        Assert.Equal("B0001", newest.BookCode);
        Assert.Equal(Today.AddDays(-1), newest.LoanDate);
        Assert.Equal(Today.AddDays(13), newest.DueDate);
        Assert.Null(newest.ReturnDate);
        Assert.Equal(LoanStatus.Borrowing, newest.Status);
    }

    // ---- Lọc trạng thái và seed (T107, US4) ----

    [Fact]
    public async Task FR028_filters_by_status()
    {
        await using var db = await SeedAsync();
        var returned = await AddLoanAsync(db, "M0001", "B0001", Today.AddDays(-30), returnDate: Today.AddDays(-10));
        var overdue = await AddLoanAsync(db, "M0002", "B0001", Today.AddDays(-15)); // hạn hôm qua
        var dueToday = await AddLoanAsync(db, "M0001", "B0004", Today.AddDays(-14)); // hạn hôm nay
        var borrowing = await AddLoanAsync(db, "M0002", "B0004", Today.AddDays(-1));
        await using var context = db.CreateContext();
        var service = Service(context);

        var all = await service.ListAsync(null);
        var byBorrowing = await service.ListAsync("Borrowing");
        var byOverdue = await service.ListAsync("Overdue");
        var byReturned = await service.ListAsync("Returned");

        Assert.Equal([borrowing, dueToday], byBorrowing.Select(l => l.Code));
        Assert.All(byBorrowing, l => Assert.Equal(LoanStatus.Borrowing, l.Status));
        Assert.Equal([overdue], byOverdue.Select(l => l.Code));
        Assert.Equal(LoanStatus.Overdue, byOverdue[0].Status);
        Assert.Equal([returned], byReturned.Select(l => l.Code));
        Assert.Equal(LoanStatus.Returned, byReturned[0].Status);
        Assert.Equal(
            all.Select(l => l.Code).Order(),
            byBorrowing.Concat(byOverdue).Concat(byReturned).Select(l => l.Code).Order());
        Assert.Equal(all.Select(l => l.Code), (await service.ListAsync("")).Select(l => l.Code));
    }

    [Theory]
    [InlineData("Late")]
    [InlineData("borrowing")]
    [InlineData("1")]
    public async Task FR028_rejects_unknown_status(string status)
    {
        await using var db = await SeedAsync();
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).ListAsync(status));

        Assert.Equal(ErrorCodes.InvalidRequest, error.Code);
        Assert.Null(error.Field);
    }

    [Fact]
    public async Task FR031_seed_has_overdue_loan()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var seed = db.CreateContext())
        {
            SeedData.Seed(seed, FakeClock.At(Today));
        }

        await using var context = db.CreateContext();
        var loans = await Service(context).ListAsync(null);

        Assert.Equal(10, loans.Count);
        Assert.Contains(loans, l => l.Status == LoanStatus.Overdue);
        Assert.Contains(loans, l => l.Status == LoanStatus.Borrowing);
        Assert.Contains(loans, l => l.Status == LoanStatus.Returned);
        Assert.Equal(3, loans.Count(l => l.MemberCode == "M0001" && l.ReturnDate == null));
        Assert.DoesNotContain(loans, l => l.MemberCode == "M0001" && l.Status == LoanStatus.Overdue);
        Assert.Equal(0, await AvailableAsync(context, "B0009"));
        Assert.Contains(loans, l => l.BookTitle == "Truyện Kiều" && l.Status == LoanStatus.Returned);
        Assert.Contains(loans, l => l.MemberName == "Đỗ Quang Huy" && l.Status == LoanStatus.Returned);
        Assert.True(await context.Books.AnyAsync(b => b.Title == "Truyện Kiều" && b.IsDeleted));
        Assert.True(await context.Members.AnyAsync(m => m.FullName == "Đỗ Quang Huy" && m.IsDeleted));
    }

    // ---- Hỗ trợ ----

    private static LoanService Service(LibraryDbContext context) => new(
        new LoanRepository(context),
        new MemberRepository(context),
        new BookRepository(context),
        new CodeGenerator(),
        FakeClock.At(Today));

    private static CreateLoanRequest Request(
        string memberCode = "M0001", string bookCode = "B0001", DateOnly? loanDate = null) =>
        new() { MemberCode = memberCode, BookCode = bookCode, LoanDate = loanDate };

    // M0001, M0002 đang hoạt động, M0003 đã xoá; B0001 (5 cuốn), B0002 (1 cuốn), B0004 (2 cuốn), B0003 đã xoá.
    private async Task<TestDb> SeedAsync()
    {
        var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.AddRange(
            NewMember("M0001", "Nguyễn Văn An", "an.nguyen@example.com"),
            NewMember("M0002", "Trần Thị Bình", "binh.tran@example.com"),
            NewMember("M0003", "Lê Hoàng Cường", "cuong.le@example.com", isDeleted: true));
        context.Books.AddRange(
            NewBook("B0001", "Dế Mèn phiêu lưu ký", 5),
            NewBook("B0002", "Vũ trụ", 1),
            NewBook("B0003", "Truyện Kiều", 2, isDeleted: true),
            NewBook("B0004", "Số đỏ", 2));
        await context.SaveChangesAsync();
        return db;
    }

    // Chèn thẳng một phiếu; mã mặc định là mã kế tiếp theo số phiếu đang có.
    private static async Task<string> AddLoanAsync(
        TestDb db, string memberCode, string bookCode, DateOnly loanDate, DateOnly? returnDate = null, string? code = null)
    {
        await using var context = db.CreateContext();
        var loan = new Loan
        {
            Code = code ?? $"L{await context.Loans.CountAsync() + 1:D4}",
            MemberId = (await context.Members.SingleAsync(m => m.Code == memberCode)).Id,
            BookId = (await context.Books.SingleAsync(b => b.Code == bookCode)).Id,
            LoanDate = loanDate,
            DueDate = loanDate.AddDays(Loan.LoanPeriodDays),
            ReturnDate = returnDate,
        };
        context.Loans.Add(loan);
        await context.SaveChangesAsync();
        return loan.Code;
    }

    private static async Task<int> AvailableAsync(LibraryDbContext context, string bookCode)
    {
        var book = await context.Books.SingleAsync(b => b.Code == bookCode);
        return book.Quantity - await new BookRepository(context).CountActiveLoansAsync(book.Id);
    }

    private static async Task<int> ActiveLoansOfMemberAsync(LibraryDbContext context, string memberCode)
    {
        var member = await context.Members.SingleAsync(m => m.Code == memberCode);
        return await new LoanRepository(context).CountActiveByMemberAsync(member.Id);
    }

    private static Member NewMember(string code, string fullName, string email, bool isDeleted = false) => new()
    {
        Code = code,
        FullName = fullName,
        Email = email,
        RegisteredDate = Today.AddDays(-100),
        IsDeleted = isDeleted,
    };

    private static Book NewBook(string code, string title, int quantity, bool isDeleted = false) => new()
    {
        Code = code,
        Title = title,
        Author = "Tác giả",
        Category = "Thể loại",
        Quantity = quantity,
        IsDeleted = isDeleted,
    };
}
