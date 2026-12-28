using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace RestaurantManagement.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetails;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetails,
        IHostEnvironment environment)
    {
        _logger = logger;
        _problemDetails = problemDetails;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // The full details go to the log, never to the client in production
        _logger.LogError(exception, "Unhandled exception on {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        // SQL error 2601/2627 = unique violation, 547 = foreign key violation
        var (status, title) = exception switch
        {
            DbUpdateConcurrencyException
                => (StatusCodes.Status409Conflict, "Someone else changed this record. Reload it and try again."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } }
                => (StatusCodes.Status409Conflict, "The change conflicts with existing data."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        httpContext.Response.StatusCode = status;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = _environment.IsDevelopment() ? exception.Message : null,   // hidden in production
                Instance = httpContext.Request.Path
            }
        });
    }
}
