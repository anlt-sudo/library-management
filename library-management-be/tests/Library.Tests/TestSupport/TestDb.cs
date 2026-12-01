using Library.Api.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Tests.TestSupport;

// Mỗi test một database riêng trên container chung của PostgresFixture; xoá khi test xong.
public sealed class TestDb : IAsyncDisposable
{
    private readonly string _adminConnectionString;
    private readonly string _databaseName;

    private TestDb(string adminConnectionString, string databaseName, string connectionString)
    {
        _adminConnectionString = adminConnectionString;
        _databaseName = databaseName;
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public static async Task<TestDb> CreateAsync(PostgresFixture postgres)
    {
        var databaseName = $"test_{Guid.NewGuid():N}";
        await ExecuteAsync(postgres.ConnectionString, $"CREATE DATABASE \"{databaseName}\"");

        var connectionString = new NpgsqlConnectionStringBuilder(postgres.ConnectionString)
        {
            Database = databaseName,
        }.ConnectionString;

        var db = new TestDb(postgres.ConnectionString, databaseName, connectionString);
        await using var context = db.CreateContext();
        await context.Database.EnsureCreatedAsync();
        return db;
    }

    public LibraryDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<LibraryDbContext>().UseNpgsql(ConnectionString).Options);

    public async ValueTask DisposeAsync()
    {
        NpgsqlConnection.ClearAllPools();
        await ExecuteAsync(_adminConnectionString, $"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)");
    }

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
