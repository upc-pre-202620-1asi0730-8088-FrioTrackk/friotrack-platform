using System.Text.Json;
using FrioTrack.Api.Interfaces;
using FrioTrack.Api.Shared.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class IdentityErrorResponsesTests {
    [Theory]
    [InlineData("invalidLanguage", 400, "es-419", "Selecciona español")]
    [InlineData("invalidLanguage", 400, "en-US", "Select Spanish")]
    [InlineData("assignedClientRole", 409, "es-419", "envíos asignados")]
    [InlineData("invalidResetToken", 400, "en-US", "Request a new recovery link")]
    public async Task Identity_errors_include_localized_guidance(string code, int status, string language, string guidance) {
        using var services = new ServiceCollection().BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Request.Headers.AcceptLanguage = language;
        using var body = new MemoryStream();
        context.Response.Body = body;
        var middleware = new ApiErrorMiddleware(_ => throw new ApiError(code, status), NullLogger<ApiErrorMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        body.Position = 0;
        using var json = await JsonDocument.ParseAsync(body);
        Assert.Equal(status, context.Response.StatusCode);
        Assert.Equal(code, json.RootElement.GetProperty("code").GetString());
        Assert.Contains(guidance, json.RootElement.GetProperty("message").GetString());
    }
}
