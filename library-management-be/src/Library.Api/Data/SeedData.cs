using Library.Api.Domain;
using Library.Api.Services;

namespace Library.Api.Data;

// Dữ liệu mẫu (architecture.md §7, dd/book.md §4, dd/member.md §4, dd/loan.md §4). Mỗi bảng chỉ seed khi chưa có dòng nào (kể cả đã xoá).
public static class SeedData
{
    public static void Seed(LibraryDbContext context, TimeProvider timeProvider)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        SeedBooks(context);
        SeedMembers(context, today);
        SeedLoans(context, today);
    }

    private static void SeedBooks(LibraryDbContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

        context.Books.AddRange(
            NewBook("B0001", "Dế Mèn phiêu lưu ký", "Tô Hoài", "Thiếu nhi", 5, 1941),
            NewBook("B0002", "Vợ chồng A Phủ", "Tô Hoài", "Văn học Việt Nam", 3, 1952),
            NewBook("B0003", "Số đỏ", "Vũ Trọng Phụng", "Văn học Việt Nam", 2, 1936),
            NewBook("B0004", "Tắt đèn", "Ngô Tất Tố", "Văn học Việt Nam", 2),
            NewBook("B0005", "Nhà giả kim", "Paulo Coelho", "Văn học nước ngoài", 4, 1988),
            NewBook("B0006", "Ông già và biển cả", "Ernest Hemingway", "Văn học nước ngoài", 2, 1952),
            NewBook("B0007", "Hoàng tử bé", "Antoine de Saint-Exupéry", "Thiếu nhi", 3, 1943),
            NewBook("B0008", "Lược sử thời gian", "Stephen Hawking", "Khoa học", 2, 1988),
            NewBook("B0009", "Vũ trụ", "Carl Sagan", "Khoa học", 1),
            NewBook("B0010", "Đất rừng phương Nam", "Đoàn Giỏi", "Thiếu nhi", 3, 1957));
        context.SaveChanges();
    }

    // Kiểm tra riêng bảng Members để DB đã có sách từ Phase 3 vẫn nhận được thành viên.
    private static void SeedMembers(LibraryDbContext context, DateOnly today)
    {
        if (context.Members.Any())
        {
            return;
        }

        context.Members.AddRange(
            NewMember("M0001", "Nguyễn Văn An", "an.nguyen@example.com", today.AddDays(-120)),
            NewMember("M0002", "Trần Thị Bình", "binh.tran@example.com", today.AddDays(-100)),
            NewMember("M0003", "Lê Hoàng Cường", "cuong.le@example.com", today.AddDays(-80)),
            NewMember("M0004", "Phạm Thu Dung", "dung.pham@example.com", today.AddDays(-60)),
            NewMember("M0005", "Hoàng Minh Đức", "duc.hoang@example.com", today.AddDays(-45)),
            NewMember("M0006", "Vũ Ngọc Hà", "ha.vu@example.com", today.AddDays(-30)));
        context.SaveChanges();
    }

    // Kiểm tra riêng bảng Loans; ngày tính lùi từ today. Thiếu sách/thành viên seed nào thì bỏ qua cả phần này.
    private static void SeedLoans(LibraryDbContext context, DateOnly today)
    {
        if (context.Loans.Any())
        {
            return;
        }

        string[] bookCodes = ["B0001", "B0002", "B0003", "B0004", "B0005", "B0006", "B0007", "B0008", "B0009"];
        string[] memberCodes = ["M0001", "M0002", "M0003", "M0004"];
        var books = context.Books.Where(b => !b.IsDeleted && bookCodes.Contains(b.Code)).ToDictionary(b => b.Code);
        var members = context.Members.Where(m => !m.IsDeleted && memberCodes.Contains(m.Code)).ToDictionary(m => m.Code);
        if (books.Count != bookCodes.Length || members.Count != memberCodes.Length)
        {
            return;
        }

        // Sách và thành viên đã xoá mềm có phiếu đã trả (FR-009, FR-016); mã kế tiếp, DB mới là B0011, M0007.
        var codeGenerator = new CodeGenerator();
        var deletedBook = NewBook(
            codeGenerator.Next('B', context.Books.Max(b => (string?)b.Code), "sách"),
            "Truyện Kiều", "Nguyễn Du", "Văn học Việt Nam", 2);
        deletedBook.IsDeleted = true;
        var deletedMember = NewMember(
            codeGenerator.Next('M', context.Members.Max(m => (string?)m.Code), "thành viên"),
            "Đỗ Quang Huy", "huy.do@example.com", today.AddDays(-150));
        deletedMember.IsDeleted = true;

        // Theo ngày mượn tăng dần → mã L0001..L0010. M0001: 3 phiếu chưa trả, không quá hạn (BR-01);
        // M0002: 1 phiếu quá hạn (BR-03, FR-031); B0009 (1 cuốn) còn 0 (FR-022).
        var loans = new (Member Member, Book Book, int LoanDaysAgo, int? ReturnDaysAgo)[]
        {
            (deletedMember, books["B0006"], 60, 50),
            (members["M0004"], deletedBook, 55, 45),
            (members["M0003"], books["B0002"], 40, 30),
            (members["M0004"], books["B0004"], 35, 18),
            (members["M0003"], books["B0007"], 25, 11),
            (members["M0002"], books["B0003"], 20, null),
            (members["M0001"], books["B0001"], 10, null),
            (members["M0001"], books["B0005"], 5, null),
            (members["M0003"], books["B0008"], 3, null),
            (members["M0001"], books["B0009"], 2, null),
        };

        var maxLoanCode = (string?)null;
        foreach (var (member, book, loanDaysAgo, returnDaysAgo) in loans)
        {
            var loanDate = today.AddDays(-loanDaysAgo);
            maxLoanCode = codeGenerator.Next('L', maxLoanCode, "phiếu mượn");
            context.Loans.Add(new Loan
            {
                Code = maxLoanCode,
                Member = member,
                Book = book,
                LoanDate = loanDate,
                DueDate = loanDate.AddDays(Loan.LoanPeriodDays),
                ReturnDate = returnDaysAgo is null ? null : today.AddDays(-returnDaysAgo.Value),
            });
        }

        context.SaveChanges();
    }

    // Năm xuất bản theo dd/book.md §4; B0004, B0009 và sách seed ở phần phiếu để trống (OQ-15).
    private static Book NewBook(
        string code, string title, string author, string category, int quantity, int? publishedYear = null) => new()
        {
            Code = code,
            Title = title,
            Author = author,
            Category = category,
            PublishedYear = publishedYear,
            Quantity = quantity,
        };

    private static Member NewMember(string code, string fullName, string email, DateOnly registeredDate) => new()
    {
        Code = code,
        FullName = fullName,
        Email = email,
        RegisteredDate = registeredDate,
    };
}
