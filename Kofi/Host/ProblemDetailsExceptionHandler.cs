using FluentValidation;
using Kofi.Common.Abstractions;
using Kofi.Common.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using JasperFx.Events;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wolverine.Persistence;

namespace Kofi.Host;

public class ProblemDetailsExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ProblemDetailsExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ValidationException validation => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
                Detail = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)),
            },
            // A rule of the domain said no: that is the caller's answer, not a
            // failure of ours.
            DomainRuleException rule => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Request cannot be processed",
                Detail = rule.Message,
            },
            // [Entity] found nothing to load.
            RequiredDataMissingException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not found",
            },
            NotFoundException notFound => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not found",
                Detail = notFound.Message,
            },
            // A body the model binder could not read is the caller's problem,
            // not ours. Without this arm it would leave here as a 500.
            BadHttpRequestException badRequest => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Malformed request",
                Detail = badRequest.Message,
            },
            // Someone else saved this aggregate after we loaded it. Retrying the
            // whole command could repeat its side effects, so the caller reloads
            // and decides again.
            DbUpdateConcurrencyException or EventStreamUnexpectedMaxEventIdException
                // A product's stream started by someone else at the same moment.
                or Marten.Exceptions.ExistingStreamIdCollisionException
                // Two movements written to one product's stream at once: the
                // stream version is unique, so the second one is refused
                // (MT003 is Marten's own "the stream moved on").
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

        var status = problem.Status ?? StatusCodes.Status500InternalServerError;

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        context.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
