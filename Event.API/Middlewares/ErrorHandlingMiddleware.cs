using System.Text.Json;
using Event.Core.Exceptions;
using Event.Core.Models;

namespace Event.API.Middlewares;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    public ErrorHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Care4MeException ex)
        {
            await HandleExceptionAsync(context, ex.Code, ex.Message);
        }
        catch (Exception)
        {
            await HandleExceptionAsync(context, 5000, "Error");
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, int code, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = 200;

        var response = ResponseEnvelope<object>.Fail(code, message);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        return context.Response.WriteAsync(json);
    }
}