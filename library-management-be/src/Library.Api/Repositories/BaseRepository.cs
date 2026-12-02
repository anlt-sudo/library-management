using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class BaseRepository<TEntity>(LibraryDbContext context) : IBaseRepository<TEntity>
    where TEntity : BaseEntity
{
    // Ký tự escape cho ILIKE: ký tự đại diện trong từ khoá được hiểu theo nghĩa đen.
    protected const string LikeEscape = "\\";

    private static readonly bool IsSoftDeletable = typeof(ISoftDeletable).IsAssignableFrom(typeof(TEntity));

    protected LibraryDbContext Context { get; } = context;

    protected DbSet<TEntity> Set => Context.Set<TEntity>();

    // Mọi truy vấn của entity xoá mềm đi qua đây để không lộ bản ghi đã xoá. LoanRepository ghi đè để nạp kèm Member, Book.
    protected virtual IQueryable<TEntity> Active =>
        IsSoftDeletable ? Set.Where(e => !EF.Property<bool>(e, nameof(ISoftDeletable.IsDeleted))) : Set;

    public Task<TEntity?> GetByCodeAsync(string code) => Active.FirstOrDefaultAsync(e => e.Code == code);

    public Task<bool> CodeExistsAsync(string code) => Set.AnyAsync(e => e.Code == code);

    // Mã cùng tiền tố, 4 chữ số cố định nên so sánh chuỗi cho đúng thứ tự số.
    public Task<string?> GetMaxCodeAsync() => Set.MaxAsync(e => (string?)e.Code);

    public async Task AddAsync(TEntity entity) => await Set.AddAsync(entity);

    public void Update(TEntity entity) => Set.Update(entity);

    public Task SaveChangesAsync() => Context.SaveChangesAsync();

    protected static string EscapeLike(string value) =>
        value.Replace(LikeEscape, LikeEscape + LikeEscape).Replace("%", LikeEscape + "%").Replace("_", LikeEscape + "_");
}
