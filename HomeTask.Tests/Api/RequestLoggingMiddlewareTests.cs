using HomeTask.Api.Middlewares;
using Microsoft.AspNetCore.Http;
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
    public async Task InvokeAsync_NextThrows_SetsServerErrorAndRethrows()
    {
        var context = new DefaultHttpContext();
        var expected = new InvalidOperationException("Failure");
        var middleware = new RequestLoggingMiddleware(_ => Task.FromException(expected), NullLogger<RequestLoggingMiddleware>.Instance);

        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));

        Assert.Same(expected, actual);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
    }
}
