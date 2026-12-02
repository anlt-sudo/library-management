using Library.Api.Dtos;

namespace Library.Api.Services.Interfaces;

public interface IMemberService : IBaseService<MemberDto, CreateMemberRequest, UpdateMemberRequest>
{
    Task<IReadOnlyList<MemberDto>> SearchAsync(string? search);
}
