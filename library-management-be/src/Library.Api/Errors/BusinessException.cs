namespace Library.Api.Errors;

public class BusinessException(
    string code,
    string? field = null,
    IReadOnlyDictionary<string, object?>? args = null) : Exception(ErrorMessages.Format(code, args))
{
    public string Code { get; } = code;
    public string? Field { get; } = field;
}
