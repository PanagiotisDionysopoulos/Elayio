
using Elayio.Data;
using Elayio.Entities;
using System.Net;

namespace Elayio.Middleware
{
    public class GlobalExceptionHandler : IMiddleware
    {
        private readonly AppDbContext _appDbContext;
        public GlobalExceptionHandler(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex) 
            {
                var statusCode = (int)HttpStatusCode.InternalServerError;
                var error = new Error
                {
                    Message = ex.Message,
                    Exception = ex.ToString(),
                    StatusCode = statusCode,
                    TimeStamp = DateTimeOffset.UtcNow
                };

                await _appDbContext.Errors.AddAsync(error);
                await _appDbContext.SaveChangesAsync();

                await context.Response.WriteAsJsonAsync("Something went wrong");
            }
        }
    }
}
