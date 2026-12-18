using System.Text.Json;
using ilyaeykov_kt_41_23.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.UnitTests;

public class ExceptionHandlerMiddlewareTests
{
    [Fact]
    public async Task Invoke_УспешныйОбработчик_ПередаётУправлениеБезОшибки()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = new DefaultHttpContext();
        context.Response.Body = body;
        HttpContext? receivedContext = null;
        RequestDelegate next = current =>
        {
            receivedContext = current;
            current.Response.StatusCode = StatusCodes.Status204NoContent;
            return Task.CompletedTask;
        };
        var middleware = new ExceptionHandlerMiddleware(next, NullLogger<ExceptionHandlerMiddleware>.Instance);

        // Act
        await middleware.Invoke(context);

        // Assert
        Assert.Same(context, receivedContext);
        Assert.Equal(StatusCodes.Status204NoContent, context.Response.StatusCode);
        Assert.Equal(0, body.Length);
    }

    [Fact]
    public async Task Invoke_ИсключениеБезВнутреннего_ВозвращаетПустойСписокОшибок()
    {
        // Arrange
        const string message = "Ошибка запроса";
        using var body = new MemoryStream();
        var context = new DefaultHttpContext();
        context.Response.Body = body;
        RequestDelegate next = _ => Task.FromException(new InvalidOperationException(message));
        var middleware = new ExceptionHandlerMiddleware(next, NullLogger<ExceptionHandlerMiddleware>.Instance);

        // Act
        await middleware.Invoke(context);

        // Assert
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal("application/json; charset=utf-8", context.Response.ContentType);
        body.Position = 0;
        using var document = await JsonDocument.ParseAsync(body, cancellationToken: TestContext.Current.CancellationToken);
        var response = document.RootElement;
        Assert.False(response.GetProperty("succeeded").GetBoolean());
        Assert.Equal(message, response.GetProperty("message").GetString());
        Assert.Empty(response.GetProperty("errors").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, response.GetProperty("data").ValueKind);
    }

    [Fact]
    public async Task Invoke_ИсключениеСВнутренним_ВозвращаетСообщениеВнутреннейОшибки()
    {
        // Arrange
        const string message = "Ошибка запроса";
        const string innerMessage = "Причина ошибки";
        using var body = new MemoryStream();
        var context = new DefaultHttpContext();
        context.Response.Body = body;
        RequestDelegate next = _ => Task.FromException(
            new InvalidOperationException(message, new ArgumentException(innerMessage)));
        var middleware = new ExceptionHandlerMiddleware(next, NullLogger<ExceptionHandlerMiddleware>.Instance);

        // Act
        await middleware.Invoke(context);

        // Assert
        body.Position = 0;
        using var document = await JsonDocument.ParseAsync(body, cancellationToken: TestContext.Current.CancellationToken);
        var response = document.RootElement;
        Assert.Equal(message, response.GetProperty("message").GetString());
        var error = Assert.Single(response.GetProperty("errors").EnumerateArray());
        Assert.Equal(innerMessage, error.GetString());
    }
}
