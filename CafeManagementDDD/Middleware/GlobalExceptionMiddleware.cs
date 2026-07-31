using System.Net;
using System.Text.Json;

namespace CafeManagementDDD.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(ex,
                "İstek işlenirken beklenmeyen bir hata oluştu. Path:{Path}",
                context.Request.Path);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        int statusCode;
        string message;

        switch (ex)
        {
            case ArgumentException:
                statusCode = StatusCodes.Status400BadRequest;
                message = ex.Message;
                break;

            case KeyNotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                message = ex.Message;
                break;

            case UnauthorizedAccessException:
                statusCode = StatusCodes.Status401Unauthorized;
                message = "Bu işlem için yetkiniz bulunmuyor.";
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = "Beklenmeyen bir sunucu hatası oluştu.";
                break;
        }

        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            StatusCode = statusCode,
            Message = message
        }));
    }
}