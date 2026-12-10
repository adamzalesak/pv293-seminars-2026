using FluentValidation;
using JasperFx.Events;
using Kofi.Common.Abstractions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Npgsql;
using Wolverine.Persistence;

namespace Kofi.Warehouse.Host;

// The warehouse's answers to failed requests, as the shop gives them.
public class WarehouseProblems(IProblemDetailsService problemDetailsService, ILogger<WarehouseProblems> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var problem = exception switch
        {
            ValidationException validation => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
                Detail = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)),
            },
            DomainRuleException rule => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Request cannot be processed",
                Detail = rule.Message,
            },
            RequiredDataMissingException or NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not found",
            },
            BadHttpRequestException badRequest => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Malformed request",
                Detail = badRequest.Message,
            },
            // Two movements written to one product's stream at once.
            EventStreamUnexpectedMaxEventIdException
                or ExistingStreamIdCollisionException
                or PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, TableName: "mt_events" }
                or PostgresException { SqlState: "MT003" } => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Changed meanwhile",
                Detail = "The data changed after it was loaded. Reload it and try again.",
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Unexpected error",
            },
        };

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        context.Response.StatusCode = problem.Status!.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
