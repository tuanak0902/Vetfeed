using System.Net;
using System.Text.Json;

namespace Vetfeed.Helpers;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = ex is UnauthorizedAccessException
                ? (int)HttpStatusCode.Unauthorized
                : (int)HttpStatusCode.InternalServerError;

            var response = ex is UnauthorizedAccessException
                ? ApiResponse.FailureResult(ex.Message)
                : _env.IsDevelopment()
                ? ApiResponse.FailureResult(ex.Message, new List<string> { ex.InnerException?.Message ?? "", ex.StackTrace ?? "" })
                : ApiResponse.FailureResult("An internal server error occurred.");

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(response, options);

            await context.Response.WriteAsync(json);
        }
    }
}
