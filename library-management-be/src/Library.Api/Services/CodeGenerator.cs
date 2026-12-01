using Library.Api.Domain;
using Library.Api.Errors;
using Library.Api.Repositories.Interfaces;

namespace Library.Api.Services;

public class CodeGenerator
{
    private const int MaxNumber = 9999;

    // maxCode: mã lớn nhất hiện có cùng tiền tố (kể cả đã xoá), null nếu chưa có.
    public string Next(char prefix, string? maxCode, string kind)
    {
        var current = maxCode is null ? 0 : int.Parse(maxCode[1..]);
        if (current >= MaxNumber)
        {
            throw new BusinessException(
                ErrorCodes.CodeExhausted,
                args: new Dictionary<string, object?> { ["kind"] = kind });
        }

        return $"{prefix}{current + 1:D4}";
    }

    public async Task<string> NextAsync<TEntity>(IBaseRepository<TEntity> repository, char prefix, string kind)
        where TEntity : BaseEntity =>
        Next(prefix, await repository.GetMaxCodeAsync(), kind);
}
