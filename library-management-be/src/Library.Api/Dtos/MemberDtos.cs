using Library.Api.Dtos.Common;

namespace Library.Api.Dtos;

public class MemberDto : BaseDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly RegisteredDate { get; set; }

    // Số phiếu chưa trả của thành viên (FR-010); không lưu.
    public int ActiveLoanCount { get; set; }
}

// Mọi trường nullable để service trả VALIDATION_REQUIRED (dd/member.md §1.1). Không có RegisteredDate: hệ thống gán (FR-012).
public class CreateMemberRequest
{
    public string? Code { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
}

// Không có Code, RegisteredDate: không sửa được (FR-014); nếu body gửi kèm thì bị bỏ qua.
public class UpdateMemberRequest
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
}
