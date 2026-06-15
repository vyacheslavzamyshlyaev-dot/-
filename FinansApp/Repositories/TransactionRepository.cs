using Dapper;
using FinansApp.Data;
using FinansApp.Models;
using Microsoft.Data.Sqlite;

namespace FinansApp.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private const string SelectWithJoin = @"
        SELECT 
            t.Id, t.CategoryId, t.Amount, t.TransactionDate, t.Note,
            c.Name AS CategoryName, c.IsIncome
        FROM Transactions t
        INNER JOIN Categories c ON t.CategoryId = c.Id";

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        return await connection.QueryAsync<Transaction>(
            $"{SelectWithJoin} ORDER BY t.TransactionDate DESC");
    }

    public async Task<IEnumerable<Transaction>> GetFilteredAsync(DateTime? from, DateTime? to, bool? isIncome)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);

        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (from.HasValue)
        {
            conditions.Add("t.TransactionDate >= @From");
            parameters.Add("From", from.Value.ToString("yyyy-MM-dd"));
        }
        if (to.HasValue)
        {
            conditions.Add("t.TransactionDate <= @To");
            parameters.Add("To", to.Value.ToString("yyyy-MM-dd"));
        }
        if (isIncome.HasValue)
        {
            conditions.Add("c.IsIncome = @IsIncome");
            parameters.Add("IsIncome", isIncome.Value ? 1 : 0);
        }

        var where = conditions.Count > 0 ? " WHERE " + string.Join(" AND ", conditions) : "";
        var sql = $"{SelectWithJoin}{where} ORDER BY t.TransactionDate DESC";

        return await connection.QueryAsync<Transaction>(sql, parameters);
    }

    public async Task<IEnumerable<Transaction>> GetRecentAsync(int count)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        return await connection.QueryAsync<Transaction>(
            $"{SelectWithJoin} ORDER BY t.TransactionDate DESC LIMIT @Count",
            new { Count = count });
    }

    public async Task<decimal> GetTotalBalanceAsync()
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        const string sql = @"
            SELECT COALESCE(SUM(
                CASE WHEN c.IsIncome = 1 THEN t.Amount ELSE -t.Amount END
            ), 0)
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryId = c.Id";
        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<decimal> GetMonthIncomeAsync(int year, int month)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        const string sql = @"
            SELECT COALESCE(SUM(t.Amount), 0)
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryId = c.Id
            WHERE c.IsIncome = 1
              AND t.TransactionDate >= @From
              AND t.TransactionDate < @To";
        var from = new DateTime(year, month, 1).ToString("yyyy-MM-dd");
        var to = new DateTime(year, month, 1).AddMonths(1).ToString("yyyy-MM-dd");
        return await connection.ExecuteScalarAsync<decimal>(sql, new { From = from, To = to });
    }

    public async Task<decimal> GetMonthExpenseAsync(int year, int month)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        const string sql = @"
            SELECT COALESCE(SUM(t.Amount), 0)
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryId = c.Id
            WHERE c.IsIncome = 0
              AND t.TransactionDate >= @From
              AND t.TransactionDate < @To";
        var from = new DateTime(year, month, 1).ToString("yyyy-MM-dd");
        var to = new DateTime(year, month, 1).AddMonths(1).ToString("yyyy-MM-dd");
        return await connection.ExecuteScalarAsync<decimal>(sql, new { From = from, To = to });
    }

    public async Task<int> AddAsync(Transaction transaction)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        const string sql = @"
            INSERT INTO Transactions (CategoryId, Amount, TransactionDate, Note)
            VALUES (@CategoryId, @Amount, @TransactionDate, @Note);
            SELECT last_insert_rowid();";
        return await connection.ExecuteScalarAsync<int>(sql, new
        {
            transaction.CategoryId,
            transaction.Amount,
            TransactionDate = transaction.TransactionDate.ToString("yyyy-MM-dd"),
            transaction.Note
        });
    }

    public async Task DeleteAsync(int id)
    {
        await using var connection = new SqliteConnection(DatabaseBootstrapper.ConnectionString);
        await connection.ExecuteAsync("DELETE FROM Transactions WHERE Id = @Id", new { Id = id });
    }
}
