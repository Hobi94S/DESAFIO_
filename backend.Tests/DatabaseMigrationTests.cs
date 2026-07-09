using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HomeExpenseManager.Tests;

public sealed class DatabaseMigrationTests
{
    private const string InitialMigration = "20260709114500_InitialCreate";

    [Fact]
    public async Task Migrations_CreateExpectedTablesInCleanDatabase()
    {
        await using var database = await TemporaryDatabase.CreateMigratedAsync();

        var tables = await database.QueryStringsAsync("""
            SELECT name
            FROM sqlite_master
            WHERE type = 'table' AND name IN ('People', 'Transactions', '__EFMigrationsHistory')
            ORDER BY name
            """);

        Assert.Contains("__EFMigrationsHistory", tables);
        Assert.Contains("People", tables);
        Assert.Contains("Transactions", tables);
    }

    [Fact]
    public async Task DatabaseConstraints_RejectInvalidDirectInserts()
    {
        await using var database = await TemporaryDatabase.CreateMigratedAsync();

        await Assert.ThrowsAsync<SqliteException>(() =>
            database.Context.Database.ExecuteSqlRawAsync("INSERT INTO People (Name, Age) VALUES ('   ', 10)"));
        await Assert.ThrowsAsync<SqliteException>(() =>
            database.Context.Database.ExecuteSqlRawAsync("INSERT INTO People (Name, Age) VALUES ('Invalid', -1)"));

        database.Context.People.Add(new Person { Name = "Valid", Age = 20 });
        await database.Context.SaveChangesAsync();
        var personId = database.Context.People.Single().Id;

        await Assert.ThrowsAsync<SqliteException>(() =>
            database.Context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Transactions (Description, AmountInCents, Type, PersonId) VALUES ('Bad amount', 0, 'Expense', {0})",
                personId));
        await Assert.ThrowsAsync<SqliteException>(() =>
            database.Context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Transactions (Description, AmountInCents, Type, PersonId) VALUES ('   ', 100, 'Expense', {0})",
                personId));
        await Assert.ThrowsAsync<SqliteException>(() =>
            database.Context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Transactions (Description, AmountInCents, Type, PersonId) VALUES ('Bad type', 100, 'Bonus', {0})",
                personId));
    }

    [Fact]
    public async Task CascadeDeletion_WorksAtRelationalDatabaseLevel()
    {
        await using var database = await TemporaryDatabase.CreateMigratedAsync();
        var person = new Person { Name = "Cascade", Age = 30 };
        database.Context.People.Add(person);
        await database.Context.SaveChangesAsync();

        database.Context.Transactions.Add(new FinancialTransaction
        {
            Description = "Expense",
            Amount = 25.50m,
            Type = TransactionType.Expense,
            PersonId = person.Id
        });
        await database.Context.SaveChangesAsync();

        database.Context.People.Remove(person);
        await database.Context.SaveChangesAsync();

        Assert.False(await database.Context.Transactions.AnyAsync());
    }

    [Fact]
    public async Task MonetaryValues_PersistAndReloadExactly()
    {
        await using var database = await TemporaryDatabase.CreateMigratedAsync();
        var person = new Person { Name = "Persisted", Age = 30 };
        database.Context.People.Add(person);
        await database.Context.SaveChangesAsync();
        database.Context.Transactions.Add(new FinancialTransaction
        {
            Description = "Exact",
            Amount = 10.99m,
            Type = TransactionType.Income,
            PersonId = person.Id
        });
        await database.Context.SaveChangesAsync();
        await database.Context.DisposeAsync();

        await using var reloadedContext = database.CreateContext();
        var transaction = await reloadedContext.Transactions.SingleAsync();

        Assert.Equal(1099L, transaction.AmountInCents);
        Assert.Equal(10.99m, transaction.Amount);
    }

    [Fact]
    public async Task AmountMigration_ConvertsLegacyDecimalAmountsToExactIntegerCents()
    {
        await using var database = await TemporaryDatabase.CreateAsync();
        await database.Context.GetService<IMigrator>().MigrateAsync(InitialMigration);
        await database.Context.Database.ExecuteSqlRawAsync("INSERT INTO People (Name, Age) VALUES ('Legacy', 30)");

        var legacyAmounts = new (string Description, decimal Amount, long ExpectedCents)[]
        {
            ("0.01", 0.01m, 1L),
            ("0.10", 0.10m, 10L),
            ("0.29", 0.29m, 29L),
            ("1.15", 1.15m, 115L),
            ("10.99", 10.99m, 1099L),
            ("1500.50", 1500.50m, 150050L)
        };

        foreach (var legacyAmount in legacyAmounts)
        {
            await database.Context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Transactions (Description, Amount, Type, PersonId) VALUES ({0}, {1}, 'Income', 1)",
                legacyAmount.Description,
                legacyAmount.Amount);
        }

        await database.Context.Database.MigrateAsync();

        var converted = await database.QueryInt64RowsAsync("""
            SELECT Description, AmountInCents
            FROM Transactions
            ORDER BY Id
            """);

        Assert.Equal(legacyAmounts.Select(item => (item.Description, item.ExpectedCents)), converted);
    }

    private sealed class TemporaryDatabase : IAsyncDisposable
    {
        private readonly string _path;

        private TemporaryDatabase(string path, AppDbContext context)
        {
            _path = path;
            Context = context;
        }

        public AppDbContext Context { get; private set; }

        public static async Task<TemporaryDatabase> CreateMigratedAsync()
        {
            var database = Create();
            await database.Context.Database.MigrateAsync();
            return database;
        }

        public static Task<TemporaryDatabase> CreateAsync()
        {
            return Task.FromResult(Create());
        }

        private static TemporaryDatabase Create()
        {
            var path = Path.Combine(Path.GetTempPath(), $"home-expense-db-{Guid.NewGuid():N}.db");
            return new TemporaryDatabase(path, CreateContext(path));
        }

        public AppDbContext CreateContext()
        {
            Context = CreateContext(_path);
            return Context;
        }

        public async Task<List<string>> QueryStringsAsync(string sql)
        {
            var results = new List<string>();
            await using var command = Context.Database.GetDbConnection().CreateCommand();
            command.CommandText = sql;
            await Context.Database.OpenConnectionAsync();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                results.Add(reader.GetString(0));
            }

            return results;
        }

        public async Task<List<(string Description, long AmountInCents)>> QueryInt64RowsAsync(string sql)
        {
            var results = new List<(string Description, long AmountInCents)>();
            await using var command = Context.Database.GetDbConnection().CreateCommand();
            command.CommandText = sql;
            await Context.Database.OpenConnectionAsync();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                results.Add((reader.GetString(0), reader.GetInt64(1)));
            }

            return results;
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            SqliteConnection.ClearAllPools();

            foreach (var path in new[] { _path, $"{_path}-shm", $"{_path}-wal" })
            {
                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
                catch (IOException)
                {
                    // Handles do SQLite podem permanecer brevemente nos executores de teste do Windows; arquivos temporários podem permanecer com segurança.
                }
            }
        }

        private static AppDbContext CreateContext(string path)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={path};Pooling=False")
                .Options;

            return new AppDbContext(options);
        }
    }
}
