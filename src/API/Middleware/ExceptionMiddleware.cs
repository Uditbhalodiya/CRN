using System;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = StatusCodes.Status500InternalServerError;
        var result = string.Empty;

        switch (exception)
        {
            case ValidationException valEx:
                statusCode = StatusCodes.Status400BadRequest;
                result = JsonSerializer.Serialize(new { message = valEx.Message, errors = valEx.Errors });
                break;

            case NotFoundException notFoundEx:
                statusCode = StatusCodes.Status404NotFound;
                result = JsonSerializer.Serialize(new { message = notFoundEx.Message });
                break;

            default:
                result = JsonSerializer.Serialize(new { message = "An internal server error occurred." });
                break;
        }

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsync(result);
    }
}
