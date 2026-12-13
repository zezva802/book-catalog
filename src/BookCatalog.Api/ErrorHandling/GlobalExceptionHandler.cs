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

        if (exception is UnknownAuthorsException unknownAuthors)
        {
            _logger.LogInformation("Rejected {Method} {Path}: {Reason}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, unknownAuthors.Message, traceId);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            var validationProblem = new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["AuthorIds"] = [unknownAuthors.Message]
            })
            {
                Status = StatusCodes.Status400BadRequest,
                Extensions = { ["traceId"] = traceId }
            };
            await httpContext.Response.WriteAsJsonAsync(
                validationProblem, options: null, contentType: "application/problem+json", cancellationToken);
            return true;
        }

        if (exception is DuplicateEmailException duplicateEmail)
        {
            _logger.LogInformation("Rejected {Method} {Path}: {Reason}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, duplicateEmail.Message, traceId);

            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            var conflict = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = duplicateEmail.Message,
                Extensions = { ["traceId"] = traceId }
            };
            await httpContext.Response.WriteAsJsonAsync(
                conflict, options: null, contentType: "application/problem+json", cancellationToken);
            return true;
        }

        if (exception is CopyAlreadyBorrowedException copyAlreadyBorrowed)
        {
            _logger.LogInformation("Rejected {Method} {Path}: {Reason}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, copyAlreadyBorrowed.Message, traceId);
            
            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            var conflict = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = copyAlreadyBorrowed.Message,
                Extensions = { ["traceId"] = traceId }
            };
            await httpContext.Response.WriteAsJsonAsync(
                conflict, options: null, contentType: "application/problem+json", cancellationToken);
            return true;
        }

        if (exception is LoanAlreadyReturnedException loanAlreadyReturned)
        {
            _logger.LogInformation("Rejected {Method} {Path}: {Reason}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, loanAlreadyReturned.Message, traceId);
            
            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            var conflict = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = loanAlreadyReturned.Message,
                Extensions = {["traceId"] = traceId}
            };
            await httpContext.Response.WriteAsJsonAsync(
                conflict, options: null, contentType: "application/problem+json", cancellationToken);
            return true;
        }

        if (exception is ReferenceNotFoundException referenceNotFound)
        {
            _logger.LogInformation("Rejected {Method} {Path}: {Reason}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, referenceNotFound.Message, traceId);
            
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            var validationProblem = new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [referenceNotFound.Field] = [referenceNotFound.Message] 
            })
            {
                Status = StatusCodes.Status400BadRequest,
                Extensions = { ["traceId"] = traceId }
            };
            await httpContext.Response.WriteAsJsonAsync(
                validationProblem, options: null, contentType: "application/problem+json", cancellationToken);
            return true;
        }

        _logger.LogError(exception, "Unhandled exception for {Method} {Path}. TraceId: {TraceId}", httpContext.Request.Method, httpContext.Request.Path, traceId);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Extensions = { ["traceId"] = traceId }
        };
        await httpContext.Response.WriteAsJsonAsync(
            problem, options: null, contentType: "application/problem+json", cancellationToken
        );

        return true;
    }
}