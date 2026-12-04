using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlatformsService.Data;
using PlatformsService.Dtos;
using Xunit;

namespace PlatformService.Tests;

public sealed class PlatformReadEndpointTests
{
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task GetPlatformsReturnsSeededCollection()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/Api/Platforms");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var platforms = await response.Content.ReadFromJsonAsync<List<PlatformReadDto>>(WebJson);
        Assert.NotNull(platforms);
        Assert.NotEmpty(platforms);
    }

    [Fact]
    public async Task GetPlatformsReturnsAnEmptyCollectionWhenNoPlatformsExist()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Platforms.RemoveRange(await db.Platforms.ToListAsync());
            await db.SaveChangesAsync();
        }

        var response = await client.GetAsync("/Api/Platforms");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var platforms = await response.Content.ReadFromJsonAsync<List<PlatformReadDto>>(WebJson);
        Assert.NotNull(platforms);
        Assert.Empty(platforms);
    }

    [Fact]
    public async Task GetPlatformReturnsTheRequestedPlatform()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/Api/Platforms/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var platform = await response.Content.ReadFromJsonAsync<PlatformReadDto>(WebJson);
        Assert.NotNull(platform);
        Assert.Equal("Do Net", platform.name);
    }

    [Fact]
    public async Task GetPlatformReturnsNotFoundForUnknownId()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/Api/Platforms/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
