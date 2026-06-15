using Dapper;
using FinansApp.Data;
using FinansApp.Models;
using Microsoft.Data.Sqlite;

namespace FinansApp.Repositories;

public class CategoryRepository : ICategoryRepository
{
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        return await connection.QueryAsync<Category>("SELECT Id, Name, IsIncome FROM Categories ORDER BY IsIncome DESC, Name");
    }

    public async Task<IEnumerable<Category>> GetByTypeAsync(bool isIncome)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        return await connection.QueryAsync<Category>(
            "SELECT Id, Name, IsIncome FROM Categories WHERE IsIncome = @IsIncome ORDER BY Name",
            new { IsIncome = isIncome ? 1 : 0 });
    }

    public async Task<int> AddAsync(Category category)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        const string sql = @"
            INSERT INTO Categories (Name, IsIncome) VALUES (@Name, @IsIncome);
            SELECT last_insert_rowid();";
        return await connection.ExecuteScalarAsync<int>(sql, new { category.Name, IsIncome = category.IsIncome ? 1 : 0 });
    }

    public async Task DeleteAsync(int id)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        await connection.ExecuteAsync("DELETE FROM Categories WHERE Id = @Id", new { Id = id });
    }
}
