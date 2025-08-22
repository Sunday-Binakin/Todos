using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;
using ToDoApp.Domain.Dtos;

namespace ToDoApp.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        _logger.LogError(ex, "An unexpected error occurred: {Message}", ex.Message);

        var response = new ErrorResponse
        {
            Type = ex.GetType().Name,
            Message = ex.Message,
            StatusCode = (int)HttpStatusCode.InternalServerError,
            StackTrace = _env.IsDevelopment() ? ex.StackTrace : null
        };

        switch (ex)
        {
            case ArgumentException argEx:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = argEx.Message;
                break;
            case KeyNotFoundException notFoundEx:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                response.Message = notFoundEx.Message;
                break;
            case DbUpdateException dbEx:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = "Database error: Unable to save changes. " + 
                    (dbEx.InnerException?.Message ?? "Check the data and try again.");
                break;
            case InvalidOperationException invEx:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.Message = invEx.Message;
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}