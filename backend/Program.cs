using System.Text.Json;
using System.Text.Json.Serialization;
using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Middleware;
using HomeExpenseManager.Api.Repositories;
using HomeExpenseManager.Api.Services;
using HomeExpenseManager.Api.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Enums são trocados como texto para rejeitar valores numéricos inválidos na borda da API.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => string.IsNullOrWhiteSpace(entry.Key)
                    ? "request"
                    : char.ToLowerInvariant(entry.Key[0]) + entry.Key[1..],
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        var response = ApiErrorResponse.Create(
            StatusCodes.Status400BadRequest,
            "Erro de validação",
            "O corpo da requisição contém valores inválidos.",
            errors);

        return new BadRequestObjectResult(response);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gerenciador de Despesas Domésticas API",
        Description = "API para gerenciar pessoas, transações e relatórios de totais domésticos.",
        Version = "v1"
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                {
                    return false;
                }

                var isLocalHost = uri.Host is "localhost" or "127.0.0.1";
                var isFrontendPort = uri.Port is >= 5173 and <= 5179;

                return isLocalHost && isFrontendPort;
            })
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=home_expenses.db";

    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ITotalsRepository, TotalsRepository>();

builder.Services.AddScoped<IPersonValidator, PersonValidator>();
builder.Services.AddScoped<ITransactionValidator, TransactionValidator>();

builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ITotalsService, TotalsService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await database.Database.MigrateAsync();
}

await app.RunAsync();

public partial class Program;
