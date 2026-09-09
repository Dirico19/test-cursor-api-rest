using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Dirico.Planner.WebAPI.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<ExceptionHandlingMiddleware> logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, errors) = exception switch
        {
            ArgumentException => (
                HttpStatusCode.BadRequest,
                "Invalid request data",
                default(object)),
            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred",
                default(object))
        };

        logger.LogError(exception, "Request failed with status code {StatusCode}", statusCode);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var problemDetails = new Dictionary<string, object?>
        {
            ["title"] = title,
            ["status"] = (int)statusCode,
            ["traceId"] = context.TraceIdentifier
        };

        if (errors is not null)
        {
            problemDetails["errors"] = errors;
        }
        else
        {
            problemDetails["detail"] = exception.Message;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        }));
    }
}
