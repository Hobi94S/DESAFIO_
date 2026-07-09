using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Tests;

public sealed class ApiIntegrationTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    static ApiIntegrationTests()
    {
        JsonOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    }

    [Fact]
    public async Task PeopleEndpoints_CreateListAndDeletePerson()
    {
        using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/people", new
        {
            name = "Integration Person",
            age = 28
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await ReadJsonAsync<PersonDto>(createResponse);
        Assert.Equal("Integration Person", created.Name);

        var people = await client.GetFromJsonAsync<List<PersonDto>>("/api/people", JsonOptions);
        Assert.Contains(people!, person => person.Id == created.Id);

        var deleteResponse = await client.DeleteAsync($"/api/people/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        people = await client.GetFromJsonAsync<List<PersonDto>>("/api/people", JsonOptions);
        Assert.DoesNotContain(people!, person => person.Id == created.Id);
    }

    [Fact]
    public async Task PeopleEndpoints_ReturnStandardValidationError()
    {
        using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/people", new
        {
            name = "   ",
            age = -1
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadJsonAsync<ApiErrorResponse>(response);
        Assert.Equal(400, error.Status);
        Assert.Contains("name", error.Errors.Keys);
        Assert.Contains("age", error.Errors.Keys);
    }

    [Fact]
    public async Task TransactionsEndpoints_CreateListAndCascadeDelete()
    {
        using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();
        var person = await CreatePersonAsync(client, "Adult", 33);

        var createResponse = await client.PostAsJsonAsync("/api/transactions", new
        {
            description = "Salary",
            amount = 1500.50m,
            type = "Income",
            personId = person.Id
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var transaction = await ReadJsonAsync<TransactionDto>(createResponse);
        Assert.Equal(TransactionType.Income, transaction.Type);
        Assert.Equal(1500.50m, transaction.Amount);
        Assert.Equal("Adult", transaction.PersonName);

        var transactions = await client.GetFromJsonAsync<List<TransactionDto>>("/api/transactions", JsonOptions);
        Assert.Contains(transactions!, item => item.Id == transaction.Id);

        var deleteResponse = await client.DeleteAsync($"/api/people/{person.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        transactions = await client.GetFromJsonAsync<List<TransactionDto>>("/api/transactions", JsonOptions);
        Assert.DoesNotContain(transactions!, item => item.Id == transaction.Id);
    }

    [Fact]
    public async Task TransactionsEndpoint_Returns404ForNonexistentPerson()
    {
        using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/transactions", new
        {
            description = "Unknown",
            amount = 10m,
            type = "Expense",
            personId = 999
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await ReadJsonAsync<ApiErrorResponse>(response);
        Assert.Equal(404, error.Status);
        Assert.Equal("Recurso não encontrado", error.Title);
        Assert.Equal("Pessoa com ID 999 não encontrada.", error.Message);
    }

    [Theory]
    [InlineData("\"Bonus\"")]
    [InlineData("999")]
    public async Task TransactionsEndpoint_RejectsInvalidEnumValues(string invalidTypeJson)
    {
        using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();
        var person = await CreatePersonAsync(client, "Enum Adult", 33);
        using var content = new StringContent(
            $$"""
            {"description":"Invalid enum","amount":10,"type":{{invalidTypeJson}},"personId":{{person.Id}}}
            """,
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/transactions", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ReadJsonAsync<ApiErrorResponse>(response);
        Assert.Equal(400, error.Status);
    }

    [Fact]
    public async Task TotalsEndpoint_ReturnsExpectedReport()
    {
        using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();
        var adult = await CreatePersonAsync(client, "Totals Adult", 33);
        await CreateTransactionAsync(client, "Salary", 0.10m, "Income", adult.Id);
        await CreateTransactionAsync(client, "Salary 2", 0.10m, "Income", adult.Id);
        await CreateTransactionAsync(client, "Salary 3", 0.10m, "Income", adult.Id);
        await CreateTransactionAsync(client, "Expense", 0.30m, "Expense", adult.Id);

        var response = await client.GetAsync("/api/totals");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var report = await ReadJsonAsync<TotalsReportDto>(response);
        var row = Assert.Single(report.People);
        Assert.Equal(0.30m, row.TotalIncome);
        Assert.Equal(0.30m, row.TotalExpenses);
        Assert.Equal(0.00m, row.Balance);
        Assert.Equal(0.00m, report.OverallBalance);
    }

    private static async Task<PersonDto> CreatePersonAsync(HttpClient client, string name, int age)
    {
        var response = await client.PostAsJsonAsync("/api/people", new { name, age });
        response.EnsureSuccessStatusCode();
        return await ReadJsonAsync<PersonDto>(response);
    }

    private static async Task<TransactionDto> CreateTransactionAsync(
        HttpClient client,
        string description,
        decimal amount,
        string type,
        int personId)
    {
        var response = await client.PostAsJsonAsync("/api/transactions", new { description, amount, type, personId });
        response.EnsureSuccessStatusCode();
        return await ReadJsonAsync<TransactionDto>(response);
    }

    private static async Task<T> ReadJsonAsync<T>(HttpResponseMessage response)
    {
        var value = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return Assert.IsType<T>(value);
    }
}
