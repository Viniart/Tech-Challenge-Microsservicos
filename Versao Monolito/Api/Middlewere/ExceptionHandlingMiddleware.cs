using System.Net;
using System.Text.Json;

namespace Api.Middlewere;

public class ExceptionHandlingMiddleware {
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger) {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context) {
        try {
            await _next(context);
        }
        catch (ArgumentException ex) {
            _logger.LogWarning(ex, "Erro de validação");
            await HandleExceptionAsync(context, ex.Message, HttpStatusCode.BadRequest);
        }
        catch (InvalidOperationException ex) {
            _logger.LogWarning(ex, "Operação inválida");
            await HandleExceptionAsync(context, ex.Message, HttpStatusCode.UnprocessableEntity);
        }
        catch (ApplicationException ex) {
            _logger.LogWarning(ex, "Erro de aplicação");
            await HandleExceptionAsync(context, ex.Message, HttpStatusCode.UnprocessableEntity);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Erro inesperado");
            await HandleExceptionAsync(context, "Erro interno do servidor", HttpStatusCode.InternalServerError);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, string message, HttpStatusCode statusCode) {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            status = context.Response.StatusCode,
            erro = message
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
