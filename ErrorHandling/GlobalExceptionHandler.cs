using Microsoft.AspNetCore.Diagnostics;
namespace ProductManagement.API.ErrorHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problems;
    private readonly ILogger<GlobalExceptionHandler> _logger;


    public GlobalExceptionHandler(
        IProblemDetailsService problems, ILogger<GlobalExceptionHandler> logger)
    {
        _problems = problems;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        _logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await _problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Title = "Server error" }
        });
    }
}