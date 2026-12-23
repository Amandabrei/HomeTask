using System.Diagnostics;

namespace HomeTask.Api.Middlewares
{
    /// <summary>
    /// Middleware responsável por registrar informações das requisições HTTP.
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        /// <summary>
        /// Inicializa o middleware de logging.
        /// </summary>
        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Processa a requisição e registra o resultado e o tempo de execução.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Requisição recebida {Method} {Path}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode =
                        StatusCodes.Status500InternalServerError;
                }

                _logger.LogError(
                    exception,
                    "Erro ao processar requisição {Method} {Path}. TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.TraceIdentifier
                );

                throw;
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "Requisição {Method} {Path} finalizada com status {StatusCode} em {ElapsedMilliseconds} ms. TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    context.TraceIdentifier
                );
            }
        }
    }
}
