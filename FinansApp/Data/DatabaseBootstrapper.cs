using Dapper;
using Microsoft.Data.Sqlite;

namespace FinansApp.Data;

public static class DatabaseBootstrapper
{
    private const string DbFileName = "finans.db";

    public static string ConnectionString => $"Data Source={DbFileName}";

    public static async Task InitializeAsync()
    {
        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();

        const string sql = @"
            CREATE TABLE IF NOT EXISTS Categories (
                Id    INTEGER PRIMARY KEY AUTOINCREMENT,
                Name  TEXT    NOT NULL,
                IsIncome INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Transactions (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                CategoryId      INTEGER NOT NULL,
                Amount          REAL    NOT NULL,
                TransactionDate TEXT    NOT NULL,
                Note            TEXT,
                FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
            );

            INSERT INTO Categories (Name, IsIncome) SELECT 'Зарплата', 1 WHERE NOT EXISTS (SELECT 1 FROM Categories);
            INSERT INTO Categories (Name, IsIncome) SELECT 'Фриланс', 1 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Фриланс');
            INSERT INTO Categories (Name, IsIncome) SELECT 'Подарки', 1 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Подарки');
            INSERT INTO Categories (Name, IsIncome) SELECT 'Продукты', 0 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Продукты');
            INSERT INTO Categories (Name, IsIncome) SELECT 'Транспорт', 0 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Транспорт');
            INSERT INTO Categories (Name, IsIncome) SELECT 'Развлечения', 0 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Развлечения');
            INSERT INTO Categories (Name, IsIncome) SELECT 'Коммунальные', 0 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Коммунальные');
            INSERT INTO Categories (Name, IsIncome) SELECT 'Здоровье', 0 WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Здоровье');
        ";

        await connection.ExecuteAsync(sql);
    }
}
