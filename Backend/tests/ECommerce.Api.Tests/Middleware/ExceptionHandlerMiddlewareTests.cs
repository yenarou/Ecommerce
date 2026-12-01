using System.Text.Json;
using System.Text;
using ECommerce.Api.Middleware;
using ECommerce.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace ECommerce.Api.Tests.Middleware;

public class ExceptionHandlerMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenNextSucceeds_PassesThroughWithoutChangingResponse()
    {
        var context = new DefaultHttpContext();
        var middleware = CreateMiddleware(_ => Task.CompletedTask);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.Null(context.Response.ContentType);
    }

    [Fact]
    public async Task InvokeAsync_WhenProductIsMissing_WritesNotFoundProblem()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = CreateMiddleware(
            _ => Task.FromException(new ProductNotFoundException("product-id")));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        using var problem = await ReadProblem(context.Response.Body);
        Assert.Equal("Product Not Found", problem.RootElement.GetProperty("title").GetString());
        Assert.Equal(404, problem.RootElement.GetProperty("status").GetInt32());
        Assert.Contains("product-id", problem.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task InvokeAsync_WhenTransitionIsInvalid_WritesConflictProblem()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = CreateMiddleware(
            _ => Task.FromException(new InvalidOrderStatusTransition("Pending", "Shipped")));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        using var problem = await ReadProblem(context.Response.Body);
        Assert.Equal("Invalid Order Status Transition", problem.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task InvokeAsync_WhenUnexpectedExceptionOccurs_WritesInternalServerError()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = CreateMiddleware(
            _ => Task.FromException(new InvalidOperationException("unexpected failure")));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        using var problem = await ReadProblem(context.Response.Body);
        Assert.Equal("Internal Server Error", problem.RootElement.GetProperty("title").GetString());
        Assert.Equal(
            "An unexpected error occurred.",
            problem.RootElement.GetProperty("detail").GetString());
        Assert.DoesNotContain("unexpected failure", problem.RootElement.ToString());
    }

    private static ExceptionHandlerMiddleware CreateMiddleware(RequestDelegate next) =>
        new(next, NullLogger<ExceptionHandlerMiddleware>.Instance);

    private static async Task<JsonDocument> ReadProblem(Stream body)
    {
        body.Position = 0;
        using var reader = new StreamReader(body, Encoding.UTF8, true, 1024, true);
        var json = await reader.ReadToEndAsync();
        return JsonDocument.Parse(json);
    }
}
