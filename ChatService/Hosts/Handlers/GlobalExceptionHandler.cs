using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ChatService.API.Handlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Произошла ошибка при обработке запроса: {Message}", exception.Message);

        // Сопоставляем типы исключений из слоя Application с HTTP-кодами.
        var (statusCode, title) = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Некорректные данные запроса"),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Доступ запрещён"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Ресурс не найден"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Конфликт состояния"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            // В продакшене для 500-х ошибок детали скрываем, чтобы не светить внутренности БД/кода.
            Detail = statusCode == StatusCodes.Status500InternalServerError
                ? "Произошла непредвиденная ошибка. Попробуйте позже."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true; // Исключение полностью обработано.
    }
}
