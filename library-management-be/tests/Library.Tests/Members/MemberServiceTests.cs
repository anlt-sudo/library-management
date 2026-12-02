using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Dtos;
using Library.Api.Errors;
using Library.Api.Repositories;
using Library.Api.Services;
using Library.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Library.Tests.Members;

// specs/dd/member.md §7. Phiếu mượn được chèn thẳng qua LibraryDbContext vì chưa có LoanService.
[Collection(PostgresCollection.Name)]
public class MemberServiceTests(PostgresFixture postgres)
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    // ---- Danh sách / tìm (T074) ----

    [Fact]
    public async Task FR010_lists_members_with_active_loan_count()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var member = NewMember("M0002", registeredDate: Today.AddDays(-10));
            context.Members.AddRange(
                member,
                NewMember("M0001", fullName: "Trần Thị Bình", email: "binh.tran@example.com"),
                NewMember("M0003", fullName: "Lê Hoàng Cường", email: "cuong.le@example.com", isDeleted: true));
            await context.SaveChangesAsync();
            await AddLoansAsync(context, member, active: 2, returned: 1);
        }

        await using var read = db.CreateContext();
        var members = await Service(read).SearchAsync(null);

        Assert.Equal(["M0001", "M0002"], members.Select(m => m.Code));
        var dto = members[1];
        Assert.Equal("Nguyễn Văn An", dto.FullName);
        Assert.Equal("an.nguyen@example.com", dto.Email);
        Assert.Equal(Today.AddDays(-10), dto.RegisteredDate);
        Assert.Equal(2, dto.ActiveLoanCount);
        Assert.Equal(0, members[0].ActiveLoanCount);
    }

    [Fact]
    public async Task FR011_search_matches_full_name_case_insensitive()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchMembersAsync(db);

        var members = await Service(context).SearchAsync("  văn an ");

        Assert.Equal(["M0001"], members.Select(m => m.Code));
    }

    [Theory]
    [InlineData("an.nguyen")]
    [InlineData("AN.NGUYEN")]
    public async Task FR011_search_matches_email_partial(string search)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchMembersAsync(db);

        var members = await Service(context).SearchAsync(search);

        Assert.Equal(["M0001"], members.Select(m => m.Code));
    }

    [Fact]
    public async Task FR011_search_treats_wildcards_literally()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchMembersAsync(db);

        Assert.Empty(await Service(context).SearchAsync("_"));
        Assert.Empty(await Service(context).SearchAsync("%"));
    }

    [Fact]
    public async Task FR011_search_hides_deleted_members()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = await SeedSearchMembersAsync(db);

        var members = await Service(context).SearchAsync("example");

        Assert.Equal(["M0001", "M0002"], members.Select(m => m.Code));
    }

    // ---- Thêm (T074) ----

    [Fact]
    public async Task FR012_next_code_follows_max_code_including_deleted()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.AddRange(
            NewMember("M0011", email: "a@example.com"),
            NewMember("M0012", email: "b@example.com", isDeleted: true));
        await context.SaveChangesAsync();

        Assert.Equal("M0013", await Service(context).GetNextCodeAsync());
    }

    [Fact]
    public async Task FR012_registered_date_is_today()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var created = await Service(context).CreateAsync(new CreateMemberRequest
            {
                Code = " M0001 ",
                FullName = "  Nguyễn Văn An ",
                Email = " an.nguyen@example.com ",
            });

            Assert.Equal("M0001", created.Code);
            Assert.Equal(Today, created.RegisteredDate);
            Assert.Equal(0, created.ActiveLoanCount);
        }

        await using var read = db.CreateContext();
        var member = await Service(read, Today.AddDays(5)).GetByCodeAsync("M0001");
        Assert.Equal("Nguyễn Văn An", member.FullName);
        Assert.Equal("an.nguyen@example.com", member.Email);
        Assert.Equal(Today, member.RegisteredDate);
    }

    [Fact]
    public async Task FR012_accepts_code_other_than_suggested()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0007"));
        await context.SaveChangesAsync();
        var service = Service(context);

        await service.CreateAsync(ValidCreate("M0050"));

        Assert.Equal("M0051", await service.GetNextCodeAsync());
    }

    [Theory]
    [InlineData("M12")]
    [InlineData("m0001")]
    [InlineData("B0001")]
    [InlineData("M00012")]
    [InlineData("M００01")]
    public async Task FR012_rejects_invalid_code_format(string code)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(ValidCreate(code)));

        Assert.Equal(ErrorCodes.MemberCodeInvalid, error.Code);
        Assert.Equal("code", error.Field);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FR012_rejects_duplicate_code_including_deleted(bool isDeleted)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001", email: "old@example.com", isDeleted: isDeleted));
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(ValidCreate("M0001")));

        Assert.Equal(ErrorCodes.MemberCodeDuplicate, error.Code);
        Assert.Equal("code", error.Field);
        Assert.Equal("Mã thành viên M0001 đã được sử dụng.", error.Message);
    }

    [Theory]
    [InlineData("code", "mã thành viên")]
    [InlineData("fullName", "họ tên")]
    [InlineData("email", "email")]
    public async Task FR013_rejects_missing_required_fields(string field, string label)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();

        foreach (var blank in new[] { null, "", "   " })
        {
            var request = ValidCreate("M0001");
            switch (field)
            {
                case "code": request.Code = blank; break;
                case "fullName": request.FullName = blank; break;
                case "email": request.Email = blank; break;
            }

            var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

            Assert.Equal(ErrorCodes.ValidationRequired, error.Code);
            Assert.Equal(field, error.Field);
            Assert.Equal($"Vui lòng nhập {label}.", error.Message);
        }
    }

    [Theory]
    [InlineData("fullName", "Họ tên không được dài quá 100 ký tự.")]
    [InlineData("email", "Email không được dài quá 254 ký tự.")]
    public async Task FR013_rejects_too_long_fields(string field, string message)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var request = ValidCreate("M0001");
        if (field == "fullName")
        {
            request.FullName = new string('x', 101);
        }
        else
        {
            request.Email = new string('a', 243) + "@example.com"; // 255 ký tự
        }

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

        Assert.Equal(ErrorCodes.ValidationMaxLength, error.Code);
        Assert.Equal(field, error.Field);
        Assert.Equal(message, error.Message);
    }

    [Fact]
    public async Task FR013_accepts_boundary_lengths()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var email = new string('a', 242) + "@example.com"; // 254 ký tự

        var created = await Service(context).CreateAsync(new CreateMemberRequest
        {
            Code = "M0001",
            FullName = new string('x', 100),
            Email = email,
        });

        Assert.Equal(email, created.Email);
    }

    [Theory]
    [InlineData("an.nguyen")]
    [InlineData("an@")]
    [InlineData("@example.com")]
    [InlineData("an@example")]
    [InlineData("an nguyen@example.com")]
    [InlineData("an@@example.com")]
    public async Task FR013_rejects_invalid_email_format(string email)
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        var request = ValidCreate("M0001");
        request.Email = email;

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

        Assert.Equal(ErrorCodes.MemberEmailInvalid, error.Code);
        Assert.Equal("email", error.Field);
        Assert.Equal("Email không đúng định dạng.", error.Message);
    }

    [Fact]
    public async Task FR013_stores_email_lowercase()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var request = ValidCreate("M0001");
            request.Email = "An.Nguyen@Example.COM";

            var created = await Service(context).CreateAsync(request);

            Assert.Equal("an.nguyen@example.com", created.Email);
        }

        await using var read = db.CreateContext();
        Assert.Equal("an.nguyen@example.com", (await read.Members.SingleAsync()).Email);
    }

    [Fact]
    public async Task FR013_rejects_duplicate_email_case_insensitive()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001"));
        await context.SaveChangesAsync();
        var request = ValidCreate("M0002");
        request.Email = "AN.Nguyen@example.com";

        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(request));

        Assert.Equal(ErrorCodes.MemberEmailDuplicate, error.Code);
        Assert.Equal("email", error.Field);
        Assert.Equal("Email an.nguyen@example.com đã được thành viên khác sử dụng.", error.Message);
    }

    [Fact]
    public async Task FR013_allows_email_of_deleted_member()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001", isDeleted: true));
        await context.SaveChangesAsync();
        var request = ValidCreate("M0002");
        request.Email = "an.nguyen@example.com";

        var created = await Service(context).CreateAsync(request);

        Assert.Equal("an.nguyen@example.com", created.Email);
        Assert.Equal(2, await context.Members.CountAsync(m => m.Email == "an.nguyen@example.com"));
    }

    [Fact]
    public async Task FR013_reports_first_error_in_field_order()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001"));
        await context.SaveChangesAsync();

        var badCodeAndEmail = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(new CreateMemberRequest { Code = "X1", FullName = "", Email = "sai" }));
        Assert.Equal("code", badCodeAndEmail.Field);

        // Trùng mã kiểm trước trùng email.
        var duplicateBoth = ValidCreate("M0001");
        duplicateBoth.Email = "an.nguyen@example.com";
        var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).CreateAsync(duplicateBoth));
        Assert.Equal(ErrorCodes.MemberCodeDuplicate, error.Code);

        // Luật cần đọc CSDL chỉ kiểm sau khi mọi trường hợp lệ.
        var duplicateCodeBadEmail = ValidCreate("M0001");
        duplicateCodeBadEmail.Email = "sai";
        var formatError = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).CreateAsync(duplicateCodeBadEmail));
        Assert.Equal(ErrorCodes.MemberEmailInvalid, formatError.Code);
    }

    // ---- Sửa / xoá (T075) ----

    [Fact]
    public async Task FR014_updates_name_and_email_but_not_code_or_date()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            context.Members.Add(NewMember("M0001", registeredDate: Today.AddDays(-30)));
            await context.SaveChangesAsync();

            var updated = await Service(context, Today.AddDays(3)).UpdateAsync("M0001", new UpdateMemberRequest
            {
                FullName = " Nguyễn Văn Ánh ",
                Email = "Anh.Nguyen@example.com",
            });

            Assert.Equal("M0001", updated.Code);
            Assert.Equal(Today.AddDays(-30), updated.RegisteredDate);
        }

        await using var read = db.CreateContext();
        var stored = await read.Members.SingleAsync();
        Assert.Equal("M0001", stored.Code);
        Assert.Equal("Nguyễn Văn Ánh", stored.FullName);
        Assert.Equal("anh.nguyen@example.com", stored.Email);
        Assert.Equal(Today.AddDays(-30), stored.RegisteredDate);
    }

    [Fact]
    public async Task FR014_rejects_email_of_other_member()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.AddRange(
            NewMember("M0001"),
            NewMember("M0002", fullName: "Trần Thị Bình", email: "binh.tran@example.com"));
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).UpdateAsync("M0002", new UpdateMemberRequest
            {
                FullName = "Trần Thị Bình",
                Email = "an.nguyen@example.com",
            }));

        Assert.Equal(ErrorCodes.MemberEmailDuplicate, error.Code);
        Assert.Equal("email", error.Field);
    }

    [Fact]
    public async Task FR014_keeps_own_email()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001"));
        await context.SaveChangesAsync();

        var updated = await Service(context).UpdateAsync("M0001", new UpdateMemberRequest
        {
            FullName = "Nguyễn Văn Ân",
            Email = "AN.NGUYEN@example.com",
        });

        Assert.Equal("Nguyễn Văn Ân", updated.FullName);
        Assert.Equal("an.nguyen@example.com", updated.Email);
    }

    [Fact]
    public async Task FR014_update_unknown_or_deleted_member_not_found()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001", isDeleted: true));
        await context.SaveChangesAsync();
        var service = Service(context);

        foreach (var code in new[] { "M0001", "M0099" })
        {
            var error = await Assert.ThrowsAsync<BusinessException>(() =>
                service.UpdateAsync(code, new UpdateMemberRequest { FullName = "A", Email = "a@example.com" }));
            Assert.Equal(ErrorCodes.MemberNotFound, error.Code);
        }

        var getError = await Assert.ThrowsAsync<BusinessException>(() => service.GetByCodeAsync("M0001"));
        Assert.Equal(ErrorCodes.MemberNotFound, getError.Code);
    }

    [Fact]
    public async Task FR014_update_validates_fields()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001"));
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            Service(context).UpdateAsync("M0001", new UpdateMemberRequest { FullName = "A", Email = "sai@" }));

        Assert.Equal(ErrorCodes.MemberEmailInvalid, error.Code);
        Assert.Equal("email", error.Field);
    }

    [Fact]
    public async Task BR04_FR015_rejects_delete_member_with_active_loan()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var member = NewMember("M0001");
            context.Members.Add(member);
            await context.SaveChangesAsync();
            await AddLoansAsync(context, member, active: 1, returned: 1);

            var error = await Assert.ThrowsAsync<BusinessException>(() => Service(context).DeleteAsync("M0001"));

            Assert.Equal(ErrorCodes.MemberHasActiveLoans, error.Code);
            Assert.Equal("Không thể xoá thành viên vì còn phiếu mượn chưa trả.", error.Message);
        }

        await using var read = db.CreateContext();
        Assert.False((await read.Members.SingleAsync()).IsDeleted);
    }

    [Fact]
    public async Task FR016_soft_deleted_member_hidden_but_kept_on_loans()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using (var context = db.CreateContext())
        {
            var member = NewMember("M0001");
            context.Members.AddRange(member, NewMember("M0002", fullName: "Trần Thị Bình", email: "binh.tran@example.com"));
            await context.SaveChangesAsync();
            await AddLoansAsync(context, member, active: 0, returned: 2);

            await Service(context).DeleteAsync("M0001");
        }

        await using var read = db.CreateContext();
        var service = Service(read);
        Assert.Equal(["M0002"], (await service.SearchAsync(null)).Select(m => m.Code));
        var error = await Assert.ThrowsAsync<BusinessException>(() => service.GetByCodeAsync("M0001"));
        Assert.Equal(ErrorCodes.MemberNotFound, error.Code);

        var stored = await read.Members.SingleAsync(m => m.Code == "M0001");
        Assert.True(stored.IsDeleted);
        var loanNames = await read.Loans.Include(l => l.Member).Select(l => l.Member.FullName).ToListAsync();
        Assert.Equal(["Nguyễn Văn An", "Nguyễn Văn An"], loanNames);
    }

    [Fact]
    public async Task FR016_delete_twice_not_found()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Members.Add(NewMember("M0001"));
        await context.SaveChangesAsync();
        var service = Service(context);

        await service.DeleteAsync("M0001");
        var error = await Assert.ThrowsAsync<BusinessException>(() => service.DeleteAsync("M0001"));

        Assert.Equal(ErrorCodes.MemberNotFound, error.Code);
    }

    // ---- Hỗ trợ ----

    private static MemberService Service(LibraryDbContext context) => Service(context, Today);

    private static MemberService Service(LibraryDbContext context, DateOnly today) =>
        new(new MemberRepository(context), new CodeGenerator(), FakeClock.At(today));

    private static Member NewMember(
        string code,
        string fullName = "Nguyễn Văn An",
        string email = "an.nguyen@example.com",
        DateOnly? registeredDate = null,
        bool isDeleted = false) => new()
        {
            Code = code,
            FullName = fullName,
            Email = email,
            RegisteredDate = registeredDate ?? Today,
            IsDeleted = isDeleted,
        };

    private static CreateMemberRequest ValidCreate(string? code) => new()
    {
        Code = code,
        FullName = "Phạm Thu Dung",
        Email = "dung.pham@example.com",
    };

    private static async Task<LibraryDbContext> SeedSearchMembersAsync(TestDb db)
    {
        var context = db.CreateContext();
        context.Members.AddRange(
            NewMember("M0001"),
            NewMember("M0002", fullName: "Trần Thị Bình", email: "binh.tran@example.com"),
            NewMember("M0003", fullName: "Nguyễn Văn An Khang", email: "khang@example.com", isDeleted: true));
        await context.SaveChangesAsync();
        return context;
    }

    private static async Task AddLoansAsync(LibraryDbContext context, Member member, int active, int returned)
    {
        var book = new Book
        {
            Code = $"B{await context.Books.CountAsync() + 1:D4}",
            Title = "Dế Mèn phiêu lưu ký",
            Author = "Tô Hoài",
            Category = "Thiếu nhi",
            Quantity = 5,
        };
        context.Books.Add(book);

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
