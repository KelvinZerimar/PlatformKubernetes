using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace PlatformService.Tests;

public sealed class SmokeTests : IClassFixture<PlatformServiceFactory>
{
    private readonly PlatformServiceFactory _factory;

    public SmokeTests(PlatformServiceFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ApplicationStartsAndReturnsNotFoundForUnknownRoute()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/not-a-route");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
