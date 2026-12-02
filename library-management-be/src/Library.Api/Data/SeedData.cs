using Library.Api.Domain;

namespace Library.Api.Data;

// Dữ liệu mẫu (architecture.md §7, dd/book.md §4, dd/member.md §4). Mỗi bảng chỉ seed khi chưa có dòng nào (kể cả đã xoá).
public static class SeedData
{
    public static void Seed(LibraryDbContext context, TimeProvider timeProvider)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        SeedBooks(context);
        SeedMembers(context, today);
    }

    private static void SeedBooks(LibraryDbContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

        context.Books.AddRange(
            NewBook("B0001", "Dế Mèn phiêu lưu ký", "Tô Hoài", "Thiếu nhi", 5),
            NewBook("B0002", "Vợ chồng A Phủ", "Tô Hoài", "Văn học Việt Nam", 3),
            NewBook("B0003", "Số đỏ", "Vũ Trọng Phụng", "Văn học Việt Nam", 2),
            NewBook("B0004", "Tắt đèn", "Ngô Tất Tố", "Văn học Việt Nam", 2),
            NewBook("B0005", "Nhà giả kim", "Paulo Coelho", "Văn học nước ngoài", 4),
            NewBook("B0006", "Ông già và biển cả", "Ernest Hemingway", "Văn học nước ngoài", 2),
            NewBook("B0007", "Hoàng tử bé", "Antoine de Saint-Exupéry", "Thiếu nhi", 3),
            NewBook("B0008", "Lược sử thời gian", "Stephen Hawking", "Khoa học", 2),
            NewBook("B0009", "Vũ trụ", "Carl Sagan", "Khoa học", 1),
            NewBook("B0010", "Đất rừng phương Nam", "Đoàn Giỏi", "Thiếu nhi", 3));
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

    private static Book NewBook(string code, string title, string author, string category, int quantity) => new()
    {
        Code = code,
        Title = title,
        Author = author,
        Category = category,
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
