using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

namespace ProcurementManagementWeb.Api.Middleware;

/// <summary>
/// Класс middleware трансляции исключений.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="next">Следующий делегат конвейера.</param>
    /// <param name="logger">Логгер.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Метод обрабатывает запрос и транслирует исключения в HTTP-ответы.
    /// </summary>
    /// <param name="context">HttpContext запроса.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }

        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        int status;
        string detail;

        switch (exception)
        {
            case KeyNotFoundException:
                status = StatusCodes.Status404NotFound;
                detail = exception.Message;
                break;

            case InvalidOperationException:
                status = StatusCodes.Status400BadRequest;
                detail = exception.Message;
                break;

            case ArgumentNullException:
                status = StatusCodes.Status400BadRequest;
                detail = exception.Message;
                break;

            case SecurityTokenException:
                status = StatusCodes.Status401Unauthorized;
                detail = "Недействительный токен.";
                break;

            case UnauthorizedAccessException:
                status = StatusCodes.Status403Forbidden;
                detail = exception.Message;
                break;

            case Exception when GetSqlState(exception) == "23503":
                status = StatusCodes.Status409Conflict;
                detail = "Нельзя удалить запись: есть связанные записи.";
                break;

            case Exception when GetSqlState(exception) == "40001":
                status = StatusCodes.Status409Conflict;
                detail = "Заявка уже рассмотрена: параллельное решение отклонено.";
                break;

            default:
                status = StatusCodes.Status500InternalServerError;
                detail = "Внутренняя ошибка сервера.";
                break;
        }

        if (status >= 500)
        {
            _logger.LogError(exception, "Необработанное исключение при запросе {Path}", context.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = Microsoft.AspNetCore.WebUtilities.ReasonPhrases.GetReasonPhrase(status),
            Detail = detail
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem);
    }

    /// <summary>
    /// Метод ищет SQLSTATE PostgreSQL в цепочке InnerException:
    /// </summary>
    /// <param name="exception">Исключение.</param>
    /// <returns>SQLSTATE.</returns>
    private static string? GetSqlState(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException postgres)
            {
                return postgres.SqlState;
            }
        }

        return null;
    }
}
