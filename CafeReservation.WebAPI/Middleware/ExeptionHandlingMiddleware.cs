using FluentValidation;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Net;
using System.Text.Json;

namespace CafeReservation.WebAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }

            catch (ValidationException validationException)
            {
                _logger.LogWarning("Some validation errors occured !");
                await HandleValidationExceptionAsync(context, validationException);
            }

            catch (Exception exception)
            {
                _logger.LogWarning("An unknown error occured !");
                await HandleGenericExceptionAsync(context, exception);
            }
        }
        public async Task HandleValidationExceptionAsync(HttpContext context, ValidationException validationException)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).FirstOrDefault());

            var response = new
            {
                Title = "Some validation errors occured !",
                Errors = errors,
                Status = (int)HttpStatusCode.BadRequest

            };

            var jsonResponse = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(jsonResponse);
        }

        public async Task HandleGenericExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                Title = "Some errors occured in server !",
                Status = (int)HttpStatusCode.InternalServerError,
                Errors = ex.Message
            };

            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json);

        }
    }
}
