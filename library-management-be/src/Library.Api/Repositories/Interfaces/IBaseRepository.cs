using Library.Api.Domain;

namespace Library.Api.Repositories.Interfaces;

public interface IBaseRepository<TEntity> where TEntity : BaseEntity
{
    // Bỏ qua bản ghi đã xoá mềm.
    Task<TEntity?> GetByCodeAsync(string code);

    // Tính cả bản ghi đã xoá mềm (mã không bao giờ được dùng lại).
    Task<bool> CodeExistsAsync(string code);

    // Mã lớn nhất, tính cả bản ghi đã xoá mềm; null nếu chưa có bản ghi nào.
    Task<string?> GetMaxCodeAsync();

    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    Task SaveChangesAsync();
}
