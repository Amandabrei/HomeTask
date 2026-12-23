using HomeTask.Api.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace HomeTask.Tests.Api;

public class RequestLoggingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_NextCompletes_PreservesResponseStatus()
    {
        var context = new DefaultHttpContext();
        context.Response.StatusCode = StatusCodes.Status204NoContent;
        var middleware = new RequestLoggingMiddleware(_ => Task.CompletedTask, NullLogger<RequestLoggingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status204NoContent, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_LogsRequestEntryAndCompletion()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/api/TaskList";
        context.Response.StatusCode = StatusCodes.Status204NoContent;
        var logger = new CapturingLogger<RequestLoggingMiddleware>();
        var middleware = new RequestLoggingMiddleware(_ => Task.CompletedTask, logger);

        await middleware.InvokeAsync(context);

        Assert.Collection(
            logger.Messages,
            entry => Assert.Contains("Requisição recebida GET /api/TaskList", entry),
            completion =>
            {
                Assert.Contains("Requisição GET /api/TaskList finalizada", completion);
                Assert.Contains("status 204", completion);
                Assert.Contains(context.TraceIdentifier, completion);
            });
    }

    [Fact]
    public async Task InvokeAsync_NextThrows_SetsServerErrorAndRethrows()
    {
        var context = new DefaultHttpContext();
        var expected = new InvalidOperationException("Failure");
        var middleware = new RequestLoggingMiddleware(_ => Task.FromException(expected), NullLogger<RequestLoggingMiddleware>.Instance);

        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));

        Assert.Same(expected, actual);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Messages.Add(formatter(state, exception));
        }
    }
}
