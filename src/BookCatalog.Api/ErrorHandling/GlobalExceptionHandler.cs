using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookCatalog.Application.Exceptions;

namespace BookCatalog.Api.ErrorHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation("Client aborted {Method} {Path}. TraceId: {TraceId}", httpContext.Request.Method, httpContext.Request.Path, traceId);
            return true;
        }

        if (exception is AppException appException)
        {
            _logger.LogInformation("Rejected {Method} {Path}: {Reason}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, appException.Message, traceId);
            
            ProblemDetails problem = appException.Kind switch
            {
                ErrorKind.Validation => new ValidationProblemDetails(new Dictionary<string, string[]>
                {
                    [appException.Field ?? "request"] = [appException.Message]
                })
                {
                    Status = StatusCodes.Status400BadRequest
                },
                ErrorKind.Conflict => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = appException.Message
                },
                _ => throw new UnreachableException($"Unmapped error kind {appException.Kind}")
            };

            problem.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode = problem.Status!.Value;
            await httpContext.Response.WriteAsJsonAsync(
                problem, problem.GetType(), options: null, contentType: "application/problem+json", cancellationToken
            );
            return true;
        }

        _logger.LogError(exception, "Unhandled exception for {Method} {Path}. TraceId: {TraceId}", httpContext.Request.Method, httpContext.Request.Path, traceId);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var unexpected = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Extensions = { ["traceId"] = traceId }
        };
        await httpContext.Response.WriteAsJsonAsync(
            unexpected, options: null, contentType: "application/problem+json", cancellationToken
        );

        return true;
    }
}