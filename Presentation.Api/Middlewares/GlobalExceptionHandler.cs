using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Middlewares
{
    public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
        {
            logger.LogError(
                exception,
                "Excepción no controlada: {Message}",
                exception.Message);

            // Mapeo de excepciones de dominio/aplicación a códigos HTTP
            var (statusCode, title) = exception switch
            {
                ArgumentException or BadHttpRequestException => (StatusCodes.Status400BadRequest, "Solicitud inválida"),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "No autorizado"),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
                _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = exception.Message, // En producción, oculta detalles internos para errores 500
                Type = $"https://httpstatuses.com/{statusCode}",
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            // Opcional: agregar TraceId para rastreo de logs
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}

