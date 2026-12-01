using Library.Api.Dtos.Common;

namespace Library.Api.Services.Interfaces;

public interface IBaseService<TDto, TCreateRequest, TUpdateRequest> where TDto : BaseDto
{
    Task<TDto> GetByCodeAsync(string code);
    Task<string> GetNextCodeAsync();
    Task<TDto> CreateAsync(TCreateRequest request);
    Task<TDto> UpdateAsync(string code, TUpdateRequest request);
    Task DeleteAsync(string code);
}
