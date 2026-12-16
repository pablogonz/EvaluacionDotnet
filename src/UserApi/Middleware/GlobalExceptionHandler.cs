using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserApi.Exceptions;

namespace UserApi.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string ProblemJsonContentType = "application/problem+json";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = CreateProblemDetails(exception);

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Error no controlado procesando {Path}", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning("Solicitud rechazada ({Status}) en {Path}: {Message}",
                problem.Status, httpContext.Request.Path, exception.Message);
        }

        problem.Instance = httpContext.Request.Path;
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync<object>(
            problem, options: null, contentType: ProblemJsonContentType, cancellationToken);

        return true;
    }

    private static ProblemDetails CreateProblemDetails(Exception exception) => exception switch
    {
        ValidationException validationException => new ValidationProblemDetails(
            validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Los datos enviados no son válidos."
        },
        InvalidCredentialsException => new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "No autorizado.",
            Detail = exception.Message
        },
        HttpRequestException or TaskCanceledException => new ProblemDetails
        {
            Status = StatusCodes.Status502BadGateway,
            Title = "Error al comunicarse con el servicio externo.",
            Detail = "La API de jsonplaceholder no respondió correctamente. Intente más tarde."
        },
        _ => new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Ocurrió un error inesperado.",
            Detail = "Contacte al administrador si el problema persiste."
        }
    };
}
