using System.Text.RegularExpressions;
using Library.Api.Domain;
using Library.Api.Dtos;
using Library.Api.Errors;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

// Luật thành viên theo specs/dd/member.md; thứ tự kiểm tra: tồn tại → từng trường (§2) → trùng mã → trùng email.
public partial class MemberService(
    IMemberRepository repository, CodeGenerator codeGenerator, TimeProvider timeProvider) : IMemberService
{
    private const int FullNameMaxLength = 100;
    private const int EmailMaxLength = 254;

    public async Task<IReadOnlyList<MemberDto>> SearchAsync(string? search)
    {
        var rows = await repository.SearchAsync(search);
        return rows.Select(r => ToDto(r.Member, r.ActiveLoans)).ToList();
    }

    public async Task<MemberDto> GetByCodeAsync(string code)
    {
        var member = await FindAsync(code);
        return ToDto(member, await repository.CountActiveLoansAsync(member.Id));
    }

    public Task<string> GetNextCodeAsync() => codeGenerator.NextAsync(repository, 'M', "thành viên");

    public async Task<MemberDto> CreateAsync(CreateMemberRequest request)
    {
        var code = ValidateCode(request.Code);
        var fields = ValidateFields(request.FullName, request.Email);

        if (await repository.CodeExistsAsync(code))
        {
            throw new BusinessException(ErrorCodes.MemberCodeDuplicate, "code", Args("code", code));
        }

        await EnsureEmailFreeAsync(fields.Email, excludeMemberId: null);

        var member = new Member
        {
            Code = code,
            FullName = fields.FullName,
            Email = fields.Email,
            // Ngày đăng ký = hôm nay, lấy từ TimeProvider (FR-012, FR-032).
            RegisteredDate = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime),
        };
        await repository.AddAsync(member);
        await repository.SaveChangesAsync();

        return ToDto(member, activeLoans: 0);
    }

    public async Task<MemberDto> UpdateAsync(string code, UpdateMemberRequest request)
    {
        var member = await FindAsync(code);
        var fields = ValidateFields(request.FullName, request.Email);

        await EnsureEmailFreeAsync(fields.Email, member.Id);

        member.FullName = fields.FullName;
        member.Email = fields.Email;
        repository.Update(member);
        await repository.SaveChangesAsync();

        return ToDto(member, await repository.CountActiveLoansAsync(member.Id));
    }

    public async Task DeleteAsync(string code)
    {
        var member = await FindAsync(code);

        // BR-04: không xoá thành viên còn phiếu chưa trả.
        if (await repository.CountActiveLoansAsync(member.Id) > 0)
        {
            throw new BusinessException(ErrorCodes.MemberHasActiveLoans);
        }

        // Xoá mềm để phiếu cũ vẫn giữ thông tin thành viên (FR-016).
        member.IsDeleted = true;
        repository.Update(member);
        await repository.SaveChangesAsync();
    }

    private async Task<Member> FindAsync(string code) =>
        await repository.GetByCodeAsync(code) ?? throw new BusinessException(ErrorCodes.MemberNotFound);

    private async Task EnsureEmailFreeAsync(string email, int? excludeMemberId)
    {
        if (await repository.EmailExistsAsync(email, excludeMemberId))
        {
            throw new BusinessException(ErrorCodes.MemberEmailDuplicate, "email", Args("email", email));
        }
    }

    private static string ValidateCode(string? value)
    {
        var code = Required(value, "code", "mã thành viên");
        if (!CodePattern().IsMatch(code))
        {
            throw new BusinessException(ErrorCodes.MemberCodeInvalid, "code");
        }

        return code;
    }

    private static (string FullName, string Email) ValidateFields(string? fullName, string? email)
    {
        var validFullName = Text(fullName, "fullName", "họ tên", "Họ tên", FullNameMaxLength);
        var validEmail = Text(email, "email", "email", "Email", EmailMaxLength);

        if (!EmailPattern().IsMatch(validEmail))
        {
            throw new BusinessException(ErrorCodes.MemberEmailInvalid, "email");
        }

        // Lưu và so trùng bằng chữ thường (architecture.md §4 Member.Email).
        return (validFullName, validEmail.ToLowerInvariant());
    }

    private static string Text(string? value, string field, string label, string labelCapitalized, int maxLength)
    {
        var text = Required(value, field, label);
        if (text.Length > maxLength)
        {
            throw new BusinessException(
                ErrorCodes.ValidationMaxLength,
                field,
                new Dictionary<string, object?> { ["field"] = labelCapitalized, ["n"] = maxLength });
        }

        return text;
    }

    private static string Required(string? value, string field, string label)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            throw new BusinessException(ErrorCodes.ValidationRequired, field, Args("field", label));
        }

        return text;
    }

    private static Dictionary<string, object?> Args(string name, object? value) => new() { [name] = value };

    private static MemberDto ToDto(Member member, int activeLoans) => new()
    {
        Code = member.Code,
        FullName = member.FullName,
        Email = member.Email,
        RegisteredDate = member.RegisteredDate,
        ActiveLoanCount = activeLoans,
    };

    // ^M\d{4}$ (§4); [0-9] vì \d của .NET khớp cả chữ số Unicode khác.
    [GeneratedRegex("^M[0-9]{4}$")]
    private static partial Regex CodePattern();

    // dd/member.md §2: đúng một @, hai phía không rỗng, không khoảng trắng, tên miền có dấu chấm ở giữa.
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();
}
