using System.Text.Json;
using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Exceptions;

namespace HomeExpenseManager.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (RequestValidationException exception)
        {
            await WriteErrorAsync(
                context,
                ApiErrorResponse.Create(
                    exception.StatusCode,
                    "Erro de validação",
                    exception.Message,
                    exception.Errors));
        }
        catch (BusinessRuleException exception)
        {
            await WriteErrorAsync(
                context,
                ApiErrorResponse.Create(
                    exception.StatusCode,
                    "Conflito de regra de negócio",
                    exception.Message,
                    exception.Errors));
        }
        catch (NotFoundException exception)
        {
            await WriteErrorAsync(
                context,
                ApiErrorResponse.Create(
                    exception.StatusCode,
                    "Recurso não encontrado",
                    exception.Message));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Exceção não tratada na API.");

            await WriteErrorAsync(
                context,
                ApiErrorResponse.Create(
                    StatusCodes.Status500InternalServerError,
                    "Erro inesperado",
                    "Ocorreu um erro inesperado ao processar a requisição."));
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, ApiErrorResponse response)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
