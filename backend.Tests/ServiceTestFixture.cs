using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.Repositories;
using HomeExpenseManager.Api.Services;
using HomeExpenseManager.Api.Validators;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HomeExpenseManager.Tests;

public sealed class ServiceTestFixture : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    public ServiceTestFixture()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        DbContext = new AppDbContext(options);
        DbContext.Database.EnsureCreated();

        PeopleRepository = new PersonRepository(DbContext);
        TransactionRepository = new TransactionRepository(DbContext);
        TotalsRepository = new TotalsRepository(DbContext);

        PeopleService = new PersonService(PeopleRepository, new PersonValidator());
        TransactionService = new TransactionService(
            TransactionRepository,
            PeopleRepository,
            new TransactionValidator());
        TotalsService = new TotalsService(TotalsRepository);
    }

    public AppDbContext DbContext { get; }

    public IPersonRepository PeopleRepository { get; }

    public ITransactionRepository TransactionRepository { get; }

    public ITotalsRepository TotalsRepository { get; }

    public IPersonService PeopleService { get; }

    public ITransactionService TransactionService { get; }

    public ITotalsService TotalsService { get; }

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
