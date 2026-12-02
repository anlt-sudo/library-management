using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Dtos;
using Library.Api.Errors;
using Library.Api.Repositories;
using Library.Api.Services;
using Library.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests.Books;

// specs/dd/book.md §7. Phiếu mượn được chèn thẳng qua LibraryDbContext vì chưa có LoanService.
[Collection(PostgresCollection.Name)]
public class BookServiceTests(PostgresFixture postgres)
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    // ---- Danh sách / tìm / lọc (T054) ----

    [Fact]
    public async Task FR001_lists_books_with_available()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var book = NewBook("B0002", quantity: 5);
            context.Books.AddRange(book, NewBook("B0001", title: "Số đỏ", author: "Vũ Trọng Phụng"));
            await context.SaveChangesAsync();
            await AddLoansAsync(context, book, active: 2, returned: 1);
        }

        await using var read = db.CreateContext();
        var books = await Service(read).SearchAsync(null, null);

        Assert.Equal(["B0001", "B0002"], books.Select(b => b.Code));
        var dto = books[1];
        Assert.Equal("Dế Mèn phiêu lưu ký", dto.Title);
        Assert.Equal("Tô Hoài", dto.Author);
        Assert.Equal("Thiếu nhi", dto.Category);
        Assert.Equal(5, dto.Quantity);
        Assert.Equal(3, dto.Available);
        Assert.Equal(3, books[0].Available);
    }

    [Fact]
    public async Task FR002_search_matches_title_case_insensitive()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        var books = await Service(context).SearchAsync("  dế mèn ", null);

        Assert.Equal(["B0001"], books.Select(b => b.Code));
    }

    [Fact]
    public async Task FR002_search_matches_author_case_insensitive()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        var books = await Service(context).SearchAsync("tô hoài", null);

        Assert.Equal(["B0001", "B0002"], books.Select(b => b.Code));
    }

    [Fact]
    public async Task FR002_search_treats_wildcards_literally()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        Assert.Empty(await Service(context).SearchAsync("%", null));
        Assert.Empty(await Service(context).SearchAsync("_", null));
    }

    [Fact]
    public async Task FR002_search_hides_deleted_books()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        var books = await Service(context).SearchAsync(null, null);

        Assert.DoesNotContain(books, b => b.Code == "B0004");
    }

    [Fact]
    public async Task FR003_filters_by_category()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        var books = await Service(context).SearchAsync(null, "Văn học Việt Nam");

        Assert.Equal(["B0002", "B0003"], books.Select(b => b.Code));
    }

    [Fact]
    public async Task FR003_combines_search_and_category()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        var books = await Service(context).SearchAsync("tô hoài", "Văn học Việt Nam");

        Assert.Equal(["B0002"], books.Select(b => b.Code));
    }

    [Fact]
    public async Task FR003_categories_distinct_sorted_without_deleted()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchBooksAsync(db);

        var categories = await Service(context).GetCategoriesAsync();

        Assert.Equal(["Thiếu nhi", "Văn học Việt Nam"], categories);
    }

    // ---- Thêm / sửa (T055) ----

    [Fact]
    public async Task FR004_next_code_follows_max_code()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.AddRange(NewBook("B0003"), NewBook("B0007"));
        await context.SaveChangesAsync();

        Assert.Equal("B0008", await Service(context).GetNextCodeAsync());
    }

    [Fact]
    public async Task FR004_next_code_counts_deleted_books()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.AddRange(NewBook("B0006"), NewBook("B0007", isDeleted: true));
        await context.SaveChangesAsync();

        Assert.Equal("B0008", await Service(context).GetNextCodeAsync());
    }

    [Fact]
    public async Task FR004_creates_book_with_available_equal_quantity()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var created = await Service(context).CreateAsync(new CreateBookRequest
            {
                Code = " B0001 ",
                Title = "  Dế Mèn phiêu lưu ký ",
                Author = " Tô Hoài",
                Category = "Thiếu nhi ",
                Quantity = 4,
            });

            Assert.Equal("B0001", created.Code);
            Assert.Equal(4, created.Available);
        }

        await using var read = db.CreateContext();
        var book = await Service(read).GetByCodeAsync("B0001");
        Assert.Equal("Dế Mèn phiêu lưu ký", book.Title);
        Assert.Equal("Tô Hoài", book.Author);
        Assert.Equal("Thiếu nhi", book.Category);
        Assert.Equal(4, book.Quantity);
        Assert.Equal(4, book.Available);
    }

    [Fact]
    public async Task FR004_accepts_code_other_than_suggested()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0007"));
        await context.SaveChangesAsync();
        var service = Service(context);

        await service.CreateAsync(ValidCreate("B0050"));

        Assert.Equal("B0051", await service.GetNextCodeAsync());
    }

    [Theory]
    [InlineData("B12")]
    [InlineData("b0001")]
    [InlineData("X0001")]
    [InlineData("B00012")]
    [InlineData("B００01")]
    public async Task FR004_rejects_invalid_code_format(string code)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(ValidCreate(code)));

        Assert.Equal(ErrorCodes.BookCodeInvalid, error.Code);
        Assert.Equal("code", error.Field);
    }

    [Fact]
    public async Task FR004_rejects_duplicate_code()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0001"));
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(ValidCreate("B0001")));

        Assert.Equal(ErrorCodes.BookCodeDuplicate, error.Code);
        Assert.Equal("code", error.Field);
        Assert.Equal("Mã sách B0001 đã được sử dụng.", error.Message);
    }

    [Fact]
    public async Task FR004_rejects_code_of_deleted_book()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0001", isDeleted: true));
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(ValidCreate("B0001")));

        Assert.Equal(ErrorCodes.BookCodeDuplicate, error.Code);
    }

    [Theory]
    [InlineData("code", "mã sách")]
    [InlineData("title", "tên sách")]
    [InlineData("author", "tác giả")]
    [InlineData("category", "thể loại")]
    [InlineData("quantity", "số lượng")]
    public async Task FR005_rejects_missing_required_fields(string field, string label)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();

        foreach (var blank in new[] { null, "", "   " })
        {
            var request = ValidCreate("B0001");
            switch (field)
            {
                case "code": request.Code = blank; break;
                case "title": request.Title = blank; break;
                case "author": request.Author = blank; break;
                case "category": request.Category = blank; break;
                case "quantity": request.Quantity = null; break;
            }

            var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

            Assert.Equal(ErrorCodes.ValidationRequired, error.Code);
            Assert.Equal(field, error.Field);
            Assert.Equal($"Vui lòng nhập {label}.", error.Message);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10000)]
    public async Task FR005_rejects_quantity_out_of_range(int quantity)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var request = ValidCreate("B0001");
        request.Quantity = quantity;

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

        Assert.Equal(ErrorCodes.BookQuantityInvalid, error.Code);
        Assert.Equal("quantity", error.Field);
    }

    [Fact]
    public async Task FR005_accepts_boundary_lengths_and_quantity()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();

        var created = await Service(context).CreateAsync(new CreateBookRequest
        {
            Code = "B0001",
            Title = new string('a', 200),
            Author = new string('b', 100),
            Category = new string('c', 50),
            Quantity = 9999,
        });

        Assert.Equal(9999, created.Available);
    }

    [Theory]
    [InlineData("title", 201, "Tên sách không được dài quá 200 ký tự.")]
    [InlineData("author", 101, "Tác giả không được dài quá 100 ký tự.")]
    [InlineData("category", 51, "Thể loại không được dài quá 50 ký tự.")]
    public async Task FR005_rejects_too_long_fields(string field, int length, string message)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var request = ValidCreate("B0001");
        var value = new string('x', length);
        switch (field)
        {
            case "title": request.Title = value; break;
            case "author": request.Author = value; break;
            case "category": request.Category = value; break;
        }

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

        Assert.Equal(ErrorCodes.ValidationMaxLength, error.Code);
        Assert.Equal(field, error.Field);
        Assert.Equal(message, error.Message);
    }

    [Fact]
    public async Task FR005_reports_first_error_in_field_order()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0001"));
        await context.SaveChangesAsync();

        var badCodeAndTitle = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(new CreateBookRequest { Code = "X1", Title = "", Quantity = 0 }));
        Assert.Equal("code", badCodeAndTitle.Field);

        // Trùng mã (cần đọc CSDL) chỉ kiểm sau khi mọi trường hợp lệ.
        var duplicateAndBadQuantity = ValidCreate("B0001");
        duplicateAndBadQuantity.Quantity = 0;
        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(duplicateAndBadQuantity));
        Assert.Equal(ErrorCodes.BookQuantityInvalid, error.Code);
    }

    [Fact]
    public async Task FR006_updates_fields_but_not_code()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            context.Books.Add(NewBook("B0001"));
            await context.SaveChangesAsync();

            var updated = await Service(context).UpdateAsync("B0001", new UpdateBookRequest
            {
                Title = " Tô Hoài tuyển tập ",
                Author = "Tô Hoài",
                Category = "Văn học Việt Nam",
                Quantity = 8,
            });

            Assert.Equal("B0001", updated.Code);
            Assert.Equal(8, updated.Available);
        }

        await using var read = db.CreateContext();
        var stored = await read.Books.SingleAsync();
        Assert.Equal("B0001", stored.Code);
        Assert.Equal("Tô Hoài tuyển tập", stored.Title);
        Assert.Equal("Văn học Việt Nam", stored.Category);
        Assert.Equal(8, stored.Quantity);
    }

    [Fact]
    public async Task FR006_update_unknown_or_deleted_book_not_found()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0001", isDeleted: true));
        await context.SaveChangesAsync();
        var service = Service(context);

        foreach (var code in new[] { "B0001", "B0099" })
        {
            var error = await Assert.ThrowsAsync<BusinessException>(() =>
                service.UpdateAsync(code, ValidUpdate(quantity: 3)));
            Assert.Equal(ErrorCodes.BookNotFound, error.Code);
        }

        var getError = await Assert.ThrowsAsync<BusinessException>(() => service.GetByCodeAsync("B0001"));
        Assert.Equal(ErrorCodes.BookNotFound, getError.Code);
    }

    [Fact]
    public async Task FR006_update_validates_fields()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0001"));
        await context.SaveChangesAsync();
        var request = ValidUpdate(quantity: 3);
        request.Author = " ";

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).UpdateAsync("B0001", request));

        Assert.Equal(ErrorCodes.ValidationRequired, error.Code);
        Assert.Equal("author", error.Field);
    }

    [Fact]
    public async Task FR007_rejects_quantity_below_active_loans()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var book = NewBook("B0001", quantity: 5);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        await AddLoansAsync(context, book, active: 3, returned: 1);

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).UpdateAsync("B0001", ValidUpdate(quantity: 2)));

        Assert.Equal(ErrorCodes.BookQuantityBelowOnLoan, error.Code);
        Assert.Equal("quantity", error.Field);
        Assert.Equal("Số lượng không được nhỏ hơn số cuốn đang cho mượn (3).", error.Message);
    }

    [Fact]
    public async Task FR007_allows_quantity_equal_active_loans()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var book = NewBook("B0001", quantity: 5);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        await AddLoansAsync(context, book, active: 3, returned: 0);

        var updated = await Service(context).UpdateAsync("B0001", ValidUpdate(quantity: 3));

        Assert.Equal(3, updated.Quantity);
        Assert.Equal(0, updated.Available);
    }

    // ---- Xoá (T056) ----

    [Fact]
    public async Task BR04_FR008_rejects_delete_book_with_active_loan()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var book = NewBook("B0001");
            context.Books.Add(book);
            await context.SaveChangesAsync();
            await AddLoansAsync(context, book, active: 1, returned: 1);

            var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).DeleteAsync("B0001"));

            Assert.Equal(ErrorCodes.BookHasActiveLoans, error.Code);
            Assert.Equal("Không thể xoá sách vì còn phiếu mượn chưa trả.", error.Message);
        }

        await using var read = db.CreateContext();
        Assert.False((await read.Books.SingleAsync()).IsDeleted);
    }

    [Fact]
    public async Task FR009_soft_deleted_book_hidden_but_kept_on_loans()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var book = NewBook("B0001");
            context.Books.AddRange(book, NewBook("B0002", title: "Số đỏ"));
            await context.SaveChangesAsync();
            await AddLoansAsync(context, book, active: 0, returned: 2);

            await Service(context).DeleteAsync("B0001");
        }

        await using var read = db.CreateContext();
        var service = Service(read);
        Assert.Equal(["B0002"], (await service.SearchAsync(null, null)).Select(b => b.Code));
        var error = await Assert.ThrowsAsync<BusinessException>(() => service.GetByCodeAsync("B0001"));
        Assert.Equal(ErrorCodes.BookNotFound, error.Code);

        var stored = await read.Books.SingleAsync(b => b.Code == "B0001");
        Assert.True(stored.IsDeleted);
        var loanTitles = await read.Loans.Include(l => l.Book).Select(l => l.Book.Title).ToListAsync();
        Assert.Equal(["Dế Mèn phiêu lưu ký", "Dế Mèn phiêu lưu ký"], loanTitles);
    }

    [Fact]
    public async Task FR009_delete_twice_not_found()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0001"));
        await context.SaveChangesAsync();
        var service = Service(context);

        await service.DeleteAsync("B0001");
        var error = await Assert.ThrowsAsync<BusinessException>(() => service.DeleteAsync("B0001"));

        Assert.Equal(ErrorCodes.BookNotFound, error.Code);
    }

    // ---- Hỗ trợ ----

    private static BookService Service(LibraryDbContext context) => new(new BookRepository(context), new CodeGenerator());

    private static Book NewBook(
        string code,
        string title = "Dế Mèn phiêu lưu ký",
        string author = "Tô Hoài",
        string category = "Thiếu nhi",
        int quantity = 3,
        bool isDeleted = false) => new()
        {
            Code = code,
            Title = title,
            Author = author,
            Category = category,
            Quantity = quantity,
            IsDeleted = isDeleted,
        };

    private static CreateBookRequest ValidCreate(string? code) => new()
    {
        Code = code,
        Title = "Nhà giả kim",
        Author = "Paulo Coelho",
        Category = "Văn học nước ngoài",
        Quantity = 2,
    };

    private static UpdateBookRequest ValidUpdate(int quantity) => new()
    {
        Title = "Dế Mèn phiêu lưu ký",
        Author = "Tô Hoài",
        Category = "Thiếu nhi",
        Quantity = quantity,
    };

    private static async Task<LibraryDbContext> SeedSearchBooksAsync(TestDb db)
    {
        var context = db.CreateContext();
        context.Books.AddRange(
            NewBook("B0001"),
            NewBook("B0002", title: "Vợ chồng A Phủ", category: "Văn học Việt Nam"),
            NewBook("B0003", title: "Số đỏ", author: "Vũ Trọng Phụng", category: "Văn học Việt Nam"),
            NewBook("B0004", title: "Tô Hoài toàn tập", category: "Khoa học", isDeleted: true));
        await context.SaveChangesAsync();
        return context;
    }

    private static async Task AddLoansAsync(LibraryDbContext context, Book book, int active, int returned)
    {
        var member = new Member
        {
            Code = $"M{await context.Members.CountAsync() + 1:D4}",
            FullName = "Nguyễn Văn An",
            Email = $"{Guid.NewGuid():N}@example.com",
            RegisteredDate = Today,
        };
        context.Members.Add(member);

        var next = await context.Loans.CountAsync();
        for (var i = 0; i < active + returned; i++)
        {
            context.Loans.Add(new Loan
            {
                Code = $"L{++next:D4}",
                Member = member,
                Book = book,
                LoanDate = Today,
                DueDate = Today.AddDays(14),
                ReturnDate = i < active ? null : Today,
            });
        }

        await context.SaveChangesAsync();
    }
}
