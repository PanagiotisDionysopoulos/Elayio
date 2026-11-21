using System.Net;
using Elayio.Data;
using Elayio.Entities;
using FluentValidation;

namespace Elayio.Middleware
{
    public class GlobalValidationHandler : IMiddleware
    {
        private readonly AppDbContext _context;

        public GlobalValidationHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException ex)
            {
                var errors = ex.Errors
                    .Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                    .ToList();

                var formattedMessage = string.Join(" | ", errors.Select(e => $"{e.field}: {e.message}"));

                var error = new Error
                {
                    Message = formattedMessage,
                    Exception = ex.ToString(),
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    TimeStamp = DateTimeOffset.UtcNow
                };

                await _context.Errors.AddAsync(error);
                await _context.SaveChangesAsync();

                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        success = false,
                        message = "Validation failed",
                        errors
                    });
                }
            }
        }
    }
}