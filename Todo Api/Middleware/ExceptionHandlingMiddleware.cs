using Microsoft.AspNetCore.Mvc;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Domain.Exceptions;

namespace Todo_Api.Middleware
{

    /// - NotFoundException          => 404
    /// - DomainException            => 400
    /// - ValidationException        => 422
    /// - UnauthorizedAccessException => 403
    /// - ConflictException          => 409
    /// - anything else              => 500 (logged; details only in Development)
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                    throw;

                var (status, problem) = Map(ex);
                if (status >= StatusCodes.Status500InternalServerError)
                    _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
        private (int, ProblemDetails) Map(Exception ex)
        {
            return ex switch
            {
                NotFoundException nf => (StatusCodes.Status404NotFound,
                    new ProblemDetails { Title = "Not Found", Detail = nf.Message, Status = StatusCodes.Status404NotFound }),

                DomainException de => (StatusCodes.Status400BadRequest,
                    new ProblemDetails { Title = "Domain Error", Detail = de.Message, Status = StatusCodes.Status400BadRequest }),

                FluentValidation.ValidationException ve =>
                    (StatusCodes.Status422UnprocessableEntity,
                        new ValidationProblemDetails(
                            ve.Errors.GroupBy(e => e.PropertyName)
                                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
                        { Title = "Validation Failed", Status = StatusCodes.Status422UnprocessableEntity }),

                UnauthorizedAccessException ua => (StatusCodes.Status403Forbidden,
                    new ProblemDetails { Title = "Forbidden", Detail = ua.Message, Status = StatusCodes.Status403Forbidden }),

                ConflictException ce => (StatusCodes.Status409Conflict,
                    new ProblemDetails { Title = "Conflict", Detail = ce.Message, Status = StatusCodes.Status409Conflict }),

                _ => (StatusCodes.Status500InternalServerError,
                    new ProblemDetails
                    {
                        Title = "Server Error",
                        // Exception messages can contain SQL, connection or file-system details.
                        Detail = _environment.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
                        Status = StatusCodes.Status500InternalServerError
                    })
            };
        }

       
    }
}